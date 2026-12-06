# Modulo: FLEET

Totale endpoint: **65**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/fleet/aci-tariffs` | `api.v1.fleet.aci-tariffs.index` | `Modules\Fleet\Http\Controllers\FiscalController@tariffs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/aci-tariffs` | `api.v1.fleet.aci-tariffs.store` | `Modules\Fleet\Http\Controllers\FiscalController@storeTariff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `DELETE` | `/api/v1/fleet/aci-tariffs/{id}` | `api.v1.fleet.aci-tariffs.destroy` | `Modules\Fleet\Http\Controllers\FiscalController@destroyTariff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/analytics/cost-per-km` | `api.v1.fleet.analytics.cost-per-km` | `Modules\Fleet\Http\Controllers\FleetAnalyticsController@costPerKm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/assignments` | `api.v1.fleet.assignments.index` | `Modules\Fleet\Http\Controllers\AssignmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/assignments` | `api.v1.fleet.assignments.store` | `Modules\Fleet\Http\Controllers\AssignmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/assignments/{id}` | `api.v1.fleet.assignments.show` | `Modules\Fleet\Http\Controllers\AssignmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `PUT` | `/api/v1/fleet/assignments/{id}` | `api.v1.fleet.assignments.update` | `Modules\Fleet\Http\Controllers\AssignmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `DELETE` | `/api/v1/fleet/assignments/{id}` | `api.v1.fleet.assignments.destroy` | `Modules\Fleet\Http\Controllers\AssignmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/assignments/{id}/end` | `api.v1.fleet.assignments.end` | `Modules\Fleet\Http\Controllers\AssignmentController@end` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/compliance/upcoming` | `api.v1.fleet.compliance.upcoming` | `Modules\Fleet\Http\Controllers\FleetAnalyticsController@upcoming` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/dashboard` | `api.v1.fleet.dashboard` | `Modules\Fleet\Http\Controllers\DashboardController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/deadlines` | `api.v1.fleet.deadlines.index` | `Modules\Fleet\Http\Controllers\DeadlineController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/deadlines` | `api.v1.fleet.deadlines.store` | `Modules\Fleet\Http\Controllers\DeadlineController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/deadlines/{id}` | `api.v1.fleet.deadlines.show` | `Modules\Fleet\Http\Controllers\DeadlineController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `PUT` | `/api/v1/fleet/deadlines/{id}` | `api.v1.fleet.deadlines.update` | `Modules\Fleet\Http\Controllers\DeadlineController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `DELETE` | `/api/v1/fleet/deadlines/{id}` | `api.v1.fleet.deadlines.destroy` | `Modules\Fleet\Http\Controllers\DeadlineController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/deadlines/{id}/complete` | `api.v1.fleet.deadlines.complete` | `Modules\Fleet\Http\Controllers\DeadlineController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/deadlines/{id}/renew` | `api.v1.fleet.deadlines.renew` | `Modules\Fleet\Http\Controllers\DeadlineController@renew` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/expenses` | `api.v1.fleet.expenses.index` | `Modules\Fleet\Http\Controllers\ExpenseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/expenses` | `api.v1.fleet.expenses.store` | `Modules\Fleet\Http\Controllers\ExpenseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/expenses/import` | `api.v1.fleet.expenses.import` | `Modules\Fleet\Http\Controllers\ExpenseController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/expenses/{id}` | `api.v1.fleet.expenses.show` | `Modules\Fleet\Http\Controllers\ExpenseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `PUT` | `/api/v1/fleet/expenses/{id}` | `api.v1.fleet.expenses.update` | `Modules\Fleet\Http\Controllers\ExpenseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `DELETE` | `/api/v1/fleet/expenses/{id}` | `api.v1.fleet.expenses.destroy` | `Modules\Fleet\Http\Controllers\ExpenseController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/expenses/{id}/link-invoice` | `api.v1.fleet.expenses.link-invoice` | `Modules\Fleet\Http\Controllers\ExpenseController@linkInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/fiscal/preview` | `api.v1.fleet.fiscal.preview` | `Modules\Fleet\Http\Controllers\FiscalController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/fringe-benefits` | `api.v1.fleet.fringe-benefits.index` | `Modules\Fleet\Http\Controllers\FringeBenefitController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/fringe-benefits/calculate` | `api.v1.fleet.fringe-benefits.calculate` | `Modules\Fleet\Http\Controllers\FringeBenefitController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/fringe-benefits/swiss-vat` | `api.v1.fleet.fringe-benefits.swiss-vat` | `Modules\Fleet\Http\Controllers\FringeBenefitController@registerSwissVat` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/fuel-entries` | `api.v1.fleet.fuel-entries.index` | `Modules\Fleet\Http\Controllers\FuelEntryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/fuel-entries` | `api.v1.fleet.fuel-entries.store` | `Modules\Fleet\Http\Controllers\FuelEntryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/fuel-entries/{id}` | `api.v1.fleet.fuel-entries.show` | `Modules\Fleet\Http\Controllers\FuelEntryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `PUT` | `/api/v1/fleet/fuel-entries/{id}` | `api.v1.fleet.fuel-entries.update` | `Modules\Fleet\Http\Controllers\FuelEntryController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `DELETE` | `/api/v1/fleet/fuel-entries/{id}` | `api.v1.fleet.fuel-entries.destroy` | `Modules\Fleet\Http\Controllers\FuelEntryController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/import-batches` | `api.v1.fleet.import-batches.index` | `Modules\Fleet\Http\Controllers\ExpenseController@batches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/incidents` | `api.v1.fleet.incidents.index` | `Modules\Fleet\Http\Controllers\IncidentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/incidents` | `api.v1.fleet.incidents.store` | `Modules\Fleet\Http\Controllers\IncidentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/incidents/{id}` | `api.v1.fleet.incidents.show` | `Modules\Fleet\Http\Controllers\IncidentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `PUT` | `/api/v1/fleet/incidents/{id}` | `api.v1.fleet.incidents.update` | `Modules\Fleet\Http\Controllers\IncidentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `DELETE` | `/api/v1/fleet/incidents/{id}` | `api.v1.fleet.incidents.destroy` | `Modules\Fleet\Http\Controllers\IncidentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/incidents/{id}/pay` | `api.v1.fleet.incidents.pay` | `Modules\Fleet\Http\Controllers\IncidentController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/pool-bookings` | `api.v1.fleet.pool-bookings.index` | `Modules\Fleet\Http\Controllers\PoolBookingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/pool-bookings` | `api.v1.fleet.pool-bookings.store` | `Modules\Fleet\Http\Controllers\PoolBookingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/pool-bookings/availability` | `api.v1.fleet.pool-bookings.availability` | `Modules\Fleet\Http\Controllers\PoolBookingController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/pool-bookings/{id}/cancel` | `api.v1.fleet.pool-bookings.cancel` | `Modules\Fleet\Http\Controllers\PoolBookingController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/pool-bookings/{id}/complete` | `api.v1.fleet.pool-bookings.complete` | `Modules\Fleet\Http\Controllers\PoolBookingController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/pool-bookings/{id}/start` | `api.v1.fleet.pool-bookings.start` | `Modules\Fleet\Http\Controllers\PoolBookingController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/scheduled-services` | `api.v1.fleet.scheduled-services.index` | `Modules\Fleet\Http\Controllers\ScheduledServiceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/scheduled-services` | `api.v1.fleet.scheduled-services.store` | `Modules\Fleet\Http\Controllers\ScheduledServiceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/scheduled-services/{id}` | `api.v1.fleet.scheduled-services.show` | `Modules\Fleet\Http\Controllers\ScheduledServiceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `PUT` | `/api/v1/fleet/scheduled-services/{id}` | `api.v1.fleet.scheduled-services.update` | `Modules\Fleet\Http\Controllers\ScheduledServiceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `DELETE` | `/api/v1/fleet/scheduled-services/{id}` | `api.v1.fleet.scheduled-services.destroy` | `Modules\Fleet\Http\Controllers\ScheduledServiceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/services` | `api.v1.fleet.services.index` | `Modules\Fleet\Http\Controllers\ServiceRecordController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/services` | `api.v1.fleet.services.store` | `Modules\Fleet\Http\Controllers\ServiceRecordController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/services/{id}` | `api.v1.fleet.services.show` | `Modules\Fleet\Http\Controllers\ServiceRecordController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `PUT` | `/api/v1/fleet/services/{id}` | `api.v1.fleet.services.update` | `Modules\Fleet\Http\Controllers\ServiceRecordController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `DELETE` | `/api/v1/fleet/services/{id}` | `api.v1.fleet.services.destroy` | `Modules\Fleet\Http\Controllers\ServiceRecordController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/vehicles` | `api.v1.fleet.vehicles.index` | `Modules\Fleet\Http\Controllers\VehicleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/vehicles` | `api.v1.fleet.vehicles.store` | `Modules\Fleet\Http\Controllers\VehicleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/vehicles/{id}` | `api.v1.fleet.vehicles.show` | `Modules\Fleet\Http\Controllers\VehicleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `PUT` | `/api/v1/fleet/vehicles/{id}` | `api.v1.fleet.vehicles.update` | `Modules\Fleet\Http\Controllers\VehicleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `DELETE` | `/api/v1/fleet/vehicles/{id}` | `api.v1.fleet.vehicles.destroy` | `Modules\Fleet\Http\Controllers\VehicleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `POST` | `/api/v1/fleet/vehicles/{id}/assign` | `api.v1.fleet.vehicles.assign` | `Modules\Fleet\Http\Controllers\VehicleAssignCommandController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |
| `GET|HEAD` | `/api/v1/fleet/vehicles/{id}/costs` | `api.v1.fleet.vehicles.costs` | `Modules\Fleet\Http\Controllers\VehicleController@costs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/fleet/aci-tariffs`

- **Route Name**: `api.v1.fleet.aci-tariffs.index`
- **Action**: `Modules\Fleet\Http\Controllers\FiscalController@tariffs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `powertrain_type`: `['nullable', 'string', 'max:10']`
  - `make`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\AciTariffResource`
  - `id`: `$this->id`
  - `make`: `$this->make`
  - `model`: `$this->model`
  - `powertrain_type`: `$this->powertrain_type`
  - `tariff_year`: `$this->tariff_year`
  - `tariff_per_km`: `$this->tariff_per_km`
  - `source`: `$this->source`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetAciTariff::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/aci-tariffs`

- **Route Name**: `api.v1.fleet.aci-tariffs.store`
- **Action**: `Modules\Fleet\Http\Controllers\FiscalController@storeTariff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\AciTariffRequest`
  - **Regole**:
    - `make`: `['required', 'string', 'max:80']`
    - `model`: `['nullable', 'string', 'max:80']`
    - `powertrain_type`: `['required', Rule::in(PowertrainType::values())]`
    - `tariff_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `tariff_per_km`: `['required', 'numeric', 'gt:0', 'max:1000']`
    - `source`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\AciTariffResource`
  - `id`: `$this->id`
  - `make`: `$this->make`
  - `model`: `$this->model`
  - `powertrain_type`: `$this->powertrain_type`
  - `tariff_year`: `$this->tariff_year`
  - `tariff_per_km`: `$this->tariff_per_km`
  - `source`: `$this->source`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetAciTariff::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/fleet/aci-tariffs/{id}`

