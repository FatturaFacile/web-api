# Modulo: PASSENGER TRANSPORT

Totale endpoint: **50**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/passenger-transport/billing/monthly-invoices` | `passenger-transport.billing.invoices` | `Modules\PassengerTransport\Http\Controllers\BillingController@invoiceMonth` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/billing/monthly-preview` | `passenger-transport.billing.preview` | `Modules\PassengerTransport\Http\Controllers\BillingController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/bookings` | `passenger-transport.bookings.index` | `Modules\PassengerTransport\Http\Controllers\BookingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/bookings` | `passenger-transport.bookings.store` | `Modules\PassengerTransport\Http\Controllers\BookingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/bookings/quote` | `passenger-transport.bookings.quote` | `Modules\PassengerTransport\Http\Controllers\BookingController@quote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/bookings/{id}` | `passenger-transport.bookings.show` | `Modules\PassengerTransport\Http\Controllers\BookingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `PUT` | `/api/v1/passenger-transport/bookings/{id}` | `passenger-transport.bookings.update` | `Modules\PassengerTransport\Http\Controllers\BookingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `DELETE` | `/api/v1/passenger-transport/bookings/{id}` | `passenger-transport.bookings.destroy` | `Modules\PassengerTransport\Http\Controllers\BookingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/bookings/{id}/assign` | `passenger-transport.bookings.assign` | `Modules\PassengerTransport\Http\Controllers\BookingController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/bookings/{id}/invoice` | `passenger-transport.bookings.invoice` | `Modules\PassengerTransport\Http\Controllers\BookingController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/bookings/{id}/service-sheets` | `passenger-transport.service-sheets.index` | `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/bookings/{id}/service-sheets` | `passenger-transport.service-sheets.store` | `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/bookings/{id}/service-sheets/generate` | `passenger-transport.service-sheets.generate` | `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/bookings/{id}/subcontract` | `passenger-transport.bookings.subcontract` | `Modules\PassengerTransport\Http\Controllers\BookingController@subcontract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/bookings/{id}/track-flight` | `passenger-transport.bookings.track-flight` | `Modules\PassengerTransport\Http\Controllers\BookingController@trackFlight` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/bookings/{id}/transition` | `passenger-transport.bookings.transition` | `Modules\PassengerTransport\Http\Controllers\BookingController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/bookings/{id}/welcome-logo` | `passenger-transport.bookings.welcome-logo` | `Modules\PassengerTransport\Http\Controllers\BookingController@welcomeLogo` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/bookings/{id}/welcome-sign` | `passenger-transport.bookings.welcome-sign` | `Modules\PassengerTransport\Http\Controllers\BookingController@welcomeSign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/bookings/{id}/welcome-sign/pdf` | `passenger-transport.bookings.welcome-sign.pdf` | `Modules\PassengerTransport\Http\Controllers\BookingController@welcomeSignPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/dispatch/timeline` | `passenger-transport.dispatch.timeline` | `Modules\PassengerTransport\Http\Controllers\DispatchController@timeline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/drivers` | `passenger-transport.drivers.index` | `Modules\PassengerTransport\Http\Controllers\FleetController@drivers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/drivers` | `passenger-transport.drivers.store` | `Modules\PassengerTransport\Http\Controllers\FleetController@storeDriver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `PUT` | `/api/v1/passenger-transport/drivers/{id}` | `passenger-transport.drivers.update` | `Modules\PassengerTransport\Http\Controllers\FleetController@updateDriver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/hotel-contracts` | `passenger-transport.hotel-contracts.index` | `Modules\PassengerTransport\Http\Controllers\ContractController@hotels` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/hotel-contracts` | `passenger-transport.hotel-contracts.store` | `Modules\PassengerTransport\Http\Controllers\ContractController@storeHotel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `PUT` | `/api/v1/passenger-transport/hotel-contracts/{id}` | `passenger-transport.hotel-contracts.update` | `Modules\PassengerTransport\Http\Controllers\ContractController@updateHotel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `DELETE` | `/api/v1/passenger-transport/hotel-contracts/{id}` | `passenger-transport.hotel-contracts.destroy` | `Modules\PassengerTransport\Http\Controllers\ContractController@destroyHotel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/hotel-contracts/{id}/bookings` | `passenger-transport.hotel-contracts.bookings` | `Modules\PassengerTransport\Http\Controllers\ContractController@concierge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/lookups` | `passenger-transport.lookups` | `Modules\PassengerTransport\Http\Controllers\LookupController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/lookups/contacts` | `passenger-transport.lookups.contacts` | `Modules\PassengerTransport\Http\Controllers\LookupController@contacts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/lookups/drivers` | `passenger-transport.lookups.drivers` | `Modules\PassengerTransport\Http\Controllers\LookupController@drivers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/school-contracts` | `passenger-transport.school-contracts.index` | `Modules\PassengerTransport\Http\Controllers\ContractController@schools` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/school-contracts` | `passenger-transport.school-contracts.store` | `Modules\PassengerTransport\Http\Controllers\ContractController@storeSchool` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `PUT` | `/api/v1/passenger-transport/school-contracts/{id}` | `passenger-transport.school-contracts.update` | `Modules\PassengerTransport\Http\Controllers\ContractController@updateSchool` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `DELETE` | `/api/v1/passenger-transport/school-contracts/{id}` | `passenger-transport.school-contracts.destroy` | `Modules\PassengerTransport\Http\Controllers\ContractController@destroySchool` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/service-sheets/{id}` | `passenger-transport.service-sheets.show` | `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `PUT` | `/api/v1/passenger-transport/service-sheets/{id}` | `passenger-transport.service-sheets.update` | `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/service-sheets/{id}/close` | `passenger-transport.service-sheets.close` | `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/service-sheets/{id}/interbus-pdf` | `passenger-transport.service-sheets.interbus-pdf` | `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@interbusPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/service-sheets/{id}/pdf` | `passenger-transport.service-sheets.pdf` | `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/service-sheets/{id}/transmit` | `passenger-transport.service-sheets.transmit` | `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@transmit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/subcontract/ledger` | `passenger-transport.subcontract.ledger` | `Modules\PassengerTransport\Http\Controllers\BillingController@ledger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/tachograph/archives` | `passenger-transport.tachograph.archives.index` | `Modules\PassengerTransport\Http\Controllers\TachographController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/tachograph/archives` | `passenger-transport.tachograph.archives.store` | `Modules\PassengerTransport\Http\Controllers\TachographController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/tachograph/archives/{id}/download` | `passenger-transport.tachograph.archives.download` | `Modules\PassengerTransport\Http\Controllers\TachographController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/tachograph/infringements` | `passenger-transport.tachograph.infringements` | `Modules\PassengerTransport\Http\Controllers\TachographController@infringements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `GET|HEAD` | `/api/v1/passenger-transport/vehicles` | `passenger-transport.vehicles.index` | `Modules\PassengerTransport\Http\Controllers\FleetController@vehicles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `POST` | `/api/v1/passenger-transport/vehicles` | `passenger-transport.vehicles.store` | `Modules\PassengerTransport\Http\Controllers\FleetController@storeVehicle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `PUT` | `/api/v1/passenger-transport/vehicles/{id}` | `passenger-transport.vehicles.update` | `Modules\PassengerTransport\Http\Controllers\FleetController@updateVehicle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |
| `DELETE` | `/api/v1/passenger-transport/vehicles/{id}` | `passenger-transport.vehicles.destroy` | `Modules\PassengerTransport\Http\Controllers\FleetController@destroyVehicle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/passenger-transport/billing/monthly-invoices`

- **Route Name**: `passenger-transport.billing.invoices`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BillingController@invoiceMonth`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\MonthlyBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `contact_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('contacts')]`
    - `contact_ids`: `['sometimes', 'nullable', 'array', 'max:500']`
    - `contact_ids.*`: `['uuid', $this->tenantExists('contacts')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($invoicing->invoiceMonth((string) $request->validated('period'), $request->validated('contact_ids'), $this->userId()), $this->message('invoiced'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/billing/monthly-preview`

- **Route Name**: `passenger-transport.billing.preview`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BillingController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\MonthlyBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `contact_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('contacts')]`
    - `contact_ids`: `['sometimes', 'nullable', 'array', 'max:500']`
    - `contact_ids.*`: `['uuid', $this->tenantExists('contacts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($invoicing->preview((string) $request->validated('period'), $request->validated('contact_id')), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/bookings`

