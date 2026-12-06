# Modulo: WORKSHOP

Totale endpoint: **62**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/automotive/vehicles` | `api.v1.automotive.vehicles.store` | `Modules\Workshop\Http\Controllers\CustomerVehicleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `GET|HEAD` | `/api/v1/automotive/vehicles/{id}` | `api.v1.automotive.vehicles.show` | `Modules\Workshop\Http\Controllers\CustomerVehicleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `PUT` | `/api/v1/automotive/vehicles/{id}` | `api.v1.automotive.vehicles.update` | `Modules\Workshop\Http\Controllers\CustomerVehicleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `PATCH` | `/api/v1/automotive/vehicles/{id}` | `api.v1.automotive.vehicles.patch` | `Modules\Workshop\Http\Controllers\CustomerVehicleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `DELETE` | `/api/v1/automotive/vehicles/{id}` | `api.v1.automotive.vehicles.destroy` | `Modules\Workshop\Http\Controllers\CustomerVehicleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `GET|HEAD` | `/api/v1/workshop/bays` | `api.v1.workshop.bays.index` | `Modules\Workshop\Http\Controllers\SchedulingController@bays` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/bays` | `api.v1.workshop.bays.store` | `Modules\Workshop\Http\Controllers\SchedulingController@storeBay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `PUT` | `/api/v1/workshop/bays/{id}` | `api.v1.workshop.bays.update` | `Modules\Workshop\Http\Controllers\SchedulingController@updateBay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/estimates` | `api.v1.workshop.estimates.index` | `Modules\Workshop\Http\Controllers\EstimateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/estimates` | `api.v1.workshop.estimates.store` | `Modules\Workshop\Http\Controllers\EstimateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/estimates/{id}` | `api.v1.workshop.estimates.show` | `Modules\Workshop\Http\Controllers\EstimateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `PUT` | `/api/v1/workshop/estimates/{id}` | `api.v1.workshop.estimates.update` | `Modules\Workshop\Http\Controllers\EstimateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `DELETE` | `/api/v1/workshop/estimates/{id}` | `api.v1.workshop.estimates.destroy` | `Modules\Workshop\Http\Controllers\EstimateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/estimates/{id}/approve` | `api.v1.workshop.estimates.approve` | `Modules\Workshop\Http\Controllers\EstimateController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/estimates/{id}/convert` | `api.v1.workshop.estimates.convert` | `Modules\Workshop\Http\Controllers\EstimateController@convert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/estimates/{id}/lines` | `api.v1.workshop.estimates.lines.store` | `Modules\Workshop\Http\Controllers\EstimateController@storeLine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `DELETE` | `/api/v1/workshop/estimates/{id}/lines/{lineId}` | `api.v1.workshop.estimates.lines.destroy` | `Modules\Workshop\Http\Controllers\EstimateController@destroyLine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/estimates/{id}/reject` | `api.v1.workshop.estimates.reject` | `Modules\Workshop\Http\Controllers\EstimateController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/estimates/{id}/send` | `api.v1.workshop.estimates.send` | `Modules\Workshop\Http\Controllers\EstimateController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/folders` | `api.v1.workshop.folders.index` | `Modules\Workshop\Http\Controllers\FolderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/folders` | `api.v1.workshop.folders.store` | `Modules\Workshop\Http\Controllers\FolderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/folders/{id}` | `api.v1.workshop.folders.show` | `Modules\Workshop\Http\Controllers\FolderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `PUT` | `/api/v1/workshop/folders/{id}` | `api.v1.workshop.folders.update` | `Modules\Workshop\Http\Controllers\FolderController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/folders/{id}/delivery-note` | `api.v1.workshop.folders.delivery-note` | `Modules\Workshop\Http\Controllers\FolderController@deliveryNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/folders/{id}/invoice` | `api.v1.workshop.folders.invoice` | `Modules\Workshop\Http\Controllers\FolderController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/folders/{id}/lines` | `api.v1.workshop.folders.lines.store` | `Modules\Workshop\Http\Controllers\FolderController@storeLine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `DELETE` | `/api/v1/workshop/folders/{id}/lines/{lineId}` | `api.v1.workshop.folders.lines.destroy` | `Modules\Workshop\Http\Controllers\FolderController@destroyLine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/folders/{id}/parts` | `api.v1.workshop.folders.parts.index` | `Modules\Workshop\Http\Controllers\PartConsumptionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/folders/{id}/parts` | `api.v1.workshop.folders.parts.reserve` | `Modules\Workshop\Http\Controllers\PartConsumptionController@reserve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/folders/{id}/quote` | `api.v1.workshop.folders.quote` | `Modules\Workshop\Http\Controllers\FolderController@quote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/folders/{id}/status` | `api.v1.workshop.folders.status` | `Modules\Workshop\Http\Controllers\FolderController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/folders/{id}/time-entries` | `api.v1.workshop.folders.time.index` | `Modules\Workshop\Http\Controllers\LabourTimeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/folders/{id}/time-entries` | `api.v1.workshop.folders.time.store` | `Modules\Workshop\Http\Controllers\LabourTimeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/folders/{id}/time-entries/bill` | `api.v1.workshop.folders.time.bill` | `Modules\Workshop\Http\Controllers\LabourTimeController@bill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/folders/{id}/time-entries/start` | `api.v1.workshop.folders.time.start` | `Modules\Workshop\Http\Controllers\LabourTimeController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/part-consumptions/{id}/issue` | `api.v1.workshop.part-consumptions.issue` | `Modules\Workshop\Http\Controllers\PartConsumptionController@issue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/part-consumptions/{id}/release` | `api.v1.workshop.part-consumptions.release` | `Modules\Workshop\Http\Controllers\PartConsumptionController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/parts/{id}/availability` | `api.v1.workshop.parts.availability` | `Modules\Workshop\Http\Controllers\PartConsumptionController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/recurring-services` | `api.v1.workshop.recurring-services.index` | `Modules\Workshop\Http\Controllers\RecurringServiceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/recurring-services` | `api.v1.workshop.recurring-services.store` | `Modules\Workshop\Http\Controllers\RecurringServiceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/recurring-services/{id}/stop` | `api.v1.workshop.recurring-services.stop` | `Modules\Workshop\Http\Controllers\RecurringServiceController@stop` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/schedule` | `api.v1.workshop.schedule.index` | `Modules\Workshop\Http\Controllers\SchedulingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/schedule` | `api.v1.workshop.schedule.store` | `Modules\Workshop\Http\Controllers\SchedulingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `PUT` | `/api/v1/workshop/schedule/{id}` | `api.v1.workshop.schedule.update` | `Modules\Workshop\Http\Controllers\SchedulingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/schedule/{id}/cancel` | `api.v1.workshop.schedule.cancel` | `Modules\Workshop\Http\Controllers\SchedulingController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/schedule/{id}/complete` | `api.v1.workshop.schedule.complete` | `Modules\Workshop\Http\Controllers\SchedulingController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/schedule/{id}/start` | `api.v1.workshop.schedule.start` | `Modules\Workshop\Http\Controllers\SchedulingController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/time-entries/{id}/stop` | `api.v1.workshop.time.stop` | `Modules\Workshop\Http\Controllers\LabourTimeController@stop` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/vehicle-stock` | `api.v1.workshop.vehicle-stock.index` | `Modules\Workshop\Http\Controllers\VehicleStockController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/vehicle-stock` | `api.v1.workshop.vehicle-stock.store` | `Modules\Workshop\Http\Controllers\VehicleStockController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/vehicle-stock/{id}` | `api.v1.workshop.vehicle-stock.show` | `Modules\Workshop\Http\Controllers\VehicleStockController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `PUT` | `/api/v1/workshop/vehicle-stock/{id}` | `api.v1.workshop.vehicle-stock.update` | `Modules\Workshop\Http\Controllers\VehicleStockController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/vehicle-stock/{id}/sell` | `api.v1.workshop.vehicle-stock.sell` | `Modules\Workshop\Http\Controllers\VehicleStockController@sell` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/vehicles/{id}/history` | `api.v1.workshop.vehicles.history` | `Modules\Workshop\Http\Controllers\LabourTimeController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/warranty-claims` | `api.v1.workshop.warranty-claims.index` | `Modules\Workshop\Http\Controllers\WarrantyClaimController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/warranty-claims` | `api.v1.workshop.warranty-claims.store` | `Modules\Workshop\Http\Controllers\WarrantyClaimController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `GET|HEAD` | `/api/v1/workshop/warranty-claims/{id}` | `api.v1.workshop.warranty-claims.show` | `Modules\Workshop\Http\Controllers\WarrantyClaimController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `PUT` | `/api/v1/workshop/warranty-claims/{id}` | `api.v1.workshop.warranty-claims.update` | `Modules\Workshop\Http\Controllers\WarrantyClaimController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/warranty-claims/{id}/accept` | `api.v1.workshop.warranty-claims.accept` | `Modules\Workshop\Http\Controllers\WarrantyClaimController@accept` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/warranty-claims/{id}/reimburse` | `api.v1.workshop.warranty-claims.reimburse` | `Modules\Workshop\Http\Controllers\WarrantyClaimController@reimburse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/warranty-claims/{id}/reject` | `api.v1.workshop.warranty-claims.reject` | `Modules\Workshop\Http\Controllers\WarrantyClaimController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |
| `POST` | `/api/v1/workshop/warranty-claims/{id}/submit` | `api.v1.workshop.warranty-claims.submit` | `Modules\Workshop\Http\Controllers\WarrantyClaimController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/automotive/vehicles`