- **Route Name**: `api.v1.fleet.aci-tariffs.destroy`
- **Action**: `Modules\Fleet\Http\Controllers\FiscalController@destroyTariff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $tariff`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/analytics/cost-per-km`

- **Route Name**: `api.v1.fleet.analytics.cost-per-km`
- **Action**: `Modules\Fleet\Http\Controllers\FleetAnalyticsController@costPerKm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
  - `vehicle_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $handler->handle(new GetFleetCostPerKmAnalyticsQuery($this->tenantId(), $filters['from'] ?? null, $filters['to'] ?? null, $filters['vehicle_id'] ?? null))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetVehicle::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/assignments`

- **Route Name**: `api.v1.fleet.assignments.index`
- **Action**: `Modules\Fleet\Http\Controllers\AssignmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `vehicle_id`: `['nullable', 'uuid']`
  - `employee_id`: `['nullable', 'uuid']`
  - `open`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\AssignmentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `driver_label`: `$this->driver_label`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `is_open`: `$this->ends_on === null`
  - `notes`: `$this->notes`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetVehicleAssignment::class`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/assignments`

- **Route Name**: `api.v1.fleet.assignments.store`
- **Action**: `Modules\Fleet\Http\Controllers\AssignmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\AssignmentRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['employee_id' => ['nullable', 'uuid'], 'driver_label' => ['nullable', 'string', 'max:120'], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => array_filter(['nullable', 'date_format:Y-m-d', $this->filled('starts_on') ? 'after_or_equal:starts_on' : null]), 'start_odometer_km' => ['sometimes', 'integer', 'min:0', 'max:9999999'], 'end_odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\AssignmentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `driver_label`: `$this->driver_label`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `is_open`: `$this->ends_on === null`
  - `notes`: `$this->notes`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetVehicleAssignment::class`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Service / Action Calls**: `$this->assignments->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/assignments/{id}`

- **Route Name**: `api.v1.fleet.assignments.show`
- **Action**: `Modules\Fleet\Http\Controllers\AssignmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Fleet\Http\Resources\AssignmentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `driver_label`: `$this->driver_label`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `is_open`: `$this->ends_on === null`
  - `notes`: `$this->notes`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $assignment`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fleet/assignments/{id}`

- **Route Name**: `api.v1.fleet.assignments.update`
- **Action**: `Modules\Fleet\Http\Controllers\AssignmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\AssignmentRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['employee_id' => ['nullable', 'uuid'], 'driver_label' => ['nullable', 'string', 'max:120'], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => array_filter(['nullable', 'date_format:Y-m-d', $this->filled('starts_on') ? 'after_or_equal:starts_on' : null]), 'start_odometer_km' => ['sometimes', 'integer', 'min:0', 'max:9999999'], 'end_odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\AssignmentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `driver_label`: `$this->driver_label`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `is_open`: `$this->ends_on === null`
  - `notes`: `$this->notes`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $assignment`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Service / Action Calls**: `$this->assignments->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fleet/assignments/{id}`

- **Route Name**: `api.v1.fleet.assignments.destroy`
- **Action**: `Modules\Fleet\Http\Controllers\AssignmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $assignment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/fleet/assignments/{id}/end`

- **Route Name**: `api.v1.fleet.assignments.end`
- **Action**: `Modules\Fleet\Http\Controllers\AssignmentController@end`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\EndAssignmentRequest`
  - **Regole**:
    - `ends_on`: `['required', 'date_format:Y-m-d']`
    - `end_odometer_km`: `['required', 'integer', 'min:0', 'max:9999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\AssignmentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `driver_label`: `$this->driver_label`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `is_open`: `$this->ends_on === null`
  - `notes`: `$this->notes`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $assignment`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Service / Action Calls**: `$this->assignments->end()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/compliance/upcoming`

- **Route Name**: `api.v1.fleet.compliance.upcoming`
- **Action**: `Modules\Fleet\Http\Controllers\FleetAnalyticsController@upcoming`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `vehicle_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $handler->handle(new GetUpcomingVehicleDeadlinesAndLeaseCapsQuery($this->tenantId(), $filters['vehicle_id'] ?? null))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetVehicle::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/dashboard`

- **Route Name**: `api.v1.fleet.dashboard`
- **Action**: `Modules\Fleet\Http\Controllers\DashboardController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `days`: `['nullable', 'integer', 'min:0', 'max:365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->dashboard->summary($this->tenantId(), (int) ($filters['days'] ?? 30))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetVehicle::class`
- **Service / Action Calls**: `$this->dashboard->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/deadlines`

- **Route Name**: `api.v1.fleet.deadlines.index`
- **Action**: `Modules\Fleet\Http\Controllers\DeadlineController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `vehicle_id`: `['nullable', 'uuid']`
  - `deadline_type`: `['nullable', Rule::in(FleetDeadline::Types)]`
  - `status`: `['nullable', Rule::in(FleetDeadline::Statuses)]`
  - `expiring`: `['nullable', 'integer', 'min:0', 'max:3650']`
  - `expired`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\DeadlineResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `deadline_type`: `$this->deadline_type`
  - `provider`: `$this->provider`
  - `reference`: `$this->reference`
  - `expires_on`: `$this->expires_on->toDateString()`
  - `days_to_expiry`: `$days`
  - `is_expired`: `$this->status === FleetDeadline::Open && $days < 0`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `renewed_at`: `$this->renewed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `alert_stage`: `$this->alert_stage`
  - `last_alerted_at`: `$this->last_alerted_at?->toIso8601String()`
  - `compliance_status`: `$this->complianceStatus()`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetDeadline::class`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/deadlines`

- **Route Name**: `api.v1.fleet.deadlines.store`
- **Action**: `Modules\Fleet\Http\Controllers\DeadlineController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\DeadlineRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['deadline_type' => ['required', Rule::in(FleetDeadline::Types)], 'contract_mileage_limit_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'provider' => ['nullable', 'string', 'max:160'], 'reference' => ['nullable', 'string', 'max:80'], 'expires_on' => ['required', 'date_format:Y-m-d'], 'cost' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\DeadlineResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `deadline_type`: `$this->deadline_type`
  - `provider`: `$this->provider`
  - `reference`: `$this->reference`
  - `expires_on`: `$this->expires_on->toDateString()`
  - `days_to_expiry`: `$days`
  - `is_expired`: `$this->status === FleetDeadline::Open && $days < 0`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `renewed_at`: `$this->renewed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `alert_stage`: `$this->alert_stage`
  - `last_alerted_at`: `$this->last_alerted_at?->toIso8601String()`
  - `compliance_status`: `$this->complianceStatus()`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetDeadline::class`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate'`
- **Service / Action Calls**: `$this->deadlines->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/deadlines/{id}`

- **Route Name**: `api.v1.fleet.deadlines.show`
- **Action**: `Modules\Fleet\Http\Controllers\DeadlineController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Fleet\Http\Resources\DeadlineResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `deadline_type`: `$this->deadline_type`
  - `provider`: `$this->provider`
  - `reference`: `$this->reference`
  - `expires_on`: `$this->expires_on->toDateString()`
  - `days_to_expiry`: `$days`
  - `is_expired`: `$this->status === FleetDeadline::Open && $days < 0`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `renewed_at`: `$this->renewed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `alert_stage`: `$this->alert_stage`
  - `last_alerted_at`: `$this->last_alerted_at?->toIso8601String()`
  - `compliance_status`: `$this->complianceStatus()`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $deadline`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fleet/deadlines/{id}`

- **Route Name**: `api.v1.fleet.deadlines.update`
- **Action**: `Modules\Fleet\Http\Controllers\DeadlineController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\DeadlineRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['deadline_type' => ['required', Rule::in(FleetDeadline::Types)], 'contract_mileage_limit_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'provider' => ['nullable', 'string', 'max:160'], 'reference' => ['nullable', 'string', 'max:80'], 'expires_on' => ['required', 'date_format:Y-m-d'], 'cost' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\DeadlineResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `deadline_type`: `$this->deadline_type`
  - `provider`: `$this->provider`
  - `reference`: `$this->reference`
  - `expires_on`: `$this->expires_on->toDateString()`
  - `days_to_expiry`: `$days`
  - `is_expired`: `$this->status === FleetDeadline::Open && $days < 0`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `renewed_at`: `$this->renewed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `alert_stage`: `$this->alert_stage`
  - `last_alerted_at`: `$this->last_alerted_at?->toIso8601String()`
  - `compliance_status`: `$this->complianceStatus()`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $deadline`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate'`
- **Service / Action Calls**: `$this->deadlines->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fleet/deadlines/{id}`

- **Route Name**: `api.v1.fleet.deadlines.destroy`
- **Action**: `Modules\Fleet\Http\Controllers\DeadlineController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $deadline`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/fleet/deadlines/{id}/complete`

- **Route Name**: `api.v1.fleet.deadlines.complete`
- **Action**: `Modules\Fleet\Http\Controllers\DeadlineController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\CompleteDeadlineRequest`
  - **Regole**:
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\DeadlineResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `deadline_type`: `$this->deadline_type`
  - `provider`: `$this->provider`
  - `reference`: `$this->reference`
  - `expires_on`: `$this->expires_on->toDateString()`
  - `days_to_expiry`: `$days`
  - `is_expired`: `$this->status === FleetDeadline::Open && $days < 0`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `renewed_at`: `$this->renewed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `alert_stage`: `$this->alert_stage`
  - `last_alerted_at`: `$this->last_alerted_at?->toIso8601String()`
  - `compliance_status`: `$this->complianceStatus()`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $deadline`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate'`
- **Service / Action Calls**: `$this->deadlines->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/deadlines/{id}/renew`

- **Route Name**: `api.v1.fleet.deadlines.renew`
- **Action**: `Modules\Fleet\Http\Controllers\DeadlineController@renew`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\RenewDeadlineRequest`
  - **Regole**:
    - `expires_on`: `['required', 'date_format:Y-m-d']`
    - `cost`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `provider`: `['nullable', 'string', 'max:160']`
    - `reference`: `['nullable', 'string', 'max:80']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\DeadlineResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `deadline_type`: `$this->deadline_type`
  - `provider`: `$this->provider`
  - `reference`: `$this->reference`
  - `expires_on`: `$this->expires_on->toDateString()`
  - `days_to_expiry`: `$days`
  - `is_expired`: `$this->status === FleetDeadline::Open && $days < 0`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `renewed_at`: `$this->renewed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `alert_stage`: `$this->alert_stage`
  - `last_alerted_at`: `$this->last_alerted_at?->toIso8601String()`
  - `compliance_status`: `$this->complianceStatus()`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $deadline`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate'`
- **Service / Action Calls**: `$this->deadlines->renew()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/expenses`

- **Route Name**: `api.v1.fleet.expenses.index`
- **Action**: `Modules\Fleet\Http\Controllers\ExpenseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `vehicle_id`: `['nullable', 'uuid']`
  - `expense_category`: `['nullable', Rule::in(ExpenseCategory::values())]`
  - `source`: `['nullable', Rule::in([FleetExpenseLog::SourceManual, FleetExpenseLog::SourceCsv, FleetExpenseLog::SourceInvoice])]`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`
  - `linked`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\ExpenseResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `transaction_date`: `$this->transaction_date->toDateString()`
  - `expense_category`: `$this->expense_category`
  - `fuel_type`: `$this->fuel_type`
  - `fuel_liters_or_kwh`: `$this->fuel_liters_or_kwh`
  - `odometer_km`: `$this->odometer_km`
  - `distance_km`: `$this->distance_km`
  - `net_amount`: `$this->net_amount`
  - `vat_amount`: `$this->vat_amount`
  - `gross_amount`: `$this->gross_amount`
  - `currency`: `$this->currency`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `usage_classification`: `$this->usage_classification`
  - `deductible_vat_percent`: `$this->deductible_vat_percent`
  - `deductible_vat_amount`: `FleetDecimal::round(FleetDecimal::sub((string) $this->vat_amount, (string) $this->non_deductible_vat_amount))`
  - `non_deductible_vat_amount`: `$this->non_deductible_vat_amount`
  - `deductible_cost_percent`: `$this->deductible_cost_percent`
  - `deductible_cost_amount`: `$this->deductible_cost_amount`
  - `vendor_invoice_id`: `$this->vendor_invoice_id`
  - `vendor`: `$this->vendor`
  - `external_reference`: `$this->external_reference`
  - `source`: `$this->source`
  - `import_batch_id`: `$this->import_batch_id`
  - `esg_status`: `$this->esg_status`
  - `esg_activity_id`: `$this->esg_activity_id`
  - `esg_co2e_kg`: `$this->esg_co2e_kg`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetExpenseLog::class`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate,make,model'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/expenses`

- **Route Name**: `api.v1.fleet.expenses.store`
- **Action**: `Modules\Fleet\Http\Controllers\ExpenseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\ExpenseRequest`
  - **Regole**:
    - `__raw__`: `$fuel = ExpenseCategory::FuelOrEvCharging->value;
return $this->forMethod(['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], 'transaction_date' => $this->filled('vendor_invoice_id') ? ['nullable', 'date_format:Y-m-d'] : ['required', 'date_format:Y-m-d'], 'expense_category' => ['required', Rule::in(ExpenseCategory::values())], 'fuel_type' => ['nullable', 'required_if:expense_category,' . $fuel, Rule::in(ExpenseFuelType::values())], 'fuel_liters_or_kwh' => ['nullable', 'numeric', 'gt:0', 'max:9999999'], 'odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'net_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'vat_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'gross_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['nullable', 'string', 'size:3'], 'vendor_invoice_id' => ['nullable', 'uuid', $this->ownRow('passive_invoices')], 'vendor' => ['nullable', 'string', 'max:160'], 'external_reference' => ['nullable', 'string', 'max:190'], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\ExpenseResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `transaction_date`: `$this->transaction_date->toDateString()`
  - `expense_category`: `$this->expense_category`
  - `fuel_type`: `$this->fuel_type`
  - `fuel_liters_or_kwh`: `$this->fuel_liters_or_kwh`
  - `odometer_km`: `$this->odometer_km`
  - `distance_km`: `$this->distance_km`
  - `net_amount`: `$this->net_amount`
  - `vat_amount`: `$this->vat_amount`
  - `gross_amount`: `$this->gross_amount`
  - `currency`: `$this->currency`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `usage_classification`: `$this->usage_classification`
  - `deductible_vat_percent`: `$this->deductible_vat_percent`
  - `deductible_vat_amount`: `FleetDecimal::round(FleetDecimal::sub((string) $this->vat_amount, (string) $this->non_deductible_vat_amount))`
  - `non_deductible_vat_amount`: `$this->non_deductible_vat_amount`
  - `deductible_cost_percent`: `$this->deductible_cost_percent`
  - `deductible_cost_amount`: `$this->deductible_cost_amount`
  - `vendor_invoice_id`: `$this->vendor_invoice_id`
  - `vendor`: `$this->vendor`
  - `external_reference`: `$this->external_reference`
  - `source`: `$this->source`
  - `import_batch_id`: `$this->import_batch_id`
  - `esg_status`: `$this->esg_status`
  - `esg_activity_id`: `$this->esg_activity_id`
  - `esg_co2e_kg`: `$this->esg_co2e_kg`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetExpenseLog::class`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate,make,model'`
- **Service / Action Calls**: `$this->expenses->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/fleet/expenses/import`

- **Route Name**: `api.v1.fleet.expenses.import`
- **Action**: `Modules\Fleet\Http\Controllers\ExpenseController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\ImportFuelCardCsvRequest`
  - **Regole**:
    - `file`: `['nullable', 'file', 'max:10240', 'required_without:csv_content']`
    - `csv_content`: `['nullable', 'string', 'max:5000000', 'required_without:file']`
    - `provider`: `['sometimes', Rule::in(FleetCsvParser::Providers)]`
    - `column_mapping`: `['sometimes', 'array']`
    - `column_mapping.*`: `['nullable', 'string', 'max:120']`
    - `dry_run`: `['sometimes', 'boolean']`
    - `default_vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $summary])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetExpenseLog::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (FleetCsvException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/expenses/{id}`

- **Route Name**: `api.v1.fleet.expenses.show`
- **Action**: `Modules\Fleet\Http\Controllers\ExpenseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Fleet\Http\Resources\ExpenseResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `transaction_date`: `$this->transaction_date->toDateString()`
  - `expense_category`: `$this->expense_category`
  - `fuel_type`: `$this->fuel_type`
  - `fuel_liters_or_kwh`: `$this->fuel_liters_or_kwh`
  - `odometer_km`: `$this->odometer_km`
  - `distance_km`: `$this->distance_km`
  - `net_amount`: `$this->net_amount`
  - `vat_amount`: `$this->vat_amount`
  - `gross_amount`: `$this->gross_amount`
  - `currency`: `$this->currency`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `usage_classification`: `$this->usage_classification`
  - `deductible_vat_percent`: `$this->deductible_vat_percent`
  - `deductible_vat_amount`: `FleetDecimal::round(FleetDecimal::sub((string) $this->vat_amount, (string) $this->non_deductible_vat_amount))`
  - `non_deductible_vat_amount`: `$this->non_deductible_vat_amount`
  - `deductible_cost_percent`: `$this->deductible_cost_percent`
  - `deductible_cost_amount`: `$this->deductible_cost_amount`
  - `vendor_invoice_id`: `$this->vendor_invoice_id`
  - `vendor`: `$this->vendor`
  - `external_reference`: `$this->external_reference`
  - `source`: `$this->source`
  - `import_batch_id`: `$this->import_batch_id`
  - `esg_status`: `$this->esg_status`
  - `esg_activity_id`: `$this->esg_activity_id`
  - `esg_co2e_kg`: `$this->esg_co2e_kg`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $expense`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate,make,model'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fleet/expenses/{id}`

- **Route Name**: `api.v1.fleet.expenses.update`
- **Action**: `Modules\Fleet\Http\Controllers\ExpenseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\ExpenseRequest`
  - **Regole**:
    - `__raw__`: `$fuel = ExpenseCategory::FuelOrEvCharging->value;
return $this->forMethod(['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], 'transaction_date' => $this->filled('vendor_invoice_id') ? ['nullable', 'date_format:Y-m-d'] : ['required', 'date_format:Y-m-d'], 'expense_category' => ['required', Rule::in(ExpenseCategory::values())], 'fuel_type' => ['nullable', 'required_if:expense_category,' . $fuel, Rule::in(ExpenseFuelType::values())], 'fuel_liters_or_kwh' => ['nullable', 'numeric', 'gt:0', 'max:9999999'], 'odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'net_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'vat_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'gross_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['nullable', 'string', 'size:3'], 'vendor_invoice_id' => ['nullable', 'uuid', $this->ownRow('passive_invoices')], 'vendor' => ['nullable', 'string', 'max:160'], 'external_reference' => ['nullable', 'string', 'max:190'], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\ExpenseResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `transaction_date`: `$this->transaction_date->toDateString()`
  - `expense_category`: `$this->expense_category`
  - `fuel_type`: `$this->fuel_type`
  - `fuel_liters_or_kwh`: `$this->fuel_liters_or_kwh`
  - `odometer_km`: `$this->odometer_km`
  - `distance_km`: `$this->distance_km`
  - `net_amount`: `$this->net_amount`
  - `vat_amount`: `$this->vat_amount`
  - `gross_amount`: `$this->gross_amount`
  - `currency`: `$this->currency`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `usage_classification`: `$this->usage_classification`
  - `deductible_vat_percent`: `$this->deductible_vat_percent`
  - `deductible_vat_amount`: `FleetDecimal::round(FleetDecimal::sub((string) $this->vat_amount, (string) $this->non_deductible_vat_amount))`
  - `non_deductible_vat_amount`: `$this->non_deductible_vat_amount`
  - `deductible_cost_percent`: `$this->deductible_cost_percent`
  - `deductible_cost_amount`: `$this->deductible_cost_amount`
  - `vendor_invoice_id`: `$this->vendor_invoice_id`
  - `vendor`: `$this->vendor`
  - `external_reference`: `$this->external_reference`
  - `source`: `$this->source`
  - `import_batch_id`: `$this->import_batch_id`
  - `esg_status`: `$this->esg_status`
  - `esg_activity_id`: `$this->esg_activity_id`
  - `esg_co2e_kg`: `$this->esg_co2e_kg`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $expense`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate,make,model'`
- **Service / Action Calls**: `$this->expenses->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fleet/expenses/{id}`

- **Route Name**: `api.v1.fleet.expenses.destroy`
- **Action**: `Modules\Fleet\Http\Controllers\ExpenseController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $expense`
- **Service / Action Calls**: `$this->expenses->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/fleet/expenses/{id}/link-invoice`

- **Route Name**: `api.v1.fleet.expenses.link-invoice`
- **Action**: `Modules\Fleet\Http\Controllers\ExpenseController@linkInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\LinkExpenseInvoiceRequest`
  - **Regole**:
    - `vendor_invoice_id`: `['required', 'uuid', $this->ownRow('passive_invoices')]`
    - `use_invoice_amounts`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\ExpenseResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `transaction_date`: `$this->transaction_date->toDateString()`
  - `expense_category`: `$this->expense_category`
  - `fuel_type`: `$this->fuel_type`
  - `fuel_liters_or_kwh`: `$this->fuel_liters_or_kwh`
  - `odometer_km`: `$this->odometer_km`
  - `distance_km`: `$this->distance_km`
  - `net_amount`: `$this->net_amount`
  - `vat_amount`: `$this->vat_amount`
  - `gross_amount`: `$this->gross_amount`
  - `currency`: `$this->currency`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `usage_classification`: `$this->usage_classification`
  - `deductible_vat_percent`: `$this->deductible_vat_percent`
  - `deductible_vat_amount`: `FleetDecimal::round(FleetDecimal::sub((string) $this->vat_amount, (string) $this->non_deductible_vat_amount))`
  - `non_deductible_vat_amount`: `$this->non_deductible_vat_amount`
  - `deductible_cost_percent`: `$this->deductible_cost_percent`
  - `deductible_cost_amount`: `$this->deductible_cost_amount`
  - `vendor_invoice_id`: `$this->vendor_invoice_id`
  - `vendor`: `$this->vendor`
  - `external_reference`: `$this->external_reference`
  - `source`: `$this->source`
  - `import_batch_id`: `$this->import_batch_id`
  - `esg_status`: `$this->esg_status`
  - `esg_activity_id`: `$this->esg_activity_id`
  - `esg_co2e_kg`: `$this->esg_co2e_kg`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $expense`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate,make,model'`
- **Service / Action Calls**: `$this->expenses->linkInvoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/fiscal/preview`

- **Route Name**: `api.v1.fleet.fiscal.preview`
- **Action**: `Modules\Fleet\Http\Controllers\FiscalController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\FleetFiscalPreviewRequest`
  - **Regole**:
    - `fiscal_jurisdiction`: `['required', Rule::in(FiscalJurisdiction::values())]`
    - `powertrain_type`: `['required', Rule::in(PowertrainType::values())]`
    - `acquisition_type`: `['sometimes', Rule::in(AcquisitionType::values())]`
    - `usage_classification`: `['required', Rule::in(UsageClassification::values())]`
    - `make`: `['nullable', 'string', 'max:80']`
    - `model`: `['nullable', 'string', 'max:80']`
    - `co2_emissions_g_per_km`: `['nullable', 'integer', 'min:0', 'max:1000']`
    - `aci_annual_tariff_per_km`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `purchase_or_catalog_price_gross`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `purchase_price_net_vat`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `assignment_date`: `['nullable', 'date_format:Y-m-d']`
    - `registration_date`: `['nullable', 'date_format:Y-m-d']`
    - `employee_monthly_withholding_gross`: `['sometimes', 'numeric', 'min:0', 'max:9999999999']`
    - `period`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `assigned_days`: `['nullable', 'integer', 'min:1', 'max:31']`
    - `expense_category`: `['nullable', Rule::in(ExpenseCategory::values())]`
    - `net_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `vat_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['period' => $period, 'jurisdiction' => $jurisdiction->value, 'aci_tariff_per_km' => $tariff, 'fringe_benefit' => $fringe, 'fringe_benefit_error' => $error, 'deductibility' => $strategy->deductibilityPercents($profile), 'expense_sample' => $sample]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetVehicle::class`
- **Service / Action Calls**: `$this->tariffs->lookup()`, `$this->strategies->for()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($tariff === null && $jurisdiction === FiscalJurisdiction::Italy)`
  - Branch: `if (isset($data['expense_category'], $data['net_amount']))`
  - Branch: `catch (FleetFiscalException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/fringe-benefits`

- **Route Name**: `api.v1.fleet.fringe-benefits.index`
- **Action**: `Modules\Fleet\Http\Controllers\FringeBenefitController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
  - `jurisdiction`: `['nullable', 'in:IT,CH']`
  - `legal_entity_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\FringeBenefitResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `assignment_id`: `$this->assignment_id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `period`: `$this->period`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `regime`: `$this->regime`
  - `assigned_days`: `$this->assigned_days`
  - `days_in_month`: `$this->days_in_month`
  - `base_amount`: `$this->base_amount`
  - `percentage`: `$this->percentage`
  - `gross_benefit`: `$this->gross_benefit`
  - `employee_withholding`: `$this->employee_withholding`
  - `net_benefit`: `$this->net_benefit`
  - `vat_private_share`: `$this->vat_private_share`
  - `details`: `$this->details`
  - `payroll_status`: `$this->payroll_status`
  - `payroll_message`: `$this->payroll_message`
  - `payroll_synced_at`: `$this->payroll_synced_at?->toIso8601String()`
  - `swiss_vat_adjustment_id`: `$this->swiss_vat_adjustment_id`
  - `calculated_at`: `$this->calculated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetFringeBenefitResult::class`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate,make,model', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/fringe-benefits/calculate`

- **Route Name**: `api.v1.fleet.fringe-benefits.calculate`
- **Action**: `Modules\Fleet\Http\Controllers\FringeBenefitController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\CalculateFringeBenefitRequest`
  - **Regole**:
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `sync_payroll`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\FringeBenefitResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `assignment_id`: `$this->assignment_id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `period`: `$this->period`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `regime`: `$this->regime`
  - `assigned_days`: `$this->assigned_days`
  - `days_in_month`: `$this->days_in_month`
  - `base_amount`: `$this->base_amount`
  - `percentage`: `$this->percentage`
  - `gross_benefit`: `$this->gross_benefit`
  - `employee_withholding`: `$this->employee_withholding`
  - `net_benefit`: `$this->net_benefit`
  - `vat_private_share`: `$this->vat_private_share`
  - `details`: `$this->details`
  - `payroll_status`: `$this->payroll_status`
  - `payroll_message`: `$this->payroll_message`
  - `payroll_synced_at`: `$this->payroll_synced_at?->toIso8601String()`
  - `swiss_vat_adjustment_id`: `$this->swiss_vat_adjustment_id`
  - `calculated_at`: `$this->calculated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetFringeBenefitResult::class`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate,make,model', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/fringe-benefits/swiss-vat`

- **Route Name**: `api.v1.fleet.fringe-benefits.swiss-vat`
- **Action**: `Modules\Fleet\Http\Controllers\FringeBenefitController@registerSwissVat`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\RegisterSwissVatPrivateUseRequest`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $service->register($this->tenantId(), (int) $request->validated('year'), $request->user()?->id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetFringeBenefitResult::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/fuel-entries`

- **Route Name**: `api.v1.fleet.fuel-entries.index`
- **Action**: `Modules\Fleet\Http\Controllers\FuelEntryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `vehicle_id`: `['nullable', 'uuid']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\FuelEntryResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `energy_unit`: `$this->energy_unit`
  - `quantity`: `$this->quantity`
  - `unit_price`: `$this->unit_price`
  - `total_cost`: `$this->total_cost`
  - `currency`: `$this->currency`
  - `odometer_km`: `$this->odometer_km`
  - `is_full_tank`: `$this->is_full_tank`
  - `station`: `$this->station`
  - `distance_km`: `$this->distance_km`
  - `consumption_per_100km`: `$this->consumption_per_100km`
  - `cost_per_km`: `$this->cost_per_km`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetFuelEntry::class`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/fuel-entries`

- **Route Name**: `api.v1.fleet.fuel-entries.store`
- **Action**: `Modules\Fleet\Http\Controllers\FuelEntryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\FuelEntryRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['employee_id' => ['nullable', 'uuid'], 'entry_date' => ['required', 'date_format:Y-m-d'], 'energy_unit' => ['required', Rule::in(FleetFuelEntry::Units)], 'quantity' => ['required', 'numeric', 'gt:0', 'max:999999'], 'unit_price' => ['nullable', 'numeric', 'min:0', 'max:99999'], 'total_cost' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'odometer_km' => ['required', 'integer', 'min:0', 'max:9999999'], 'is_full_tank' => ['sometimes', 'boolean'], 'station' => ['nullable', 'string', 'max:160'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\FuelEntryResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `energy_unit`: `$this->energy_unit`
  - `quantity`: `$this->quantity`
  - `unit_price`: `$this->unit_price`
  - `total_cost`: `$this->total_cost`
  - `currency`: `$this->currency`
  - `odometer_km`: `$this->odometer_km`
  - `is_full_tank`: `$this->is_full_tank`
  - `station`: `$this->station`
  - `distance_km`: `$this->distance_km`
  - `consumption_per_100km`: `$this->consumption_per_100km`
  - `cost_per_km`: `$this->cost_per_km`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetFuelEntry::class`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Service / Action Calls**: `$this->entries->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/fuel-entries/{id}`

- **Route Name**: `api.v1.fleet.fuel-entries.show`
- **Action**: `Modules\Fleet\Http\Controllers\FuelEntryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Fleet\Http\Resources\FuelEntryResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `energy_unit`: `$this->energy_unit`
  - `quantity`: `$this->quantity`
  - `unit_price`: `$this->unit_price`
  - `total_cost`: `$this->total_cost`
  - `currency`: `$this->currency`
  - `odometer_km`: `$this->odometer_km`
  - `is_full_tank`: `$this->is_full_tank`
  - `station`: `$this->station`
  - `distance_km`: `$this->distance_km`
  - `consumption_per_100km`: `$this->consumption_per_100km`
  - `cost_per_km`: `$this->cost_per_km`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $entry`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fleet/fuel-entries/{id}`

- **Route Name**: `api.v1.fleet.fuel-entries.update`
- **Action**: `Modules\Fleet\Http\Controllers\FuelEntryController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\FuelEntryRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['employee_id' => ['nullable', 'uuid'], 'entry_date' => ['required', 'date_format:Y-m-d'], 'energy_unit' => ['required', Rule::in(FleetFuelEntry::Units)], 'quantity' => ['required', 'numeric', 'gt:0', 'max:999999'], 'unit_price' => ['nullable', 'numeric', 'min:0', 'max:99999'], 'total_cost' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'odometer_km' => ['required', 'integer', 'min:0', 'max:9999999'], 'is_full_tank' => ['sometimes', 'boolean'], 'station' => ['nullable', 'string', 'max:160'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\FuelEntryResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `energy_unit`: `$this->energy_unit`
  - `quantity`: `$this->quantity`
  - `unit_price`: `$this->unit_price`
  - `total_cost`: `$this->total_cost`
  - `currency`: `$this->currency`
  - `odometer_km`: `$this->odometer_km`
  - `is_full_tank`: `$this->is_full_tank`
  - `station`: `$this->station`
  - `distance_km`: `$this->distance_km`
  - `consumption_per_100km`: `$this->consumption_per_100km`
  - `cost_per_km`: `$this->cost_per_km`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $entry`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Service / Action Calls**: `$this->entries->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fleet/fuel-entries/{id}`

- **Route Name**: `api.v1.fleet.fuel-entries.destroy`
- **Action**: `Modules\Fleet\Http\Controllers\FuelEntryController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $entry`
- **Service / Action Calls**: `$this->entries->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/import-batches`

- **Route Name**: `api.v1.fleet.import-batches.index`
- **Action**: `Modules\Fleet\Http\Controllers\ExpenseController@batches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Fleet\Http\Resources\ImportBatchResource`
  - `id`: `$this->id`
  - `provider`: `$this->provider`
  - `source_filename`: `$this->source_filename`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `duplicate_rows`: `$this->duplicate_rows`
  - `error_rows`: `$this->error_rows`
  - `errors`: `$this->errors`
  - `column_mapping`: `$this->column_mapping`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetImportBatch::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/incidents`

- **Route Name**: `api.v1.fleet.incidents.index`
- **Action**: `Modules\Fleet\Http\Controllers\IncidentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `vehicle_id`: `['nullable', 'uuid']`
  - `employee_id`: `['nullable', 'uuid']`
  - `kind`: `['nullable', Rule::in(FleetIncident::Kinds)]`
  - `payment_status`: `['nullable', Rule::in(FleetIncident::PaymentStatuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\IncidentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `kind`: `$this->kind`
  - `occurred_on`: `$this->occurred_on->toDateString()`
  - `reference`: `$this->reference`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `payment_status`: `$this->payment_status`
  - `due_on`: `$this->due_on?->toDateString()`
  - `paid_on`: `$this->paid_on?->toDateString()`
  - `is_overdue`: `IncidentService::isOverdue($this->resource)`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetIncident::class`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/incidents`

- **Route Name**: `api.v1.fleet.incidents.store`
- **Action**: `Modules\Fleet\Http\Controllers\IncidentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\IncidentRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['employee_id' => ['nullable', 'uuid'], 'kind' => ['sometimes', Rule::in(FleetIncident::Kinds)], 'occurred_on' => ['required', 'date_format:Y-m-d'], 'reference' => ['nullable', 'string', 'max:80'], 'description' => ['required', 'string', 'max:255'], 'location' => ['nullable', 'string', 'max:160'], 'amount' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'payment_status' => ['sometimes', Rule::in(FleetIncident::PaymentStatuses)], 'due_on' => ['nullable', 'date_format:Y-m-d'], 'paid_on' => ['nullable', 'date_format:Y-m-d'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\IncidentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `kind`: `$this->kind`
  - `occurred_on`: `$this->occurred_on->toDateString()`
  - `reference`: `$this->reference`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `payment_status`: `$this->payment_status`
  - `due_on`: `$this->due_on?->toDateString()`
  - `paid_on`: `$this->paid_on?->toDateString()`
  - `is_overdue`: `IncidentService::isOverdue($this->resource)`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetIncident::class`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Service / Action Calls**: `$this->incidents->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/incidents/{id}`

- **Route Name**: `api.v1.fleet.incidents.show`
- **Action**: `Modules\Fleet\Http\Controllers\IncidentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Fleet\Http\Resources\IncidentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `kind`: `$this->kind`
  - `occurred_on`: `$this->occurred_on->toDateString()`
  - `reference`: `$this->reference`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `payment_status`: `$this->payment_status`
  - `due_on`: `$this->due_on?->toDateString()`
  - `paid_on`: `$this->paid_on?->toDateString()`
  - `is_overdue`: `IncidentService::isOverdue($this->resource)`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $incident`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fleet/incidents/{id}`

- **Route Name**: `api.v1.fleet.incidents.update`
- **Action**: `Modules\Fleet\Http\Controllers\IncidentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\IncidentRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['employee_id' => ['nullable', 'uuid'], 'kind' => ['sometimes', Rule::in(FleetIncident::Kinds)], 'occurred_on' => ['required', 'date_format:Y-m-d'], 'reference' => ['nullable', 'string', 'max:80'], 'description' => ['required', 'string', 'max:255'], 'location' => ['nullable', 'string', 'max:160'], 'amount' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'payment_status' => ['sometimes', Rule::in(FleetIncident::PaymentStatuses)], 'due_on' => ['nullable', 'date_format:Y-m-d'], 'paid_on' => ['nullable', 'date_format:Y-m-d'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\IncidentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `kind`: `$this->kind`
  - `occurred_on`: `$this->occurred_on->toDateString()`
  - `reference`: `$this->reference`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `payment_status`: `$this->payment_status`
  - `due_on`: `$this->due_on?->toDateString()`
  - `paid_on`: `$this->paid_on?->toDateString()`
  - `is_overdue`: `IncidentService::isOverdue($this->resource)`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $incident`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Service / Action Calls**: `$this->incidents->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fleet/incidents/{id}`

- **Route Name**: `api.v1.fleet.incidents.destroy`
- **Action**: `Modules\Fleet\Http\Controllers\IncidentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $incident`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/fleet/incidents/{id}/pay`

- **Route Name**: `api.v1.fleet.incidents.pay`
- **Action**: `Modules\Fleet\Http\Controllers\IncidentController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\PayIncidentRequest`
  - **Regole**:
    - `paid_on`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\IncidentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `kind`: `$this->kind`
  - `occurred_on`: `$this->occurred_on->toDateString()`
  - `reference`: `$this->reference`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `payment_status`: `$this->payment_status`
  - `due_on`: `$this->due_on?->toDateString()`
  - `paid_on`: `$this->paid_on?->toDateString()`
  - `is_overdue`: `IncidentService::isOverdue($this->resource)`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $incident`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate', 'employee']`
- **Service / Action Calls**: `$this->incidents->pay()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/pool-bookings`

- **Route Name**: `api.v1.fleet.pool-bookings.index`
- **Action**: `Modules\Fleet\Http\Controllers\PoolBookingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `vehicle_id`: `['nullable', 'uuid']`
  - `employee_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in(PoolBookingStatus::values())]`
  - `from`: `['nullable', 'date']`
  - `to`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\PoolBookingResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `start_datetime`: `$this->start_datetime->toIso8601String()`
  - `end_datetime`: `$this->end_datetime->toIso8601String()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `distance_km`: `$this->start_odometer_km !== null && $this->end_odometer_km !== null ? $this->end_odometer_km - $this->start_odometer_km : null`
  - `purpose`: `$this->purpose`
  - `damage_check_notes`: `$this->damage_check_notes`
  - `status`: `$this->status`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetPoolBooking::class`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate,make,model', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/pool-bookings`

- **Route Name**: `api.v1.fleet.pool-bookings.store`
- **Action**: `Modules\Fleet\Http\Controllers\PoolBookingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\BookPoolVehicleRequest`
  - **Regole**:
    - `vehicle_id`: `['required', 'uuid', $this->ownRow('fleet_vehicles')]`
    - `employee_id`: `['required', 'uuid', $this->ownRow('hr_employees')]`
    - `start_datetime`: `['required', 'date']`
    - `end_datetime`: `['required', 'date', 'after:start_datetime']`
    - `purpose`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\PoolBookingResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `start_datetime`: `$this->start_datetime->toIso8601String()`
  - `end_datetime`: `$this->end_datetime->toIso8601String()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `distance_km`: `$this->start_odometer_km !== null && $this->end_odometer_km !== null ? $this->end_odometer_km - $this->start_odometer_km : null`
  - `purpose`: `$this->purpose`
  - `damage_check_notes`: `$this->damage_check_notes`
  - `status`: `$this->status`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetPoolBooking::class`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate,make,model', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/pool-bookings/availability`

- **Route Name**: `api.v1.fleet.pool-bookings.availability`
- **Action**: `Modules\Fleet\Http\Controllers\PoolBookingController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['required', 'date']`
  - `to`: `['required', 'date', 'after:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\PoolBookingResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `start_datetime`: `$this->start_datetime->toIso8601String()`
  - `end_datetime`: `$this->end_datetime->toIso8601String()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `distance_km`: `$this->start_odometer_km !== null && $this->end_odometer_km !== null ? $this->end_odometer_km - $this->start_odometer_km : null`
  - `purpose`: `$this->purpose`
  - `damage_check_notes`: `$this->damage_check_notes`
  - `status`: `$this->status`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
- **JsonResource**: `Modules\Fleet\Http\Resources\VehicleResource`
  - `id`: `$this->id`
  - `license_plate`: `$this->license_plate`
  - `vin`: `$this->vin`
  - `make`: `$this->make`
  - `model`: `$this->model`
  - `model_year`: `$this->model_year`
  - `vehicle_type`: `$this->vehicle_type`
  - `fuel_type`: `$this->fuel_type`
  - `status`: `$this->status`
  - `initial_odometer_km`: `$this->initial_odometer_km`
  - `odometer_km`: `$this->odometer_km`
  - `ownership`: `$this->ownership`
  - `acquired_on`: `$this->acquired_on?->toDateString()`
  - `contract_ends_on`: `$this->contract_ends_on?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `currency`: `$this->currency`
  - `asset_id`: `$this->asset_id`
  - `notes`: `$this->notes`
  - `current_odometer_km`: `$this->odometer_km`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `assignment_date`: `$this->assignment_date?->toDateString()`
  - `powertrain_type`: `$this->powertrain_type`
  - `co2_emissions_g_per_km`: `$this->co2_emissions_g_per_km`
  - `aci_annual_tariff_per_km`: `$this->aci_annual_tariff_per_km`
  - `acquisition_type`: `$this->acquisition_type`
  - `purchase_or_catalog_price_gross`: `$this->purchase_or_catalog_price_gross`
  - `purchase_price_net_vat`: `$this->purchase_price_net_vat`
  - `contract_start_date`: `$this->contract_start_date?->toDateString()`
  - `contract_start_odometer_km`: `$this->contract_start_odometer_km`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `cost_center_id`: `$this->cost_center_id`
  - `assigned_employee_id`: `$this->whenLoaded('openAssignment', fn(): ?string => $this->openAssignment?->employee_id)`
  - `lease_cap`: `$this->when($this->contract_mileage_limit_km !== null, fn(): ?array => app(LeaseCapService::class)->projection($this->resource))`
  - `current_assignment`: `$this->whenLoaded('openAssignment', fn(): ?AssignmentResource => $this->openAssignment !== null ? new AssignmentResource($this->openAssignment) : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Fleet\Http\Resources\AssignmentResource`**:
    - `id`: `$this->id`
    - `vehicle_id`: `$this->vehicle_id`
    - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
    - `driver_label`: `$this->driver_label`
    - `starts_on`: `$this->starts_on->toDateString()`
    - `ends_on`: `$this->ends_on?->toDateString()`
    - `start_odometer_km`: `$this->start_odometer_km`
    - `end_odometer_km`: `$this->end_odometer_km`
    - `is_open`: `$this->ends_on === null`
    - `notes`: `$this->notes`
    - `usage_classification`: `$this->usage_classification`
    - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetPoolBooking::class`
- **Service / Action Calls**: `$this->bookings->availability()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/pool-bookings/{id}/cancel`

- **Route Name**: `api.v1.fleet.pool-bookings.cancel`
- **Action**: `Modules\Fleet\Http\Controllers\PoolBookingController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\CancelPoolBookingRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\PoolBookingResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `start_datetime`: `$this->start_datetime->toIso8601String()`
  - `end_datetime`: `$this->end_datetime->toIso8601String()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `distance_km`: `$this->start_odometer_km !== null && $this->end_odometer_km !== null ? $this->end_odometer_km - $this->start_odometer_km : null`
  - `purpose`: `$this->purpose`
  - `damage_check_notes`: `$this->damage_check_notes`
  - `status`: `$this->status`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $booking`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate,make,model', 'employee']`
- **Service / Action Calls**: `$this->bookings->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/pool-bookings/{id}/complete`

- **Route Name**: `api.v1.fleet.pool-bookings.complete`
- **Action**: `Modules\Fleet\Http\Controllers\PoolBookingController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\CompletePoolBookingRequest`
  - **Regole**:
    - `end_odometer_km`: `['required', 'integer', 'min:0', 'max:9999999']`
    - `start_odometer_km`: `['nullable', 'integer', 'min:0', 'max:9999999']`
    - `damage_check_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\PoolBookingResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `start_datetime`: `$this->start_datetime->toIso8601String()`
  - `end_datetime`: `$this->end_datetime->toIso8601String()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `distance_km`: `$this->start_odometer_km !== null && $this->end_odometer_km !== null ? $this->end_odometer_km - $this->start_odometer_km : null`
  - `purpose`: `$this->purpose`
  - `damage_check_notes`: `$this->damage_check_notes`
  - `status`: `$this->status`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $booking`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate,make,model', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/pool-bookings/{id}/start`

- **Route Name**: `api.v1.fleet.pool-bookings.start`
- **Action**: `Modules\Fleet\Http\Controllers\PoolBookingController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\StartPoolBookingRequest`
  - **Regole**:
    - `start_odometer_km`: `['nullable', 'integer', 'min:0', 'max:9999999']`
    - `damage_check_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\PoolBookingResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `start_datetime`: `$this->start_datetime->toIso8601String()`
  - `end_datetime`: `$this->end_datetime->toIso8601String()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `distance_km`: `$this->start_odometer_km !== null && $this->end_odometer_km !== null ? $this->end_odometer_km - $this->start_odometer_km : null`
  - `purpose`: `$this->purpose`
  - `damage_check_notes`: `$this->damage_check_notes`
  - `status`: `$this->status`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $booking`
- **Eager Loading (`with`/`load`)**: `['vehicle:id,license_plate,make,model', 'employee']`
- **Service / Action Calls**: `$this->bookings->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/scheduled-services`

- **Route Name**: `api.v1.fleet.scheduled-services.index`
- **Action**: `Modules\Fleet\Http\Controllers\ScheduledServiceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `vehicle_id`: `['nullable', 'uuid']`
  - `overdue`: `['nullable', 'boolean']`
  - `active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\ScheduledServiceResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$vehicle !== null ? ['id' => $vehicle->id, 'license_plate' => $vehicle->license_plate, 'odometer_km' => $vehicle->odometer_km] : null`
  - `name`: `$this->name`
  - `service_type`: `$this->service_type`
  - `interval_days`: `$this->interval_days`
  - `interval_km`: `$this->interval_km`
  - `last_service_on`: `$this->last_service_on?->toDateString()`
  - `last_service_km`: `$this->last_service_km`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `next_due_km`: `$this->next_due_km`
  - `is_active`: `$this->is_active`
  - `__spread_12__`: `$vehicle !== null ? app(ScheduledServiceService::class)->dueStatus($this->resource, $vehicle) : ['days_to_due' => null, 'km_to_due' => null, 'is_overdue' => false]`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetScheduledService::class`
- **Eager Loading (`with`/`load`)**: `'vehicle'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/scheduled-services`

- **Route Name**: `api.v1.fleet.scheduled-services.store`
- **Action**: `Modules\Fleet\Http\Controllers\ScheduledServiceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\ScheduledServiceRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:160'], 'service_type' => ['sometimes', Rule::in(FleetServiceRecord::Types)], 'interval_days' => ['nullable', 'integer', 'min:1', 'max:3650'], 'interval_km' => ['nullable', 'integer', 'min:1', 'max:1000000'], 'last_service_on' => ['nullable', 'date_format:Y-m-d'], 'last_service_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'next_due_on' => ['nullable', 'date_format:Y-m-d'], 'next_due_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\ScheduledServiceResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$vehicle !== null ? ['id' => $vehicle->id, 'license_plate' => $vehicle->license_plate, 'odometer_km' => $vehicle->odometer_km] : null`
  - `name`: `$this->name`
  - `service_type`: `$this->service_type`
  - `interval_days`: `$this->interval_days`
  - `interval_km`: `$this->interval_km`
  - `last_service_on`: `$this->last_service_on?->toDateString()`
  - `last_service_km`: `$this->last_service_km`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `next_due_km`: `$this->next_due_km`
  - `is_active`: `$this->is_active`
  - `__spread_12__`: `$vehicle !== null ? app(ScheduledServiceService::class)->dueStatus($this->resource, $vehicle) : ['days_to_due' => null, 'km_to_due' => null, 'is_overdue' => false]`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetScheduledService::class`
- **Eager Loading (`with`/`load`)**: `'vehicle'`
- **Service / Action Calls**: `$this->schedules->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/scheduled-services/{id}`

- **Route Name**: `api.v1.fleet.scheduled-services.show`
- **Action**: `Modules\Fleet\Http\Controllers\ScheduledServiceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Fleet\Http\Resources\ScheduledServiceResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$vehicle !== null ? ['id' => $vehicle->id, 'license_plate' => $vehicle->license_plate, 'odometer_km' => $vehicle->odometer_km] : null`
  - `name`: `$this->name`
  - `service_type`: `$this->service_type`
  - `interval_days`: `$this->interval_days`
  - `interval_km`: `$this->interval_km`
  - `last_service_on`: `$this->last_service_on?->toDateString()`
  - `last_service_km`: `$this->last_service_km`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `next_due_km`: `$this->next_due_km`
  - `is_active`: `$this->is_active`
  - `__spread_12__`: `$vehicle !== null ? app(ScheduledServiceService::class)->dueStatus($this->resource, $vehicle) : ['days_to_due' => null, 'km_to_due' => null, 'is_overdue' => false]`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $schedule`
- **Eager Loading (`with`/`load`)**: `'vehicle'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fleet/scheduled-services/{id}`

- **Route Name**: `api.v1.fleet.scheduled-services.update`
- **Action**: `Modules\Fleet\Http\Controllers\ScheduledServiceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\ScheduledServiceRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:160'], 'service_type' => ['sometimes', Rule::in(FleetServiceRecord::Types)], 'interval_days' => ['nullable', 'integer', 'min:1', 'max:3650'], 'interval_km' => ['nullable', 'integer', 'min:1', 'max:1000000'], 'last_service_on' => ['nullable', 'date_format:Y-m-d'], 'last_service_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'next_due_on' => ['nullable', 'date_format:Y-m-d'], 'next_due_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\ScheduledServiceResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$vehicle !== null ? ['id' => $vehicle->id, 'license_plate' => $vehicle->license_plate, 'odometer_km' => $vehicle->odometer_km] : null`
  - `name`: `$this->name`
  - `service_type`: `$this->service_type`
  - `interval_days`: `$this->interval_days`
  - `interval_km`: `$this->interval_km`
  - `last_service_on`: `$this->last_service_on?->toDateString()`
  - `last_service_km`: `$this->last_service_km`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `next_due_km`: `$this->next_due_km`
  - `is_active`: `$this->is_active`
  - `__spread_12__`: `$vehicle !== null ? app(ScheduledServiceService::class)->dueStatus($this->resource, $vehicle) : ['days_to_due' => null, 'km_to_due' => null, 'is_overdue' => false]`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $schedule`
- **Eager Loading (`with`/`load`)**: `'vehicle'`
- **Service / Action Calls**: `$this->schedules->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fleet/scheduled-services/{id}`

- **Route Name**: `api.v1.fleet.scheduled-services.destroy`
- **Action**: `Modules\Fleet\Http\Controllers\ScheduledServiceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $schedule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/services`

- **Route Name**: `api.v1.fleet.services.index`
- **Action**: `Modules\Fleet\Http\Controllers\ServiceRecordController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `vehicle_id`: `['nullable', 'uuid']`
  - `service_type`: `['nullable', Rule::in(FleetServiceRecord::Types)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\ServiceRecordResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `scheduled_service_id`: `$this->scheduled_service_id`
  - `service_type`: `$this->service_type`
  - `service_date`: `$this->service_date->toDateString()`
  - `odometer_km`: `$this->odometer_km`
  - `vendor`: `$this->vendor`
  - `description`: `$this->description`
  - `reference`: `$this->reference`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetServiceRecord::class`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/services`

- **Route Name**: `api.v1.fleet.services.store`
- **Action**: `Modules\Fleet\Http\Controllers\ServiceRecordController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\ServiceRecordRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['scheduled_service_id' => ['nullable', 'uuid'], 'service_type' => ['sometimes', Rule::in(FleetServiceRecord::Types)], 'service_date' => ['required', 'date_format:Y-m-d'], 'odometer_km' => ['required', 'integer', 'min:0', 'max:9999999'], 'vendor' => ['nullable', 'string', 'max:160'], 'description' => ['required', 'string', 'max:255'], 'reference' => ['nullable', 'string', 'max:80'], 'cost' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\ServiceRecordResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `scheduled_service_id`: `$this->scheduled_service_id`
  - `service_type`: `$this->service_type`
  - `service_date`: `$this->service_date->toDateString()`
  - `odometer_km`: `$this->odometer_km`
  - `vendor`: `$this->vendor`
  - `description`: `$this->description`
  - `reference`: `$this->reference`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetServiceRecord::class`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate'`
- **Service / Action Calls**: `$this->records->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/services/{id}`

- **Route Name**: `api.v1.fleet.services.show`
- **Action**: `Modules\Fleet\Http\Controllers\ServiceRecordController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Fleet\Http\Resources\ServiceRecordResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `scheduled_service_id`: `$this->scheduled_service_id`
  - `service_type`: `$this->service_type`
  - `service_date`: `$this->service_date->toDateString()`
  - `odometer_km`: `$this->odometer_km`
  - `vendor`: `$this->vendor`
  - `description`: `$this->description`
  - `reference`: `$this->reference`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fleet/services/{id}`

- **Route Name**: `api.v1.fleet.services.update`
- **Action**: `Modules\Fleet\Http\Controllers\ServiceRecordController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\ServiceRecordRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['scheduled_service_id' => ['nullable', 'uuid'], 'service_type' => ['sometimes', Rule::in(FleetServiceRecord::Types)], 'service_date' => ['required', 'date_format:Y-m-d'], 'odometer_km' => ['required', 'integer', 'min:0', 'max:9999999'], 'vendor' => ['nullable', 'string', 'max:160'], 'description' => ['required', 'string', 'max:255'], 'reference' => ['nullable', 'string', 'max:80'], 'cost' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\ServiceRecordResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `scheduled_service_id`: `$this->scheduled_service_id`
  - `service_type`: `$this->service_type`
  - `service_date`: `$this->service_date->toDateString()`
  - `odometer_km`: `$this->odometer_km`
  - `vendor`: `$this->vendor`
  - `description`: `$this->description`
  - `reference`: `$this->reference`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `'vehicle:id,license_plate'`
- **Service / Action Calls**: `$this->records->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fleet/services/{id}`

- **Route Name**: `api.v1.fleet.services.destroy`
- **Action**: `Modules\Fleet\Http\Controllers\ServiceRecordController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->records->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/vehicles`

- **Route Name**: `api.v1.fleet.vehicles.index`
- **Action**: `Modules\Fleet\Http\Controllers\VehicleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(FleetVehicle::Statuses)]`
  - `vehicle_type`: `['nullable', Rule::in(FleetVehicle::Types)]`
  - `fuel_type`: `['nullable', Rule::in(FleetVehicle::FuelTypes)]`
  - `ownership`: `['nullable', Rule::in(FleetVehicle::Ownerships)]`
  - `powertrain_type`: `['nullable', Rule::in(PowertrainType::values())]`
  - `usage_classification`: `['nullable', Rule::in(UsageClassification::values())]`
  - `fiscal_jurisdiction`: `['nullable', Rule::in(FiscalJurisdiction::values())]`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\VehicleResource`
  - `id`: `$this->id`
  - `license_plate`: `$this->license_plate`
  - `vin`: `$this->vin`
  - `make`: `$this->make`
  - `model`: `$this->model`
  - `model_year`: `$this->model_year`
  - `vehicle_type`: `$this->vehicle_type`
  - `fuel_type`: `$this->fuel_type`
  - `status`: `$this->status`
  - `initial_odometer_km`: `$this->initial_odometer_km`
  - `odometer_km`: `$this->odometer_km`
  - `ownership`: `$this->ownership`
  - `acquired_on`: `$this->acquired_on?->toDateString()`
  - `contract_ends_on`: `$this->contract_ends_on?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `currency`: `$this->currency`
  - `asset_id`: `$this->asset_id`
  - `notes`: `$this->notes`
  - `current_odometer_km`: `$this->odometer_km`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `assignment_date`: `$this->assignment_date?->toDateString()`
  - `powertrain_type`: `$this->powertrain_type`
  - `co2_emissions_g_per_km`: `$this->co2_emissions_g_per_km`
  - `aci_annual_tariff_per_km`: `$this->aci_annual_tariff_per_km`
  - `acquisition_type`: `$this->acquisition_type`
  - `purchase_or_catalog_price_gross`: `$this->purchase_or_catalog_price_gross`
  - `purchase_price_net_vat`: `$this->purchase_price_net_vat`
  - `contract_start_date`: `$this->contract_start_date?->toDateString()`
  - `contract_start_odometer_km`: `$this->contract_start_odometer_km`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `cost_center_id`: `$this->cost_center_id`
  - `assigned_employee_id`: `$this->whenLoaded('openAssignment', fn(): ?string => $this->openAssignment?->employee_id)`
  - `lease_cap`: `$this->when($this->contract_mileage_limit_km !== null, fn(): ?array => app(LeaseCapService::class)->projection($this->resource))`
  - `current_assignment`: `$this->whenLoaded('openAssignment', fn(): ?AssignmentResource => $this->openAssignment !== null ? new AssignmentResource($this->openAssignment) : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Fleet\Http\Resources\AssignmentResource`**:
    - `id`: `$this->id`
    - `vehicle_id`: `$this->vehicle_id`
    - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
    - `driver_label`: `$this->driver_label`
    - `starts_on`: `$this->starts_on->toDateString()`
    - `ends_on`: `$this->ends_on?->toDateString()`
    - `start_odometer_km`: `$this->start_odometer_km`
    - `end_odometer_km`: `$this->end_odometer_km`
    - `is_open`: `$this->ends_on === null`
    - `notes`: `$this->notes`
    - `usage_classification`: `$this->usage_classification`
    - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FleetVehicle::class`
- **Eager Loading (`with`/`load`)**: `'openAssignment.employee'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fleet/vehicles`

- **Route Name**: `api.v1.fleet.vehicles.store`
- **Action**: `Modules\Fleet\Http\Controllers\VehicleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\VehicleRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['license_plate' => ['required', 'string', 'max:20'], 'vin' => ['nullable', 'string', 'max:32'], 'make' => ['required', 'string', 'max:80'], 'model' => ['required', 'string', 'max:80'], 'model_year' => ['nullable', 'integer', 'min:1950', 'max:2100'], 'vehicle_type' => ['sometimes', Rule::in(FleetVehicle::Types)], 'fuel_type' => ['sometimes', Rule::in(FleetVehicle::FuelTypes)], 'status' => ['sometimes', Rule::in(FleetVehicle::Statuses)], 'odometer_km' => ['sometimes', 'integer', 'min:0', 'max:9999999'], 'ownership' => ['sometimes', Rule::in(FleetVehicle::Ownerships)], 'acquired_on' => ['nullable', 'date_format:Y-m-d'], 'contract_ends_on' => array_filter(['nullable', 'date_format:Y-m-d', $this->filled('acquired_on') ? 'after_or_equal:acquired_on' : null]), 'purchase_value' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'asset_id' => ['nullable', 'uuid'], 'legal_entity_id' => ['nullable', 'uuid'], 'fiscal_jurisdiction' => ['sometimes', Rule::in(FiscalJurisdiction::values())], 'registration_date' => ['nullable', 'date_format:Y-m-d'], 'powertrain_type' => ['sometimes', Rule::in(PowertrainType::values())], 'co2_emissions_g_per_km' => ['nullable', 'integer', 'min:0', 'max:1000'], 'aci_annual_tariff_per_km' => ['nullable', 'numeric', 'min:0', 'max:1000'], 'acquisition_type' => ['sometimes', Rule::in(AcquisitionType::values())], 'purchase_or_catalog_price_gross' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'purchase_price_net_vat' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'contract_start_date' => ['nullable', 'date_format:Y-m-d'], 'contract_start_odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'contract_mileage_limit_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'cost_center_id' => ['nullable', 'uuid'], 'usage_classification' => ['sometimes', Rule::in(UsageClassification::values())], 'employee_monthly_withholding_gross' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\VehicleResource`
  - `id`: `$this->id`
  - `license_plate`: `$this->license_plate`
  - `vin`: `$this->vin`
  - `make`: `$this->make`
  - `model`: `$this->model`
  - `model_year`: `$this->model_year`
  - `vehicle_type`: `$this->vehicle_type`
  - `fuel_type`: `$this->fuel_type`
  - `status`: `$this->status`
  - `initial_odometer_km`: `$this->initial_odometer_km`
  - `odometer_km`: `$this->odometer_km`
  - `ownership`: `$this->ownership`
  - `acquired_on`: `$this->acquired_on?->toDateString()`
  - `contract_ends_on`: `$this->contract_ends_on?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `currency`: `$this->currency`
  - `asset_id`: `$this->asset_id`
  - `notes`: `$this->notes`
  - `current_odometer_km`: `$this->odometer_km`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `assignment_date`: `$this->assignment_date?->toDateString()`
  - `powertrain_type`: `$this->powertrain_type`
  - `co2_emissions_g_per_km`: `$this->co2_emissions_g_per_km`
  - `aci_annual_tariff_per_km`: `$this->aci_annual_tariff_per_km`
  - `acquisition_type`: `$this->acquisition_type`
  - `purchase_or_catalog_price_gross`: `$this->purchase_or_catalog_price_gross`
  - `purchase_price_net_vat`: `$this->purchase_price_net_vat`
  - `contract_start_date`: `$this->contract_start_date?->toDateString()`
  - `contract_start_odometer_km`: `$this->contract_start_odometer_km`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `cost_center_id`: `$this->cost_center_id`
  - `assigned_employee_id`: `$this->whenLoaded('openAssignment', fn(): ?string => $this->openAssignment?->employee_id)`
  - `lease_cap`: `$this->when($this->contract_mileage_limit_km !== null, fn(): ?array => app(LeaseCapService::class)->projection($this->resource))`
  - `current_assignment`: `$this->whenLoaded('openAssignment', fn(): ?AssignmentResource => $this->openAssignment !== null ? new AssignmentResource($this->openAssignment) : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Fleet\Http\Resources\AssignmentResource`**:
    - `id`: `$this->id`
    - `vehicle_id`: `$this->vehicle_id`
    - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
    - `driver_label`: `$this->driver_label`
    - `starts_on`: `$this->starts_on->toDateString()`
    - `ends_on`: `$this->ends_on?->toDateString()`
    - `start_odometer_km`: `$this->start_odometer_km`
    - `end_odometer_km`: `$this->end_odometer_km`
    - `is_open`: `$this->ends_on === null`
    - `notes`: `$this->notes`
    - `usage_classification`: `$this->usage_classification`
    - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FleetVehicle::class`
- **Service / Action Calls**: `$this->vehicles->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/vehicles/{id}`

- **Route Name**: `api.v1.fleet.vehicles.show`
- **Action**: `Modules\Fleet\Http\Controllers\VehicleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Fleet\Http\Resources\VehicleResource`
  - `id`: `$this->id`
  - `license_plate`: `$this->license_plate`
  - `vin`: `$this->vin`
  - `make`: `$this->make`
  - `model`: `$this->model`
  - `model_year`: `$this->model_year`
  - `vehicle_type`: `$this->vehicle_type`
  - `fuel_type`: `$this->fuel_type`
  - `status`: `$this->status`
  - `initial_odometer_km`: `$this->initial_odometer_km`
  - `odometer_km`: `$this->odometer_km`
  - `ownership`: `$this->ownership`
  - `acquired_on`: `$this->acquired_on?->toDateString()`
  - `contract_ends_on`: `$this->contract_ends_on?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `currency`: `$this->currency`
  - `asset_id`: `$this->asset_id`
  - `notes`: `$this->notes`
  - `current_odometer_km`: `$this->odometer_km`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `assignment_date`: `$this->assignment_date?->toDateString()`
  - `powertrain_type`: `$this->powertrain_type`
  - `co2_emissions_g_per_km`: `$this->co2_emissions_g_per_km`
  - `aci_annual_tariff_per_km`: `$this->aci_annual_tariff_per_km`
  - `acquisition_type`: `$this->acquisition_type`
  - `purchase_or_catalog_price_gross`: `$this->purchase_or_catalog_price_gross`
  - `purchase_price_net_vat`: `$this->purchase_price_net_vat`
  - `contract_start_date`: `$this->contract_start_date?->toDateString()`
  - `contract_start_odometer_km`: `$this->contract_start_odometer_km`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `cost_center_id`: `$this->cost_center_id`
  - `assigned_employee_id`: `$this->whenLoaded('openAssignment', fn(): ?string => $this->openAssignment?->employee_id)`
  - `lease_cap`: `$this->when($this->contract_mileage_limit_km !== null, fn(): ?array => app(LeaseCapService::class)->projection($this->resource))`
  - `current_assignment`: `$this->whenLoaded('openAssignment', fn(): ?AssignmentResource => $this->openAssignment !== null ? new AssignmentResource($this->openAssignment) : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Fleet\Http\Resources\AssignmentResource`**:
    - `id`: `$this->id`
    - `vehicle_id`: `$this->vehicle_id`
    - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
    - `driver_label`: `$this->driver_label`
    - `starts_on`: `$this->starts_on->toDateString()`
    - `ends_on`: `$this->ends_on?->toDateString()`
    - `start_odometer_km`: `$this->start_odometer_km`
    - `end_odometer_km`: `$this->end_odometer_km`
    - `is_open`: `$this->ends_on === null`
    - `notes`: `$this->notes`
    - `usage_classification`: `$this->usage_classification`
    - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $vehicle`
- **Eager Loading (`with`/`load`)**: `'openAssignment.employee'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fleet/vehicles/{id}`

- **Route Name**: `api.v1.fleet.vehicles.update`
- **Action**: `Modules\Fleet\Http\Controllers\VehicleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\VehicleRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['license_plate' => ['required', 'string', 'max:20'], 'vin' => ['nullable', 'string', 'max:32'], 'make' => ['required', 'string', 'max:80'], 'model' => ['required', 'string', 'max:80'], 'model_year' => ['nullable', 'integer', 'min:1950', 'max:2100'], 'vehicle_type' => ['sometimes', Rule::in(FleetVehicle::Types)], 'fuel_type' => ['sometimes', Rule::in(FleetVehicle::FuelTypes)], 'status' => ['sometimes', Rule::in(FleetVehicle::Statuses)], 'odometer_km' => ['sometimes', 'integer', 'min:0', 'max:9999999'], 'ownership' => ['sometimes', Rule::in(FleetVehicle::Ownerships)], 'acquired_on' => ['nullable', 'date_format:Y-m-d'], 'contract_ends_on' => array_filter(['nullable', 'date_format:Y-m-d', $this->filled('acquired_on') ? 'after_or_equal:acquired_on' : null]), 'purchase_value' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'asset_id' => ['nullable', 'uuid'], 'legal_entity_id' => ['nullable', 'uuid'], 'fiscal_jurisdiction' => ['sometimes', Rule::in(FiscalJurisdiction::values())], 'registration_date' => ['nullable', 'date_format:Y-m-d'], 'powertrain_type' => ['sometimes', Rule::in(PowertrainType::values())], 'co2_emissions_g_per_km' => ['nullable', 'integer', 'min:0', 'max:1000'], 'aci_annual_tariff_per_km' => ['nullable', 'numeric', 'min:0', 'max:1000'], 'acquisition_type' => ['sometimes', Rule::in(AcquisitionType::values())], 'purchase_or_catalog_price_gross' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'purchase_price_net_vat' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'contract_start_date' => ['nullable', 'date_format:Y-m-d'], 'contract_start_odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'contract_mileage_limit_km' => ['nullable', 'integer', 'min:0', 'max:9999999'], 'cost_center_id' => ['nullable', 'uuid'], 'usage_classification' => ['sometimes', Rule::in(UsageClassification::values())], 'employee_monthly_withholding_gross' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\VehicleResource`
  - `id`: `$this->id`
  - `license_plate`: `$this->license_plate`
  - `vin`: `$this->vin`
  - `make`: `$this->make`
  - `model`: `$this->model`
  - `model_year`: `$this->model_year`
  - `vehicle_type`: `$this->vehicle_type`
  - `fuel_type`: `$this->fuel_type`
  - `status`: `$this->status`
  - `initial_odometer_km`: `$this->initial_odometer_km`
  - `odometer_km`: `$this->odometer_km`
  - `ownership`: `$this->ownership`
  - `acquired_on`: `$this->acquired_on?->toDateString()`
  - `contract_ends_on`: `$this->contract_ends_on?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `currency`: `$this->currency`
  - `asset_id`: `$this->asset_id`
  - `notes`: `$this->notes`
  - `current_odometer_km`: `$this->odometer_km`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `assignment_date`: `$this->assignment_date?->toDateString()`
  - `powertrain_type`: `$this->powertrain_type`
  - `co2_emissions_g_per_km`: `$this->co2_emissions_g_per_km`
  - `aci_annual_tariff_per_km`: `$this->aci_annual_tariff_per_km`
  - `acquisition_type`: `$this->acquisition_type`
  - `purchase_or_catalog_price_gross`: `$this->purchase_or_catalog_price_gross`
  - `purchase_price_net_vat`: `$this->purchase_price_net_vat`
  - `contract_start_date`: `$this->contract_start_date?->toDateString()`
  - `contract_start_odometer_km`: `$this->contract_start_odometer_km`
  - `contract_mileage_limit_km`: `$this->contract_mileage_limit_km`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `cost_center_id`: `$this->cost_center_id`
  - `assigned_employee_id`: `$this->whenLoaded('openAssignment', fn(): ?string => $this->openAssignment?->employee_id)`
  - `lease_cap`: `$this->when($this->contract_mileage_limit_km !== null, fn(): ?array => app(LeaseCapService::class)->projection($this->resource))`
  - `current_assignment`: `$this->whenLoaded('openAssignment', fn(): ?AssignmentResource => $this->openAssignment !== null ? new AssignmentResource($this->openAssignment) : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Fleet\Http\Resources\AssignmentResource`**:
    - `id`: `$this->id`
    - `vehicle_id`: `$this->vehicle_id`
    - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
    - `driver_label`: `$this->driver_label`
    - `starts_on`: `$this->starts_on->toDateString()`
    - `ends_on`: `$this->ends_on?->toDateString()`
    - `start_odometer_km`: `$this->start_odometer_km`
    - `end_odometer_km`: `$this->end_odometer_km`
    - `is_open`: `$this->ends_on === null`
    - `notes`: `$this->notes`
    - `usage_classification`: `$this->usage_classification`
    - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $vehicle`
- **Eager Loading (`with`/`load`)**: `'openAssignment.employee'`
- **Service / Action Calls**: `$this->vehicles->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fleet/vehicles/{id}`

- **Route Name**: `api.v1.fleet.vehicles.destroy`
- **Action**: `Modules\Fleet\Http\Controllers\VehicleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $vehicle`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/fleet/vehicles/{id}/assign`

- **Route Name**: `api.v1.fleet.vehicles.assign`
- **Action**: `Modules\Fleet\Http\Controllers\VehicleAssignCommandController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Fleet\Http\Requests\AssignVehicleRequest`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid', $this->ownRow('hr_employees')]`
    - `driver_label`: `['nullable', 'string', 'max:120', 'required_without:employee_id']`
    - `effective_date`: `['required', 'date_format:Y-m-d']`
    - `usage_classification`: `['required', Rule::in(UsageClassification::values())]`
    - `employee_monthly_withholding_gross`: `['sometimes', 'numeric', 'min:0', 'max:9999999999']`
    - `odometer_km`: `['nullable', 'integer', 'min:0', 'max:9999999']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Fleet\Http\Resources\AssignmentResource`
  - `id`: `$this->id`
  - `vehicle_id`: `$this->vehicle_id`
  - `vehicle`: `$this->whenLoaded('vehicle', fn(): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null)`
  - `driver_label`: `$this->driver_label`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `start_odometer_km`: `$this->start_odometer_km`
  - `end_odometer_km`: `$this->end_odometer_km`
  - `is_open`: `$this->ends_on === null`
  - `notes`: `$this->notes`
  - `usage_classification`: `$this->usage_classification`
  - `employee_monthly_withholding_gross`: `$this->employee_monthly_withholding_gross`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $vehicle`
- **Eager Loading (`with`/`load`)**: `['vehicle', 'employee']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fleet/vehicles/{id}/costs`

- **Route Name**: `api.v1.fleet.vehicles.costs`
- **Action**: `Modules\Fleet\Http\Controllers\VehicleController@costs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fleet`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->dashboard->costsOf($vehicle)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $vehicle`
- **Service / Action Calls**: `$this->dashboard->costsOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

