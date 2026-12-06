# Modulo: DOCK SCHEDULING

Totale endpoint: **34**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/dock-scheduling/appointments` | `dock-scheduling.appointments.index` | `Modules\DockScheduling\Http\Controllers\AppointmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/appointments` | `dock-scheduling.appointments.store` | `Modules\DockScheduling\Http\Controllers\AppointmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/appointments/{id}` | `dock-scheduling.appointments.show` | `Modules\DockScheduling\Http\Controllers\AppointmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `PUT` | `/api/v1/dock-scheduling/appointments/{id}` | `dock-scheduling.appointments.update` | `Modules\DockScheduling\Http\Controllers\AppointmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/appointments/{id}/booking-link` | `dock-scheduling.appointments.booking-link` | `Modules\DockScheduling\Http\Controllers\AppointmentController@bookingLink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/appointments/{id}/cancel` | `dock-scheduling.appointments.cancel` | `Modules\DockScheduling\Http\Controllers\AppointmentController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/appointments/{id}/reschedule` | `dock-scheduling.appointments.reschedule` | `Modules\DockScheduling\Http\Controllers\AppointmentController@reschedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/availability` | `dock-scheduling.availability` | `Modules\DockScheduling\Http\Controllers\DockController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/docks` | `dock-scheduling.docks.index` | `Modules\DockScheduling\Http\Controllers\DockController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/docks` | `dock-scheduling.docks.store` | `Modules\DockScheduling\Http\Controllers\DockController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/docks/{id}` | `dock-scheduling.docks.show` | `Modules\DockScheduling\Http\Controllers\DockController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `PUT` | `/api/v1/dock-scheduling/docks/{id}` | `dock-scheduling.docks.update` | `Modules\DockScheduling\Http\Controllers\DockController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `DELETE` | `/api/v1/dock-scheduling/docks/{id}` | `dock-scheduling.docks.destroy` | `Modules\DockScheduling\Http\Controllers\DockController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/dwell-records` | `dock-scheduling.dwell.index` | `Modules\DockScheduling\Http\Controllers\DwellController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/dwell-records/kpis` | `dock-scheduling.dwell.kpis` | `Modules\DockScheduling\Http\Controllers\DwellController@kpis` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/dwell-records/{appointmentId}/certificate` | `dock-scheduling.dwell.certificate` | `Modules\DockScheduling\Http\Controllers\DwellController@certificate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/lookups` | `dock-scheduling.lookups` | `Modules\DockScheduling\Http\Controllers\LookupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/purchase-orders/{id}/appointment` | `dock-scheduling.purchase-orders.appointment` | `Modules\DockScheduling\Http\Controllers\AppointmentController@fromPurchaseOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/settings` | `dock-scheduling.settings.show` | `Modules\DockScheduling\Http\Controllers\LookupController@showSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `PUT` | `/api/v1/dock-scheduling/settings` | `dock-scheduling.settings.update` | `Modules\DockScheduling\Http\Controllers\LookupController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/slot-estimate` | `dock-scheduling.slot-estimate` | `Modules\DockScheduling\Http\Controllers\DockController@estimate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/yard-display` | `dock-scheduling.yard.display` | `Modules\DockScheduling\Http\Controllers\YardController@display` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/dock-scheduling/yard/board` | `dock-scheduling.yard.board` | `Modules\DockScheduling\Http\Controllers\YardController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/yard/{appointmentId}/call-to-dock` | `dock-scheduling.yard.call-to-dock` | `Modules\DockScheduling\Http\Controllers\YardController@callToDock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/yard/{appointmentId}/complete-operations` | `dock-scheduling.yard.complete-operations` | `Modules\DockScheduling\Http\Controllers\YardController@completeOperations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/yard/{appointmentId}/force-majeure` | `dock-scheduling.yard.force-majeure` | `Modules\DockScheduling\Http\Controllers\YardController@forceMajeure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/yard/{appointmentId}/gate-exit` | `dock-scheduling.yard.gate-exit` | `Modules\DockScheduling\Http\Controllers\YardController@gateExit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `POST` | `/api/v1/dock-scheduling/yard/{appointmentId}/start-operations` | `dock-scheduling.yard.start-operations` | `Modules\DockScheduling\Http\Controllers\YardController@startOperations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling` |
| `GET|HEAD` | `/api/v1/public/dock-booking/{token}` | `dock-scheduling.public.booking.show` | `Modules\DockScheduling\Http\Controllers\PublicDockController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/public/dock-booking/{token}/confirm` | `dock-scheduling.public.booking.confirm` | `Modules\DockScheduling\Http\Controllers\PublicDockController@confirm` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/public/dock-booking/{token}/pass` | `dock-scheduling.public.booking.pass` | `Modules\DockScheduling\Http\Controllers\PublicDockController@pass` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/public/dock-kiosk/check-in` | `dock-scheduling.public.kiosk.check-in` | `Modules\DockScheduling\Http\Controllers\PublicDockController@checkIn` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/public/dock-kiosk/lookup` | `dock-scheduling.public.kiosk.lookup` | `Modules\DockScheduling\Http\Controllers\PublicDockController@lookup` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/public/dock-scheduling/dictionary` | `dock-scheduling.public.dictionary` | `Modules\DockScheduling\Http\Controllers\PublicDockController@dictionary` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/dock-scheduling/appointments`

- **Route Name**: `dock-scheduling.appointments.index`
- **Action**: `Modules\DockScheduling\Http\Controllers\AppointmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\AppointmentListRequest`
  - `authorize()`: `return Gate::allows('viewAny', DockAppointment::class);`
  - **Regole**:
    - `date_from`: `['nullable', 'date_format:Y-m-d']`
    - `date_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:date_from']`
    - `status`: `['nullable', Rule::in(AppointmentStatus::values())]`
    - `loading_dock_id`: `['nullable', 'uuid']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DockScheduling\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `booking_reference`: `$this->booking_reference`
  - `loading_dock_id`: `$this->loading_dock_id`
  - `dock`: `$this->dock === null ? null : ['id' => $this->dock->id, 'code' => $this->dock->code, 'name' => $this->dock->name]`
  - `warehouse_id`: `$this->warehouse_id`
  - `direction`: `$this->direction`
  - `appointment_date`: `$this->appointment_date?->toDateString()`
  - `scheduled_start_at`: `$this->scheduled_start_at?->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at?->toIso8601String()`
  - `calculated_duration_minutes`: `(int) $this->calculated_duration_minutes`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `reference_number`: `$this->reference_number`
  - `pallet_count`: `(int) $this->pallet_count`
  - `parcel_count`: `(int) $this->parcel_count`
  - `cargo_notes`: `$this->cargo_notes`
  - `requires_cold_chain`: `(bool) $this->requires_cold_chain`
  - `special_equipment_needed`: `array_values((array) ($this->special_equipment_needed ?? []))`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_company_name`: `$this->carrier_company_name`
  - `tractor_plate`: `$this->tractor_plate`
  - `trailer_plate`: `$this->trailer_plate`
  - `driver_name`: `$this->driver_name`
  - `driver_phone`: `$this->driver_phone`
  - `driver_email`: `$this->driver_email`
  - `driver_language`: `$this->driver_language`
  - `status`: `$this->status`
  - `token_expires_at`: `$this->token_expires_at?->toIso8601String()`
  - `qr_access_code`: `$this->qr_access_code`
  - `yard`: `$movement === null ? null : ['assigned_waiting_bay' => $movement->assigned_waiting_bay, 'assigned_dock_id' => $movement->assigned_dock_id, 'gate_check_in_at' => $movement->gate_check_in_at?->toIso8601String(), 'called_to_dock_at' => $movement->called_to_dock_at?->toIso8601String(), 'dock_arrived_at' => $movement->dock_arrived_at?->toIso8601String(), 'gate_exit_at' => $movement->gate_exit_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->appointments->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/appointments`

