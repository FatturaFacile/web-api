# Modulo: HOSPITALITY

Totale endpoint: **59**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/hospitality/accommodations` | `api.v1.hospitality.accommodations.index` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@accommodations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/accommodations` | `api.v1.hospitality.accommodations.store` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@storeAccommodation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `PUT` | `/api/v1/hospitality/accommodations/{id}` | `api.v1.hospitality.accommodations.update` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@updateAccommodation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/availability-grid` | `api.v1.hospitality.stays.availability-grid` | `Modules\Hospitality\Http\Controllers\StayController@availabilityGrid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/folio-entries/{id}/void` | `api.v1.hospitality.folio-entries.void` | `Modules\Hospitality\Http\Controllers\StayController@voidEntry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/group-blocks` | `api.v1.hospitality.group-blocks.index` | `Modules\Hospitality\Http\Controllers\GroupBlockController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/group-blocks` | `api.v1.hospitality.group-blocks.store` | `Modules\Hospitality\Http\Controllers\GroupBlockController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/group-blocks/{id}` | `api.v1.hospitality.group-blocks.show` | `Modules\Hospitality\Http\Controllers\GroupBlockController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `PUT` | `/api/v1/hospitality/group-blocks/{id}` | `api.v1.hospitality.group-blocks.update` | `Modules\Hospitality\Http\Controllers\GroupBlockController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/group-blocks/{id}/cancel` | `api.v1.hospitality.group-blocks.cancel` | `Modules\Hospitality\Http\Controllers\GroupBlockController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/group-blocks/{id}/dates` | `api.v1.hospitality.group-blocks.dates` | `Modules\Hospitality\Http\Controllers\GroupBlockController@changeDates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/group-blocks/{id}/release` | `api.v1.hospitality.group-blocks.release` | `Modules\Hospitality\Http\Controllers\GroupBlockController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/group-blocks/{id}/stays` | `api.v1.hospitality.group-blocks.stays.store` | `Modules\Hospitality\Http\Controllers\GroupBlockController@storeStay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/housekeeping-tasks` | `api.v1.hospitality.housekeeping-tasks.index` | `Modules\Hospitality\Http\Controllers\HousekeepingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/housekeeping-tasks` | `api.v1.hospitality.housekeeping-tasks.store` | `Modules\Hospitality\Http\Controllers\HousekeepingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/housekeeping-tasks/{id}/complete` | `api.v1.hospitality.housekeeping-tasks.complete` | `Modules\Hospitality\Http\Controllers\HousekeepingController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/housekeeping-tasks/{id}/start` | `api.v1.hospitality.housekeeping-tasks.start` | `Modules\Hospitality\Http\Controllers\HousekeepingController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/kitchen-tickets` | `api.v1.hospitality.kitchen-tickets.index` | `Modules\Hospitality\Http\Controllers\OrderController@tickets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/kitchen-tickets/{id}/status` | `api.v1.hospitality.kitchen-tickets.advance` | `Modules\Hospitality\Http\Controllers\OrderController@advanceTicket` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/order-items/{id}/void` | `api.v1.hospitality.items.void` | `Modules\Hospitality\Http\Controllers\OrderController@void` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/orders` | `api.v1.hospitality.orders.store` | `Modules\Hospitality\Http\Controllers\OrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/orders/{id}` | `api.v1.hospitality.orders.show` | `Modules\Hospitality\Http\Controllers\OrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/orders/{id}/bill` | `api.v1.hospitality.orders.bill` | `Modules\Hospitality\Http\Controllers\OrderController@bill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/orders/{id}/cancel` | `api.v1.hospitality.orders.cancel` | `Modules\Hospitality\Http\Controllers\OrderController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/orders/{id}/fire` | `api.v1.hospitality.orders.fire` | `Modules\Hospitality\Http\Controllers\OrderController@fire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/orders/{id}/items` | `api.v1.hospitality.orders.items.store` | `Modules\Hospitality\Http\Controllers\OrderController@storeItems` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/orders/{id}/move` | `api.v1.hospitality.orders.move` | `Modules\Hospitality\Http\Controllers\OrderController@move` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/orders/{id}/payments` | `api.v1.hospitality.orders.payments.store` | `Modules\Hospitality\Http\Controllers\OrderController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/rate-plans` | `api.v1.hospitality.rate-plans.index` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@ratePlans` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/rate-plans` | `api.v1.hospitality.rate-plans.store` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@storeRatePlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `PUT` | `/api/v1/hospitality/rate-plans/{id}` | `api.v1.hospitality.rate-plans.update` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@updateRatePlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/reservations` | `api.v1.hospitality.reservations.index` | `Modules\Hospitality\Http\Controllers\ReservationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/reservations` | `api.v1.hospitality.reservations.store` | `Modules\Hospitality\Http\Controllers\ReservationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/reservations/availability` | `api.v1.hospitality.reservations.availability` | `Modules\Hospitality\Http\Controllers\ReservationController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/reservations/{id}` | `api.v1.hospitality.reservations.show` | `Modules\Hospitality\Http\Controllers\ReservationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `PUT` | `/api/v1/hospitality/reservations/{id}` | `api.v1.hospitality.reservations.update` | `Modules\Hospitality\Http\Controllers\ReservationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/reservations/{id}/seat` | `api.v1.hospitality.reservations.seat` | `Modules\Hospitality\Http\Controllers\ReservationController@seat` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/reservations/{id}/status` | `api.v1.hospitality.reservations.status` | `Modules\Hospitality\Http\Controllers\ReservationController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/room-types` | `api.v1.hospitality.room-types.index` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@roomTypes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/room-types` | `api.v1.hospitality.room-types.store` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@storeRoomType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `PUT` | `/api/v1/hospitality/room-types/{id}` | `api.v1.hospitality.room-types.update` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@updateRoomType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/rooms` | `api.v1.hospitality.rooms.index` | `Modules\Hospitality\Http\Controllers\FloorController@rooms` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/rooms` | `api.v1.hospitality.rooms.store` | `Modules\Hospitality\Http\Controllers\FloorController@storeRoom` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/rooms/{id}/plan` | `api.v1.hospitality.rooms.plan` | `Modules\Hospitality\Http\Controllers\FloorController@plan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/rooms/{id}/tables` | `api.v1.hospitality.rooms.tables.store` | `Modules\Hospitality\Http\Controllers\FloorController@storeTable` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/stay-availability` | `api.v1.hospitality.stays.availability` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/stay-quote` | `api.v1.hospitality.stays.quote` | `Modules\Hospitality\Http\Controllers\LodgingCatalogController@quote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/stays` | `api.v1.hospitality.stays.index` | `Modules\Hospitality\Http\Controllers\StayController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/stays` | `api.v1.hospitality.stays.store` | `Modules\Hospitality\Http\Controllers\StayController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/stays/{id}` | `api.v1.hospitality.stays.show` | `Modules\Hospitality\Http\Controllers\StayController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/stays/{id}/cancel` | `api.v1.hospitality.stays.cancel` | `Modules\Hospitality\Http\Controllers\StayController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/stays/{id}/charges` | `api.v1.hospitality.stays.charges.store` | `Modules\Hospitality\Http\Controllers\StayController@storeCharge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/stays/{id}/check-in` | `api.v1.hospitality.stays.check-in` | `Modules\Hospitality\Http\Controllers\StayController@checkIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/stays/{id}/check-out` | `api.v1.hospitality.stays.check-out` | `Modules\Hospitality\Http\Controllers\StayController@checkOut` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `GET|HEAD` | `/api/v1/hospitality/stays/{id}/folio-statement` | `api.v1.hospitality.stays.folio-statement` | `Modules\Hospitality\Http\Controllers\StayController@folioStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/stays/{id}/invoice` | `api.v1.hospitality.stays.invoice` | `Modules\Hospitality\Http\Controllers\StayController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/stays/{id}/no-show` | `api.v1.hospitality.stays.no-show` | `Modules\Hospitality\Http\Controllers\StayController@noShow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `POST` | `/api/v1/hospitality/stays/{id}/payments` | `api.v1.hospitality.stays.payments.store` | `Modules\Hospitality\Http\Controllers\StayController@storePayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |
| `PUT` | `/api/v1/hospitality/tables/{id}` | `api.v1.hospitality.tables.update` | `Modules\Hospitality\Http\Controllers\FloorController@updateTable` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/hospitality/accommodations`