- **Route Name**: `passenger-transport.bookings.index`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `service_type`
  - `customer_id`
  - `driver_employee_id`
  - `from`
  - `to`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', Rule::in(BookingStatus::values())]`
    - `service_type`: `['sometimes', 'nullable', Rule::in(ServiceType::values())]`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['sometimes', 'nullable', 'uuid']`
    - `driver_employee_id`: `['sometimes', 'nullable', 'uuid']`
    - `carrier_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['orderingCustomer:id,company_name', 'vehicle:id,license_plate', 'driver:id,full_name', 'carrier:id,company_name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/bookings`

- **Route Name**: `passenger-transport.bookings.store`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `service_type`: `[$required, Rule::in(ServiceType::values())]`
    - `ordering_customer_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `hotel_contract_id`: `['nullable', 'uuid', $this->tenantExists('ptr_hotel_concierge_contracts')]`
    - `school_contract_id`: `['nullable', 'uuid', $this->tenantExists('ptr_school_bus_contracts')]`
    - `lead_passenger_name`: `['nullable', 'string', 'max:160']`
    - `lead_passenger_phone`: `['nullable', 'string', 'max:40']`
    - `vip_welcome_sign_text`: `['nullable', 'string', 'max:200']`
    - `passengers_count`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `luggage_count`: `['sometimes', 'integer', 'min:0', 'max:200']`
    - `child_seats_spec`: `['nullable', 'array']`
    - `child_seats_spec.infant`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `child_seats_spec.child`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `child_seats_spec.booster`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `accessibility_notes`: `['nullable', 'string', 'max:2000']`
    - `flight_or_train_number`: `['nullable', 'string', 'max:20']`
    - `flight_carrier_iata`: `['nullable', 'string', 'regex:/^[A-Za-z0-9]{2,3}$/']`
    - `arrival_airport_iata`: `['nullable', 'string', 'regex:/^[A-Za-z]{3}$/']`
    - `scheduled_flight_arrival_at`: `['nullable', 'date']`
    - `pickup_datetime`: `[$required, 'date']`
    - `estimated_dropoff_datetime`: `['nullable', 'date', 'after:pickup_datetime']`
    - `pickup_address`: `[$required, 'string', 'max:255']`
    - `pickup_lat`: `['nullable', 'numeric', 'between:-90,90', 'required_with:pickup_lng']`
    - `pickup_lng`: `['nullable', 'numeric', 'between:-180,180', 'required_with:pickup_lat']`
    - `pickup_country_code`: `['sometimes', 'string', 'size:2']`
    - `dropoff_address`: `[$required, 'string', 'max:255']`
    - `dropoff_lat`: `['nullable', 'numeric', 'between:-90,90', 'required_with:dropoff_lng']`
    - `dropoff_lng`: `['nullable', 'numeric', 'between:-180,180', 'required_with:dropoff_lat']`
    - `dropoff_country_code`: `['sometimes', 'string', 'size:2']`
    - `waypoints`: `['nullable', 'array', 'max:20']`
    - `waypoints.*.address`: `['required_with:waypoints', 'string', 'max:255']`
    - `waypoints.*.lat`: `['nullable', 'numeric', 'between:-90,90']`
    - `waypoints.*.lng`: `['nullable', 'numeric', 'between:-180,180']`
    - `border_crossing_point`: `['sometimes', Rule::in(BorderCrossing::values())]`
    - `total_distance_km`: `['sometimes', 'numeric', 'min:0']`
    - `it_territory_km`: `['sometimes', 'numeric', 'min:0']`
    - `ch_territory_km`: `['sometimes', 'numeric', 'min:0']`
    - `other_eu_territory_km`: `['sometimes', 'numeric', 'min:0']`
    - `agreed_price_net`: `[$required, 'numeric', 'min:0']`
    - `currency`: `['sometimes', Rule::in(['CHF', 'EUR'])]`
    - `vat_exemption_art23`: `['sometimes', 'boolean']`
    - `municipal_urban_service`: `['sometimes', 'boolean']`
    - `hotel_concierge_commission_rate`: `['nullable', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `service_type`: `$this->service_type->value`
  - `status`: `$this->status->value`
  - `ordering_customer_id`: `$this->ordering_customer_id`
  - `ordering_customer_name`: `$this->whenLoaded('orderingCustomer', fn(): ?string => $this->orderingCustomer?->company_name)`
  - `b2b_concierge_user_id`: `$this->b2b_concierge_user_id`
  - `hotel_contract_id`: `$this->hotel_contract_id`
  - `school_contract_id`: `$this->school_contract_id`
  - `lead_passenger_name`: `$this->lead_passenger_name`
  - `lead_passenger_phone`: `$this->lead_passenger_phone`
  - `vip_welcome_sign_text`: `$this->vip_welcome_sign_text`
  - `has_welcome_logo`: `$this->vip_welcome_logo_path !== null`
  - `passengers_count`: `$this->passengers_count`
  - `luggage_count`: `$this->luggage_count`
  - `child_seats_spec`: `$this->child_seats_spec`
  - `accessibility_notes`: `$this->accessibility_notes`
  - `flight_or_train_number`: `$this->flight_or_train_number`
  - `flight_carrier_iata`: `$this->flight_carrier_iata`
  - `arrival_airport_iata`: `$this->arrival_airport_iata`
  - `scheduled_flight_arrival_at`: `$this->scheduled_flight_arrival_at?->toIso8601String()`
  - `estimated_flight_arrival_at`: `$this->estimated_flight_arrival_at?->toIso8601String()`
  - `flight_status`: `$this->flight_status?->value`
  - `flight_delay_minutes`: `$this->flight_delay_minutes`
  - `flight_checked_at`: `$this->flight_checked_at?->toIso8601String()`
  - `pickup_datetime`: `$this->pickup_datetime->toIso8601String()`
  - `estimated_dropoff_datetime`: `$this->estimated_dropoff_datetime?->toIso8601String()`
  - `pickup_address`: `$this->pickup_address`
  - `pickup_lat`: `$this->pickup_lat`
  - `pickup_lng`: `$this->pickup_lng`
  - `pickup_country_code`: `$this->pickup_country_code`
  - `dropoff_address`: `$this->dropoff_address`
  - `dropoff_lat`: `$this->dropoff_lat`
  - `dropoff_lng`: `$this->dropoff_lng`
  - `dropoff_country_code`: `$this->dropoff_country_code`
  - `waypoints`: `$this->waypoints`
  - `total_distance_km`: `$this->total_distance_km`
  - `it_territory_km`: `$this->it_territory_km`
  - `ch_territory_km`: `$this->ch_territory_km`
  - `other_eu_territory_km`: `$this->other_eu_territory_km`
  - `border_crossing_point`: `$this->border_crossing_point->value`
  - `cross_border`: `$this->isCrossBorder()`
  - `agreed_price_net`: `$this->agreed_price_net`
  - `currency`: `$this->currency`
  - `vat_exemption_art23`: `$this->vat_exemption_art23`
  - `municipal_urban_service`: `$this->municipal_urban_service`
  - `hotel_concierge_commission_rate`: `$this->hotel_concierge_commission_rate`
  - `hotel_concierge_commission_amount`: `$this->hotel_concierge_commission_amount`
  - `exchange_direction`: `$this->exchange_direction->value`
  - `subcontracted_carrier_id`: `$this->subcontracted_carrier_id`
  - `subcontracted_carrier_name`: `$this->whenLoaded('carrier', fn(): ?string => $this->carrier?->company_name)`
  - `subcontractor_payout_amount`: `$this->subcontractor_payout_amount`
  - `assignor_commission_amount`: `$this->assignor_commission_amount`
  - `assigned_vehicle_id`: `$this->assigned_vehicle_id`
  - `assigned_vehicle_plate`: `$this->whenLoaded('vehicle', fn(): ?string => $this->vehicle?->license_plate)`
  - `assigned_driver_id`: `$this->assigned_driver_id`
  - `assigned_driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `invoice_id`: `$this->invoice_id`
  - `editable`: `$this->isEditable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/bookings/quote`

- **Route Name**: `passenger-transport.bookings.quote`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@quote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `service_type`: `[$required, Rule::in(ServiceType::values())]`
    - `ordering_customer_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `hotel_contract_id`: `['nullable', 'uuid', $this->tenantExists('ptr_hotel_concierge_contracts')]`
    - `school_contract_id`: `['nullable', 'uuid', $this->tenantExists('ptr_school_bus_contracts')]`
    - `lead_passenger_name`: `['nullable', 'string', 'max:160']`
    - `lead_passenger_phone`: `['nullable', 'string', 'max:40']`
    - `vip_welcome_sign_text`: `['nullable', 'string', 'max:200']`
    - `passengers_count`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `luggage_count`: `['sometimes', 'integer', 'min:0', 'max:200']`
    - `child_seats_spec`: `['nullable', 'array']`
    - `child_seats_spec.infant`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `child_seats_spec.child`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `child_seats_spec.booster`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `accessibility_notes`: `['nullable', 'string', 'max:2000']`
    - `flight_or_train_number`: `['nullable', 'string', 'max:20']`
    - `flight_carrier_iata`: `['nullable', 'string', 'regex:/^[A-Za-z0-9]{2,3}$/']`
    - `arrival_airport_iata`: `['nullable', 'string', 'regex:/^[A-Za-z]{3}$/']`
    - `scheduled_flight_arrival_at`: `['nullable', 'date']`
    - `pickup_datetime`: `[$required, 'date']`
    - `estimated_dropoff_datetime`: `['nullable', 'date', 'after:pickup_datetime']`
    - `pickup_address`: `[$required, 'string', 'max:255']`
    - `pickup_lat`: `['nullable', 'numeric', 'between:-90,90', 'required_with:pickup_lng']`
    - `pickup_lng`: `['nullable', 'numeric', 'between:-180,180', 'required_with:pickup_lat']`
    - `pickup_country_code`: `['sometimes', 'string', 'size:2']`
    - `dropoff_address`: `[$required, 'string', 'max:255']`
    - `dropoff_lat`: `['nullable', 'numeric', 'between:-90,90', 'required_with:dropoff_lng']`
    - `dropoff_lng`: `['nullable', 'numeric', 'between:-180,180', 'required_with:dropoff_lat']`
    - `dropoff_country_code`: `['sometimes', 'string', 'size:2']`
    - `waypoints`: `['nullable', 'array', 'max:20']`
    - `waypoints.*.address`: `['required_with:waypoints', 'string', 'max:255']`
    - `waypoints.*.lat`: `['nullable', 'numeric', 'between:-90,90']`
    - `waypoints.*.lng`: `['nullable', 'numeric', 'between:-180,180']`
    - `border_crossing_point`: `['sometimes', Rule::in(BorderCrossing::values())]`
    - `total_distance_km`: `['sometimes', 'numeric', 'min:0']`
    - `it_territory_km`: `['sometimes', 'numeric', 'min:0']`
    - `ch_territory_km`: `['sometimes', 'numeric', 'min:0']`
    - `other_eu_territory_km`: `['sometimes', 'numeric', 'min:0']`
    - `agreed_price_net`: `[$required, 'numeric', 'min:0']`
    - `currency`: `['sometimes', Rule::in(['CHF', 'EUR'])]`
    - `vat_exemption_art23`: `['sometimes', 'boolean']`
    - `municipal_urban_service`: `['sometimes', 'boolean']`
    - `hotel_concierge_commission_rate`: `['nullable', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($bookings->quote($request->validated()), $this->message('quoted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/bookings/{id}`

- **Route Name**: `passenger-transport.bookings.show`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `service_type`: `$this->service_type->value`
  - `status`: `$this->status->value`
  - `ordering_customer_id`: `$this->ordering_customer_id`
  - `ordering_customer_name`: `$this->whenLoaded('orderingCustomer', fn(): ?string => $this->orderingCustomer?->company_name)`
  - `b2b_concierge_user_id`: `$this->b2b_concierge_user_id`
  - `hotel_contract_id`: `$this->hotel_contract_id`
  - `school_contract_id`: `$this->school_contract_id`
  - `lead_passenger_name`: `$this->lead_passenger_name`
  - `lead_passenger_phone`: `$this->lead_passenger_phone`
  - `vip_welcome_sign_text`: `$this->vip_welcome_sign_text`
  - `has_welcome_logo`: `$this->vip_welcome_logo_path !== null`
  - `passengers_count`: `$this->passengers_count`
  - `luggage_count`: `$this->luggage_count`
  - `child_seats_spec`: `$this->child_seats_spec`
  - `accessibility_notes`: `$this->accessibility_notes`
  - `flight_or_train_number`: `$this->flight_or_train_number`
  - `flight_carrier_iata`: `$this->flight_carrier_iata`
  - `arrival_airport_iata`: `$this->arrival_airport_iata`
  - `scheduled_flight_arrival_at`: `$this->scheduled_flight_arrival_at?->toIso8601String()`
  - `estimated_flight_arrival_at`: `$this->estimated_flight_arrival_at?->toIso8601String()`
  - `flight_status`: `$this->flight_status?->value`
  - `flight_delay_minutes`: `$this->flight_delay_minutes`
  - `flight_checked_at`: `$this->flight_checked_at?->toIso8601String()`
  - `pickup_datetime`: `$this->pickup_datetime->toIso8601String()`
  - `estimated_dropoff_datetime`: `$this->estimated_dropoff_datetime?->toIso8601String()`
  - `pickup_address`: `$this->pickup_address`
  - `pickup_lat`: `$this->pickup_lat`
  - `pickup_lng`: `$this->pickup_lng`
  - `pickup_country_code`: `$this->pickup_country_code`
  - `dropoff_address`: `$this->dropoff_address`
  - `dropoff_lat`: `$this->dropoff_lat`
  - `dropoff_lng`: `$this->dropoff_lng`
  - `dropoff_country_code`: `$this->dropoff_country_code`
  - `waypoints`: `$this->waypoints`
  - `total_distance_km`: `$this->total_distance_km`
  - `it_territory_km`: `$this->it_territory_km`
  - `ch_territory_km`: `$this->ch_territory_km`
  - `other_eu_territory_km`: `$this->other_eu_territory_km`
  - `border_crossing_point`: `$this->border_crossing_point->value`
  - `cross_border`: `$this->isCrossBorder()`
  - `agreed_price_net`: `$this->agreed_price_net`
  - `currency`: `$this->currency`
  - `vat_exemption_art23`: `$this->vat_exemption_art23`
  - `municipal_urban_service`: `$this->municipal_urban_service`
  - `hotel_concierge_commission_rate`: `$this->hotel_concierge_commission_rate`
  - `hotel_concierge_commission_amount`: `$this->hotel_concierge_commission_amount`
  - `exchange_direction`: `$this->exchange_direction->value`
  - `subcontracted_carrier_id`: `$this->subcontracted_carrier_id`
  - `subcontracted_carrier_name`: `$this->whenLoaded('carrier', fn(): ?string => $this->carrier?->company_name)`
  - `subcontractor_payout_amount`: `$this->subcontractor_payout_amount`
  - `assignor_commission_amount`: `$this->assignor_commission_amount`
  - `assigned_vehicle_id`: `$this->assigned_vehicle_id`
  - `assigned_vehicle_plate`: `$this->whenLoaded('vehicle', fn(): ?string => $this->vehicle?->license_plate)`
  - `assigned_driver_id`: `$this->assigned_driver_id`
  - `assigned_driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `invoice_id`: `$this->invoice_id`
  - `editable`: `$this->isEditable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/passenger-transport/bookings/{id}`

- **Route Name**: `passenger-transport.bookings.update`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `service_type`: `[$required, Rule::in(ServiceType::values())]`
    - `ordering_customer_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `hotel_contract_id`: `['nullable', 'uuid', $this->tenantExists('ptr_hotel_concierge_contracts')]`
    - `school_contract_id`: `['nullable', 'uuid', $this->tenantExists('ptr_school_bus_contracts')]`
    - `lead_passenger_name`: `['nullable', 'string', 'max:160']`
    - `lead_passenger_phone`: `['nullable', 'string', 'max:40']`
    - `vip_welcome_sign_text`: `['nullable', 'string', 'max:200']`
    - `passengers_count`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `luggage_count`: `['sometimes', 'integer', 'min:0', 'max:200']`
    - `child_seats_spec`: `['nullable', 'array']`
    - `child_seats_spec.infant`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `child_seats_spec.child`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `child_seats_spec.booster`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `accessibility_notes`: `['nullable', 'string', 'max:2000']`
    - `flight_or_train_number`: `['nullable', 'string', 'max:20']`
    - `flight_carrier_iata`: `['nullable', 'string', 'regex:/^[A-Za-z0-9]{2,3}$/']`
    - `arrival_airport_iata`: `['nullable', 'string', 'regex:/^[A-Za-z]{3}$/']`
    - `scheduled_flight_arrival_at`: `['nullable', 'date']`
    - `pickup_datetime`: `[$required, 'date']`
    - `estimated_dropoff_datetime`: `['nullable', 'date', 'after:pickup_datetime']`
    - `pickup_address`: `[$required, 'string', 'max:255']`
    - `pickup_lat`: `['nullable', 'numeric', 'between:-90,90', 'required_with:pickup_lng']`
    - `pickup_lng`: `['nullable', 'numeric', 'between:-180,180', 'required_with:pickup_lat']`
    - `pickup_country_code`: `['sometimes', 'string', 'size:2']`
    - `dropoff_address`: `[$required, 'string', 'max:255']`
    - `dropoff_lat`: `['nullable', 'numeric', 'between:-90,90', 'required_with:dropoff_lng']`
    - `dropoff_lng`: `['nullable', 'numeric', 'between:-180,180', 'required_with:dropoff_lat']`
    - `dropoff_country_code`: `['sometimes', 'string', 'size:2']`
    - `waypoints`: `['nullable', 'array', 'max:20']`
    - `waypoints.*.address`: `['required_with:waypoints', 'string', 'max:255']`
    - `waypoints.*.lat`: `['nullable', 'numeric', 'between:-90,90']`
    - `waypoints.*.lng`: `['nullable', 'numeric', 'between:-180,180']`
    - `border_crossing_point`: `['sometimes', Rule::in(BorderCrossing::values())]`
    - `total_distance_km`: `['sometimes', 'numeric', 'min:0']`
    - `it_territory_km`: `['sometimes', 'numeric', 'min:0']`
    - `ch_territory_km`: `['sometimes', 'numeric', 'min:0']`
    - `other_eu_territory_km`: `['sometimes', 'numeric', 'min:0']`
    - `agreed_price_net`: `[$required, 'numeric', 'min:0']`
    - `currency`: `['sometimes', Rule::in(['CHF', 'EUR'])]`
    - `vat_exemption_art23`: `['sometimes', 'boolean']`
    - `municipal_urban_service`: `['sometimes', 'boolean']`
    - `hotel_concierge_commission_rate`: `['nullable', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `service_type`: `$this->service_type->value`
  - `status`: `$this->status->value`
  - `ordering_customer_id`: `$this->ordering_customer_id`
  - `ordering_customer_name`: `$this->whenLoaded('orderingCustomer', fn(): ?string => $this->orderingCustomer?->company_name)`
  - `b2b_concierge_user_id`: `$this->b2b_concierge_user_id`
  - `hotel_contract_id`: `$this->hotel_contract_id`
  - `school_contract_id`: `$this->school_contract_id`
  - `lead_passenger_name`: `$this->lead_passenger_name`
  - `lead_passenger_phone`: `$this->lead_passenger_phone`
  - `vip_welcome_sign_text`: `$this->vip_welcome_sign_text`
  - `has_welcome_logo`: `$this->vip_welcome_logo_path !== null`
  - `passengers_count`: `$this->passengers_count`
  - `luggage_count`: `$this->luggage_count`
  - `child_seats_spec`: `$this->child_seats_spec`
  - `accessibility_notes`: `$this->accessibility_notes`
  - `flight_or_train_number`: `$this->flight_or_train_number`
  - `flight_carrier_iata`: `$this->flight_carrier_iata`
  - `arrival_airport_iata`: `$this->arrival_airport_iata`
  - `scheduled_flight_arrival_at`: `$this->scheduled_flight_arrival_at?->toIso8601String()`
  - `estimated_flight_arrival_at`: `$this->estimated_flight_arrival_at?->toIso8601String()`
  - `flight_status`: `$this->flight_status?->value`
  - `flight_delay_minutes`: `$this->flight_delay_minutes`
  - `flight_checked_at`: `$this->flight_checked_at?->toIso8601String()`
  - `pickup_datetime`: `$this->pickup_datetime->toIso8601String()`
  - `estimated_dropoff_datetime`: `$this->estimated_dropoff_datetime?->toIso8601String()`
  - `pickup_address`: `$this->pickup_address`
  - `pickup_lat`: `$this->pickup_lat`
  - `pickup_lng`: `$this->pickup_lng`
  - `pickup_country_code`: `$this->pickup_country_code`
  - `dropoff_address`: `$this->dropoff_address`
  - `dropoff_lat`: `$this->dropoff_lat`
  - `dropoff_lng`: `$this->dropoff_lng`
  - `dropoff_country_code`: `$this->dropoff_country_code`
  - `waypoints`: `$this->waypoints`
  - `total_distance_km`: `$this->total_distance_km`
  - `it_territory_km`: `$this->it_territory_km`
  - `ch_territory_km`: `$this->ch_territory_km`
  - `other_eu_territory_km`: `$this->other_eu_territory_km`
  - `border_crossing_point`: `$this->border_crossing_point->value`
  - `cross_border`: `$this->isCrossBorder()`
  - `agreed_price_net`: `$this->agreed_price_net`
  - `currency`: `$this->currency`
  - `vat_exemption_art23`: `$this->vat_exemption_art23`
  - `municipal_urban_service`: `$this->municipal_urban_service`
  - `hotel_concierge_commission_rate`: `$this->hotel_concierge_commission_rate`
  - `hotel_concierge_commission_amount`: `$this->hotel_concierge_commission_amount`
  - `exchange_direction`: `$this->exchange_direction->value`
  - `subcontracted_carrier_id`: `$this->subcontracted_carrier_id`
  - `subcontracted_carrier_name`: `$this->whenLoaded('carrier', fn(): ?string => $this->carrier?->company_name)`
  - `subcontractor_payout_amount`: `$this->subcontractor_payout_amount`
  - `assignor_commission_amount`: `$this->assignor_commission_amount`
  - `assigned_vehicle_id`: `$this->assigned_vehicle_id`
  - `assigned_vehicle_plate`: `$this->whenLoaded('vehicle', fn(): ?string => $this->vehicle?->license_plate)`
  - `assigned_driver_id`: `$this->assigned_driver_id`
  - `assigned_driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `invoice_id`: `$this->invoice_id`
  - `editable`: `$this->isEditable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/passenger-transport/bookings/{id}`

- **Route Name**: `passenger-transport.bookings.destroy`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/bookings/{id}/assign`

- **Route Name**: `passenger-transport.bookings.assign`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\AssignRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `vehicle_id`: `['required', 'uuid', $this->tenantExists('ptr_fleet_vehicles')]`
    - `driver_employee_id`: `['required', 'uuid', $this->tenantExists('hr_employees')]`
    - `planned_break_minutes`: `['sometimes', 'integer', 'min:0', 'max:600']`
    - `acknowledge_warnings`: `['sometimes', 'boolean']`
    - `dry_run`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `service_type`: `$this->service_type->value`
  - `status`: `$this->status->value`
  - `ordering_customer_id`: `$this->ordering_customer_id`
  - `ordering_customer_name`: `$this->whenLoaded('orderingCustomer', fn(): ?string => $this->orderingCustomer?->company_name)`
  - `b2b_concierge_user_id`: `$this->b2b_concierge_user_id`
  - `hotel_contract_id`: `$this->hotel_contract_id`
  - `school_contract_id`: `$this->school_contract_id`
  - `lead_passenger_name`: `$this->lead_passenger_name`
  - `lead_passenger_phone`: `$this->lead_passenger_phone`
  - `vip_welcome_sign_text`: `$this->vip_welcome_sign_text`
  - `has_welcome_logo`: `$this->vip_welcome_logo_path !== null`
  - `passengers_count`: `$this->passengers_count`
  - `luggage_count`: `$this->luggage_count`
  - `child_seats_spec`: `$this->child_seats_spec`
  - `accessibility_notes`: `$this->accessibility_notes`
  - `flight_or_train_number`: `$this->flight_or_train_number`
  - `flight_carrier_iata`: `$this->flight_carrier_iata`
  - `arrival_airport_iata`: `$this->arrival_airport_iata`
  - `scheduled_flight_arrival_at`: `$this->scheduled_flight_arrival_at?->toIso8601String()`
  - `estimated_flight_arrival_at`: `$this->estimated_flight_arrival_at?->toIso8601String()`
  - `flight_status`: `$this->flight_status?->value`
  - `flight_delay_minutes`: `$this->flight_delay_minutes`
  - `flight_checked_at`: `$this->flight_checked_at?->toIso8601String()`
  - `pickup_datetime`: `$this->pickup_datetime->toIso8601String()`
  - `estimated_dropoff_datetime`: `$this->estimated_dropoff_datetime?->toIso8601String()`
  - `pickup_address`: `$this->pickup_address`
  - `pickup_lat`: `$this->pickup_lat`
  - `pickup_lng`: `$this->pickup_lng`
  - `pickup_country_code`: `$this->pickup_country_code`
  - `dropoff_address`: `$this->dropoff_address`
  - `dropoff_lat`: `$this->dropoff_lat`
  - `dropoff_lng`: `$this->dropoff_lng`
  - `dropoff_country_code`: `$this->dropoff_country_code`
  - `waypoints`: `$this->waypoints`
  - `total_distance_km`: `$this->total_distance_km`
  - `it_territory_km`: `$this->it_territory_km`
  - `ch_territory_km`: `$this->ch_territory_km`
  - `other_eu_territory_km`: `$this->other_eu_territory_km`
  - `border_crossing_point`: `$this->border_crossing_point->value`
  - `cross_border`: `$this->isCrossBorder()`
  - `agreed_price_net`: `$this->agreed_price_net`
  - `currency`: `$this->currency`
  - `vat_exemption_art23`: `$this->vat_exemption_art23`
  - `municipal_urban_service`: `$this->municipal_urban_service`
  - `hotel_concierge_commission_rate`: `$this->hotel_concierge_commission_rate`
  - `hotel_concierge_commission_amount`: `$this->hotel_concierge_commission_amount`
  - `exchange_direction`: `$this->exchange_direction->value`
  - `subcontracted_carrier_id`: `$this->subcontracted_carrier_id`
  - `subcontracted_carrier_name`: `$this->whenLoaded('carrier', fn(): ?string => $this->carrier?->company_name)`
  - `subcontractor_payout_amount`: `$this->subcontractor_payout_amount`
  - `assignor_commission_amount`: `$this->assignor_commission_amount`
  - `assigned_vehicle_id`: `$this->assigned_vehicle_id`
  - `assigned_vehicle_plate`: `$this->whenLoaded('vehicle', fn(): ?string => $this->vehicle?->license_plate)`
  - `assigned_driver_id`: `$this->assigned_driver_id`
  - `assigned_driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `invoice_id`: `$this->invoice_id`
  - `editable`: `$this->isEditable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/bookings/{id}/invoice`

- **Route Name**: `passenger-transport.bookings.invoice`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `service_type`: `$this->service_type->value`
  - `status`: `$this->status->value`
  - `ordering_customer_id`: `$this->ordering_customer_id`
  - `ordering_customer_name`: `$this->whenLoaded('orderingCustomer', fn(): ?string => $this->orderingCustomer?->company_name)`
  - `b2b_concierge_user_id`: `$this->b2b_concierge_user_id`
  - `hotel_contract_id`: `$this->hotel_contract_id`
  - `school_contract_id`: `$this->school_contract_id`
  - `lead_passenger_name`: `$this->lead_passenger_name`
  - `lead_passenger_phone`: `$this->lead_passenger_phone`
  - `vip_welcome_sign_text`: `$this->vip_welcome_sign_text`
  - `has_welcome_logo`: `$this->vip_welcome_logo_path !== null`
  - `passengers_count`: `$this->passengers_count`
  - `luggage_count`: `$this->luggage_count`
  - `child_seats_spec`: `$this->child_seats_spec`
  - `accessibility_notes`: `$this->accessibility_notes`
  - `flight_or_train_number`: `$this->flight_or_train_number`
  - `flight_carrier_iata`: `$this->flight_carrier_iata`
  - `arrival_airport_iata`: `$this->arrival_airport_iata`
  - `scheduled_flight_arrival_at`: `$this->scheduled_flight_arrival_at?->toIso8601String()`
  - `estimated_flight_arrival_at`: `$this->estimated_flight_arrival_at?->toIso8601String()`
  - `flight_status`: `$this->flight_status?->value`
  - `flight_delay_minutes`: `$this->flight_delay_minutes`
  - `flight_checked_at`: `$this->flight_checked_at?->toIso8601String()`
  - `pickup_datetime`: `$this->pickup_datetime->toIso8601String()`
  - `estimated_dropoff_datetime`: `$this->estimated_dropoff_datetime?->toIso8601String()`
  - `pickup_address`: `$this->pickup_address`
  - `pickup_lat`: `$this->pickup_lat`
  - `pickup_lng`: `$this->pickup_lng`
  - `pickup_country_code`: `$this->pickup_country_code`
  - `dropoff_address`: `$this->dropoff_address`
  - `dropoff_lat`: `$this->dropoff_lat`
  - `dropoff_lng`: `$this->dropoff_lng`
  - `dropoff_country_code`: `$this->dropoff_country_code`
  - `waypoints`: `$this->waypoints`
  - `total_distance_km`: `$this->total_distance_km`
  - `it_territory_km`: `$this->it_territory_km`
  - `ch_territory_km`: `$this->ch_territory_km`
  - `other_eu_territory_km`: `$this->other_eu_territory_km`
  - `border_crossing_point`: `$this->border_crossing_point->value`
  - `cross_border`: `$this->isCrossBorder()`
  - `agreed_price_net`: `$this->agreed_price_net`
  - `currency`: `$this->currency`
  - `vat_exemption_art23`: `$this->vat_exemption_art23`
  - `municipal_urban_service`: `$this->municipal_urban_service`
  - `hotel_concierge_commission_rate`: `$this->hotel_concierge_commission_rate`
  - `hotel_concierge_commission_amount`: `$this->hotel_concierge_commission_amount`
  - `exchange_direction`: `$this->exchange_direction->value`
  - `subcontracted_carrier_id`: `$this->subcontracted_carrier_id`
  - `subcontracted_carrier_name`: `$this->whenLoaded('carrier', fn(): ?string => $this->carrier?->company_name)`
  - `subcontractor_payout_amount`: `$this->subcontractor_payout_amount`
  - `assignor_commission_amount`: `$this->assignor_commission_amount`
  - `assigned_vehicle_id`: `$this->assigned_vehicle_id`
  - `assigned_vehicle_plate`: `$this->whenLoaded('vehicle', fn(): ?string => $this->vehicle?->license_plate)`
  - `assigned_driver_id`: `$this->assigned_driver_id`
  - `assigned_driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `invoice_id`: `$this->invoice_id`
  - `editable`: `$this->isEditable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/bookings/{id}/service-sheets`

- **Route Name**: `passenger-transport.service-sheets.index`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\ServiceSheetResource`
  - `id`: `$this->id`
  - `number`: `$this->number()`
  - `sheet_year`: `$this->sheet_year`
  - `progressive_sheet_number`: `$this->progressive_sheet_number`
  - `booking_id`: `$this->booking_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `driver_employee_id`: `$this->driver_employee_id`
  - `status`: `$this->status->value`
  - `garage_departure_at`: `$this->garage_departure_at?->toIso8601String()`
  - `garage_departure_km`: `$this->garage_departure_km`
  - `service_start_at`: `$this->service_start_at?->toIso8601String()`
  - `service_start_km`: `$this->service_start_km`
  - `service_end_at`: `$this->service_end_at?->toIso8601String()`
  - `service_end_km`: `$this->service_end_km`
  - `garage_return_at`: `$this->garage_return_at?->toIso8601String()`
  - `garage_return_km`: `$this->garage_return_km`
  - `mit_fdse_protocol_code_it`: `$this->mit_fdse_protocol_code_it`
  - `mit_fdse_transmitted_at`: `$this->mit_fdse_transmitted_at?->toIso8601String()`
  - `interbus_eu_waybill_number`: `$this->interbus_eu_waybill_number`
  - `passenger_manifest`: `$this->passenger_manifest ?? []`
  - `digital_signature_hash`: `$this->digital_signature_hash`
  - `has_pdf`: `$this->pdf_storage_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/bookings/{id}/service-sheets`

- **Route Name**: `passenger-transport.service-sheets.store`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ServiceSheetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `garage_departure_at`: `['nullable', 'date']`
    - `garage_departure_km`: `['nullable', 'integer', 'min:0']`
    - `service_start_at`: `['nullable', 'date']`
    - `service_start_km`: `['nullable', 'integer', 'min:0']`
    - `service_end_at`: `['nullable', 'date', 'after_or_equal:service_start_at']`
    - `service_end_km`: `['nullable', 'integer', 'min:0']`
    - `garage_return_at`: `['nullable', 'date', 'after_or_equal:service_end_at']`
    - `garage_return_km`: `['nullable', 'integer', 'min:0']`
    - `passenger_manifest`: `['nullable', 'array', 'max:80']`
    - `passenger_manifest.*.name`: `['required_with:passenger_manifest', 'string', 'max:160']`
    - `passenger_manifest.*.birth_date`: `['nullable', 'date']`
    - `passenger_manifest.*.document`: `['nullable', 'string', 'max:60']`
    - `passenger_manifest.*.nationality`: `['nullable', 'string', 'max:60']`
    - `close`: `['sometimes', 'boolean']`
    - `transmit`: `['sometimes', 'boolean']`
    - `invoice`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\ServiceSheetResource`
  - `id`: `$this->id`
  - `number`: `$this->number()`
  - `sheet_year`: `$this->sheet_year`
  - `progressive_sheet_number`: `$this->progressive_sheet_number`
  - `booking_id`: `$this->booking_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `driver_employee_id`: `$this->driver_employee_id`
  - `status`: `$this->status->value`
  - `garage_departure_at`: `$this->garage_departure_at?->toIso8601String()`
  - `garage_departure_km`: `$this->garage_departure_km`
  - `service_start_at`: `$this->service_start_at?->toIso8601String()`
  - `service_start_km`: `$this->service_start_km`
  - `service_end_at`: `$this->service_end_at?->toIso8601String()`
  - `service_end_km`: `$this->service_end_km`
  - `garage_return_at`: `$this->garage_return_at?->toIso8601String()`
  - `garage_return_km`: `$this->garage_return_km`
  - `mit_fdse_protocol_code_it`: `$this->mit_fdse_protocol_code_it`
  - `mit_fdse_transmitted_at`: `$this->mit_fdse_transmitted_at?->toIso8601String()`
  - `interbus_eu_waybill_number`: `$this->interbus_eu_waybill_number`
  - `passenger_manifest`: `$this->passenger_manifest ?? []`
  - `digital_signature_hash`: `$this->digital_signature_hash`
  - `has_pdf`: `$this->pdf_storage_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/bookings/{id}/service-sheets/generate`

- **Route Name**: `passenger-transport.service-sheets.generate`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ServiceSheetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `garage_departure_at`: `['nullable', 'date']`
    - `garage_departure_km`: `['nullable', 'integer', 'min:0']`
    - `service_start_at`: `['nullable', 'date']`
    - `service_start_km`: `['nullable', 'integer', 'min:0']`
    - `service_end_at`: `['nullable', 'date', 'after_or_equal:service_start_at']`
    - `service_end_km`: `['nullable', 'integer', 'min:0']`
    - `garage_return_at`: `['nullable', 'date', 'after_or_equal:service_end_at']`
    - `garage_return_km`: `['nullable', 'integer', 'min:0']`
    - `passenger_manifest`: `['nullable', 'array', 'max:80']`
    - `passenger_manifest.*.name`: `['required_with:passenger_manifest', 'string', 'max:160']`
    - `passenger_manifest.*.birth_date`: `['nullable', 'date']`
    - `passenger_manifest.*.document`: `['nullable', 'string', 'max:60']`
    - `passenger_manifest.*.nationality`: `['nullable', 'string', 'max:60']`
    - `close`: `['sometimes', 'boolean']`
    - `transmit`: `['sometimes', 'boolean']`
    - `invoice`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\ServiceSheetResource`
  - `id`: `$this->id`
  - `number`: `$this->number()`
  - `sheet_year`: `$this->sheet_year`
  - `progressive_sheet_number`: `$this->progressive_sheet_number`
  - `booking_id`: `$this->booking_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `driver_employee_id`: `$this->driver_employee_id`
  - `status`: `$this->status->value`
  - `garage_departure_at`: `$this->garage_departure_at?->toIso8601String()`
  - `garage_departure_km`: `$this->garage_departure_km`
  - `service_start_at`: `$this->service_start_at?->toIso8601String()`
  - `service_start_km`: `$this->service_start_km`
  - `service_end_at`: `$this->service_end_at?->toIso8601String()`
  - `service_end_km`: `$this->service_end_km`
  - `garage_return_at`: `$this->garage_return_at?->toIso8601String()`
  - `garage_return_km`: `$this->garage_return_km`
  - `mit_fdse_protocol_code_it`: `$this->mit_fdse_protocol_code_it`
  - `mit_fdse_transmitted_at`: `$this->mit_fdse_transmitted_at?->toIso8601String()`
  - `interbus_eu_waybill_number`: `$this->interbus_eu_waybill_number`
  - `passenger_manifest`: `$this->passenger_manifest ?? []`
  - `digital_signature_hash`: `$this->digital_signature_hash`
  - `has_pdf`: `$this->pdf_storage_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($data['invoice'] ?? false)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/bookings/{id}/subcontract`

- **Route Name**: `passenger-transport.bookings.subcontract`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@subcontract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SubcontractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', Rule::in(['cede', 'acquire', 'release'])]`
    - `carrier_id`: `['required_unless:action,release', 'nullable', 'uuid', $this->tenantExists('contacts')]`
    - `amount`: `['required_unless:action,release', 'nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `service_type`: `$this->service_type->value`
  - `status`: `$this->status->value`
  - `ordering_customer_id`: `$this->ordering_customer_id`
  - `ordering_customer_name`: `$this->whenLoaded('orderingCustomer', fn(): ?string => $this->orderingCustomer?->company_name)`
  - `b2b_concierge_user_id`: `$this->b2b_concierge_user_id`
  - `hotel_contract_id`: `$this->hotel_contract_id`
  - `school_contract_id`: `$this->school_contract_id`
  - `lead_passenger_name`: `$this->lead_passenger_name`
  - `lead_passenger_phone`: `$this->lead_passenger_phone`
  - `vip_welcome_sign_text`: `$this->vip_welcome_sign_text`
  - `has_welcome_logo`: `$this->vip_welcome_logo_path !== null`
  - `passengers_count`: `$this->passengers_count`
  - `luggage_count`: `$this->luggage_count`
  - `child_seats_spec`: `$this->child_seats_spec`
  - `accessibility_notes`: `$this->accessibility_notes`
  - `flight_or_train_number`: `$this->flight_or_train_number`
  - `flight_carrier_iata`: `$this->flight_carrier_iata`
  - `arrival_airport_iata`: `$this->arrival_airport_iata`
  - `scheduled_flight_arrival_at`: `$this->scheduled_flight_arrival_at?->toIso8601String()`
  - `estimated_flight_arrival_at`: `$this->estimated_flight_arrival_at?->toIso8601String()`
  - `flight_status`: `$this->flight_status?->value`
  - `flight_delay_minutes`: `$this->flight_delay_minutes`
  - `flight_checked_at`: `$this->flight_checked_at?->toIso8601String()`
  - `pickup_datetime`: `$this->pickup_datetime->toIso8601String()`
  - `estimated_dropoff_datetime`: `$this->estimated_dropoff_datetime?->toIso8601String()`
  - `pickup_address`: `$this->pickup_address`
  - `pickup_lat`: `$this->pickup_lat`
  - `pickup_lng`: `$this->pickup_lng`
  - `pickup_country_code`: `$this->pickup_country_code`
  - `dropoff_address`: `$this->dropoff_address`
  - `dropoff_lat`: `$this->dropoff_lat`
  - `dropoff_lng`: `$this->dropoff_lng`
  - `dropoff_country_code`: `$this->dropoff_country_code`
  - `waypoints`: `$this->waypoints`
  - `total_distance_km`: `$this->total_distance_km`
  - `it_territory_km`: `$this->it_territory_km`
  - `ch_territory_km`: `$this->ch_territory_km`
  - `other_eu_territory_km`: `$this->other_eu_territory_km`
  - `border_crossing_point`: `$this->border_crossing_point->value`
  - `cross_border`: `$this->isCrossBorder()`
  - `agreed_price_net`: `$this->agreed_price_net`
  - `currency`: `$this->currency`
  - `vat_exemption_art23`: `$this->vat_exemption_art23`
  - `municipal_urban_service`: `$this->municipal_urban_service`
  - `hotel_concierge_commission_rate`: `$this->hotel_concierge_commission_rate`
  - `hotel_concierge_commission_amount`: `$this->hotel_concierge_commission_amount`
  - `exchange_direction`: `$this->exchange_direction->value`
  - `subcontracted_carrier_id`: `$this->subcontracted_carrier_id`
  - `subcontracted_carrier_name`: `$this->whenLoaded('carrier', fn(): ?string => $this->carrier?->company_name)`
  - `subcontractor_payout_amount`: `$this->subcontractor_payout_amount`
  - `assignor_commission_amount`: `$this->assignor_commission_amount`
  - `assigned_vehicle_id`: `$this->assigned_vehicle_id`
  - `assigned_vehicle_plate`: `$this->whenLoaded('vehicle', fn(): ?string => $this->vehicle?->license_plate)`
  - `assigned_driver_id`: `$this->assigned_driver_id`
  - `assigned_driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `invoice_id`: `$this->invoice_id`
  - `editable`: `$this->isEditable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'carrier:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/bookings/{id}/track-flight`

- **Route Name**: `passenger-transport.bookings.track-flight`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@trackFlight`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `service_type`: `$this->service_type->value`
  - `status`: `$this->status->value`
  - `ordering_customer_id`: `$this->ordering_customer_id`
  - `ordering_customer_name`: `$this->whenLoaded('orderingCustomer', fn(): ?string => $this->orderingCustomer?->company_name)`
  - `b2b_concierge_user_id`: `$this->b2b_concierge_user_id`
  - `hotel_contract_id`: `$this->hotel_contract_id`
  - `school_contract_id`: `$this->school_contract_id`
  - `lead_passenger_name`: `$this->lead_passenger_name`
  - `lead_passenger_phone`: `$this->lead_passenger_phone`
  - `vip_welcome_sign_text`: `$this->vip_welcome_sign_text`
  - `has_welcome_logo`: `$this->vip_welcome_logo_path !== null`
  - `passengers_count`: `$this->passengers_count`
  - `luggage_count`: `$this->luggage_count`
  - `child_seats_spec`: `$this->child_seats_spec`
  - `accessibility_notes`: `$this->accessibility_notes`
  - `flight_or_train_number`: `$this->flight_or_train_number`
  - `flight_carrier_iata`: `$this->flight_carrier_iata`
  - `arrival_airport_iata`: `$this->arrival_airport_iata`
  - `scheduled_flight_arrival_at`: `$this->scheduled_flight_arrival_at?->toIso8601String()`
  - `estimated_flight_arrival_at`: `$this->estimated_flight_arrival_at?->toIso8601String()`
  - `flight_status`: `$this->flight_status?->value`
  - `flight_delay_minutes`: `$this->flight_delay_minutes`
  - `flight_checked_at`: `$this->flight_checked_at?->toIso8601String()`
  - `pickup_datetime`: `$this->pickup_datetime->toIso8601String()`
  - `estimated_dropoff_datetime`: `$this->estimated_dropoff_datetime?->toIso8601String()`
  - `pickup_address`: `$this->pickup_address`
  - `pickup_lat`: `$this->pickup_lat`
  - `pickup_lng`: `$this->pickup_lng`
  - `pickup_country_code`: `$this->pickup_country_code`
  - `dropoff_address`: `$this->dropoff_address`
  - `dropoff_lat`: `$this->dropoff_lat`
  - `dropoff_lng`: `$this->dropoff_lng`
  - `dropoff_country_code`: `$this->dropoff_country_code`
  - `waypoints`: `$this->waypoints`
  - `total_distance_km`: `$this->total_distance_km`
  - `it_territory_km`: `$this->it_territory_km`
  - `ch_territory_km`: `$this->ch_territory_km`
  - `other_eu_territory_km`: `$this->other_eu_territory_km`
  - `border_crossing_point`: `$this->border_crossing_point->value`
  - `cross_border`: `$this->isCrossBorder()`
  - `agreed_price_net`: `$this->agreed_price_net`
  - `currency`: `$this->currency`
  - `vat_exemption_art23`: `$this->vat_exemption_art23`
  - `municipal_urban_service`: `$this->municipal_urban_service`
  - `hotel_concierge_commission_rate`: `$this->hotel_concierge_commission_rate`
  - `hotel_concierge_commission_amount`: `$this->hotel_concierge_commission_amount`
  - `exchange_direction`: `$this->exchange_direction->value`
  - `subcontracted_carrier_id`: `$this->subcontracted_carrier_id`
  - `subcontracted_carrier_name`: `$this->whenLoaded('carrier', fn(): ?string => $this->carrier?->company_name)`
  - `subcontractor_payout_amount`: `$this->subcontractor_payout_amount`
  - `assignor_commission_amount`: `$this->assignor_commission_amount`
  - `assigned_vehicle_id`: `$this->assigned_vehicle_id`
  - `assigned_vehicle_plate`: `$this->whenLoaded('vehicle', fn(): ?string => $this->vehicle?->license_plate)`
  - `assigned_driver_id`: `$this->assigned_driver_id`
  - `assigned_driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `invoice_id`: `$this->invoice_id`
  - `editable`: `$this->isEditable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/bookings/{id}/transition`

- **Route Name**: `passenger-transport.bookings.transition`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', Rule::in(['confirm', 'start_run', 'arrive', 'board', 'complete', 'cancel'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `service_type`: `$this->service_type->value`
  - `status`: `$this->status->value`
  - `ordering_customer_id`: `$this->ordering_customer_id`
  - `ordering_customer_name`: `$this->whenLoaded('orderingCustomer', fn(): ?string => $this->orderingCustomer?->company_name)`
  - `b2b_concierge_user_id`: `$this->b2b_concierge_user_id`
  - `hotel_contract_id`: `$this->hotel_contract_id`
  - `school_contract_id`: `$this->school_contract_id`
  - `lead_passenger_name`: `$this->lead_passenger_name`
  - `lead_passenger_phone`: `$this->lead_passenger_phone`
  - `vip_welcome_sign_text`: `$this->vip_welcome_sign_text`
  - `has_welcome_logo`: `$this->vip_welcome_logo_path !== null`
  - `passengers_count`: `$this->passengers_count`
  - `luggage_count`: `$this->luggage_count`
  - `child_seats_spec`: `$this->child_seats_spec`
  - `accessibility_notes`: `$this->accessibility_notes`
  - `flight_or_train_number`: `$this->flight_or_train_number`
  - `flight_carrier_iata`: `$this->flight_carrier_iata`
  - `arrival_airport_iata`: `$this->arrival_airport_iata`
  - `scheduled_flight_arrival_at`: `$this->scheduled_flight_arrival_at?->toIso8601String()`
  - `estimated_flight_arrival_at`: `$this->estimated_flight_arrival_at?->toIso8601String()`
  - `flight_status`: `$this->flight_status?->value`
  - `flight_delay_minutes`: `$this->flight_delay_minutes`
  - `flight_checked_at`: `$this->flight_checked_at?->toIso8601String()`
  - `pickup_datetime`: `$this->pickup_datetime->toIso8601String()`
  - `estimated_dropoff_datetime`: `$this->estimated_dropoff_datetime?->toIso8601String()`
  - `pickup_address`: `$this->pickup_address`
  - `pickup_lat`: `$this->pickup_lat`
  - `pickup_lng`: `$this->pickup_lng`
  - `pickup_country_code`: `$this->pickup_country_code`
  - `dropoff_address`: `$this->dropoff_address`
  - `dropoff_lat`: `$this->dropoff_lat`
  - `dropoff_lng`: `$this->dropoff_lng`
  - `dropoff_country_code`: `$this->dropoff_country_code`
  - `waypoints`: `$this->waypoints`
  - `total_distance_km`: `$this->total_distance_km`
  - `it_territory_km`: `$this->it_territory_km`
  - `ch_territory_km`: `$this->ch_territory_km`
  - `other_eu_territory_km`: `$this->other_eu_territory_km`
  - `border_crossing_point`: `$this->border_crossing_point->value`
  - `cross_border`: `$this->isCrossBorder()`
  - `agreed_price_net`: `$this->agreed_price_net`
  - `currency`: `$this->currency`
  - `vat_exemption_art23`: `$this->vat_exemption_art23`
  - `municipal_urban_service`: `$this->municipal_urban_service`
  - `hotel_concierge_commission_rate`: `$this->hotel_concierge_commission_rate`
  - `hotel_concierge_commission_amount`: `$this->hotel_concierge_commission_amount`
  - `exchange_direction`: `$this->exchange_direction->value`
  - `subcontracted_carrier_id`: `$this->subcontracted_carrier_id`
  - `subcontracted_carrier_name`: `$this->whenLoaded('carrier', fn(): ?string => $this->carrier?->company_name)`
  - `subcontractor_payout_amount`: `$this->subcontractor_payout_amount`
  - `assignor_commission_amount`: `$this->assignor_commission_amount`
  - `assigned_vehicle_id`: `$this->assigned_vehicle_id`
  - `assigned_vehicle_plate`: `$this->whenLoaded('vehicle', fn(): ?string => $this->vehicle?->license_plate)`
  - `assigned_driver_id`: `$this->assigned_driver_id`
  - `assigned_driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `invoice_id`: `$this->invoice_id`
  - `editable`: `$this->isEditable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/bookings/{id}/welcome-logo`

- **Route Name**: `passenger-transport.bookings.welcome-logo`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@welcomeLogo`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\WelcomeLogoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `logo`: `['required', 'image', 'mimes:png,jpg,jpeg', 'max:2048']`
    - `vip_welcome_sign_text`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `service_type`: `$this->service_type->value`
  - `status`: `$this->status->value`
  - `ordering_customer_id`: `$this->ordering_customer_id`
  - `ordering_customer_name`: `$this->whenLoaded('orderingCustomer', fn(): ?string => $this->orderingCustomer?->company_name)`
  - `b2b_concierge_user_id`: `$this->b2b_concierge_user_id`
  - `hotel_contract_id`: `$this->hotel_contract_id`
  - `school_contract_id`: `$this->school_contract_id`
  - `lead_passenger_name`: `$this->lead_passenger_name`
  - `lead_passenger_phone`: `$this->lead_passenger_phone`
  - `vip_welcome_sign_text`: `$this->vip_welcome_sign_text`
  - `has_welcome_logo`: `$this->vip_welcome_logo_path !== null`
  - `passengers_count`: `$this->passengers_count`
  - `luggage_count`: `$this->luggage_count`
  - `child_seats_spec`: `$this->child_seats_spec`
  - `accessibility_notes`: `$this->accessibility_notes`
  - `flight_or_train_number`: `$this->flight_or_train_number`
  - `flight_carrier_iata`: `$this->flight_carrier_iata`
  - `arrival_airport_iata`: `$this->arrival_airport_iata`
  - `scheduled_flight_arrival_at`: `$this->scheduled_flight_arrival_at?->toIso8601String()`
  - `estimated_flight_arrival_at`: `$this->estimated_flight_arrival_at?->toIso8601String()`
  - `flight_status`: `$this->flight_status?->value`
  - `flight_delay_minutes`: `$this->flight_delay_minutes`
  - `flight_checked_at`: `$this->flight_checked_at?->toIso8601String()`
  - `pickup_datetime`: `$this->pickup_datetime->toIso8601String()`
  - `estimated_dropoff_datetime`: `$this->estimated_dropoff_datetime?->toIso8601String()`
  - `pickup_address`: `$this->pickup_address`
  - `pickup_lat`: `$this->pickup_lat`
  - `pickup_lng`: `$this->pickup_lng`
  - `pickup_country_code`: `$this->pickup_country_code`
  - `dropoff_address`: `$this->dropoff_address`
  - `dropoff_lat`: `$this->dropoff_lat`
  - `dropoff_lng`: `$this->dropoff_lng`
  - `dropoff_country_code`: `$this->dropoff_country_code`
  - `waypoints`: `$this->waypoints`
  - `total_distance_km`: `$this->total_distance_km`
  - `it_territory_km`: `$this->it_territory_km`
  - `ch_territory_km`: `$this->ch_territory_km`
  - `other_eu_territory_km`: `$this->other_eu_territory_km`
  - `border_crossing_point`: `$this->border_crossing_point->value`
  - `cross_border`: `$this->isCrossBorder()`
  - `agreed_price_net`: `$this->agreed_price_net`
  - `currency`: `$this->currency`
  - `vat_exemption_art23`: `$this->vat_exemption_art23`
  - `municipal_urban_service`: `$this->municipal_urban_service`
  - `hotel_concierge_commission_rate`: `$this->hotel_concierge_commission_rate`
  - `hotel_concierge_commission_amount`: `$this->hotel_concierge_commission_amount`
  - `exchange_direction`: `$this->exchange_direction->value`
  - `subcontracted_carrier_id`: `$this->subcontracted_carrier_id`
  - `subcontracted_carrier_name`: `$this->whenLoaded('carrier', fn(): ?string => $this->carrier?->company_name)`
  - `subcontractor_payout_amount`: `$this->subcontractor_payout_amount`
  - `assignor_commission_amount`: `$this->assignor_commission_amount`
  - `assigned_vehicle_id`: `$this->assigned_vehicle_id`
  - `assigned_vehicle_plate`: `$this->whenLoaded('vehicle', fn(): ?string => $this->vehicle?->license_plate)`
  - `assigned_driver_id`: `$this->assigned_driver_id`
  - `assigned_driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `invoice_id`: `$this->invoice_id`
  - `editable`: `$this->isEditable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/bookings/{id}/welcome-sign`

- **Route Name**: `passenger-transport.bookings.welcome-sign`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@welcomeSign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($documents->welcomeSign($booking), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/bookings/{id}/welcome-sign/pdf`

- **Route Name**: `passenger-transport.bookings.welcome-sign.pdf`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BookingController@welcomeSignPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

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

### `GET|HEAD /api/v1/passenger-transport/dispatch/timeline`

- **Route Name**: `passenger-transport.dispatch.timeline`
- **Action**: `Modules\PassengerTransport\Http\Controllers\DispatchController@timeline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', Rule::in(BookingStatus::values())]`
    - `service_type`: `['sometimes', 'nullable', Rule::in(ServiceType::values())]`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['sometimes', 'nullable', 'uuid']`
    - `driver_employee_id`: `['sometimes', 'nullable', 'uuid']`
    - `carrier_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($timeline->timeline($from, $to), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/drivers`

- **Route Name**: `passenger-transport.drivers.index`
- **Action**: `Modules\PassengerTransport\Http\Controllers\FleetController@drivers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', Rule::in(BookingStatus::values())]`
    - `service_type`: `['sometimes', 'nullable', Rule::in(ServiceType::values())]`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['sometimes', 'nullable', 'uuid']`
    - `driver_employee_id`: `['sometimes', 'nullable', 'uuid']`
    - `carrier_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee:id,full_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/drivers`

- **Route Name**: `passenger-transport.drivers.store`
- **Action**: `Modules\PassengerTransport\Http\Controllers\FleetController@storeDriver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveDriverComplianceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `driver_employee_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', $this->tenantExists('hr_employees')]`
    - `driving_license_number`: `['nullable', 'string', 'max:40']`
    - `driving_license_categories`: `['nullable', 'array', 'max:12']`
    - `driving_license_categories.*`: `['string', 'in:B,BE,C,CE,D1,D1E,D,DE']`
    - `driving_license_expiry_date`: `['nullable', 'date']`
    - `cqc_persone_number_it`: `['nullable', 'string', 'max:40']`
    - `cqc_persone_expiry_date`: `['nullable', 'date']`
    - `czv_certificate_number_ch`: `['nullable', 'string', 'max:40']`
    - `czv_expiry_date`: `['nullable', 'date']`
    - `tachograph_card_number`: `['nullable', 'string', 'max:20']`
    - `tachograph_card_expiry_date`: `['nullable', 'date']`
    - `daily_driving_minutes_used`: `['sometimes', 'integer', 'min:0', 'max:1440']`
    - `extended_10h_days_used_this_week`: `['sometimes', 'integer', 'min:0', 'max:7']`
    - `continuous_driving_minutes_since_break`: `['sometimes', 'integer', 'min:0', 'max:1440']`
    - `weekly_driving_minutes_used`: `['sometimes', 'integer', 'min:0', 'max:10080']`
    - `biweekly_driving_minutes_used`: `['sometimes', 'integer', 'min:0', 'max:20160']`
    - `last_daily_rest_duration_minutes`: `['sometimes', 'integer', 'min:0', 'max:1440']`
    - `reduced_9h_rests_used_between_weekly_rests`: `['sometimes', 'integer', 'min:0', 'max:7']`
    - `last_weekly_rest_ended_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 409, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\DriverComplianceResource`
  - `id`: `$this->id`
  - `driver_employee_id`: `$this->driver_employee_id`
  - `driver_name`: `$this->whenLoaded('employee', fn(): ?string => $this->employee?->full_name)`
  - `driving_license_number`: `$this->driving_license_number`
  - `driving_license_categories`: `$this->driving_license_categories ?? []`
  - `driving_license_expiry_date`: `$this->driving_license_expiry_date?->toDateString()`
  - `cqc_persone_number_it`: `$this->cqc_persone_number_it`
  - `cqc_persone_expiry_date`: `$this->cqc_persone_expiry_date?->toDateString()`
  - `czv_certificate_number_ch`: `$this->czv_certificate_number_ch`
  - `czv_expiry_date`: `$this->czv_expiry_date?->toDateString()`
  - `tachograph_card_number`: `$this->tachograph_card_number`
  - `tachograph_card_expiry_date`: `$this->tachograph_card_expiry_date?->toDateString()`
  - `daily_driving_minutes_used`: `$this->daily_driving_minutes_used`
  - `extended_10h_days_used_this_week`: `$this->extended_10h_days_used_this_week`
  - `continuous_driving_minutes_since_break`: `$this->continuous_driving_minutes_since_break`
  - `weekly_driving_minutes_used`: `$this->weekly_driving_minutes_used`
  - `biweekly_driving_minutes_used`: `$this->biweekly_driving_minutes_used`
  - `last_daily_rest_duration_minutes`: `$this->last_daily_rest_duration_minutes`
  - `reduced_9h_rests_used_between_weekly_rests`: `$this->reduced_9h_rests_used_between_weekly_rests`
  - `last_weekly_rest_ended_at`: `$this->last_weekly_rest_ended_at?->toIso8601String()`
  - `available_for_next_trip`: `$this->available_for_next_trip`
  - `next_mandatory_break_or_rest_at`: `$this->next_mandatory_break_or_rest_at?->toIso8601String()`
  - `counters_updated_at`: `$this->counters_updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee:id,full_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (DriverComplianceState::query()->where('driver_employee_id', $request->validated('driver_employee_id'))->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/passenger-transport/drivers/{id}`

- **Route Name**: `passenger-transport.drivers.update`
- **Action**: `Modules\PassengerTransport\Http\Controllers\FleetController@updateDriver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveDriverComplianceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `driver_employee_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', $this->tenantExists('hr_employees')]`
    - `driving_license_number`: `['nullable', 'string', 'max:40']`
    - `driving_license_categories`: `['nullable', 'array', 'max:12']`
    - `driving_license_categories.*`: `['string', 'in:B,BE,C,CE,D1,D1E,D,DE']`
    - `driving_license_expiry_date`: `['nullable', 'date']`
    - `cqc_persone_number_it`: `['nullable', 'string', 'max:40']`
    - `cqc_persone_expiry_date`: `['nullable', 'date']`
    - `czv_certificate_number_ch`: `['nullable', 'string', 'max:40']`
    - `czv_expiry_date`: `['nullable', 'date']`
    - `tachograph_card_number`: `['nullable', 'string', 'max:20']`
    - `tachograph_card_expiry_date`: `['nullable', 'date']`
    - `daily_driving_minutes_used`: `['sometimes', 'integer', 'min:0', 'max:1440']`
    - `extended_10h_days_used_this_week`: `['sometimes', 'integer', 'min:0', 'max:7']`
    - `continuous_driving_minutes_since_break`: `['sometimes', 'integer', 'min:0', 'max:1440']`
    - `weekly_driving_minutes_used`: `['sometimes', 'integer', 'min:0', 'max:10080']`
    - `biweekly_driving_minutes_used`: `['sometimes', 'integer', 'min:0', 'max:20160']`
    - `last_daily_rest_duration_minutes`: `['sometimes', 'integer', 'min:0', 'max:1440']`
    - `reduced_9h_rests_used_between_weekly_rests`: `['sometimes', 'integer', 'min:0', 'max:7']`
    - `last_weekly_rest_ended_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\DriverComplianceResource`
  - `id`: `$this->id`
  - `driver_employee_id`: `$this->driver_employee_id`
  - `driver_name`: `$this->whenLoaded('employee', fn(): ?string => $this->employee?->full_name)`
  - `driving_license_number`: `$this->driving_license_number`
  - `driving_license_categories`: `$this->driving_license_categories ?? []`
  - `driving_license_expiry_date`: `$this->driving_license_expiry_date?->toDateString()`
  - `cqc_persone_number_it`: `$this->cqc_persone_number_it`
  - `cqc_persone_expiry_date`: `$this->cqc_persone_expiry_date?->toDateString()`
  - `czv_certificate_number_ch`: `$this->czv_certificate_number_ch`
  - `czv_expiry_date`: `$this->czv_expiry_date?->toDateString()`
  - `tachograph_card_number`: `$this->tachograph_card_number`
  - `tachograph_card_expiry_date`: `$this->tachograph_card_expiry_date?->toDateString()`
  - `daily_driving_minutes_used`: `$this->daily_driving_minutes_used`
  - `extended_10h_days_used_this_week`: `$this->extended_10h_days_used_this_week`
  - `continuous_driving_minutes_since_break`: `$this->continuous_driving_minutes_since_break`
  - `weekly_driving_minutes_used`: `$this->weekly_driving_minutes_used`
  - `biweekly_driving_minutes_used`: `$this->biweekly_driving_minutes_used`
  - `last_daily_rest_duration_minutes`: `$this->last_daily_rest_duration_minutes`
  - `reduced_9h_rests_used_between_weekly_rests`: `$this->reduced_9h_rests_used_between_weekly_rests`
  - `last_weekly_rest_ended_at`: `$this->last_weekly_rest_ended_at?->toIso8601String()`
  - `available_for_next_trip`: `$this->available_for_next_trip`
  - `next_mandatory_break_or_rest_at`: `$this->next_mandatory_break_or_rest_at?->toIso8601String()`
  - `counters_updated_at`: `$this->counters_updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee:id,full_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/hotel-contracts`

- **Route Name**: `passenger-transport.hotel-contracts.index`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ContractController@hotels`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', Rule::in(BookingStatus::values())]`
    - `service_type`: `['sometimes', 'nullable', Rule::in(ServiceType::values())]`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['sometimes', 'nullable', 'uuid']`
    - `driver_employee_id`: `['sometimes', 'nullable', 'uuid']`
    - `carrier_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contact:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/hotel-contracts`

- **Route Name**: `passenger-transport.hotel-contracts.store`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ContractController@storeHotel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveHotelContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[$required, 'uuid', $this->tenantExists('contacts')]`
    - `code`: `[$required, 'string', 'max:40', $this->tenantUnique('ptr_hotel_concierge_contracts')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `commission_rate`: `['sometimes', 'numeric', 'between:0,100']`
    - `currency`: `['sometimes', Rule::in(['CHF', 'EUR'])]`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `billing_cycle`: `['sometimes', Rule::in(['monthly'])]`
    - `is_active`: `['sometimes', 'boolean']`
    - `rate_card`: `['nullable', 'array', 'max:200']`
    - `rate_card.*.route_code`: `['required', 'string', 'max:40', 'distinct']`
    - `rate_card.*.origin_label`: `['required', 'string', 'max:160']`
    - `rate_card.*.destination_label`: `['required', 'string', 'max:160']`
    - `rate_card.*.vehicle_category`: `['required', Rule::in(VehicleCategory::values())]`
    - `rate_card.*.price`: `['required', 'numeric', 'min:0']`
    - `rate_card.*.origin_country`: `['nullable', 'string', 'size:2']`
    - `rate_card.*.destination_country`: `['nullable', 'string', 'size:2']`
    - `rate_card.*.origin_lat`: `['nullable', 'numeric', 'between:-90,90']`
    - `rate_card.*.origin_lng`: `['nullable', 'numeric', 'between:-180,180']`
    - `rate_card.*.destination_lat`: `['nullable', 'numeric', 'between:-90,90']`
    - `rate_card.*.destination_lng`: `['nullable', 'numeric', 'between:-180,180']`
    - `rate_card.*.border_crossing`: `['nullable', Rule::in(BorderCrossing::values())]`
    - `rate_card.*.total_km`: `['nullable', 'numeric', 'min:0']`
    - `rate_card.*.it_km`: `['nullable', 'numeric', 'min:0']`
    - `rate_card.*.ch_km`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\HotelContractResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `contact_name`: `$this->whenLoaded('contact', fn(): ?string => $this->contact?->company_name)`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `commission_rate`: `$this->commission_rate`
  - `currency`: `$this->currency`
  - `rate_card`: `$this->rate_card ?? []`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `billing_cycle`: `$this->billing_cycle`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contact:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/passenger-transport/hotel-contracts/{id}`

- **Route Name**: `passenger-transport.hotel-contracts.update`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ContractController@updateHotel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveHotelContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[$required, 'uuid', $this->tenantExists('contacts')]`
    - `code`: `[$required, 'string', 'max:40', $this->tenantUnique('ptr_hotel_concierge_contracts')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `commission_rate`: `['sometimes', 'numeric', 'between:0,100']`
    - `currency`: `['sometimes', Rule::in(['CHF', 'EUR'])]`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `billing_cycle`: `['sometimes', Rule::in(['monthly'])]`
    - `is_active`: `['sometimes', 'boolean']`
    - `rate_card`: `['nullable', 'array', 'max:200']`
    - `rate_card.*.route_code`: `['required', 'string', 'max:40', 'distinct']`
    - `rate_card.*.origin_label`: `['required', 'string', 'max:160']`
    - `rate_card.*.destination_label`: `['required', 'string', 'max:160']`
    - `rate_card.*.vehicle_category`: `['required', Rule::in(VehicleCategory::values())]`
    - `rate_card.*.price`: `['required', 'numeric', 'min:0']`
    - `rate_card.*.origin_country`: `['nullable', 'string', 'size:2']`
    - `rate_card.*.destination_country`: `['nullable', 'string', 'size:2']`
    - `rate_card.*.origin_lat`: `['nullable', 'numeric', 'between:-90,90']`
    - `rate_card.*.origin_lng`: `['nullable', 'numeric', 'between:-180,180']`
    - `rate_card.*.destination_lat`: `['nullable', 'numeric', 'between:-90,90']`
    - `rate_card.*.destination_lng`: `['nullable', 'numeric', 'between:-180,180']`
    - `rate_card.*.border_crossing`: `['nullable', Rule::in(BorderCrossing::values())]`
    - `rate_card.*.total_km`: `['nullable', 'numeric', 'min:0']`
    - `rate_card.*.it_km`: `['nullable', 'numeric', 'min:0']`
    - `rate_card.*.ch_km`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\HotelContractResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `contact_name`: `$this->whenLoaded('contact', fn(): ?string => $this->contact?->company_name)`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `commission_rate`: `$this->commission_rate`
  - `currency`: `$this->currency`
  - `rate_card`: `$this->rate_card ?? []`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `billing_cycle`: `$this->billing_cycle`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contact:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/passenger-transport/hotel-contracts/{id}`

- **Route Name**: `passenger-transport.hotel-contracts.destroy`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ContractController@destroyHotel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (PassengerBooking::query()->where('hotel_contract_id', $id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/hotel-contracts/{id}/bookings`

- **Route Name**: `passenger-transport.hotel-contracts.bookings`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ContractController@concierge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ConciergeBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `route_code`: `['required', 'string', 'max:40']`
    - `service_type`: `['sometimes', Rule::in(ServiceType::values())]`
    - `pickup_datetime`: `['required', 'date']`
    - `pickup_address`: `['nullable', 'string', 'max:255']`
    - `dropoff_address`: `['nullable', 'string', 'max:255']`
    - `lead_passenger_name`: `['required', 'string', 'max:160']`
    - `lead_passenger_phone`: `['nullable', 'string', 'max:40']`
    - `vip_welcome_sign_text`: `['nullable', 'string', 'max:200']`
    - `passengers_count`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `luggage_count`: `['sometimes', 'integer', 'min:0', 'max:200']`
    - `child_seats_spec`: `['nullable', 'array']`
    - `child_seats_spec.infant`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `child_seats_spec.child`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `child_seats_spec.booster`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `accessibility_notes`: `['nullable', 'string', 'max:2000']`
    - `flight_or_train_number`: `['nullable', 'string', 'max:20']`
    - `flight_carrier_iata`: `['nullable', 'string', 'regex:/^[A-Za-z0-9]{2,3}$/']`
    - `arrival_airport_iata`: `['nullable', 'string', 'regex:/^[A-Za-z]{3}$/']`
    - `scheduled_flight_arrival_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `service_type`: `$this->service_type->value`
  - `status`: `$this->status->value`
  - `ordering_customer_id`: `$this->ordering_customer_id`
  - `ordering_customer_name`: `$this->whenLoaded('orderingCustomer', fn(): ?string => $this->orderingCustomer?->company_name)`
  - `b2b_concierge_user_id`: `$this->b2b_concierge_user_id`
  - `hotel_contract_id`: `$this->hotel_contract_id`
  - `school_contract_id`: `$this->school_contract_id`
  - `lead_passenger_name`: `$this->lead_passenger_name`
  - `lead_passenger_phone`: `$this->lead_passenger_phone`
  - `vip_welcome_sign_text`: `$this->vip_welcome_sign_text`
  - `has_welcome_logo`: `$this->vip_welcome_logo_path !== null`
  - `passengers_count`: `$this->passengers_count`
  - `luggage_count`: `$this->luggage_count`
  - `child_seats_spec`: `$this->child_seats_spec`
  - `accessibility_notes`: `$this->accessibility_notes`
  - `flight_or_train_number`: `$this->flight_or_train_number`
  - `flight_carrier_iata`: `$this->flight_carrier_iata`
  - `arrival_airport_iata`: `$this->arrival_airport_iata`
  - `scheduled_flight_arrival_at`: `$this->scheduled_flight_arrival_at?->toIso8601String()`
  - `estimated_flight_arrival_at`: `$this->estimated_flight_arrival_at?->toIso8601String()`
  - `flight_status`: `$this->flight_status?->value`
  - `flight_delay_minutes`: `$this->flight_delay_minutes`
  - `flight_checked_at`: `$this->flight_checked_at?->toIso8601String()`
  - `pickup_datetime`: `$this->pickup_datetime->toIso8601String()`
  - `estimated_dropoff_datetime`: `$this->estimated_dropoff_datetime?->toIso8601String()`
  - `pickup_address`: `$this->pickup_address`
  - `pickup_lat`: `$this->pickup_lat`
  - `pickup_lng`: `$this->pickup_lng`
  - `pickup_country_code`: `$this->pickup_country_code`
  - `dropoff_address`: `$this->dropoff_address`
  - `dropoff_lat`: `$this->dropoff_lat`
  - `dropoff_lng`: `$this->dropoff_lng`
  - `dropoff_country_code`: `$this->dropoff_country_code`
  - `waypoints`: `$this->waypoints`
  - `total_distance_km`: `$this->total_distance_km`
  - `it_territory_km`: `$this->it_territory_km`
  - `ch_territory_km`: `$this->ch_territory_km`
  - `other_eu_territory_km`: `$this->other_eu_territory_km`
  - `border_crossing_point`: `$this->border_crossing_point->value`
  - `cross_border`: `$this->isCrossBorder()`
  - `agreed_price_net`: `$this->agreed_price_net`
  - `currency`: `$this->currency`
  - `vat_exemption_art23`: `$this->vat_exemption_art23`
  - `municipal_urban_service`: `$this->municipal_urban_service`
  - `hotel_concierge_commission_rate`: `$this->hotel_concierge_commission_rate`
  - `hotel_concierge_commission_amount`: `$this->hotel_concierge_commission_amount`
  - `exchange_direction`: `$this->exchange_direction->value`
  - `subcontracted_carrier_id`: `$this->subcontracted_carrier_id`
  - `subcontracted_carrier_name`: `$this->whenLoaded('carrier', fn(): ?string => $this->carrier?->company_name)`
  - `subcontractor_payout_amount`: `$this->subcontractor_payout_amount`
  - `assignor_commission_amount`: `$this->assignor_commission_amount`
  - `assigned_vehicle_id`: `$this->assigned_vehicle_id`
  - `assigned_vehicle_plate`: `$this->whenLoaded('vehicle', fn(): ?string => $this->vehicle?->license_plate)`
  - `assigned_driver_id`: `$this->assigned_driver_id`
  - `assigned_driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `invoice_id`: `$this->invoice_id`
  - `editable`: `$this->isEditable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/lookups`

- **Route Name**: `passenger-transport.lookups`
- **Action**: `Modules\PassengerTransport\Http\Controllers\LookupController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['service_types' => ServiceType::values(), 'booking_statuses' => BookingStatus::values(), 'flight_statuses' => FlightStatus::values(), 'vehicle_categories' => VehicleCategory::values(), 'driving_regimes' => DrivingRegime::values(), 'sheet_statuses' => SheetStatus::values(), 'exchange_directions' => ExchangeDirection::values(), 'ddd_file_types' => DddFileType::values(), 'vat_line_kinds' => VatLineKind::values(), 'currencies' => ['CHF', 'EUR'], 'border_crossings' => array_map(static fn(BorderCrossing $crossing): array => ['value' => $crossing->value, ...$crossing->coordinates()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/lookups/contacts`

- **Route Name**: `passenger-transport.lookups.contacts`
- **Action**: `Modules\PassengerTransport\Http\Controllers\LookupController@contacts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `q` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($rows, $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/lookups/drivers`

- **Route Name**: `passenger-transport.lookups.drivers`
- **Action**: `Modules\PassengerTransport\Http\Controllers\LookupController@drivers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `q` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($rows, $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/school-contracts`

- **Route Name**: `passenger-transport.school-contracts.index`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ContractController@schools`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', Rule::in(BookingStatus::values())]`
    - `service_type`: `['sometimes', 'nullable', Rule::in(ServiceType::values())]`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['sometimes', 'nullable', 'uuid']`
    - `driver_employee_id`: `['sometimes', 'nullable', 'uuid']`
    - `carrier_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contact:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/school-contracts`

- **Route Name**: `passenger-transport.school-contracts.store`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ContractController@storeSchool`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveSchoolContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[$required, 'uuid', $this->tenantExists('contacts')]`
    - `code`: `[$required, 'string', 'max:40', $this->tenantUnique('ptr_school_bus_contracts')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `currency`: `['sometimes', Rule::in(['CHF', 'EUR'])]`
    - `monthly_flat_amount`: `['nullable', 'numeric', 'min:0']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `rate_card`: `['nullable', 'array', 'max:200']`
    - `rate_card.*.route_code`: `['required', 'string', 'max:40', 'distinct']`
    - `rate_card.*.label`: `['required', 'string', 'max:160']`
    - `rate_card.*.price`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\SchoolContractResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `contact_name`: `$this->whenLoaded('contact', fn(): ?string => $this->contact?->company_name)`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `currency`: `$this->currency`
  - `rate_card`: `$this->rate_card ?? []`
  - `monthly_flat_amount`: `$this->monthly_flat_amount`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contact:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/passenger-transport/school-contracts/{id}`

- **Route Name**: `passenger-transport.school-contracts.update`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ContractController@updateSchool`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveSchoolContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[$required, 'uuid', $this->tenantExists('contacts')]`
    - `code`: `[$required, 'string', 'max:40', $this->tenantUnique('ptr_school_bus_contracts')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `currency`: `['sometimes', Rule::in(['CHF', 'EUR'])]`
    - `monthly_flat_amount`: `['nullable', 'numeric', 'min:0']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `rate_card`: `['nullable', 'array', 'max:200']`
    - `rate_card.*.route_code`: `['required', 'string', 'max:40', 'distinct']`
    - `rate_card.*.label`: `['required', 'string', 'max:160']`
    - `rate_card.*.price`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\SchoolContractResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `contact_name`: `$this->whenLoaded('contact', fn(): ?string => $this->contact?->company_name)`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `currency`: `$this->currency`
  - `rate_card`: `$this->rate_card ?? []`
  - `monthly_flat_amount`: `$this->monthly_flat_amount`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contact:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/passenger-transport/school-contracts/{id}`

- **Route Name**: `passenger-transport.school-contracts.destroy`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ContractController@destroySchool`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (PassengerBooking::query()->where('school_contract_id', $id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/service-sheets/{id}`

- **Route Name**: `passenger-transport.service-sheets.show`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\ServiceSheetResource`
  - `id`: `$this->id`
  - `number`: `$this->number()`
  - `sheet_year`: `$this->sheet_year`
  - `progressive_sheet_number`: `$this->progressive_sheet_number`
  - `booking_id`: `$this->booking_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `driver_employee_id`: `$this->driver_employee_id`
  - `status`: `$this->status->value`
  - `garage_departure_at`: `$this->garage_departure_at?->toIso8601String()`
  - `garage_departure_km`: `$this->garage_departure_km`
  - `service_start_at`: `$this->service_start_at?->toIso8601String()`
  - `service_start_km`: `$this->service_start_km`
  - `service_end_at`: `$this->service_end_at?->toIso8601String()`
  - `service_end_km`: `$this->service_end_km`
  - `garage_return_at`: `$this->garage_return_at?->toIso8601String()`
  - `garage_return_km`: `$this->garage_return_km`
  - `mit_fdse_protocol_code_it`: `$this->mit_fdse_protocol_code_it`
  - `mit_fdse_transmitted_at`: `$this->mit_fdse_transmitted_at?->toIso8601String()`
  - `interbus_eu_waybill_number`: `$this->interbus_eu_waybill_number`
  - `passenger_manifest`: `$this->passenger_manifest ?? []`
  - `digital_signature_hash`: `$this->digital_signature_hash`
  - `has_pdf`: `$this->pdf_storage_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/passenger-transport/service-sheets/{id}`

- **Route Name**: `passenger-transport.service-sheets.update`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ServiceSheetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `garage_departure_at`: `['nullable', 'date']`
    - `garage_departure_km`: `['nullable', 'integer', 'min:0']`
    - `service_start_at`: `['nullable', 'date']`
    - `service_start_km`: `['nullable', 'integer', 'min:0']`
    - `service_end_at`: `['nullable', 'date', 'after_or_equal:service_start_at']`
    - `service_end_km`: `['nullable', 'integer', 'min:0']`
    - `garage_return_at`: `['nullable', 'date', 'after_or_equal:service_end_at']`
    - `garage_return_km`: `['nullable', 'integer', 'min:0']`
    - `passenger_manifest`: `['nullable', 'array', 'max:80']`
    - `passenger_manifest.*.name`: `['required_with:passenger_manifest', 'string', 'max:160']`
    - `passenger_manifest.*.birth_date`: `['nullable', 'date']`
    - `passenger_manifest.*.document`: `['nullable', 'string', 'max:60']`
    - `passenger_manifest.*.nationality`: `['nullable', 'string', 'max:60']`
    - `close`: `['sometimes', 'boolean']`
    - `transmit`: `['sometimes', 'boolean']`
    - `invoice`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\ServiceSheetResource`
  - `id`: `$this->id`
  - `number`: `$this->number()`
  - `sheet_year`: `$this->sheet_year`
  - `progressive_sheet_number`: `$this->progressive_sheet_number`
  - `booking_id`: `$this->booking_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `driver_employee_id`: `$this->driver_employee_id`
  - `status`: `$this->status->value`
  - `garage_departure_at`: `$this->garage_departure_at?->toIso8601String()`
  - `garage_departure_km`: `$this->garage_departure_km`
  - `service_start_at`: `$this->service_start_at?->toIso8601String()`
  - `service_start_km`: `$this->service_start_km`
  - `service_end_at`: `$this->service_end_at?->toIso8601String()`
  - `service_end_km`: `$this->service_end_km`
  - `garage_return_at`: `$this->garage_return_at?->toIso8601String()`
  - `garage_return_km`: `$this->garage_return_km`
  - `mit_fdse_protocol_code_it`: `$this->mit_fdse_protocol_code_it`
  - `mit_fdse_transmitted_at`: `$this->mit_fdse_transmitted_at?->toIso8601String()`
  - `interbus_eu_waybill_number`: `$this->interbus_eu_waybill_number`
  - `passenger_manifest`: `$this->passenger_manifest ?? []`
  - `digital_signature_hash`: `$this->digital_signature_hash`
  - `has_pdf`: `$this->pdf_storage_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/service-sheets/{id}/close`

- **Route Name**: `passenger-transport.service-sheets.close`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\ServiceSheetResource`
  - `id`: `$this->id`
  - `number`: `$this->number()`
  - `sheet_year`: `$this->sheet_year`
  - `progressive_sheet_number`: `$this->progressive_sheet_number`
  - `booking_id`: `$this->booking_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `driver_employee_id`: `$this->driver_employee_id`
  - `status`: `$this->status->value`
  - `garage_departure_at`: `$this->garage_departure_at?->toIso8601String()`
  - `garage_departure_km`: `$this->garage_departure_km`
  - `service_start_at`: `$this->service_start_at?->toIso8601String()`
  - `service_start_km`: `$this->service_start_km`
  - `service_end_at`: `$this->service_end_at?->toIso8601String()`
  - `service_end_km`: `$this->service_end_km`
  - `garage_return_at`: `$this->garage_return_at?->toIso8601String()`
  - `garage_return_km`: `$this->garage_return_km`
  - `mit_fdse_protocol_code_it`: `$this->mit_fdse_protocol_code_it`
  - `mit_fdse_transmitted_at`: `$this->mit_fdse_transmitted_at?->toIso8601String()`
  - `interbus_eu_waybill_number`: `$this->interbus_eu_waybill_number`
  - `passenger_manifest`: `$this->passenger_manifest ?? []`
  - `digital_signature_hash`: `$this->digital_signature_hash`
  - `has_pdf`: `$this->pdf_storage_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/service-sheets/{id}/interbus-pdf`

- **Route Name**: `passenger-transport.service-sheets.interbus-pdf`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@interbusPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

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

### `GET|HEAD /api/v1/passenger-transport/service-sheets/{id}/pdf`

- **Route Name**: `passenger-transport.service-sheets.pdf`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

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

### `POST /api/v1/passenger-transport/service-sheets/{id}/transmit`

- **Route Name**: `passenger-transport.service-sheets.transmit`
- **Action**: `Modules\PassengerTransport\Http\Controllers\ServiceSheetController@transmit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\ServiceSheetResource`
  - `id`: `$this->id`
  - `number`: `$this->number()`
  - `sheet_year`: `$this->sheet_year`
  - `progressive_sheet_number`: `$this->progressive_sheet_number`
  - `booking_id`: `$this->booking_id`
  - `vehicle_id`: `$this->vehicle_id`
  - `driver_employee_id`: `$this->driver_employee_id`
  - `status`: `$this->status->value`
  - `garage_departure_at`: `$this->garage_departure_at?->toIso8601String()`
  - `garage_departure_km`: `$this->garage_departure_km`
  - `service_start_at`: `$this->service_start_at?->toIso8601String()`
  - `service_start_km`: `$this->service_start_km`
  - `service_end_at`: `$this->service_end_at?->toIso8601String()`
  - `service_end_km`: `$this->service_end_km`
  - `garage_return_at`: `$this->garage_return_at?->toIso8601String()`
  - `garage_return_km`: `$this->garage_return_km`
  - `mit_fdse_protocol_code_it`: `$this->mit_fdse_protocol_code_it`
  - `mit_fdse_transmitted_at`: `$this->mit_fdse_transmitted_at?->toIso8601String()`
  - `interbus_eu_waybill_number`: `$this->interbus_eu_waybill_number`
  - `passenger_manifest`: `$this->passenger_manifest ?? []`
  - `digital_signature_hash`: `$this->digital_signature_hash`
  - `has_pdf`: `$this->pdf_storage_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/subcontract/ledger`

- **Route Name**: `passenger-transport.subcontract.ledger`
- **Action**: `Modules\PassengerTransport\Http\Controllers\BillingController@ledger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `period`
  - `carrier_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', Rule::in(BookingStatus::values())]`
    - `service_type`: `['sometimes', 'nullable', Rule::in(ServiceType::values())]`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['sometimes', 'nullable', 'uuid']`
    - `driver_employee_id`: `['sometimes', 'nullable', 'uuid']`
    - `carrier_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($subcontracts->ledger($request->input('period'), $request->input('carrier_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/tachograph/archives`

- **Route Name**: `passenger-transport.tachograph.archives.index`
- **Action**: `Modules\PassengerTransport\Http\Controllers\TachographController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `driver_employee_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', Rule::in(BookingStatus::values())]`
    - `service_type`: `['sometimes', 'nullable', Rule::in(ServiceType::values())]`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['sometimes', 'nullable', 'uuid']`
    - `driver_employee_id`: `['sometimes', 'nullable', 'uuid']`
    - `carrier_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'driver:id,full_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/tachograph/archives`

- **Route Name**: `passenger-transport.tachograph.archives.store`
- **Action**: `Modules\PassengerTransport\Http\Controllers\TachographController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\UploadDddRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('passenger_transport.max_ddd_kilobytes'), 'extensions:ddd,DDD,c1b,v1b,tgd']`
    - `driver_employee_id`: `['nullable', 'uuid', $this->tenantExists('hr_employees')]`
    - `vehicle_id`: `['nullable', 'uuid', $this->tenantExists('ptr_fleet_vehicles')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\DddArchiveResource`
  - `id`: `$this->id`
  - `driver_employee_id`: `$this->driver_employee_id`
  - `driver_name`: `$this->whenLoaded('driver', fn(): ?string => $this->driver?->full_name)`
  - `vehicle_id`: `$this->vehicle_id`
  - `file_type`: `$this->file_type->value`
  - `original_name`: `$this->original_name`
  - `file_size`: `$this->file_size`
  - `sha256`: `$this->sha256`
  - `card_number`: `$this->card_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `infringements_count`: `$this->infringements_count`
  - `infringements_summary`: `$this->infringements_summary ?? []`
  - `uploaded_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'driver:id,full_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/tachograph/archives/{id}/download`

- **Route Name**: `passenger-transport.tachograph.archives.download`
- **Action**: `Modules\PassengerTransport\Http\Controllers\TachographController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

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

### `GET|HEAD /api/v1/passenger-transport/tachograph/infringements`

- **Route Name**: `passenger-transport.tachograph.infringements`
- **Action**: `Modules\PassengerTransport\Http\Controllers\TachographController@infringements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `driver_employee_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', Rule::in(BookingStatus::values())]`
    - `service_type`: `['sometimes', 'nullable', Rule::in(ServiceType::values())]`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['sometimes', 'nullable', 'uuid']`
    - `driver_employee_id`: `['sometimes', 'nullable', 'uuid']`
    - `carrier_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(collect($page->items())->map(static fn(DriverTachographEvent $event): array => ['id' => $event->id, 'driver_employee_id' => $event->driver_employee_id, 'ddd_archive_id' => $event->ddd_archive_id, 'event_date' => $event->event_date->toDateString(), 'code' => $event->infringement_code, 'minutes' => $event->infringement_minutes])->values(), $this->message('listed'), 200, ['current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/passenger-transport/vehicles`

- **Route Name**: `passenger-transport.vehicles.index`
- **Action**: `Modules\PassengerTransport\Http\Controllers\FleetController@vehicles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', Rule::in(BookingStatus::values())]`
    - `service_type`: `['sometimes', 'nullable', Rule::in(ServiceType::values())]`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['sometimes', 'nullable', 'uuid']`
    - `driver_employee_id`: `['sometimes', 'nullable', 'uuid']`
    - `carrier_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/passenger-transport/vehicles`

- **Route Name**: `passenger-transport.vehicles.store`
- **Action**: `Modules\PassengerTransport\Http\Controllers\FleetController@storeVehicle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveVehicleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `license_plate`: `[$required, 'string', 'max:20', $this->tenantUnique('ptr_fleet_vehicles', 'license_plate')->ignore($ignore)]`
    - `vehicle_category`: `[$required, Rule::in(VehicleCategory::values())]`
    - `gross_weight_tons`: `['sometimes', 'numeric', 'min:0', 'max:60']`
    - `passenger_capacity`: `[$required, 'integer', 'min:1', 'max:80']`
    - `has_digital_tachograph`: `['sometimes', 'boolean']`
    - `psva_subject`: `['sometimes', 'boolean']`
    - `ncc_authorization_number`: `['nullable', 'string', 'max:60']`
    - `ncc_issuing_municipality`: `['nullable', 'string', 'max:120']`
    - `odometer_km`: `['sometimes', 'integer', 'min:0']`
    - `active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\VehicleResource`
  - `id`: `$this->id`
  - `license_plate`: `$this->license_plate`
  - `vehicle_category`: `$this->vehicle_category->value`
  - `gross_weight_tons`: `$this->gross_weight_tons`
  - `passenger_capacity`: `$this->passenger_capacity`
  - `has_digital_tachograph`: `$this->has_digital_tachograph`
  - `psva_subject`: `$this->psva_subject`
  - `ncc_authorization_number`: `$this->ncc_authorization_number`
  - `ncc_issuing_municipality`: `$this->ncc_issuing_municipality`
  - `odometer_km`: `$this->odometer_km`
  - `active`: `$this->active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/passenger-transport/vehicles/{id}`

- **Route Name**: `passenger-transport.vehicles.update`
- **Action**: `Modules\PassengerTransport\Http\Controllers\FleetController@updateVehicle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PassengerTransport\Http\Requests\SaveVehicleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `license_plate`: `[$required, 'string', 'max:20', $this->tenantUnique('ptr_fleet_vehicles', 'license_plate')->ignore($ignore)]`
    - `vehicle_category`: `[$required, Rule::in(VehicleCategory::values())]`
    - `gross_weight_tons`: `['sometimes', 'numeric', 'min:0', 'max:60']`
    - `passenger_capacity`: `[$required, 'integer', 'min:1', 'max:80']`
    - `has_digital_tachograph`: `['sometimes', 'boolean']`
    - `psva_subject`: `['sometimes', 'boolean']`
    - `ncc_authorization_number`: `['nullable', 'string', 'max:60']`
    - `ncc_issuing_municipality`: `['nullable', 'string', 'max:120']`
    - `odometer_km`: `['sometimes', 'integer', 'min:0']`
    - `active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PassengerTransport\Http\Resources\VehicleResource`
  - `id`: `$this->id`
  - `license_plate`: `$this->license_plate`
  - `vehicle_category`: `$this->vehicle_category->value`
  - `gross_weight_tons`: `$this->gross_weight_tons`
  - `passenger_capacity`: `$this->passenger_capacity`
  - `has_digital_tachograph`: `$this->has_digital_tachograph`
  - `psva_subject`: `$this->psva_subject`
  - `ncc_authorization_number`: `$this->ncc_authorization_number`
  - `ncc_issuing_municipality`: `$this->ncc_issuing_municipality`
  - `odometer_km`: `$this->odometer_km`
  - `active`: `$this->active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/passenger-transport/vehicles/{id}`

- **Route Name**: `passenger-transport.vehicles.destroy`
- **Action**: `Modules\PassengerTransport\Http\Controllers\FleetController@destroyVehicle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:passenger_transport`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (PassengerBooking::query()->where('assigned_vehicle_id', $id)->whereIn('status', [BookingStatus::Assigned->value, BookingStatus::EnRouteToPickup->value, BookingStatus::AtPickupWaiting->value, BookingStatus::PassengerOnBoard->value])->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