- **Route Name**: `api.v1.automotive.vehicles.store`
- **Action**: `Modules\Workshop\Http\Controllers\CustomerVehicleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveCustomerVehicleRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `foreach (['license_plate', 'vin_chassis'] as $field) {
    if (is_string($this->input($field))) {
        $this->merge([$field => strtoupper(preg_replace('/\s+/', ' ', trim($this->input($field))) ?? '')]);
    }
}`
  - **Regole**:
    - `client_id`: `[$presence, 'uuid', $this->tenantOwns('contacts')]`
    - `license_plate`: `[$presence, 'string', 'max:20', Rule::unique('vehicles', 'license_plate')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `vin_chassis`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `make`: `[$presence, 'string', 'max:50']`
    - `model`: `[$presence, 'string', 'max:50']`
    - `year`: `['sometimes', 'nullable', 'integer', 'min:1900', 'max:2100']`
    - `registration_date`: `['sometimes', 'nullable', 'date']`
    - `mileage_km`: `['sometimes', 'integer', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Vehicle::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/automotive/vehicles/{id}`

- **Route Name**: `api.v1.automotive.vehicles.show`
- **Action**: `Modules\Workshop\Http\Controllers\CustomerVehicleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'client'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/automotive/vehicles/{id}`

- **Route Name**: `api.v1.automotive.vehicles.update`
- **Action**: `Modules\Workshop\Http\Controllers\CustomerVehicleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveCustomerVehicleRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `foreach (['license_plate', 'vin_chassis'] as $field) {
    if (is_string($this->input($field))) {
        $this->merge([$field => strtoupper(preg_replace('/\s+/', ' ', trim($this->input($field))) ?? '')]);
    }
}`
  - **Regole**:
    - `client_id`: `[$presence, 'uuid', $this->tenantOwns('contacts')]`
    - `license_plate`: `[$presence, 'string', 'max:20', Rule::unique('vehicles', 'license_plate')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `vin_chassis`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `make`: `[$presence, 'string', 'max:50']`
    - `model`: `[$presence, 'string', 'max:50']`
    - `year`: `['sometimes', 'nullable', 'integer', 'min:1900', 'max:2100']`
    - `registration_date`: `['sometimes', 'nullable', 'date']`
    - `mileage_km`: `['sometimes', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/automotive/vehicles/{id}`

- **Route Name**: `api.v1.automotive.vehicles.patch`
- **Action**: `Modules\Workshop\Http\Controllers\CustomerVehicleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveCustomerVehicleRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `foreach (['license_plate', 'vin_chassis'] as $field) {
    if (is_string($this->input($field))) {
        $this->merge([$field => strtoupper(preg_replace('/\s+/', ' ', trim($this->input($field))) ?? '')]);
    }
}`
  - **Regole**:
    - `client_id`: `[$presence, 'uuid', $this->tenantOwns('contacts')]`
    - `license_plate`: `[$presence, 'string', 'max:20', Rule::unique('vehicles', 'license_plate')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `vin_chassis`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `make`: `[$presence, 'string', 'max:50']`
    - `model`: `[$presence, 'string', 'max:50']`
    - `year`: `['sometimes', 'nullable', 'integer', 'min:1900', 'max:2100']`
    - `registration_date`: `['sometimes', 'nullable', 'date']`
    - `mileage_km`: `['sometimes', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/automotive/vehicles/{id}`

- **Route Name**: `api.v1.automotive.vehicles.destroy`
- **Action**: `Modules\Workshop\Http\Controllers\CustomerVehicleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/bays`

- **Route Name**: `api.v1.workshop.bays.index`
- **Action**: `Modules\Workshop\Http\Controllers\SchedulingController@bays`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WorkshopBay::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/bays`

- **Route Name**: `api.v1.workshop.bays.store`
- **Action**: `Modules\Workshop\Http\Controllers\SchedulingController@storeBay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SchedulingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$required = $this->isMethod('PUT') ? 'sometimes' : 'required';
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'bays.store', 'bays.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'is_active' => ['sometimes', 'boolean']],
    'schedule.index' => ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after:from'], 'technician_user_id' => ['sometimes', 'uuid'], 'bay_id' => ['sometimes', 'uuid'], 'folder_id' => ['sometimes', 'uuid']],
    'schedule.store', 'schedule.update' => ['folder_id' => [$this->isMethod('PUT') ? 'prohibited' : 'required', 'uuid', $this->tenantExists('workshop_folders')], 'technician_user_id' => ['nullable', 'uuid', $this->tenantMember()], 'bay_id' => ['nullable', 'uuid', $this->tenantExists('workshop_bays')], 'starts_at' => [$required, 'date'], 'ends_at' => [$required, 'date', 'after:starts_at'], 'notes' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WorkshopBay::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/workshop/bays/{id}`

- **Route Name**: `api.v1.workshop.bays.update`
- **Action**: `Modules\Workshop\Http\Controllers\SchedulingController@updateBay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SchedulingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$required = $this->isMethod('PUT') ? 'sometimes' : 'required';
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'bays.store', 'bays.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'is_active' => ['sometimes', 'boolean']],
    'schedule.index' => ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after:from'], 'technician_user_id' => ['sometimes', 'uuid'], 'bay_id' => ['sometimes', 'uuid'], 'folder_id' => ['sometimes', 'uuid']],
    'schedule.store', 'schedule.update' => ['folder_id' => [$this->isMethod('PUT') ? 'prohibited' : 'required', 'uuid', $this->tenantExists('workshop_folders')], 'technician_user_id' => ['nullable', 'uuid', $this->tenantMember()], 'bay_id' => ['nullable', 'uuid', $this->tenantExists('workshop_bays')], 'starts_at' => [$required, 'date'], 'ends_at' => [$required, 'date', 'after:starts_at'], 'notes' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $bay`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/estimates`

- **Route Name**: `api.v1.workshop.estimates.index`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `search`
  - `status`
  - `vehicle_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WorkshopEstimate::class`
- **Eager Loading (`with`/`load`)**: `['vehicle', 'contact']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/estimates`

- **Route Name**: `api.v1.workshop.estimates.store`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveEstimateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = $this->isMethod('POST') && str_ends_with((string) $this->route()?->getName(), 'estimates.store');
$presence = $creating ? 'required' : 'sometimes';
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'estimates.store', 'estimates.update' => ['vehicle_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('vehicles')], 'contact_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'kind' => [$presence, Rule::in(WorkshopFolder::Kinds)], 'currency' => [$presence, 'string', 'size:3'], 'valid_until' => ['sometimes', 'nullable', 'date_format:Y-m-d'], 'mileage_in' => ['sometimes', 'nullable', 'integer', 'min:0'], 'complaint' => ['sometimes', 'nullable', 'string', 'max:5000'], 'diagnosis' => ['sometimes', 'nullable', 'string', 'max:5000'], 'notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'lines' => [$creating ? 'sometimes' : 'prohibited', 'array', 'max:200'], ...$creating ? $this->lineRules('lines.*.') : []],
    'estimates.lines.store' => $this->lineRules(),
    'estimates.approve', 'estimates.reject' => ['note' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WorkshopEstimate::class`
- **Eager Loading (`with`/`load`)**: `['lines', 'vehicle', 'contact']`
- **Service / Action Calls**: `$this->estimates->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/estimates/{id}`

- **Route Name**: `api.v1.workshop.estimates.show`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['lines', 'vehicle', 'contact']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/workshop/estimates/{id}`

- **Route Name**: `api.v1.workshop.estimates.update`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveEstimateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = $this->isMethod('POST') && str_ends_with((string) $this->route()?->getName(), 'estimates.store');
$presence = $creating ? 'required' : 'sometimes';
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'estimates.store', 'estimates.update' => ['vehicle_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('vehicles')], 'contact_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'kind' => [$presence, Rule::in(WorkshopFolder::Kinds)], 'currency' => [$presence, 'string', 'size:3'], 'valid_until' => ['sometimes', 'nullable', 'date_format:Y-m-d'], 'mileage_in' => ['sometimes', 'nullable', 'integer', 'min:0'], 'complaint' => ['sometimes', 'nullable', 'string', 'max:5000'], 'diagnosis' => ['sometimes', 'nullable', 'string', 'max:5000'], 'notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'lines' => [$creating ? 'sometimes' : 'prohibited', 'array', 'max:200'], ...$creating ? $this->lineRules('lines.*.') : []],
    'estimates.lines.store' => $this->lineRules(),
    'estimates.approve', 'estimates.reject' => ['note' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->estimates->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/workshop/estimates/{id}`

- **Route Name**: `api.v1.workshop.estimates.destroy`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->estimates->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/workshop/estimates/{id}/approve`

- **Route Name**: `api.v1.workshop.estimates.approve`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveEstimateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = $this->isMethod('POST') && str_ends_with((string) $this->route()?->getName(), 'estimates.store');
$presence = $creating ? 'required' : 'sometimes';
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'estimates.store', 'estimates.update' => ['vehicle_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('vehicles')], 'contact_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'kind' => [$presence, Rule::in(WorkshopFolder::Kinds)], 'currency' => [$presence, 'string', 'size:3'], 'valid_until' => ['sometimes', 'nullable', 'date_format:Y-m-d'], 'mileage_in' => ['sometimes', 'nullable', 'integer', 'min:0'], 'complaint' => ['sometimes', 'nullable', 'string', 'max:5000'], 'diagnosis' => ['sometimes', 'nullable', 'string', 'max:5000'], 'notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'lines' => [$creating ? 'sometimes' : 'prohibited', 'array', 'max:200'], ...$creating ? $this->lineRules('lines.*.') : []],
    'estimates.lines.store' => $this->lineRules(),
    'estimates.approve', 'estimates.reject' => ['note' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->estimates->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/estimates/{id}/convert`

- **Route Name**: `api.v1.workshop.estimates.convert`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@convert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WorkshopEstimate::class`
- **Service / Action Calls**: `$this->estimates->convert()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/workshop/estimates/{id}/lines`

- **Route Name**: `api.v1.workshop.estimates.lines.store`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@storeLine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveEstimateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = $this->isMethod('POST') && str_ends_with((string) $this->route()?->getName(), 'estimates.store');
$presence = $creating ? 'required' : 'sometimes';
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'estimates.store', 'estimates.update' => ['vehicle_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('vehicles')], 'contact_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'kind' => [$presence, Rule::in(WorkshopFolder::Kinds)], 'currency' => [$presence, 'string', 'size:3'], 'valid_until' => ['sometimes', 'nullable', 'date_format:Y-m-d'], 'mileage_in' => ['sometimes', 'nullable', 'integer', 'min:0'], 'complaint' => ['sometimes', 'nullable', 'string', 'max:5000'], 'diagnosis' => ['sometimes', 'nullable', 'string', 'max:5000'], 'notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'lines' => [$creating ? 'sometimes' : 'prohibited', 'array', 'max:200'], ...$creating ? $this->lineRules('lines.*.') : []],
    'estimates.lines.store' => $this->lineRules(),
    'estimates.approve', 'estimates.reject' => ['note' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->estimates->addLine()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/workshop/estimates/{id}/lines/{lineId}`

- **Route Name**: `api.v1.workshop.estimates.lines.destroy`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@destroyLine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->estimates->removeLine()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/workshop/estimates/{id}/reject`

- **Route Name**: `api.v1.workshop.estimates.reject`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveEstimateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = $this->isMethod('POST') && str_ends_with((string) $this->route()?->getName(), 'estimates.store');
$presence = $creating ? 'required' : 'sometimes';
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'estimates.store', 'estimates.update' => ['vehicle_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('vehicles')], 'contact_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'kind' => [$presence, Rule::in(WorkshopFolder::Kinds)], 'currency' => [$presence, 'string', 'size:3'], 'valid_until' => ['sometimes', 'nullable', 'date_format:Y-m-d'], 'mileage_in' => ['sometimes', 'nullable', 'integer', 'min:0'], 'complaint' => ['sometimes', 'nullable', 'string', 'max:5000'], 'diagnosis' => ['sometimes', 'nullable', 'string', 'max:5000'], 'notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'lines' => [$creating ? 'sometimes' : 'prohibited', 'array', 'max:200'], ...$creating ? $this->lineRules('lines.*.') : []],
    'estimates.lines.store' => $this->lineRules(),
    'estimates.approve', 'estimates.reject' => ['note' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->estimates->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/estimates/{id}/send`

- **Route Name**: `api.v1.workshop.estimates.send`
- **Action**: `Modules\Workshop\Http\Controllers\EstimateController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->estimates->send()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/folders`

- **Route Name**: `api.v1.workshop.folders.index`
- **Action**: `Modules\Workshop\Http\Controllers\FolderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `search`
  - `status`
  - `vehicle_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WorkshopFolder::class`
- **Eager Loading (`with`/`load`)**: `['vehicle', 'contact']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/folders`

- **Route Name**: `api.v1.workshop.folders.store`
- **Action**: `Modules\Workshop\Http\Controllers\FolderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveFolderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `vehicle_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('vehicles')]`
    - `contact_id`: `['sometimes', 'uuid', $this->tenantOwns('contacts')]`
    - `kind`: `[$presence, Rule::in(WorkshopFolder::Kinds)]`
    - `received_at`: `['sometimes', 'nullable', 'date']`
    - `promised_at`: `['sometimes', 'nullable', 'date']`
    - `mileage_in`: `['sometimes', 'nullable', 'integer', 'min:0']`
    - `complaint`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `diagnosis`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `currency`: `[$presence, 'string', 'size:3']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WorkshopFolder::class`
- **Service / Action Calls**: `$this->workshop->openFolder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/folders/{id}`

- **Route Name**: `api.v1.workshop.folders.show`
- **Action**: `Modules\Workshop\Http\Controllers\FolderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['lines', 'vehicle']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/workshop/folders/{id}`

- **Route Name**: `api.v1.workshop.folders.update`
- **Action**: `Modules\Workshop\Http\Controllers\FolderController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveFolderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `vehicle_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('vehicles')]`
    - `contact_id`: `['sometimes', 'uuid', $this->tenantOwns('contacts')]`
    - `kind`: `[$presence, Rule::in(WorkshopFolder::Kinds)]`
    - `received_at`: `['sometimes', 'nullable', 'date']`
    - `promised_at`: `['sometimes', 'nullable', 'date']`
    - `mileage_in`: `['sometimes', 'nullable', 'integer', 'min:0']`
    - `complaint`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `diagnosis`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `currency`: `[$presence, 'string', 'size:3']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workshop->updateFolder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/folders/{id}/delivery-note`

- **Route Name**: `api.v1.workshop.folders.delivery-note`
- **Action**: `Modules\Workshop\Http\Controllers\FolderController@deliveryNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workshop->deliveryNote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/folders/{id}/invoice`

- **Route Name**: `api.v1.workshop.folders.invoice`
- **Action**: `Modules\Workshop\Http\Controllers\FolderController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\FolderActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', 'string', 'in:in_progress,completed,delivered,cancelled']`
    - `mileage_out`: `['sometimes', 'nullable', 'integer', 'min:0']`
    - `valid_until`: `['sometimes', 'nullable', 'date']`
    - `date`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workshop->invoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/folders/{id}/lines`

- **Route Name**: `api.v1.workshop.folders.lines.store`
- **Action**: `Modules\Workshop\Http\Controllers\FolderController@storeLine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\StoreFolderLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `line_type`: `['required', Rule::in(WorkshopFolderLine::Types)]`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `description`: `['required', 'string', 'max:500']`
    - `quantity`: `['required', 'decimal:0,4', 'gt:0']`
    - `unit_price`: `['required', 'decimal:0,4', 'min:0']`
    - `discount_percentage`: `['nullable', 'decimal:0,2', 'min:0', 'max:100']`
    - `tax_rate`: `['required', 'decimal:0,2', 'min:0', 'max:100']`
    - `technician_user_id`: `['nullable', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workshop->addLine()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/workshop/folders/{id}/lines/{lineId}`

- **Route Name**: `api.v1.workshop.folders.lines.destroy`
- **Action**: `Modules\Workshop\Http\Controllers\FolderController@destroyLine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workshop->removeLine()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/folders/{id}/parts`

- **Route Name**: `api.v1.workshop.folders.parts.index`
- **Action**: `Modules\Workshop\Http\Controllers\PartConsumptionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->parts->forFolder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/folders/{id}/parts`

- **Route Name**: `api.v1.workshop.folders.parts.reserve`
- **Action**: `Modules\Workshop\Http\Controllers\PartConsumptionController@reserve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\PartConsumptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['required', 'uuid', $this->tenantExists('products')]`
    - `quantity`: `['required', 'decimal:0,4', 'gt:0']`
    - `folder_line_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('workshop_folder_lines')]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->parts->reserve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/workshop/folders/{id}/quote`

- **Route Name**: `api.v1.workshop.folders.quote`
- **Action**: `Modules\Workshop\Http\Controllers\FolderController@quote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\FolderActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', 'string', 'in:in_progress,completed,delivered,cancelled']`
    - `mileage_out`: `['sometimes', 'nullable', 'integer', 'min:0']`
    - `valid_until`: `['sometimes', 'nullable', 'date']`
    - `date`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workshop->quote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/folders/{id}/status`

- **Route Name**: `api.v1.workshop.folders.status`
- **Action**: `Modules\Workshop\Http\Controllers\FolderController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `mileage_out`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\FolderActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', 'string', 'in:in_progress,completed,delivered,cancelled']`
    - `mileage_out`: `['sometimes', 'nullable', 'integer', 'min:0']`
    - `valid_until`: `['sometimes', 'nullable', 'date']`
    - `date`: `['sometimes', 'date']`
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['required']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workshop->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/folders/{id}/time-entries`

- **Route Name**: `api.v1.workshop.folders.time.index`
- **Action**: `Modules\Workshop\Http\Controllers\LabourTimeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->time->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/folders/{id}/time-entries`

- **Route Name**: `api.v1.workshop.folders.time.store`
- **Action**: `Modules\Workshop\Http\Controllers\LabourTimeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\LabourTimeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'folders.time.start' => ['technician_user_id' => ['sometimes', 'uuid', $this->tenantMember()], 'notes' => ['nullable', 'string', 'max:500']],
    'folders.time.store' => ['technician_user_id' => ['required', 'uuid', $this->tenantMember()], 'started_at' => ['required', 'date'], 'minutes' => ['required', 'integer', 'min:1', 'max:1440'], 'notes' => ['nullable', 'string', 'max:500']],
    'folders.time.bill' => ['hourly_rate' => ['required', 'decimal:0,4', 'gt:0'], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'description' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->time->enter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/workshop/folders/{id}/time-entries/bill`

- **Route Name**: `api.v1.workshop.folders.time.bill`
- **Action**: `Modules\Workshop\Http\Controllers\LabourTimeController@bill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\LabourTimeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'folders.time.start' => ['technician_user_id' => ['sometimes', 'uuid', $this->tenantMember()], 'notes' => ['nullable', 'string', 'max:500']],
    'folders.time.store' => ['technician_user_id' => ['required', 'uuid', $this->tenantMember()], 'started_at' => ['required', 'date'], 'minutes' => ['required', 'integer', 'min:1', 'max:1440'], 'notes' => ['nullable', 'string', 'max:500']],
    'folders.time.bill' => ['hourly_rate' => ['required', 'decimal:0,4', 'gt:0'], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'description' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->time->bill()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/workshop/folders/{id}/time-entries/start`

- **Route Name**: `api.v1.workshop.folders.time.start`
- **Action**: `Modules\Workshop\Http\Controllers\LabourTimeController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\LabourTimeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'folders.time.start' => ['technician_user_id' => ['sometimes', 'uuid', $this->tenantMember()], 'notes' => ['nullable', 'string', 'max:500']],
    'folders.time.store' => ['technician_user_id' => ['required', 'uuid', $this->tenantMember()], 'started_at' => ['required', 'date'], 'minutes' => ['required', 'integer', 'min:1', 'max:1440'], 'notes' => ['nullable', 'string', 'max:500']],
    'folders.time.bill' => ['hourly_rate' => ['required', 'decimal:0,4', 'gt:0'], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'description' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->time->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/workshop/part-consumptions/{id}/issue`

- **Route Name**: `api.v1.workshop.part-consumptions.issue`
- **Action**: `Modules\Workshop\Http\Controllers\PartConsumptionController@issue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->parts->issue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/part-consumptions/{id}/release`

- **Route Name**: `api.v1.workshop.part-consumptions.release`
- **Action**: `Modules\Workshop\Http\Controllers\PartConsumptionController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->parts->release()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/parts/{id}/availability`

- **Route Name**: `api.v1.workshop.parts.availability`
- **Action**: `Modules\Workshop\Http\Controllers\PartConsumptionController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->parts->availability($id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WorkshopPartConsumption::class`
- **Service / Action Calls**: `$this->parts->availability()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/recurring-services`

- **Route Name**: `api.v1.workshop.recurring-services.index`
- **Action**: `Modules\Workshop\Http\Controllers\RecurringServiceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `vehicle_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RecurringService::class`
- **Eager Loading (`with`/`load`)**: `['subscription.items', 'vehicle']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/recurring-services`

- **Route Name**: `api.v1.workshop.recurring-services.store`
- **Action**: `Modules\Workshop\Http\Controllers\RecurringServiceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\StoreRecurringServiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `vehicle_id`: `['required', 'uuid', $this->tenantOwns('vehicles')]`
    - `tire_hotel_record_id`: `['nullable', 'uuid', $this->tenantOwns('tire_hotel_records')]`
    - `service_type`: `['required', Rule::in(RecurringService::Types)]`
    - `name`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:1000']`
    - `interval`: `['required', Rule::enum(SubscriptionInterval::class)]`
    - `interval_count`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `start_date`: `['required', 'date']`
    - `currency`: `['required', 'string', 'size:3']`
    - `unit_price`: `['required', 'decimal:0,4', 'gt:0']`
    - `tax_rate`: `['required', 'decimal:0,2', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RecurringService::class`
- **Service / Action Calls**: `$this->workshop->startRecurringService()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/workshop/recurring-services/{id}/stop`

- **Route Name**: `api.v1.workshop.recurring-services.stop`
- **Action**: `Modules\Workshop\Http\Controllers\RecurringServiceController@stop`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $service`
- **Service / Action Calls**: `$this->workshop->stopRecurringService()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/schedule`

- **Route Name**: `api.v1.workshop.schedule.index`
- **Action**: `Modules\Workshop\Http\Controllers\SchedulingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SchedulingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$required = $this->isMethod('PUT') ? 'sometimes' : 'required';
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'bays.store', 'bays.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'is_active' => ['sometimes', 'boolean']],
    'schedule.index' => ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after:from'], 'technician_user_id' => ['sometimes', 'uuid'], 'bay_id' => ['sometimes', 'uuid'], 'folder_id' => ['sometimes', 'uuid']],
    'schedule.store', 'schedule.update' => ['folder_id' => [$this->isMethod('PUT') ? 'prohibited' : 'required', 'uuid', $this->tenantExists('workshop_folders')], 'technician_user_id' => ['nullable', 'uuid', $this->tenantMember()], 'bay_id' => ['nullable', 'uuid', $this->tenantExists('workshop_bays')], 'starts_at' => [$required, 'date'], 'ends_at' => [$required, 'date', 'after:starts_at'], 'notes' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WorkshopJobSlot::class`
- **Eager Loading (`with`/`load`)**: `['folder', 'bay']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (CarbonImmutable::parse($validated['to'])->diffInDays(CarbonImmutable::parse($validated['from']), true) > 62)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/schedule`

- **Route Name**: `api.v1.workshop.schedule.store`
- **Action**: `Modules\Workshop\Http\Controllers\SchedulingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SchedulingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$required = $this->isMethod('PUT') ? 'sometimes' : 'required';
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'bays.store', 'bays.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'is_active' => ['sometimes', 'boolean']],
    'schedule.index' => ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after:from'], 'technician_user_id' => ['sometimes', 'uuid'], 'bay_id' => ['sometimes', 'uuid'], 'folder_id' => ['sometimes', 'uuid']],
    'schedule.store', 'schedule.update' => ['folder_id' => [$this->isMethod('PUT') ? 'prohibited' : 'required', 'uuid', $this->tenantExists('workshop_folders')], 'technician_user_id' => ['nullable', 'uuid', $this->tenantMember()], 'bay_id' => ['nullable', 'uuid', $this->tenantExists('workshop_bays')], 'starts_at' => [$required, 'date'], 'ends_at' => [$required, 'date', 'after:starts_at'], 'notes' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WorkshopJobSlot::class`
- **Service / Action Calls**: `$this->scheduling->plan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/workshop/schedule/{id}`

- **Route Name**: `api.v1.workshop.schedule.update`
- **Action**: `Modules\Workshop\Http\Controllers\SchedulingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SchedulingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$required = $this->isMethod('PUT') ? 'sometimes' : 'required';
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'bays.store', 'bays.update' => ['code' => [$required, 'string', 'max:30'], 'name' => [$required, 'string', 'max:120'], 'is_active' => ['sometimes', 'boolean']],
    'schedule.index' => ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after:from'], 'technician_user_id' => ['sometimes', 'uuid'], 'bay_id' => ['sometimes', 'uuid'], 'folder_id' => ['sometimes', 'uuid']],
    'schedule.store', 'schedule.update' => ['folder_id' => [$this->isMethod('PUT') ? 'prohibited' : 'required', 'uuid', $this->tenantExists('workshop_folders')], 'technician_user_id' => ['nullable', 'uuid', $this->tenantMember()], 'bay_id' => ['nullable', 'uuid', $this->tenantExists('workshop_bays')], 'starts_at' => [$required, 'date'], 'ends_at' => [$required, 'date', 'after:starts_at'], 'notes' => ['nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scheduling->reschedule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/schedule/{id}/cancel`

- **Route Name**: `api.v1.workshop.schedule.cancel`
- **Action**: `Modules\Workshop\Http\Controllers\SchedulingController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scheduling->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/schedule/{id}/complete`

- **Route Name**: `api.v1.workshop.schedule.complete`
- **Action**: `Modules\Workshop\Http\Controllers\SchedulingController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scheduling->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/schedule/{id}/start`

- **Route Name**: `api.v1.workshop.schedule.start`
- **Action**: `Modules\Workshop\Http\Controllers\SchedulingController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scheduling->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/time-entries/{id}/stop`

- **Route Name**: `api.v1.workshop.time.stop`
- **Action**: `Modules\Workshop\Http\Controllers\LabourTimeController@stop`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $entry`
- **Service / Action Calls**: `$this->time->stop()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/vehicle-stock`

- **Route Name**: `api.v1.workshop.vehicle-stock.index`
- **Action**: `Modules\Workshop\Http\Controllers\VehicleStockController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `condition`
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VehicleStockUnit::class`
- **Eager Loading (`with`/`load`)**: `'sale.buyer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/vehicle-stock`

- **Route Name**: `api.v1.workshop.vehicle-stock.store`
- **Action**: `Modules\Workshop\Http\Controllers\VehicleStockController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveStockUnitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stock_number`: `[$presence, 'string', 'max:40', Rule::unique('workshop_vehicle_stock', 'stock_number')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `condition`: `[$presence, 'string', 'in:new,used']`
    - `vin`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `license_plate`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `make`: `[$presence, 'string', 'max:50']`
    - `model`: `[$presence, 'string', 'max:50']`
    - `year`: `['sometimes', 'nullable', 'integer', 'min:1900', 'max:2100']`
    - `mileage_km`: `['sometimes', 'integer', 'min:0']`
    - `supplier_contact_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `purchase_price`: `['sometimes', 'nullable', 'decimal:0,2', 'min:0']`
    - `list_price`: `[$presence, 'decimal:0,2', 'min:0']`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `status`: `['sometimes', 'string', 'in:in_stock,reserved']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', VehicleStockUnit::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/vehicle-stock/{id}`

- **Route Name**: `api.v1.workshop.vehicle-stock.show`
- **Action**: `Modules\Workshop\Http\Controllers\VehicleStockController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'sale'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/workshop/vehicle-stock/{id}`

- **Route Name**: `api.v1.workshop.vehicle-stock.update`
- **Action**: `Modules\Workshop\Http\Controllers\VehicleStockController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveStockUnitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stock_number`: `[$presence, 'string', 'max:40', Rule::unique('workshop_vehicle_stock', 'stock_number')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `condition`: `[$presence, 'string', 'in:new,used']`
    - `vin`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `license_plate`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `make`: `[$presence, 'string', 'max:50']`
    - `model`: `[$presence, 'string', 'max:50']`
    - `year`: `['sometimes', 'nullable', 'integer', 'min:1900', 'max:2100']`
    - `mileage_km`: `['sometimes', 'integer', 'min:0']`
    - `supplier_contact_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `purchase_price`: `['sometimes', 'nullable', 'decimal:0,2', 'min:0']`
    - `list_price`: `[$presence, 'decimal:0,2', 'min:0']`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `status`: `['sometimes', 'string', 'in:in_stock,reserved']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/vehicle-stock/{id}/sell`

- **Route Name**: `api.v1.workshop.vehicle-stock.sell`
- **Action**: `Modules\Workshop\Http\Controllers\VehicleStockController@sell`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SellVehicleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `buyer_contact_id`: `['required', 'uuid', $this->tenantOwns('contacts')]`
    - `sale_date`: `['required', 'date']`
    - `sale_price`: `['required', 'decimal:0,2', 'gt:0']`
    - `tax_rate`: `['required', 'decimal:0,2', 'min:0', 'max:100']`
    - `license_plate`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workshop->sell()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/vehicles/{id}/history`

- **Route Name**: `api.v1.workshop.vehicles.history`
- **Action**: `Modules\Workshop\Http\Controllers\LabourTimeController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $folders->map(static fn(WorkshopFolder $folder): array => [...$folder->only(['id', 'folder_number', 'kind', 'status', 'received_at', 'mileage_in', 'mileage_out', 'complaint', 'currency']), 'net_total' => Decimal::round2((string) $folder->lines->reduce(static fn(string $sum, WorkshopFolderLine $line): string => Decimal::add($sum, (string) $line->line_total), '0'))])->values()->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $vehicle`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/warranty-claims`

- **Route Name**: `api.v1.workshop.warranty-claims.index`
- **Action**: `Modules\Workshop\Http\Controllers\WarrantyClaimController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `folder_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WorkshopWarrantyClaim::class`
- **Eager Loading (`with`/`load`)**: `'folder'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/warranty-claims`

- **Route Name**: `api.v1.workshop.warranty-claims.store`
- **Action**: `Modules\Workshop\Http\Controllers\WarrantyClaimController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveWarrantyClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = str_ends_with((string) $this->route()?->getName(), 'warranty-claims.store');
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'warranty-claims.store', 'warranty-claims.update' => ['folder_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('workshop_folders')], 'folder_line_id' => [$creating ? 'sometimes' : 'prohibited', 'nullable', 'uuid', $this->tenantOwns('workshop_folder_lines')], 'product_id' => ['sometimes', 'nullable', 'uuid', $this->tenantExists('products')], 'supplier_contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'description' => [$creating ? 'required' : 'sometimes', 'string', 'max:5000'], 'claimed_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'supplier_reference' => ['sometimes', 'nullable', 'string', 'max:100']],
    'warranty-claims.submit' => ['supplier_reference' => ['nullable', 'string', 'max:100']],
    'warranty-claims.accept', 'warranty-claims.reject' => ['note' => ['nullable', 'string', 'max:500']],
    'warranty-claims.reimburse' => ['reimbursed_amount' => ['required', 'decimal:0,2', 'min:0'], 'reimbursed_on' => ['required', 'date_format:Y-m-d']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WorkshopWarrantyClaim::class`
- **Service / Action Calls**: `$this->claims->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workshop/warranty-claims/{id}`

- **Route Name**: `api.v1.workshop.warranty-claims.show`
- **Action**: `Modules\Workshop\Http\Controllers\WarrantyClaimController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'folder'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/workshop/warranty-claims/{id}`

- **Route Name**: `api.v1.workshop.warranty-claims.update`
- **Action**: `Modules\Workshop\Http\Controllers\WarrantyClaimController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveWarrantyClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = str_ends_with((string) $this->route()?->getName(), 'warranty-claims.store');
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'warranty-claims.store', 'warranty-claims.update' => ['folder_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('workshop_folders')], 'folder_line_id' => [$creating ? 'sometimes' : 'prohibited', 'nullable', 'uuid', $this->tenantOwns('workshop_folder_lines')], 'product_id' => ['sometimes', 'nullable', 'uuid', $this->tenantExists('products')], 'supplier_contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'description' => [$creating ? 'required' : 'sometimes', 'string', 'max:5000'], 'claimed_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'supplier_reference' => ['sometimes', 'nullable', 'string', 'max:100']],
    'warranty-claims.submit' => ['supplier_reference' => ['nullable', 'string', 'max:100']],
    'warranty-claims.accept', 'warranty-claims.reject' => ['note' => ['nullable', 'string', 'max:500']],
    'warranty-claims.reimburse' => ['reimbursed_amount' => ['required', 'decimal:0,2', 'min:0'], 'reimbursed_on' => ['required', 'date_format:Y-m-d']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->claims->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/warranty-claims/{id}/accept`

- **Route Name**: `api.v1.workshop.warranty-claims.accept`
- **Action**: `Modules\Workshop\Http\Controllers\WarrantyClaimController@accept`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveWarrantyClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = str_ends_with((string) $this->route()?->getName(), 'warranty-claims.store');
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'warranty-claims.store', 'warranty-claims.update' => ['folder_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('workshop_folders')], 'folder_line_id' => [$creating ? 'sometimes' : 'prohibited', 'nullable', 'uuid', $this->tenantOwns('workshop_folder_lines')], 'product_id' => ['sometimes', 'nullable', 'uuid', $this->tenantExists('products')], 'supplier_contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'description' => [$creating ? 'required' : 'sometimes', 'string', 'max:5000'], 'claimed_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'supplier_reference' => ['sometimes', 'nullable', 'string', 'max:100']],
    'warranty-claims.submit' => ['supplier_reference' => ['nullable', 'string', 'max:100']],
    'warranty-claims.accept', 'warranty-claims.reject' => ['note' => ['nullable', 'string', 'max:500']],
    'warranty-claims.reimburse' => ['reimbursed_amount' => ['required', 'decimal:0,2', 'min:0'], 'reimbursed_on' => ['required', 'date_format:Y-m-d']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->claims->accept()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/warranty-claims/{id}/reimburse`

- **Route Name**: `api.v1.workshop.warranty-claims.reimburse`
- **Action**: `Modules\Workshop\Http\Controllers\WarrantyClaimController@reimburse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveWarrantyClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = str_ends_with((string) $this->route()?->getName(), 'warranty-claims.store');
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'warranty-claims.store', 'warranty-claims.update' => ['folder_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('workshop_folders')], 'folder_line_id' => [$creating ? 'sometimes' : 'prohibited', 'nullable', 'uuid', $this->tenantOwns('workshop_folder_lines')], 'product_id' => ['sometimes', 'nullable', 'uuid', $this->tenantExists('products')], 'supplier_contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'description' => [$creating ? 'required' : 'sometimes', 'string', 'max:5000'], 'claimed_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'supplier_reference' => ['sometimes', 'nullable', 'string', 'max:100']],
    'warranty-claims.submit' => ['supplier_reference' => ['nullable', 'string', 'max:100']],
    'warranty-claims.accept', 'warranty-claims.reject' => ['note' => ['nullable', 'string', 'max:500']],
    'warranty-claims.reimburse' => ['reimbursed_amount' => ['required', 'decimal:0,2', 'min:0'], 'reimbursed_on' => ['required', 'date_format:Y-m-d']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->claims->reimburse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/warranty-claims/{id}/reject`

- **Route Name**: `api.v1.workshop.warranty-claims.reject`
- **Action**: `Modules\Workshop\Http\Controllers\WarrantyClaimController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveWarrantyClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = str_ends_with((string) $this->route()?->getName(), 'warranty-claims.store');
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'warranty-claims.store', 'warranty-claims.update' => ['folder_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('workshop_folders')], 'folder_line_id' => [$creating ? 'sometimes' : 'prohibited', 'nullable', 'uuid', $this->tenantOwns('workshop_folder_lines')], 'product_id' => ['sometimes', 'nullable', 'uuid', $this->tenantExists('products')], 'supplier_contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'description' => [$creating ? 'required' : 'sometimes', 'string', 'max:5000'], 'claimed_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'supplier_reference' => ['sometimes', 'nullable', 'string', 'max:100']],
    'warranty-claims.submit' => ['supplier_reference' => ['nullable', 'string', 'max:100']],
    'warranty-claims.accept', 'warranty-claims.reject' => ['note' => ['nullable', 'string', 'max:500']],
    'warranty-claims.reimburse' => ['reimbursed_amount' => ['required', 'decimal:0,2', 'min:0'], 'reimbursed_on' => ['required', 'date_format:Y-m-d']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->claims->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workshop/warranty-claims/{id}/submit`

- **Route Name**: `api.v1.workshop.warranty-claims.submit`
- **Action**: `Modules\Workshop\Http\Controllers\WarrantyClaimController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workshop`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workshop\Http\Requests\SaveWarrantyClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$creating = str_ends_with((string) $this->route()?->getName(), 'warranty-claims.store');
return match (str_replace('api.v1.workshop.', '', (string) $this->route()?->getName())) {
    'warranty-claims.store', 'warranty-claims.update' => ['folder_id' => [$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('workshop_folders')], 'folder_line_id' => [$creating ? 'sometimes' : 'prohibited', 'nullable', 'uuid', $this->tenantOwns('workshop_folder_lines')], 'product_id' => ['sometimes', 'nullable', 'uuid', $this->tenantExists('products')], 'supplier_contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'description' => [$creating ? 'required' : 'sometimes', 'string', 'max:5000'], 'claimed_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'supplier_reference' => ['sometimes', 'nullable', 'string', 'max:100']],
    'warranty-claims.submit' => ['supplier_reference' => ['nullable', 'string', 'max:100']],
    'warranty-claims.accept', 'warranty-claims.reject' => ['note' => ['nullable', 'string', 'max:500']],
    'warranty-claims.reimburse' => ['reimbursed_amount' => ['required', 'decimal:0,2', 'min:0'], 'reimbursed_on' => ['required', 'date_format:Y-m-d']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workshop\Http\Resources\WorkshopResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->claims->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