- **Route Name**: `api.v1.hospitality.accommodations.index`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@accommodations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `room_type_id`
  - `housekeeping_status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Accommodation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/accommodations`

- **Route Name**: `api.v1.hospitality.accommodations.store`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@storeAccommodation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', Accommodation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hospitality/accommodations/{id}`

- **Route Name**: `api.v1.hospitality.accommodations.update`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@updateAccommodation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $room`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/availability-grid`

- **Route Name**: `api.v1.hospitality.stays.availability-grid`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@availabilityGrid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\GroupBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'group-blocks.store', 'group-blocks.update' => ['name' => [$required, 'string', 'max:160'], 'organizer' => ['nullable', 'string', 'max:160'], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'check_in_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d'], 'check_out_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => [$required, 'date_format:Y-m-d', 'before_or_equal:check_in_date'], 'notes' => ['nullable', 'string', 'max:2000'], 'rooms' => [$required, 'array', 'min:1', 'max:50'], 'rooms.*.room_type_id' => ['required', 'uuid', 'distinct', $this->ownRow('hosp_room_types')], 'rooms.*.rooms_blocked' => ['required', 'integer', 'min:1', 'max:500'], 'rooms.*.nightly_rate' => ['nullable', 'numeric', 'min:0', 'max:9999999']],
    'group-blocks.dates' => ['check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:check_in_date']],
    'group-blocks.stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['sometimes', 'date_format:Y-m-d'], 'check_out_date' => ['sometimes', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.invoice' => ['contact_id' => ['required', 'uuid', $this->ownRow('contacts')], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'category_tax_rates' => ['sometimes', 'array:' . implode(',', FolioEntry::Categories)], 'category_tax_rates.*' => ['decimal:0,2', 'min:0', 'max:100'], 'date' => ['nullable', 'date_format:Y-m-d']],
    'stays.availability-grid' => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->lodging->availabilityGrid((string) $request->validated('from'), (string) $request->validated('to'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Stay::class`
- **Service / Action Calls**: `$this->lodging->availabilityGrid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/folio-entries/{id}/void`

- **Route Name**: `api.v1.hospitality.folio-entries.void`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@voidEntry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $entry`
- **Service / Action Calls**: `$this->lodging->voidEntry()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/group-blocks`

- **Route Name**: `api.v1.hospitality.group-blocks.index`
- **Action**: `Modules\Hospitality\Http\Controllers\GroupBlockController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', GroupBlock::class`
- **Eager Loading (`with`/`load`)**: `'rooms'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/group-blocks`

- **Route Name**: `api.v1.hospitality.group-blocks.store`
- **Action**: `Modules\Hospitality\Http\Controllers\GroupBlockController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\GroupBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'group-blocks.store', 'group-blocks.update' => ['name' => [$required, 'string', 'max:160'], 'organizer' => ['nullable', 'string', 'max:160'], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'check_in_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d'], 'check_out_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => [$required, 'date_format:Y-m-d', 'before_or_equal:check_in_date'], 'notes' => ['nullable', 'string', 'max:2000'], 'rooms' => [$required, 'array', 'min:1', 'max:50'], 'rooms.*.room_type_id' => ['required', 'uuid', 'distinct', $this->ownRow('hosp_room_types')], 'rooms.*.rooms_blocked' => ['required', 'integer', 'min:1', 'max:500'], 'rooms.*.nightly_rate' => ['nullable', 'numeric', 'min:0', 'max:9999999']],
    'group-blocks.dates' => ['check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:check_in_date']],
    'group-blocks.stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['sometimes', 'date_format:Y-m-d'], 'check_out_date' => ['sometimes', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.invoice' => ['contact_id' => ['required', 'uuid', $this->ownRow('contacts')], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'category_tax_rates' => ['sometimes', 'array:' . implode(',', FolioEntry::Categories)], 'category_tax_rates.*' => ['decimal:0,2', 'min:0', 'max:100'], 'date' => ['nullable', 'date_format:Y-m-d']],
    'stays.availability-grid' => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', GroupBlock::class`
- **Service / Action Calls**: `$this->groups->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/group-blocks/{id}`

- **Route Name**: `api.v1.hospitality.group-blocks.show`
- **Action**: `Modules\Hospitality\Http\Controllers\GroupBlockController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hospitality/group-blocks/{id}`

- **Route Name**: `api.v1.hospitality.group-blocks.update`
- **Action**: `Modules\Hospitality\Http\Controllers\GroupBlockController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\GroupBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'group-blocks.store', 'group-blocks.update' => ['name' => [$required, 'string', 'max:160'], 'organizer' => ['nullable', 'string', 'max:160'], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'check_in_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d'], 'check_out_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => [$required, 'date_format:Y-m-d', 'before_or_equal:check_in_date'], 'notes' => ['nullable', 'string', 'max:2000'], 'rooms' => [$required, 'array', 'min:1', 'max:50'], 'rooms.*.room_type_id' => ['required', 'uuid', 'distinct', $this->ownRow('hosp_room_types')], 'rooms.*.rooms_blocked' => ['required', 'integer', 'min:1', 'max:500'], 'rooms.*.nightly_rate' => ['nullable', 'numeric', 'min:0', 'max:9999999']],
    'group-blocks.dates' => ['check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:check_in_date']],
    'group-blocks.stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['sometimes', 'date_format:Y-m-d'], 'check_out_date' => ['sometimes', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.invoice' => ['contact_id' => ['required', 'uuid', $this->ownRow('contacts')], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'category_tax_rates' => ['sometimes', 'array:' . implode(',', FolioEntry::Categories)], 'category_tax_rates.*' => ['decimal:0,2', 'min:0', 'max:100'], 'date' => ['nullable', 'date_format:Y-m-d']],
    'stays.availability-grid' => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/group-blocks/{id}/cancel`

- **Route Name**: `api.v1.hospitality.group-blocks.cancel`
- **Action**: `Modules\Hospitality\Http\Controllers\GroupBlockController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/group-blocks/{id}/dates`

- **Route Name**: `api.v1.hospitality.group-blocks.dates`
- **Action**: `Modules\Hospitality\Http\Controllers\GroupBlockController@changeDates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\GroupBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'group-blocks.store', 'group-blocks.update' => ['name' => [$required, 'string', 'max:160'], 'organizer' => ['nullable', 'string', 'max:160'], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'check_in_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d'], 'check_out_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => [$required, 'date_format:Y-m-d', 'before_or_equal:check_in_date'], 'notes' => ['nullable', 'string', 'max:2000'], 'rooms' => [$required, 'array', 'min:1', 'max:50'], 'rooms.*.room_type_id' => ['required', 'uuid', 'distinct', $this->ownRow('hosp_room_types')], 'rooms.*.rooms_blocked' => ['required', 'integer', 'min:1', 'max:500'], 'rooms.*.nightly_rate' => ['nullable', 'numeric', 'min:0', 'max:9999999']],
    'group-blocks.dates' => ['check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:check_in_date']],
    'group-blocks.stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['sometimes', 'date_format:Y-m-d'], 'check_out_date' => ['sometimes', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.invoice' => ['contact_id' => ['required', 'uuid', $this->ownRow('contacts')], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'category_tax_rates' => ['sometimes', 'array:' . implode(',', FolioEntry::Categories)], 'category_tax_rates.*' => ['decimal:0,2', 'min:0', 'max:100'], 'date' => ['nullable', 'date_format:Y-m-d']],
    'stays.availability-grid' => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->changeDates()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/group-blocks/{id}/release`

- **Route Name**: `api.v1.hospitality.group-blocks.release`
- **Action**: `Modules\Hospitality\Http\Controllers\GroupBlockController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->release()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/group-blocks/{id}/stays`

- **Route Name**: `api.v1.hospitality.group-blocks.stays.store`
- **Action**: `Modules\Hospitality\Http\Controllers\GroupBlockController@storeStay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\GroupBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'group-blocks.store', 'group-blocks.update' => ['name' => [$required, 'string', 'max:160'], 'organizer' => ['nullable', 'string', 'max:160'], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'check_in_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d'], 'check_out_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => [$required, 'date_format:Y-m-d', 'before_or_equal:check_in_date'], 'notes' => ['nullable', 'string', 'max:2000'], 'rooms' => [$required, 'array', 'min:1', 'max:50'], 'rooms.*.room_type_id' => ['required', 'uuid', 'distinct', $this->ownRow('hosp_room_types')], 'rooms.*.rooms_blocked' => ['required', 'integer', 'min:1', 'max:500'], 'rooms.*.nightly_rate' => ['nullable', 'numeric', 'min:0', 'max:9999999']],
    'group-blocks.dates' => ['check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:check_in_date']],
    'group-blocks.stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['sometimes', 'date_format:Y-m-d'], 'check_out_date' => ['sometimes', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.invoice' => ['contact_id' => ['required', 'uuid', $this->ownRow('contacts')], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'category_tax_rates' => ['sometimes', 'array:' . implode(',', FolioEntry::Categories)], 'category_tax_rates.*' => ['decimal:0,2', 'min:0', 'max:100'], 'date' => ['nullable', 'date_format:Y-m-d']],
    'stays.availability-grid' => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Stay::class`
- **Eager Loading (`with`/`load`)**: `'roomType'`
- **Service / Action Calls**: `$this->groups->bookStay()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/housekeeping-tasks`

- **Route Name**: `api.v1.hospitality.housekeeping-tasks.index`
- **Action**: `Modules\Hospitality\Http\Controllers\HousekeepingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `due_on`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', HousekeepingTask::class`
- **Eager Loading (`with`/`load`)**: `'accommodation'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/housekeeping-tasks`

- **Route Name**: `api.v1.hospitality.housekeeping-tasks.store`
- **Action**: `Modules\Hospitality\Http\Controllers\HousekeepingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', HousekeepingTask::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/housekeeping-tasks/{id}/complete`

- **Route Name**: `api.v1.hospitality.housekeeping-tasks.complete`
- **Action**: `Modules\Hospitality\Http\Controllers\HousekeepingController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lodging->completeTask()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/housekeeping-tasks/{id}/start`

- **Route Name**: `api.v1.hospitality.housekeeping-tasks.start`
- **Action**: `Modules\Hospitality\Http\Controllers\HousekeepingController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lodging->startTask()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/kitchen-tickets`

- **Route Name**: `api.v1.hospitality.kitchen-tickets.index`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@tickets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', KitchenTicket::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/kitchen-tickets/{id}/status`

- **Route Name**: `api.v1.hospitality.kitchen-tickets.advance`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@advanceTicket`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $ticket`
- **Service / Action Calls**: `$this->service->advanceTicket()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/order-items/{id}/void`

- **Route Name**: `api.v1.hospitality.items.void`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@void`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $item`
- **Service / Action Calls**: `$this->service->voidItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/orders`

- **Route Name**: `api.v1.hospitality.orders.store`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Order::class`
- **Service / Action Calls**: `$this->service->openOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/orders/{id}`

- **Route Name**: `api.v1.hospitality.orders.show`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'payments']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/orders/{id}/bill`

- **Route Name**: `api.v1.hospitality.orders.bill`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@bill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->service->bill($this->order($id, 'view'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->bill()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/orders/{id}/cancel`

- **Route Name**: `api.v1.hospitality.orders.cancel`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $order`
- **Service / Action Calls**: `$this->service->cancelOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/orders/{id}/fire`

- **Route Name**: `api.v1.hospitality.orders.fire`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@fire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->fireCourse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/orders/{id}/items`

- **Route Name**: `api.v1.hospitality.orders.items.store`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@storeItems`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->addItems()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/orders/{id}/move`

- **Route Name**: `api.v1.hospitality.orders.move`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@move`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->moveOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/orders/{id}/payments`

- **Route Name**: `api.v1.hospitality.orders.payments.store`
- **Action**: `Modules\Hospitality\Http\Controllers\OrderController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->pay()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/rate-plans`

- **Route Name**: `api.v1.hospitality.rate-plans.index`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@ratePlans`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RatePlan::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/rate-plans`

- **Route Name**: `api.v1.hospitality.rate-plans.store`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@storeRatePlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', RatePlan::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hospitality/rate-plans/{id}`

- **Route Name**: `api.v1.hospitality.rate-plans.update`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@updateRatePlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $plan`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/reservations`

- **Route Name**: `api.v1.hospitality.reservations.index`
- **Action**: `Modules\Hospitality\Http\Controllers\ReservationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\ReservationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'reservations.store', 'reservations.update' => ['table_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('hosp_tables')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'guest_name' => [$presence, 'string', 'max:150'], 'guest_phone' => ['sometimes', 'nullable', 'string', 'max:40'], 'guest_email' => ['sometimes', 'nullable', 'email', 'max:190'], 'party_size' => [$presence, 'integer', 'min:1', 'max:100'], 'starts_at' => [$presence, 'date'], 'duration_minutes' => [$presence, 'integer', 'min:15', 'max:720'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'reservations.index' => ['date' => ['required', 'date_format:Y-m-d'], 'room_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_rooms')], 'status' => ['sometimes', 'string', 'in:booked,seated,completed,cancelled,no_show']],
    'reservations.availability' => ['starts_at' => ['required', 'date'], 'duration_minutes' => ['required', 'integer', 'min:15', 'max:720'], 'party_size' => ['required', 'integer', 'min:1', 'max:100']],
    'reservations.seat' => ['table_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_tables')]],
    'reservations.status' => ['status' => ['required', 'string', 'in:cancelled,no_show,completed'], 'reason' => ['required_if:status,cancelled,no_show', 'nullable', 'string', 'min:3', 'max:255']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Reservation::class`
- **Service / Action Calls**: `$this->reservations->calendarQuery()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/reservations`

- **Route Name**: `api.v1.hospitality.reservations.store`
- **Action**: `Modules\Hospitality\Http\Controllers\ReservationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\ReservationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'reservations.store', 'reservations.update' => ['table_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('hosp_tables')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'guest_name' => [$presence, 'string', 'max:150'], 'guest_phone' => ['sometimes', 'nullable', 'string', 'max:40'], 'guest_email' => ['sometimes', 'nullable', 'email', 'max:190'], 'party_size' => [$presence, 'integer', 'min:1', 'max:100'], 'starts_at' => [$presence, 'date'], 'duration_minutes' => [$presence, 'integer', 'min:15', 'max:720'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'reservations.index' => ['date' => ['required', 'date_format:Y-m-d'], 'room_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_rooms')], 'status' => ['sometimes', 'string', 'in:booked,seated,completed,cancelled,no_show']],
    'reservations.availability' => ['starts_at' => ['required', 'date'], 'duration_minutes' => ['required', 'integer', 'min:15', 'max:720'], 'party_size' => ['required', 'integer', 'min:1', 'max:100']],
    'reservations.seat' => ['table_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_tables')]],
    'reservations.status' => ['status' => ['required', 'string', 'in:cancelled,no_show,completed'], 'reason' => ['required_if:status,cancelled,no_show', 'nullable', 'string', 'min:3', 'max:255']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Reservation::class`
- **Service / Action Calls**: `$this->reservations->book()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/reservations/availability`

- **Route Name**: `api.v1.hospitality.reservations.availability`
- **Action**: `Modules\Hospitality\Http\Controllers\ReservationController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\ReservationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'reservations.store', 'reservations.update' => ['table_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('hosp_tables')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'guest_name' => [$presence, 'string', 'max:150'], 'guest_phone' => ['sometimes', 'nullable', 'string', 'max:40'], 'guest_email' => ['sometimes', 'nullable', 'email', 'max:190'], 'party_size' => [$presence, 'integer', 'min:1', 'max:100'], 'starts_at' => [$presence, 'date'], 'duration_minutes' => [$presence, 'integer', 'min:15', 'max:720'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'reservations.index' => ['date' => ['required', 'date_format:Y-m-d'], 'room_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_rooms')], 'status' => ['sometimes', 'string', 'in:booked,seated,completed,cancelled,no_show']],
    'reservations.availability' => ['starts_at' => ['required', 'date'], 'duration_minutes' => ['required', 'integer', 'min:15', 'max:720'], 'party_size' => ['required', 'integer', 'min:1', 'max:100']],
    'reservations.seat' => ['table_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_tables')]],
    'reservations.status' => ['status' => ['required', 'string', 'in:cancelled,no_show,completed'], 'reason' => ['required_if:status,cancelled,no_show', 'nullable', 'string', 'min:3', 'max:255']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Reservation::class`
- **Service / Action Calls**: `$this->reservations->availableTables()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/reservations/{id}`

- **Route Name**: `api.v1.hospitality.reservations.show`
- **Action**: `Modules\Hospitality\Http\Controllers\ReservationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'diningTable'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hospitality/reservations/{id}`

- **Route Name**: `api.v1.hospitality.reservations.update`
- **Action**: `Modules\Hospitality\Http\Controllers\ReservationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\ReservationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'reservations.store', 'reservations.update' => ['table_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('hosp_tables')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'guest_name' => [$presence, 'string', 'max:150'], 'guest_phone' => ['sometimes', 'nullable', 'string', 'max:40'], 'guest_email' => ['sometimes', 'nullable', 'email', 'max:190'], 'party_size' => [$presence, 'integer', 'min:1', 'max:100'], 'starts_at' => [$presence, 'date'], 'duration_minutes' => [$presence, 'integer', 'min:15', 'max:720'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'reservations.index' => ['date' => ['required', 'date_format:Y-m-d'], 'room_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_rooms')], 'status' => ['sometimes', 'string', 'in:booked,seated,completed,cancelled,no_show']],
    'reservations.availability' => ['starts_at' => ['required', 'date'], 'duration_minutes' => ['required', 'integer', 'min:15', 'max:720'], 'party_size' => ['required', 'integer', 'min:1', 'max:100']],
    'reservations.seat' => ['table_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_tables')]],
    'reservations.status' => ['status' => ['required', 'string', 'in:cancelled,no_show,completed'], 'reason' => ['required_if:status,cancelled,no_show', 'nullable', 'string', 'min:3', 'max:255']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reservations->reschedule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/reservations/{id}/seat`

- **Route Name**: `api.v1.hospitality.reservations.seat`
- **Action**: `Modules\Hospitality\Http\Controllers\ReservationController@seat`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\ReservationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'reservations.store', 'reservations.update' => ['table_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('hosp_tables')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'guest_name' => [$presence, 'string', 'max:150'], 'guest_phone' => ['sometimes', 'nullable', 'string', 'max:40'], 'guest_email' => ['sometimes', 'nullable', 'email', 'max:190'], 'party_size' => [$presence, 'integer', 'min:1', 'max:100'], 'starts_at' => [$presence, 'date'], 'duration_minutes' => [$presence, 'integer', 'min:15', 'max:720'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'reservations.index' => ['date' => ['required', 'date_format:Y-m-d'], 'room_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_rooms')], 'status' => ['sometimes', 'string', 'in:booked,seated,completed,cancelled,no_show']],
    'reservations.availability' => ['starts_at' => ['required', 'date'], 'duration_minutes' => ['required', 'integer', 'min:15', 'max:720'], 'party_size' => ['required', 'integer', 'min:1', 'max:100']],
    'reservations.seat' => ['table_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_tables')]],
    'reservations.status' => ['status' => ['required', 'string', 'in:cancelled,no_show,completed'], 'reason' => ['required_if:status,cancelled,no_show', 'nullable', 'string', 'min:3', 'max:255']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reservations->seat()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/reservations/{id}/status`

- **Route Name**: `api.v1.hospitality.reservations.status`
- **Action**: `Modules\Hospitality\Http\Controllers\ReservationController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\ReservationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'reservations.store', 'reservations.update' => ['table_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('hosp_tables')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'guest_name' => [$presence, 'string', 'max:150'], 'guest_phone' => ['sometimes', 'nullable', 'string', 'max:40'], 'guest_email' => ['sometimes', 'nullable', 'email', 'max:190'], 'party_size' => [$presence, 'integer', 'min:1', 'max:100'], 'starts_at' => [$presence, 'date'], 'duration_minutes' => [$presence, 'integer', 'min:15', 'max:720'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'reservations.index' => ['date' => ['required', 'date_format:Y-m-d'], 'room_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_rooms')], 'status' => ['sometimes', 'string', 'in:booked,seated,completed,cancelled,no_show']],
    'reservations.availability' => ['starts_at' => ['required', 'date'], 'duration_minutes' => ['required', 'integer', 'min:15', 'max:720'], 'party_size' => ['required', 'integer', 'min:1', 'max:100']],
    'reservations.seat' => ['table_id' => ['sometimes', 'uuid', $this->tenantOwns('hosp_tables')]],
    'reservations.status' => ['status' => ['required', 'string', 'in:cancelled,no_show,completed'], 'reason' => ['required_if:status,cancelled,no_show', 'nullable', 'string', 'min:3', 'max:255']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reservations->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/room-types`

- **Route Name**: `api.v1.hospitality.room-types.index`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@roomTypes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RoomType::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/room-types`

- **Route Name**: `api.v1.hospitality.room-types.store`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@storeRoomType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', RoomType::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hospitality/room-types/{id}`

- **Route Name**: `api.v1.hospitality.room-types.update`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@updateRoomType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $type`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/rooms`

- **Route Name**: `api.v1.hospitality.rooms.index`
- **Action**: `Modules\Hospitality\Http\Controllers\FloorController@rooms`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Room::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/rooms`

- **Route Name**: `api.v1.hospitality.rooms.store`
- **Action**: `Modules\Hospitality\Http\Controllers\FloorController@storeRoom`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', Room::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/rooms/{id}/plan`

- **Route Name**: `api.v1.hospitality.rooms.plan`
- **Action**: `Modules\Hospitality\Http\Controllers\FloorController@plan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $service->floorPlan($room)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $room`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/rooms/{id}/tables`

- **Route Name**: `api.v1.hospitality.rooms.tables.store`
- **Action**: `Modules\Hospitality\Http\Controllers\FloorController@storeTable`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $room`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/stay-availability`

- **Route Name**: `api.v1.hospitality.stays.availability`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->lodging->availability(RoomType::query()->findOrFail($validated['room_type_id']), $validated['from'], $validated['to'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RoomType::class`
- **Service / Action Calls**: `$this->lodging->availability()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/stay-quote`

- **Route Name**: `api.v1.hospitality.stays.quote`
- **Action**: `Modules\Hospitality\Http\Controllers\LodgingCatalogController@quote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->lodging->quote(RoomType::query()->findOrFail($validated['room_type_id']), $validated['from'], $validated['to'], $validated['rate_plan_id'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RoomType::class`
- **Service / Action Calls**: `$this->lodging->quote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/stays`

- **Route Name**: `api.v1.hospitality.stays.index`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `room_type_id`
  - `date`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Stay::class`
- **Eager Loading (`with`/`load`)**: `['roomType', 'accommodation']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/stays`

- **Route Name**: `api.v1.hospitality.stays.store`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Stay::class`
- **Eager Loading (`with`/`load`)**: `'roomType'`
- **Service / Action Calls**: `$this->lodging->book()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/stays/{id}`

- **Route Name**: `api.v1.hospitality.stays.show`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['roomType', 'accommodation', 'folioEntries']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/stays/{id}/cancel`

- **Route Name**: `api.v1.hospitality.stays.cancel`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lodging->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/stays/{id}/charges`

- **Route Name**: `api.v1.hospitality.stays.charges.store`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@storeCharge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lodging->postCharge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/stays/{id}/check-in`

- **Route Name**: `api.v1.hospitality.stays.check-in`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@checkIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['roomType', 'accommodation', 'folioEntries']`
- **Service / Action Calls**: `$this->lodging->checkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/stays/{id}/check-out`

- **Route Name**: `api.v1.hospitality.stays.check-out`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@checkOut`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['roomType', 'accommodation', 'folioEntries']`
- **Service / Action Calls**: `$this->lodging->checkOut()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hospitality/stays/{id}/folio-statement`

- **Route Name**: `api.v1.hospitality.stays.folio-statement`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@folioStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->folios->statement($this->stay($id, 'view'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->folios->statement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/stays/{id}/invoice`

- **Route Name**: `api.v1.hospitality.stays.invoice`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\GroupBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'group-blocks.store', 'group-blocks.update' => ['name' => [$required, 'string', 'max:160'], 'organizer' => ['nullable', 'string', 'max:160'], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'check_in_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d'], 'check_out_date' => [$put ? 'prohibited' : 'required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => [$required, 'date_format:Y-m-d', 'before_or_equal:check_in_date'], 'notes' => ['nullable', 'string', 'max:2000'], 'rooms' => [$required, 'array', 'min:1', 'max:50'], 'rooms.*.room_type_id' => ['required', 'uuid', 'distinct', $this->ownRow('hosp_room_types')], 'rooms.*.rooms_blocked' => ['required', 'integer', 'min:1', 'max:500'], 'rooms.*.nightly_rate' => ['nullable', 'numeric', 'min:0', 'max:9999999']],
    'group-blocks.dates' => ['check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'release_date' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:check_in_date']],
    'group-blocks.stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['sometimes', 'date_format:Y-m-d'], 'check_out_date' => ['sometimes', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.invoice' => ['contact_id' => ['required', 'uuid', $this->ownRow('contacts')], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'category_tax_rates' => ['sometimes', 'array:' . implode(',', FolioEntry::Categories)], 'category_tax_rates.*' => ['decimal:0,2', 'min:0', 'max:100'], 'date' => ['nullable', 'date_format:Y-m-d']],
    'stays.availability-grid' => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->folios->invoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/stays/{id}/no-show`

- **Route Name**: `api.v1.hospitality.stays.no-show`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@noShow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lodging->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hospitality/stays/{id}/payments`

- **Route Name**: `api.v1.hospitality.stays.payments.store`
- **Action**: `Modules\Hospitality\Http\Controllers\StayController@storePayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\LodgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$put = $this->isMethod('PUT');
$required = $put ? 'sometimes' : 'required';
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'room-types.store', 'room-types.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'max_occupancy' => ['sometimes', 'integer', 'min:1', 'max:20'], 'base_rate' => ['sometimes', 'numeric', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean']],
    'accommodations.store', 'accommodations.update' => ['room_type_id' => [$required, 'uuid', $this->ownRow('hosp_room_types')], 'number' => [$required, 'string', 'max:20'], 'floor' => ['nullable', 'string', 'max:20'], 'status' => ['sometimes', Rule::in(Accommodation::Statuses)], 'housekeeping_status' => ['sometimes', Rule::in(Accommodation::HousekeepingStatuses)]],
    'rate-plans.store', 'rate-plans.update' => ['room_type_id' => ['nullable', 'uuid', $this->ownRow('hosp_room_types')], 'code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'meal_plan' => ['nullable', Rule::in(['room_only', 'bed_breakfast', 'half_board', 'full_board'])], 'nightly_rate' => [$required, 'numeric', 'min:0', 'max:9999999'], 'valid_from' => [$required, 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'min_stay' => ['sometimes', 'integer', 'min:1', 'max:365'], 'priority' => ['sometimes', 'integer', 'min:-1000', 'max:1000'], 'is_active' => ['sometimes', 'boolean']],
    'stays.availability', 'stays.quote' => ['room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after:from'], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')]],
    'stays.store' => ['guest_name' => ['required', 'string', 'max:160'], 'guest_email' => ['nullable', 'email', 'max:190'], 'guest_country' => ['nullable', 'string', 'size:2', 'alpha'], 'room_type_id' => ['required', 'uuid', $this->ownRow('hosp_room_types')], 'rate_plan_id' => ['nullable', 'uuid', $this->ownRow('hosp_rate_plans')], 'check_in_date' => ['required', 'date_format:Y-m-d'], 'check_out_date' => ['required', 'date_format:Y-m-d', 'after:check_in_date'], 'adults' => ['required', 'integer', 'min:1', 'max:20'], 'notes' => ['nullable', 'string', 'max:2000']],
    'stays.check-in' => ['accommodation_id' => ['nullable', 'uuid', $this->ownRow('hosp_accommodations')], 'city_tax_per_person_night' => ['nullable', 'numeric', 'min:0', 'max:1000']],
    'stays.charges.store' => ['category' => ['required', Rule::in(FolioEntry::Categories)], 'description' => ['required', 'string', 'max:190'], 'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:100000'], 'unit_amount' => ['required', 'numeric', 'min:0', 'max:9999999'], 'posted_on' => ['sometimes', 'date_format:Y-m-d']],
    'stays.payments.store' => ['amount' => ['required', 'numeric', 'gt:0', 'max:9999999'], 'payment_method' => ['required', Rule::in(['cash', 'card', 'bank_transfer', 'voucher', 'other'])], 'description' => ['nullable', 'string', 'max:190']],
    'housekeeping-tasks.store' => ['accommodation_id' => ['required', 'uuid', $this->ownRow('hosp_accommodations')], 'task_type' => ['required', Rule::in(HousekeepingTask::Types)], 'due_on' => ['sometimes', 'date_format:Y-m-d'], 'assigned_to' => ['nullable', 'uuid']],
    'housekeeping-tasks.start' => ['assigned_to' => ['nullable', 'uuid']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lodging->postPayment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hospitality/tables/{id}`

- **Route Name**: `api.v1.hospitality.tables.update`
- **Action**: `Modules\Hospitality\Http\Controllers\FloorController@updateTable`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hospitality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hospitality\Http\Requests\HospitalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.hospitality.', '', (string) $this->route()?->getName())) {
    'rooms.store' => ['name' => ['required', 'string', 'max:100'], 'sort_order' => ['sometimes', 'integer', 'min:0'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000']],
    'rooms.tables.store', 'tables.update' => ['name' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:30'], 'seats' => ['sometimes', 'integer', 'min:1', 'max:100'], 'shape' => ['sometimes', 'string', 'in:square,round,rectangle'], 'pos_x' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'pos_y' => ['sometimes', 'integer', 'min:0', 'max:10000'], 'width' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'height' => ['sometimes', 'integer', 'min:1', 'max:10000'], 'is_active' => ['sometimes', 'boolean']],
    'orders.store' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')], 'covers' => ['required', 'integer', 'min:1', 'max:100'], 'notes' => ['nullable', 'string', 'max:500']],
    'orders.items.store' => ['items' => ['required', 'array', 'min:1', 'max:100'], 'items.*.product_id' => ['nullable', 'uuid', $this->tenantExists('products')], 'items.*.description' => ['required_without:items.*.product_id', 'nullable', 'string', 'max:255'], 'items.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'items.*.unit_price' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,4', 'min:0'], 'items.*.tax_rate' => ['required_without:items.*.product_id', 'nullable', 'decimal:0,2', 'min:0', 'max:100'], 'items.*.course' => ['sometimes', 'integer', 'min:1', 'max:9'], 'items.*.station' => ['sometimes', Rule::in(OrderItem::Stations)], 'items.*.notes' => ['nullable', 'string', 'max:255']],
    'orders.fire' => ['course' => ['required', 'integer', 'min:1', 'max:9']],
    'orders.move' => ['table_id' => ['required', 'uuid', $this->tenantOwns('hosp_tables')]],
    'orders.cancel', 'items.void' => ['reason' => ['required', 'string', 'min:3', 'max:255']],
    'orders.payments.store' => ['pos_session_id' => ['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))], 'mode' => ['required', 'string', 'in:items,equal'], 'lines' => ['required_if:mode,items', 'array', 'min:1'], 'lines.*.order_item_id' => ['required', 'uuid', 'distinct'], 'lines.*.quantity' => ['required', 'decimal:0,4', 'gt:0'], 'ways' => ['required_if:mode,equal', 'integer', 'min:1', 'max:100'], 'payment_method' => ['required', 'string', 'in:cash,card,mixed'], 'cash_amount' => ['nullable', 'required_if:payment_method,mixed', 'decimal:0,2', 'gt:0'], 'cash_tendered' => ['nullable', 'decimal:0,2', 'min:0'], 'contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'kitchen-tickets.index' => ['station' => ['sometimes', Rule::in(OrderItem::Stations)], 'status' => ['sometimes', 'string', 'in:open,ready,served']],
    'kitchen-tickets.advance' => ['status' => ['required', 'string', 'in:ready,served']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hospitality\Http\Resources\HospitalityResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $table`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