- **Route Name**: `dock-scheduling.appointments.store`
- **Action**: `Modules\DockScheduling\Http\Controllers\AppointmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\SaveAppointmentRequest`
  - `authorize()`: `return Gate::allows('operate', DockAppointment::class);`
  - **Regole**:
    - `loading_dock_id`: `['nullable', 'uuid', Rule::exists('loading_docks', 'id')->where('tenant_id', $tenantId)]`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `direction`: `['nullable', Rule::in(DockDirection::values())]`
    - `scheduled_start_at`: `['nullable', 'date']`
    - `reference_type`: `[$create && !$this->routeIs('dock-scheduling.purchase-orders.appointment') ? 'required' : 'sometimes', Rule::in(ReferenceType::values())]`
    - `reference_id`: `['nullable', 'uuid']`
    - `reference_number`: `['nullable', 'string', 'max:80']`
    - `pallet_count`: `[$create ? 'required' : 'sometimes', 'integer', 'min:0', 'max:100000']`
    - `parcel_count`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `cargo_notes`: `['nullable', 'string', 'max:2000']`
    - `requires_cold_chain`: `['nullable', 'boolean']`
    - `special_equipment_needed`: `['nullable', 'array']`
    - `special_equipment_needed.*`: `['string', Rule::in(DockEquipment::values()), 'distinct']`
    - `adr_items`: `['nullable', 'array', 'max:200']`
    - `adr_items.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `adr_items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `carrier_company_name`: `['nullable', 'string', 'max:160']`
    - `tractor_plate`: `['nullable', 'string', 'max:20']`
    - `trailer_plate`: `['nullable', 'string', 'max:20']`
    - `driver_name`: `['nullable', 'string', 'max:120']`
    - `driver_phone`: `['nullable', 'string', 'max:40']`
    - `driver_email`: `['nullable', 'email', 'max:160']`
    - `driver_language`: `['nullable', Rule::in(DriverLanguage::values())]`
    - `send_link`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->payload($created['appointment'], $created['booking_link']), $this->message('SAVED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->appointments->create()`, `$this->notifications->sendBookingLink()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($data['send_link']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/appointments/{id}`

- **Route Name**: `dock-scheduling.appointments.show`
- **Action**: `Modules\DockScheduling\Http\Controllers\AppointmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DockScheduling\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `booking_reference`: `$this->booking_reference`
  - `loading_dock_id`: `$this->loading_dock_id`
  - `dock`: `$this->dock === null ? null : ['id' => $this->dock->id, 'code' => $this->dock->code, 'name' => $this->dock->name]`
  - `warehouse_id`: `$this->warehouse_id`
  - `direction`: `$this->direction`
  - `appointment_date`: `$this->appointment_date?->toDateString()`
  - `scheduled_start_at`: `$this->scheduled_start_at?->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at?->toIso8601String()`
  - `calculated_duration_minutes`: `(int) $this->calculated_duration_minutes`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `reference_number`: `$this->reference_number`
  - `pallet_count`: `(int) $this->pallet_count`
  - `parcel_count`: `(int) $this->parcel_count`
  - `cargo_notes`: `$this->cargo_notes`
  - `requires_cold_chain`: `(bool) $this->requires_cold_chain`
  - `special_equipment_needed`: `array_values((array) ($this->special_equipment_needed ?? []))`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_company_name`: `$this->carrier_company_name`
  - `tractor_plate`: `$this->tractor_plate`
  - `trailer_plate`: `$this->trailer_plate`
  - `driver_name`: `$this->driver_name`
  - `driver_phone`: `$this->driver_phone`
  - `driver_email`: `$this->driver_email`
  - `driver_language`: `$this->driver_language`
  - `status`: `$this->status`
  - `token_expires_at`: `$this->token_expires_at?->toIso8601String()`
  - `qr_access_code`: `$this->qr_access_code`
  - `yard`: `$movement === null ? null : ['assigned_waiting_bay' => $movement->assigned_waiting_bay, 'assigned_dock_id' => $movement->assigned_dock_id, 'gate_check_in_at' => $movement->gate_check_in_at?->toIso8601String(), 'called_to_dock_at' => $movement->called_to_dock_at?->toIso8601String(), 'dock_arrived_at' => $movement->dock_arrived_at?->toIso8601String(), 'gate_exit_at' => $movement->gate_exit_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->appointments->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dock-scheduling/appointments/{id}`

- **Route Name**: `dock-scheduling.appointments.update`
- **Action**: `Modules\DockScheduling\Http\Controllers\AppointmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\SaveAppointmentRequest`
  - `authorize()`: `return Gate::allows('operate', DockAppointment::class);`
  - **Regole**:
    - `loading_dock_id`: `['nullable', 'uuid', Rule::exists('loading_docks', 'id')->where('tenant_id', $tenantId)]`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `direction`: `['nullable', Rule::in(DockDirection::values())]`
    - `scheduled_start_at`: `['nullable', 'date']`
    - `reference_type`: `[$create && !$this->routeIs('dock-scheduling.purchase-orders.appointment') ? 'required' : 'sometimes', Rule::in(ReferenceType::values())]`
    - `reference_id`: `['nullable', 'uuid']`
    - `reference_number`: `['nullable', 'string', 'max:80']`
    - `pallet_count`: `[$create ? 'required' : 'sometimes', 'integer', 'min:0', 'max:100000']`
    - `parcel_count`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `cargo_notes`: `['nullable', 'string', 'max:2000']`
    - `requires_cold_chain`: `['nullable', 'boolean']`
    - `special_equipment_needed`: `['nullable', 'array']`
    - `special_equipment_needed.*`: `['string', Rule::in(DockEquipment::values()), 'distinct']`
    - `adr_items`: `['nullable', 'array', 'max:200']`
    - `adr_items.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `adr_items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `carrier_company_name`: `['nullable', 'string', 'max:160']`
    - `tractor_plate`: `['nullable', 'string', 'max:20']`
    - `trailer_plate`: `['nullable', 'string', 'max:20']`
    - `driver_name`: `['nullable', 'string', 'max:120']`
    - `driver_phone`: `['nullable', 'string', 'max:40']`
    - `driver_email`: `['nullable', 'email', 'max:160']`
    - `driver_language`: `['nullable', Rule::in(DriverLanguage::values())]`
    - `send_link`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DockScheduling\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `booking_reference`: `$this->booking_reference`
  - `loading_dock_id`: `$this->loading_dock_id`
  - `dock`: `$this->dock === null ? null : ['id' => $this->dock->id, 'code' => $this->dock->code, 'name' => $this->dock->name]`
  - `warehouse_id`: `$this->warehouse_id`
  - `direction`: `$this->direction`
  - `appointment_date`: `$this->appointment_date?->toDateString()`
  - `scheduled_start_at`: `$this->scheduled_start_at?->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at?->toIso8601String()`
  - `calculated_duration_minutes`: `(int) $this->calculated_duration_minutes`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `reference_number`: `$this->reference_number`
  - `pallet_count`: `(int) $this->pallet_count`
  - `parcel_count`: `(int) $this->parcel_count`
  - `cargo_notes`: `$this->cargo_notes`
  - `requires_cold_chain`: `(bool) $this->requires_cold_chain`
  - `special_equipment_needed`: `array_values((array) ($this->special_equipment_needed ?? []))`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_company_name`: `$this->carrier_company_name`
  - `tractor_plate`: `$this->tractor_plate`
  - `trailer_plate`: `$this->trailer_plate`
  - `driver_name`: `$this->driver_name`
  - `driver_phone`: `$this->driver_phone`
  - `driver_email`: `$this->driver_email`
  - `driver_language`: `$this->driver_language`
  - `status`: `$this->status`
  - `token_expires_at`: `$this->token_expires_at?->toIso8601String()`
  - `qr_access_code`: `$this->qr_access_code`
  - `yard`: `$movement === null ? null : ['assigned_waiting_bay' => $movement->assigned_waiting_bay, 'assigned_dock_id' => $movement->assigned_dock_id, 'gate_check_in_at' => $movement->gate_check_in_at?->toIso8601String(), 'called_to_dock_at' => $movement->called_to_dock_at?->toIso8601String(), 'dock_arrived_at' => $movement->dock_arrived_at?->toIso8601String(), 'gate_exit_at' => $movement->gate_exit_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->appointments->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/appointments/{id}/booking-link`

- **Route Name**: `dock-scheduling.appointments.booking-link`
- **Action**: `Modules\DockScheduling\Http\Controllers\AppointmentController@bookingLink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `send`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($link, $this->message('LINK_CREATED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->appointments->regenerateLink()`, `$this->notifications->sendBookingLink()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('send'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/appointments/{id}/cancel`

- **Route Name**: `dock-scheduling.appointments.cancel`
- **Action**: `Modules\DockScheduling\Http\Controllers\AppointmentController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\CancelAppointmentRequest`
  - `authorize()`: `return Gate::allows('operate', DockAppointment::class);`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DockScheduling\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `booking_reference`: `$this->booking_reference`
  - `loading_dock_id`: `$this->loading_dock_id`
  - `dock`: `$this->dock === null ? null : ['id' => $this->dock->id, 'code' => $this->dock->code, 'name' => $this->dock->name]`
  - `warehouse_id`: `$this->warehouse_id`
  - `direction`: `$this->direction`
  - `appointment_date`: `$this->appointment_date?->toDateString()`
  - `scheduled_start_at`: `$this->scheduled_start_at?->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at?->toIso8601String()`
  - `calculated_duration_minutes`: `(int) $this->calculated_duration_minutes`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `reference_number`: `$this->reference_number`
  - `pallet_count`: `(int) $this->pallet_count`
  - `parcel_count`: `(int) $this->parcel_count`
  - `cargo_notes`: `$this->cargo_notes`
  - `requires_cold_chain`: `(bool) $this->requires_cold_chain`
  - `special_equipment_needed`: `array_values((array) ($this->special_equipment_needed ?? []))`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_company_name`: `$this->carrier_company_name`
  - `tractor_plate`: `$this->tractor_plate`
  - `trailer_plate`: `$this->trailer_plate`
  - `driver_name`: `$this->driver_name`
  - `driver_phone`: `$this->driver_phone`
  - `driver_email`: `$this->driver_email`
  - `driver_language`: `$this->driver_language`
  - `status`: `$this->status`
  - `token_expires_at`: `$this->token_expires_at?->toIso8601String()`
  - `qr_access_code`: `$this->qr_access_code`
  - `yard`: `$movement === null ? null : ['assigned_waiting_bay' => $movement->assigned_waiting_bay, 'assigned_dock_id' => $movement->assigned_dock_id, 'gate_check_in_at' => $movement->gate_check_in_at?->toIso8601String(), 'called_to_dock_at' => $movement->called_to_dock_at?->toIso8601String(), 'dock_arrived_at' => $movement->dock_arrived_at?->toIso8601String(), 'gate_exit_at' => $movement->gate_exit_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->appointments->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/appointments/{id}/reschedule`

- **Route Name**: `dock-scheduling.appointments.reschedule`
- **Action**: `Modules\DockScheduling\Http\Controllers\AppointmentController@reschedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\RescheduleAppointmentRequest`
  - `authorize()`: `return Gate::allows('operate', DockAppointment::class);`
  - **Regole**:
    - `loading_dock_id`: `['nullable', 'uuid', Rule::exists('loading_docks', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())]`
    - `scheduled_start_at`: `['required', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DockScheduling\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `booking_reference`: `$this->booking_reference`
  - `loading_dock_id`: `$this->loading_dock_id`
  - `dock`: `$this->dock === null ? null : ['id' => $this->dock->id, 'code' => $this->dock->code, 'name' => $this->dock->name]`
  - `warehouse_id`: `$this->warehouse_id`
  - `direction`: `$this->direction`
  - `appointment_date`: `$this->appointment_date?->toDateString()`
  - `scheduled_start_at`: `$this->scheduled_start_at?->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at?->toIso8601String()`
  - `calculated_duration_minutes`: `(int) $this->calculated_duration_minutes`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `reference_number`: `$this->reference_number`
  - `pallet_count`: `(int) $this->pallet_count`
  - `parcel_count`: `(int) $this->parcel_count`
  - `cargo_notes`: `$this->cargo_notes`
  - `requires_cold_chain`: `(bool) $this->requires_cold_chain`
  - `special_equipment_needed`: `array_values((array) ($this->special_equipment_needed ?? []))`
  - `adr_items`: `(array) ($this->adr_items ?? [])`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `carrier_company_name`: `$this->carrier_company_name`
  - `tractor_plate`: `$this->tractor_plate`
  - `trailer_plate`: `$this->trailer_plate`
  - `driver_name`: `$this->driver_name`
  - `driver_phone`: `$this->driver_phone`
  - `driver_email`: `$this->driver_email`
  - `driver_language`: `$this->driver_language`
  - `status`: `$this->status`
  - `token_expires_at`: `$this->token_expires_at?->toIso8601String()`
  - `qr_access_code`: `$this->qr_access_code`
  - `yard`: `$movement === null ? null : ['assigned_waiting_bay' => $movement->assigned_waiting_bay, 'assigned_dock_id' => $movement->assigned_dock_id, 'gate_check_in_at' => $movement->gate_check_in_at?->toIso8601String(), 'called_to_dock_at' => $movement->called_to_dock_at?->toIso8601String(), 'dock_arrived_at' => $movement->dock_arrived_at?->toIso8601String(), 'gate_exit_at' => $movement->gate_exit_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->appointments->reschedule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/availability`

- **Route Name**: `dock-scheduling.availability`
- **Action**: `Modules\DockScheduling\Http\Controllers\DockController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\AvailabilityRequest`
  - `authorize()`: `return Gate::allows('viewAny', LoadingDock::class);`
  - **Regole**:
    - `date`: `['required', 'date_format:Y-m-d']`
    - `loading_dock_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `pallet_count`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `parcel_count`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `requires_cold_chain`: `['nullable', 'boolean']`
    - `equipment`: `['nullable', 'array']`
    - `equipment.*`: `['string', Rule::in(DockEquipment::values())]`
    - `exclude_appointment_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->availability->matrix($request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->availability->matrix()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/docks`

- **Route Name**: `dock-scheduling.docks.index`
- **Action**: `Modules\DockScheduling\Http\Controllers\DockController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\DockListRequest`
  - `authorize()`: `return Gate::allows('viewAny', LoadingDock::class);`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DockScheduling\Http\Resources\LoadingDockResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_name`: `$this->warehouse?->name`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `dock_type`: `$this->dock_type`
  - `hourly_capacity_pallets`: `(int) $this->hourly_capacity_pallets`
  - `max_vehicle_length_m`: `$this->max_vehicle_length_m`
  - `required_equipment`: `array_values((array) ($this->required_equipment ?? []))`
  - `operating_hours`: `$this->operating_hours ?? config('dock_scheduling.default_operating_hours')`
  - `slot_calculation_rules`: `array_replace((array) config('dock_scheduling.default_slot_rules'), (array) ($this->slot_calculation_rules ?? []))`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->docks->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/docks`

- **Route Name**: `dock-scheduling.docks.store`
- **Action**: `Modules\DockScheduling\Http\Controllers\DockController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\SaveDockRequest`
  - `authorize()`: `return Gate::allows('manage', LoadingDock::class);`
  - **Regole**:
    - `warehouse_id`: `[$required, 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())]`
    - `code`: `[$required, 'string', 'max:30']`
    - `name`: `[$required, 'string', 'max:120']`
    - `dock_type`: `[$required, Rule::in(DockType::values())]`
    - `hourly_capacity_pallets`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `max_vehicle_length_m`: `['nullable', 'numeric', 'min:1', 'max:40']`
    - `required_equipment`: `['sometimes', 'array']`
    - `required_equipment.*`: `['string', Rule::in(DockEquipment::values()), 'distinct']`
    - `operating_hours`: `['sometimes', 'array']`
    - `operating_hours.weekly`: `['required_with:operating_hours', 'array']`
    - `operating_hours.weekly.*`: `$weekday`
    - `operating_hours.weekly.*.open`: `['required_with:operating_hours.weekly.*', 'date_format:H:i']`
    - `operating_hours.weekly.*.close`: `['required_with:operating_hours.weekly.*', 'date_format:H:i']`
    - `operating_hours.weekly.*.breaks`: `['nullable', 'array', 'max:6']`
    - `operating_hours.weekly.*.breaks.*.start`: `['required', 'date_format:H:i']`
    - `operating_hours.weekly.*.breaks.*.end`: `['required', 'date_format:H:i']`
    - `operating_hours.buffer_minutes`: `['nullable', 'integer', 'min:0', 'max:120']`
    - `slot_calculation_rules`: `['sometimes', 'array']`
    - `slot_calculation_rules.base_minutes`: `['nullable', 'numeric', 'min:0', 'max:600']`
    - `slot_calculation_rules.minutes_per_pallet`: `['nullable', 'numeric', 'min:0', 'max:60']`
    - `slot_calculation_rules.minutes_per_parcel`: `['nullable', 'numeric', 'min:0', 'max:60']`
    - `slot_calculation_rules.min_slot_minutes`: `['nullable', 'integer', 'min:5', 'max:600']`
    - `slot_calculation_rules.max_slot_minutes`: `['nullable', 'integer', 'min:5', 'max:1440']`
    - `slot_calculation_rules.grid_minutes`: `['nullable', 'integer', Rule::in([5, 10, 15, 20, 30, 60])]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\DockScheduling\Http\Resources\LoadingDockResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_name`: `$this->warehouse?->name`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `dock_type`: `$this->dock_type`
  - `hourly_capacity_pallets`: `(int) $this->hourly_capacity_pallets`
  - `max_vehicle_length_m`: `$this->max_vehicle_length_m`
  - `required_equipment`: `array_values((array) ($this->required_equipment ?? []))`
  - `operating_hours`: `$this->operating_hours ?? config('dock_scheduling.default_operating_hours')`
  - `slot_calculation_rules`: `array_replace((array) config('dock_scheduling.default_slot_rules'), (array) ($this->slot_calculation_rules ?? []))`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->docks->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/docks/{id}`

- **Route Name**: `dock-scheduling.docks.show`
- **Action**: `Modules\DockScheduling\Http\Controllers\DockController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DockScheduling\Http\Resources\LoadingDockResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_name`: `$this->warehouse?->name`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `dock_type`: `$this->dock_type`
  - `hourly_capacity_pallets`: `(int) $this->hourly_capacity_pallets`
  - `max_vehicle_length_m`: `$this->max_vehicle_length_m`
  - `required_equipment`: `array_values((array) ($this->required_equipment ?? []))`
  - `operating_hours`: `$this->operating_hours ?? config('dock_scheduling.default_operating_hours')`
  - `slot_calculation_rules`: `array_replace((array) config('dock_scheduling.default_slot_rules'), (array) ($this->slot_calculation_rules ?? []))`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->docks->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dock-scheduling/docks/{id}`

- **Route Name**: `dock-scheduling.docks.update`
- **Action**: `Modules\DockScheduling\Http\Controllers\DockController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\SaveDockRequest`
  - `authorize()`: `return Gate::allows('manage', LoadingDock::class);`
  - **Regole**:
    - `warehouse_id`: `[$required, 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())]`
    - `code`: `[$required, 'string', 'max:30']`
    - `name`: `[$required, 'string', 'max:120']`
    - `dock_type`: `[$required, Rule::in(DockType::values())]`
    - `hourly_capacity_pallets`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `max_vehicle_length_m`: `['nullable', 'numeric', 'min:1', 'max:40']`
    - `required_equipment`: `['sometimes', 'array']`
    - `required_equipment.*`: `['string', Rule::in(DockEquipment::values()), 'distinct']`
    - `operating_hours`: `['sometimes', 'array']`
    - `operating_hours.weekly`: `['required_with:operating_hours', 'array']`
    - `operating_hours.weekly.*`: `$weekday`
    - `operating_hours.weekly.*.open`: `['required_with:operating_hours.weekly.*', 'date_format:H:i']`
    - `operating_hours.weekly.*.close`: `['required_with:operating_hours.weekly.*', 'date_format:H:i']`
    - `operating_hours.weekly.*.breaks`: `['nullable', 'array', 'max:6']`
    - `operating_hours.weekly.*.breaks.*.start`: `['required', 'date_format:H:i']`
    - `operating_hours.weekly.*.breaks.*.end`: `['required', 'date_format:H:i']`
    - `operating_hours.buffer_minutes`: `['nullable', 'integer', 'min:0', 'max:120']`
    - `slot_calculation_rules`: `['sometimes', 'array']`
    - `slot_calculation_rules.base_minutes`: `['nullable', 'numeric', 'min:0', 'max:600']`
    - `slot_calculation_rules.minutes_per_pallet`: `['nullable', 'numeric', 'min:0', 'max:60']`
    - `slot_calculation_rules.minutes_per_parcel`: `['nullable', 'numeric', 'min:0', 'max:60']`
    - `slot_calculation_rules.min_slot_minutes`: `['nullable', 'integer', 'min:5', 'max:600']`
    - `slot_calculation_rules.max_slot_minutes`: `['nullable', 'integer', 'min:5', 'max:1440']`
    - `slot_calculation_rules.grid_minutes`: `['nullable', 'integer', Rule::in([5, 10, 15, 20, 30, 60])]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DockScheduling\Http\Resources\LoadingDockResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_name`: `$this->warehouse?->name`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `dock_type`: `$this->dock_type`
  - `hourly_capacity_pallets`: `(int) $this->hourly_capacity_pallets`
  - `max_vehicle_length_m`: `$this->max_vehicle_length_m`
  - `required_equipment`: `array_values((array) ($this->required_equipment ?? []))`
  - `operating_hours`: `$this->operating_hours ?? config('dock_scheduling.default_operating_hours')`
  - `slot_calculation_rules`: `array_replace((array) config('dock_scheduling.default_slot_rules'), (array) ($this->slot_calculation_rules ?? []))`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->docks->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dock-scheduling/docks/{id}`

- **Route Name**: `dock-scheduling.docks.destroy`
- **Action**: `Modules\DockScheduling\Http\Controllers\DockController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('DELETED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->docks->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/dwell-records`

- **Route Name**: `dock-scheduling.dwell.index`
- **Action**: `Modules\DockScheduling\Http\Controllers\DwellController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\DwellFilterRequest`
  - `authorize()`: `return Gate::allows('viewAny', DockAppointment::class);`
  - **Regole**:
    - `date_from`: `['nullable', 'date_format:Y-m-d']`
    - `date_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:date_from']`
    - `carrier`: `['nullable', 'string', 'max:160']`
    - `liability`: `['nullable', Rule::in(LiabilityClassification::values())]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($records, 'OK', 200, ['page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->paginate()`, `$this->reports->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/dwell-records/kpis`

- **Route Name**: `dock-scheduling.dwell.kpis`
- **Action**: `Modules\DockScheduling\Http\Controllers\DwellController@kpis`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\DwellFilterRequest`
  - `authorize()`: `return Gate::allows('viewAny', DockAppointment::class);`
  - **Regole**:
    - `date_from`: `['nullable', 'date_format:Y-m-d']`
    - `date_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:date_from']`
    - `carrier`: `['nullable', 'string', 'max:160']`
    - `liability`: `['nullable', Rule::in(LiabilityClassification::values())]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->reports->kpis($request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->kpis()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/dwell-records/{appointmentId}/certificate`

- **Route Name**: `dock-scheduling.dwell.certificate`
- **Action**: `Modules\DockScheduling\Http\Controllers\DwellController@certificate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `appointmentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->reports->certificate(DockAppointment::query()->findOrFail($appointmentId)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->certificate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/lookups`

- **Route Name**: `dock-scheduling.lookups`
- **Action**: `Modules\DockScheduling\Http\Controllers\LookupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['dock_types' => DockType::values(), 'equipment' => DockEquipment::values(), 'directions' => DockDirection::values(), 'statuses' => AppointmentStatus::values(), 'reference_types' => ReferenceType::values(), 'languages' => DriverLanguage::values(), 'liabilities' => LiabilityClassification::values(), 'milestones' => DwellMilestone::values(), 'warehouses' => $this->docks->warehouses(), 'grace_period_minutes' => $this->settings->gracePeriodMinutes(), 'thresholds' => $this->yard->thresholds()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->docks->warehouses()`, `$this->settings->gracePeriodMinutes()`, `$this->yard->thresholds()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/purchase-orders/{id}/appointment`

- **Route Name**: `dock-scheduling.purchase-orders.appointment`
- **Action**: `Modules\DockScheduling\Http\Controllers\AppointmentController@fromPurchaseOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\SaveAppointmentRequest`
  - `authorize()`: `return Gate::allows('operate', DockAppointment::class);`
  - **Regole**:
    - `loading_dock_id`: `['nullable', 'uuid', Rule::exists('loading_docks', 'id')->where('tenant_id', $tenantId)]`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `direction`: `['nullable', Rule::in(DockDirection::values())]`
    - `scheduled_start_at`: `['nullable', 'date']`
    - `reference_type`: `[$create && !$this->routeIs('dock-scheduling.purchase-orders.appointment') ? 'required' : 'sometimes', Rule::in(ReferenceType::values())]`
    - `reference_id`: `['nullable', 'uuid']`
    - `reference_number`: `['nullable', 'string', 'max:80']`
    - `pallet_count`: `[$create ? 'required' : 'sometimes', 'integer', 'min:0', 'max:100000']`
    - `parcel_count`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `cargo_notes`: `['nullable', 'string', 'max:2000']`
    - `requires_cold_chain`: `['nullable', 'boolean']`
    - `special_equipment_needed`: `['nullable', 'array']`
    - `special_equipment_needed.*`: `['string', Rule::in(DockEquipment::values()), 'distinct']`
    - `adr_items`: `['nullable', 'array', 'max:200']`
    - `adr_items.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `adr_items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `carrier_company_name`: `['nullable', 'string', 'max:160']`
    - `tractor_plate`: `['nullable', 'string', 'max:20']`
    - `trailer_plate`: `['nullable', 'string', 'max:20']`
    - `driver_name`: `['nullable', 'string', 'max:120']`
    - `driver_phone`: `['nullable', 'string', 'max:40']`
    - `driver_email`: `['nullable', 'email', 'max:160']`
    - `driver_language`: `['nullable', Rule::in(DriverLanguage::values())]`
    - `send_link`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse($this->payload($created['appointment'], $created['booking_link']), $this->message('SAVED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->appointments->createFromPurchaseOrder()`, `$this->notifications->sendBookingLink()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($data['send_link']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/settings`

- **Route Name**: `dock-scheduling.settings.show`
- **Action**: `Modules\DockScheduling\Http\Controllers\LookupController@showSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->settings->current())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->current()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dock-scheduling/settings`

- **Route Name**: `dock-scheduling.settings.update`
- **Action**: `Modules\DockScheduling\Http\Controllers\LookupController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\SaveSettingsRequest`
  - `authorize()`: `return Gate::allows('manage', DockSchedulingSetting::class);`
  - **Regole**:
    - `grace_period_minutes`: `['sometimes', 'integer', 'min:30', 'max:480']`
    - `late_arrival_tolerance_minutes`: `['sometimes', 'integer', 'min:0', 'max:240']`
    - `booking_link_ttl_hours`: `['sometimes', 'integer', 'min:1', 'max:720']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->settings->update($request->validated(), $this->userId($request)), $this->message('SAVED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/slot-estimate`

- **Route Name**: `dock-scheduling.slot-estimate`
- **Action**: `Modules\DockScheduling\Http\Controllers\DockController@estimate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\SlotEstimateRequest`
  - `authorize()`: `return Gate::allows('viewAny', LoadingDock::class);`
  - **Regole**:
    - `loading_dock_id`: `['nullable', 'uuid']`
    - `pallet_count`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `parcel_count`: `['nullable', 'integer', 'min:0', 'max:1000000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->availability->estimate($dock, (int) ($data['pallet_count'] ?? 0), (int) ($data['parcel_count'] ?? 0)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->docks->find()`, `$this->availability->estimate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/yard-display`

- **Route Name**: `dock-scheduling.yard.display`
- **Action**: `Modules\DockScheduling\Http\Controllers\YardController@display`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->yard->display())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->yard->display()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dock-scheduling/yard/board`

- **Route Name**: `dock-scheduling.yard.board`
- **Action**: `Modules\DockScheduling\Http\Controllers\YardController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->yard->board())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->yard->board()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/yard/{appointmentId}/call-to-dock`

- **Route Name**: `dock-scheduling.yard.call-to-dock`
- **Action**: `Modules\DockScheduling\Http\Controllers\YardController@callToDock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `appointmentId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\CallToDockRequest`
  - `authorize()`: `return Gate::allows('operate', DockAppointment::class);`
  - **Regole**:
    - `dock_id`: `['nullable', 'uuid', Rule::exists('loading_docks', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())]`
    - `channels`: `['nullable', 'array', 'max:3']`
    - `channels.*`: `['string', Rule::in(['sms', 'whatsapp', 'display'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($card, $this->message('CALLED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->yard->callToDock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/yard/{appointmentId}/complete-operations`

- **Route Name**: `dock-scheduling.yard.complete-operations`
- **Action**: `Modules\DockScheduling\Http\Controllers\YardController@completeOperations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `appointmentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->yard->completeOperations(DockAppointment::query()->findOrFail($appointmentId), $this->userId($request)), $this->message('OPERATIONS_COMPLETED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->yard->completeOperations()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/yard/{appointmentId}/force-majeure`

- **Route Name**: `dock-scheduling.yard.force-majeure`
- **Action**: `Modules\DockScheduling\Http\Controllers\YardController@forceMajeure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `appointmentId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\ForceMajeureRequest`
  - `authorize()`: `return Gate::allows('operate', DockAppointment::class);`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->yard->card($this->yard->reload($appointment)), $this->message('SAVED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ledger->markForceMajeure()`, `$this->yard->card()`, `$this->yard->reload()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/yard/{appointmentId}/gate-exit`

- **Route Name**: `dock-scheduling.yard.gate-exit`
- **Action**: `Modules\DockScheduling\Http\Controllers\YardController@gateExit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `appointmentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->yard->gateExit(DockAppointment::query()->findOrFail($appointmentId), $this->userId($request)), $this->message('GATE_EXIT'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->yard->gateExit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dock-scheduling/yard/{appointmentId}/start-operations`

- **Route Name**: `dock-scheduling.yard.start-operations`
- **Action**: `Modules\DockScheduling\Http\Controllers\YardController@startOperations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dock_scheduling`

#### Parametri di Route e Query String
- **Route Params**: `appointmentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->yard->startOperations(DockAppointment::query()->findOrFail($appointmentId), $this->userId($request)), $this->message('OPERATIONS_STARTED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->yard->startOperations()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/dock-booking/{token}`

- **Route Name**: `dock-scheduling.public.booking.show`
- **Action**: `Modules\DockScheduling\Http\Controllers\PublicDockController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\PublicBookingPageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', Rule::in(DriverLanguage::values())]`
    - `date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($this->resolver->withToken($token, fn(DockAppointment $appointment): array => $this->bookings->page($appointment, $data['date'] ?? null)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolver->withToken()`, `$this->bookings->page()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/dock-booking/{token}/confirm`

- **Route Name**: `dock-scheduling.public.booking.confirm`
- **Action**: `Modules\DockScheduling\Http\Controllers\PublicDockController@confirm`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\ConfirmBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `slot_start`: `['required', 'date']`
    - `dock_id`: `['nullable', 'uuid']`
    - `tractor_plate`: `['required', 'string', 'max:20']`
    - `trailer_plate`: `['nullable', 'string', 'max:20']`
    - `driver_name`: `['required', 'string', 'max:120']`
    - `driver_phone`: `['required', 'string', 'max:40']`
    - `driver_email`: `['nullable', 'email', 'max:160']`
    - `driver_language`: `['required', Rule::in(DriverLanguage::values())]`
    - `carrier_company_name`: `['nullable', 'string', 'max:160']`
    - `locale`: `['nullable', Rule::in(DriverLanguage::values())]`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($pass, $this->dictionary->message($data['locale'] ?? $data['driver_language'], 'BOOKING_CONFIRMED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolver->withToken()`, `$this->bookings->confirm()`, `$this->dictionary->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/dock-booking/{token}/pass`

- **Route Name**: `dock-scheduling.public.booking.pass`
- **Action**: `Modules\DockScheduling\Http\Controllers\PublicDockController@pass`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($this->resolver->withToken($token, fn(DockAppointment $appointment): array => $this->bookings->pass($appointment)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolver->withToken()`, `$this->bookings->pass()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/dock-kiosk/check-in`

- **Route Name**: `dock-scheduling.public.kiosk.check-in`
- **Action**: `Modules\DockScheduling\Http\Controllers\PublicDockController@checkIn`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\KioskCheckInRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `qr_code`: `['nullable', 'string', 'max:80', 'required_without:reference']`
    - `reference`: `['nullable', 'string', 'max:20', 'required_without:qr_code']`
    - `plate`: `['nullable', 'string', 'max:20', 'required_with:reference']`
    - `locale`: `['required', Rule::in(DriverLanguage::values())]`
    - `safety_rules_version`: `['required', 'string', 'max:40']`
    - `signature_data`: `['required', 'string', 'max:400000']`
    - `ppe`: `['required', 'array']`
    - `ppe.hi_vis_vest`: `['required', 'boolean']`
    - `ppe.safety_shoes`: `['required', 'boolean']`
    - `ppe.helmet`: `['required', 'boolean']`
    - `kiosk_id`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse($result, (string) $result['message'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->kiosk->checkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/dock-kiosk/lookup`

- **Route Name**: `dock-scheduling.public.kiosk.lookup`
- **Action**: `Modules\DockScheduling\Http\Controllers\PublicDockController@lookup`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\KioskLookupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `qr_code`: `['nullable', 'string', 'max:80', 'required_without:reference']`
    - `reference`: `['nullable', 'string', 'max:20', 'required_without:qr_code']`
    - `plate`: `['nullable', 'string', 'max:20', 'required_with:reference']`
    - `locale`: `['nullable', Rule::in(DriverLanguage::values())]`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse($this->kiosk->lookup($request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->kiosk->lookup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/dock-scheduling/dictionary`

- **Route Name**: `dock-scheduling.public.dictionary`
- **Action**: `Modules\DockScheduling\Http\Controllers\PublicDockController@dictionary`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DockScheduling\Http\Requests\PublicDictionaryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', Rule::in(DriverLanguage::values())]`
    - `scope`: `['nullable', Rule::in(['portal', 'kiosk'])]`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(['locale' => $locale, 'scope' => $scope, 'version' => (string) config('dock_scheduling.safety_rules_version'), 'texts' => $this->dictionary->scope($locale, $scope)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dictionary->language()`, `$this->dictionary->scope()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

