# Modulo: DAIRY CHEESE MANUFACTURING

Totale endpoint: **58**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/dairy-cheese/breeders` | `dairy-cheese.breeders.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\BreederController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/breeders` | `dairy-cheese.breeders.store` | `Modules\DairyCheeseManufacturing\Http\Controllers\BreederController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/breeders/{id}` | `dairy-cheese.breeders.show` | `Modules\DairyCheeseManufacturing\Http\Controllers\BreederController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `PUT` | `/api/v1/dairy-cheese/breeders/{id}` | `dairy-cheese.breeders.update` | `Modules\DairyCheeseManufacturing\Http\Controllers\BreederController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `DELETE` | `/api/v1/dairy-cheese/breeders/{id}` | `dairy-cheese.breeders.destroy` | `Modules\DairyCheeseManufacturing\Http\Controllers\BreederController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/care-logs` | `dairy-cheese.care-logs.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\CareController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/care-logs` | `dairy-cheese.care-logs.store` | `Modules\DairyCheeseManufacturing\Http\Controllers\CareController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/care-logs/execute-batch` | `dairy-cheese.care-logs.execute-batch` | `Modules\DairyCheeseManufacturing\Http\Controllers\CareController@executeBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/care-logs/{id}/execute` | `dairy-cheese.care-logs.execute` | `Modules\DairyCheeseManufacturing\Http\Controllers\CareController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/dashboard` | `dairy-cheese.dashboard` | `Modules\DairyCheeseManufacturing\Http\Controllers\DashboardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/deliveries` | `dairy-cheese.deliveries.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/deliveries` | `dairy-cheese.deliveries.store` | `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/deliveries/bulk` | `dairy-cheese.deliveries.bulk` | `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@bulk` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `DELETE` | `/api/v1/dairy-cheese/deliveries/{id}` | `dairy-cheese.deliveries.destroy` | `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/deliveries/{id}/reject` | `dairy-cheese.deliveries.reject` | `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/deliveries/{id}/release` | `dairy-cheese.deliveries.release` | `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/lookups` | `dairy-cheese.lookups` | `Modules\DairyCheeseManufacturing\Http\Controllers\LookupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/pricing-grids` | `dairy-cheese.pricing-grids.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\PricingGridController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/pricing-grids` | `dairy-cheese.pricing-grids.store` | `Modules\DairyCheeseManufacturing\Http\Controllers\PricingGridController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/pricing-grids/{id}` | `dairy-cheese.pricing-grids.show` | `Modules\DairyCheeseManufacturing\Http\Controllers\PricingGridController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `PUT` | `/api/v1/dairy-cheese/pricing-grids/{id}` | `dairy-cheese.pricing-grids.update` | `Modules\DairyCheeseManufacturing\Http\Controllers\PricingGridController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `DELETE` | `/api/v1/dairy-cheese/pricing-grids/{id}` | `dairy-cheese.pricing-grids.destroy` | `Modules\DairyCheeseManufacturing\Http\Controllers\PricingGridController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/quality-tests` | `dairy-cheese.quality-tests.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\QualityTestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/quality-tests` | `dairy-cheese.quality-tests.store` | `Modules\DairyCheeseManufacturing\Http\Controllers\QualityTestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/quality-tests/import` | `dairy-cheese.quality-tests.import` | `Modules\DairyCheeseManufacturing\Http\Controllers\QualityTestController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/racks` | `dairy-cheese.racks.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\RackController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/racks` | `dairy-cheese.racks.store` | `Modules\DairyCheeseManufacturing\Http\Controllers\RackController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `PUT` | `/api/v1/dairy-cheese/racks/{id}` | `dairy-cheese.racks.update` | `Modules\DairyCheeseManufacturing\Http\Controllers\RackController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/regulatory/generate` | `dairy-cheese.regulatory.generate` | `Modules\DairyCheeseManufacturing\Http\Controllers\RegulatoryController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/regulatory/preview` | `dairy-cheese.regulatory.preview` | `Modules\DairyCheeseManufacturing\Http\Controllers\RegulatoryController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/regulatory/submissions` | `dairy-cheese.regulatory.submissions` | `Modules\DairyCheeseManufacturing\Http\Controllers\RegulatoryController@submissions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/regulatory/submissions/{id}/download` | `dairy-cheese.regulatory.download` | `Modules\DairyCheeseManufacturing\Http\Controllers\RegulatoryController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/regulatory/submissions/{id}/mark-submitted` | `dairy-cheese.regulatory.mark-submitted` | `Modules\DairyCheeseManufacturing\Http\Controllers\RegulatoryController@markSubmitted` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/settlements` | `dairy-cheese.settlements.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\SettlementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/settlements/generate` | `dairy-cheese.settlements.generate` | `Modules\DairyCheeseManufacturing\Http\Controllers\SettlementController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/settlements/{id}` | `dairy-cheese.settlements.show` | `Modules\DairyCheeseManufacturing\Http\Controllers\SettlementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/settlements/{id}/approve` | `dairy-cheese.settlements.approve` | `Modules\DairyCheeseManufacturing\Http\Controllers\SettlementController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/settlements/{id}/document` | `dairy-cheese.settlements.document` | `Modules\DairyCheeseManufacturing\Http\Controllers\SettlementController@document` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/tanks` | `dairy-cheese.tanks.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\TankController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/tanks` | `dairy-cheese.tanks.store` | `Modules\DairyCheeseManufacturing\Http\Controllers\TankController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `PUT` | `/api/v1/dairy-cheese/tanks/{id}` | `dairy-cheese.tanks.update` | `Modules\DairyCheeseManufacturing\Http\Controllers\TankController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/tanks/{id}/clean` | `dairy-cheese.tanks.clean` | `Modules\DairyCheeseManufacturing\Http\Controllers\TankController@clean` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/traceability` | `dairy-cheese.traceability` | `Modules\DairyCheeseManufacturing\Http\Controllers\TraceabilityController@trace` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/traceability/recall-report` | `dairy-cheese.traceability.recall` | `Modules\DairyCheeseManufacturing\Http\Controllers\TraceabilityController@recall` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/vat-batches` | `dairy-cheese.vat-batches.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\VatBatchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/vat-batches` | `dairy-cheese.vat-batches.store` | `Modules\DairyCheeseManufacturing\Http\Controllers\VatBatchController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/vat-batches/{id}` | `dairy-cheese.vat-batches.show` | `Modules\DairyCheeseManufacturing\Http\Controllers\VatBatchController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/vat-batches/{id}/complete` | `dairy-cheese.vat-batches.complete` | `Modules\DairyCheeseManufacturing\Http\Controllers\VatBatchController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `PUT` | `/api/v1/dairy-cheese/vat-batches/{id}/process` | `dairy-cheese.vat-batches.process` | `Modules\DairyCheeseManufacturing\Http\Controllers\VatBatchController@process` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/weight-loss-curves` | `dairy-cheese.curves.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\CurveController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/weight-loss-curves` | `dairy-cheese.curves.store` | `Modules\DairyCheeseManufacturing\Http\Controllers\CurveController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `PUT` | `/api/v1/dairy-cheese/weight-loss-curves/{id}` | `dairy-cheese.curves.update` | `Modules\DairyCheeseManufacturing\Http\Controllers\CurveController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/wheels` | `dairy-cheese.wheels.index` | `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/wheels/sell` | `dairy-cheese.wheels.sell` | `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@sell` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `GET|HEAD` | `/api/v1/dairy-cheese/wheels/{id}` | `dairy-cheese.wheels.show` | `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/wheels/{id}/grade` | `dairy-cheese.wheels.grade` | `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@grade` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/wheels/{id}/move` | `dairy-cheese.wheels.move` | `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@move` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |
| `POST` | `/api/v1/dairy-cheese/wheels/{id}/weigh` | `dairy-cheese.wheels.weigh` | `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@weigh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/dairy-cheese/breeders`

- **Route Name**: `dairy-cheese.breeders.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\BreederController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\BreederResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `contact_id`: `$this->contact_id`
  - `farm_code`: `$this->farm_code`
  - `tvd_number`: `$this->tvd_number`
  - `bdm_number`: `$this->bdm_number`
  - `asl_code`: `$this->asl_code`
  - `cuaa`: `$this->cuaa`
  - `municipality`: `$this->municipality`
  - `canton_or_province`: `$this->canton_or_province`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/breeders`

- **Route Name**: `dairy-cheese.breeders.store`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\BreederController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SaveBreederRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', $this->uniqueIn('dairy_breeders', 'code')]`
    - `name`: `['required', 'string', 'max:200']`
    - `jurisdiction`: `['required', 'in:CH,IT']`
    - `contact_id`: `['nullable', 'uuid', $this->existsIn('contacts')]`
    - `farm_code`: `['nullable', 'string', 'max:40']`
    - `tvd_number`: `['nullable', 'string', 'max:40']`
    - `bdm_number`: `['nullable', 'string', 'max:40']`
    - `asl_code`: `['nullable', 'string', 'max:40']`
    - `cuaa`: `['nullable', 'string', 'max:20']`
    - `municipality`: `['nullable', 'string', 'max:120']`
    - `canton_or_province`: `['nullable', 'string', 'max:10']`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\BreederResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `contact_id`: `$this->contact_id`
  - `farm_code`: `$this->farm_code`
  - `tvd_number`: `$this->tvd_number`
  - `bdm_number`: `$this->bdm_number`
  - `asl_code`: `$this->asl_code`
  - `cuaa`: `$this->cuaa`
  - `municipality`: `$this->municipality`
  - `canton_or_province`: `$this->canton_or_province`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/breeders/{id}`

- **Route Name**: `dairy-cheese.breeders.show`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\BreederController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\BreederResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `contact_id`: `$this->contact_id`
  - `farm_code`: `$this->farm_code`
  - `tvd_number`: `$this->tvd_number`
  - `bdm_number`: `$this->bdm_number`
  - `asl_code`: `$this->asl_code`
  - `cuaa`: `$this->cuaa`
  - `municipality`: `$this->municipality`
  - `canton_or_province`: `$this->canton_or_province`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dairy-cheese/breeders/{id}`

- **Route Name**: `dairy-cheese.breeders.update`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\BreederController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SaveBreederRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', $this->uniqueIn('dairy_breeders', 'code')]`
    - `name`: `['required', 'string', 'max:200']`
    - `jurisdiction`: `['required', 'in:CH,IT']`
    - `contact_id`: `['nullable', 'uuid', $this->existsIn('contacts')]`
    - `farm_code`: `['nullable', 'string', 'max:40']`
    - `tvd_number`: `['nullable', 'string', 'max:40']`
    - `bdm_number`: `['nullable', 'string', 'max:40']`
    - `asl_code`: `['nullable', 'string', 'max:40']`
    - `cuaa`: `['nullable', 'string', 'max:20']`
    - `municipality`: `['nullable', 'string', 'max:120']`
    - `canton_or_province`: `['nullable', 'string', 'max:10']`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\BreederResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `contact_id`: `$this->contact_id`
  - `farm_code`: `$this->farm_code`
  - `tvd_number`: `$this->tvd_number`
  - `bdm_number`: `$this->bdm_number`
  - `asl_code`: `$this->asl_code`
  - `cuaa`: `$this->cuaa`
  - `municipality`: `$this->municipality`
  - `canton_or_province`: `$this->canton_or_province`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dairy-cheese/breeders/{id}`

- **Route Name**: `dairy-cheese.breeders.destroy`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\BreederController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (MilkDelivery::query()->where('breeder_id', $breeder->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/care-logs`

- **Route Name**: `dairy-cheese.care-logs.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\CareController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ViewRequest`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `breeder_id`: `['nullable', 'uuid']`
    - `tank_id`: `['nullable', 'uuid']`
    - `vat_batch_id`: `['nullable', 'uuid']`
    - `rack_id`: `['nullable', 'uuid']`
    - `period`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `status`: `['nullable', 'string', 'max:20']`
    - `grade`: `['nullable', 'string', 'max:20']`
    - `cheese_type`: `['nullable', 'string', 'max:40']`
    - `care_type`: `['nullable', 'string', 'max:20']`
    - `authority`: `['nullable', 'in:dbmilch,sian']`
    - `overdue`: `['nullable', 'boolean']`
    - `age_min`: `['nullable', 'numeric', 'min:0']`
    - `age_max`: `['nullable', 'numeric', 'min:0']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\CareLogResource`
  - `id`: `$this->id`
  - `care_type`: `$this->care_type`
  - `status`: `$this->status`
  - `scope`: `$this->scope`
  - `target_id`: `$this->target_id`
  - `scheduled_for`: `$this->scheduled_for->toDateString()`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `wheels_affected`: `(int) $this->wheels_affected`
  - `performed_by`: `$this->performed_by`
  - `notes`: `$this->notes`
  - `is_overdue`: `app(CareService::class)->isOverdue($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->care->query()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/care-logs`

- **Route Name**: `dairy-cheese.care-logs.store`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\CareController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ScheduleCareRequest`
  - **Regole**:
    - `care_type`: `['required', 'in:brining,turning,brushing,rind_washing,piercing,expert_grading']`
    - `scope`: `['required', 'in:wheel,shelf,rack,batch']`
    - `target_id`: `['required', 'uuid']`
    - `scheduled_for`: `['required', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\CareLogResource`
  - `id`: `$this->id`
  - `care_type`: `$this->care_type`
  - `status`: `$this->status`
  - `scope`: `$this->scope`
  - `target_id`: `$this->target_id`
  - `scheduled_for`: `$this->scheduled_for->toDateString()`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `wheels_affected`: `(int) $this->wheels_affected`
  - `performed_by`: `$this->performed_by`
  - `notes`: `$this->notes`
  - `is_overdue`: `app(CareService::class)->isOverdue($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->care->schedule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/care-logs/execute-batch`

- **Route Name**: `dairy-cheese.care-logs.execute-batch`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\CareController@executeBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ExecuteCareBatchRequest`
  - **Regole**:
    - `care_type`: `['required', 'in:brining,turning,brushing,rind_washing,piercing,expert_grading']`
    - `scope`: `['required', 'in:shelf,rack,batch']`
    - `target_id`: `['required', 'uuid']`
    - `performed_by`: `['nullable', 'string', 'max:200']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\CareLogResource`
  - `id`: `$this->id`
  - `care_type`: `$this->care_type`
  - `status`: `$this->status`
  - `scope`: `$this->scope`
  - `target_id`: `$this->target_id`
  - `scheduled_for`: `$this->scheduled_for->toDateString()`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `wheels_affected`: `(int) $this->wheels_affected`
  - `performed_by`: `$this->performed_by`
  - `notes`: `$this->notes`
  - `is_overdue`: `app(CareService::class)->isOverdue($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/care-logs/{id}/execute`

- **Route Name**: `dairy-cheese.care-logs.execute`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\CareController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ExecuteCareRequest`
  - **Regole**:
    - `performed_by`: `['nullable', 'string', 'max:200']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\CareLogResource`
  - `id`: `$this->id`
  - `care_type`: `$this->care_type`
  - `status`: `$this->status`
  - `scope`: `$this->scope`
  - `target_id`: `$this->target_id`
  - `scheduled_for`: `$this->scheduled_for->toDateString()`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `wheels_affected`: `(int) $this->wheels_affected`
  - `performed_by`: `$this->performed_by`
  - `notes`: `$this->notes`
  - `is_overdue`: `app(CareService::class)->isOverdue($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->care->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/dashboard`

- **Route Name**: `dairy-cheese.dashboard`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\DashboardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ViewRequest`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `breeder_id`: `['nullable', 'uuid']`
    - `tank_id`: `['nullable', 'uuid']`
    - `vat_batch_id`: `['nullable', 'uuid']`
    - `rack_id`: `['nullable', 'uuid']`
    - `period`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `status`: `['nullable', 'string', 'max:20']`
    - `grade`: `['nullable', 'string', 'max:20']`
    - `cheese_type`: `['nullable', 'string', 'max:40']`
    - `care_type`: `['nullable', 'string', 'max:20']`
    - `authority`: `['nullable', 'in:dbmilch,sian']`
    - `overdue`: `['nullable', 'boolean']`
    - `age_min`: `['nullable', 'numeric', 'min:0']`
    - `age_max`: `['nullable', 'numeric', 'min:0']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\CareLogResource`
  - `id`: `$this->id`
  - `care_type`: `$this->care_type`
  - `status`: `$this->status`
  - `scope`: `$this->scope`
  - `target_id`: `$this->target_id`
  - `scheduled_for`: `$this->scheduled_for->toDateString()`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `wheels_affected`: `(int) $this->wheels_affected`
  - `performed_by`: `$this->performed_by`
  - `notes`: `$this->notes`
  - `is_overdue`: `app(CareService::class)->isOverdue($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dashboard->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/deliveries`

- **Route Name**: `dairy-cheese.deliveries.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ViewRequest`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `breeder_id`: `['nullable', 'uuid']`
    - `tank_id`: `['nullable', 'uuid']`
    - `vat_batch_id`: `['nullable', 'uuid']`
    - `rack_id`: `['nullable', 'uuid']`
    - `period`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `status`: `['nullable', 'string', 'max:20']`
    - `grade`: `['nullable', 'string', 'max:20']`
    - `cheese_type`: `['nullable', 'string', 'max:40']`
    - `care_type`: `['nullable', 'string', 'max:20']`
    - `authority`: `['nullable', 'in:dbmilch,sian']`
    - `overdue`: `['nullable', 'boolean']`
    - `age_min`: `['nullable', 'numeric', 'min:0']`
    - `age_max`: `['nullable', 'numeric', 'min:0']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `tank_id`: `$this->tank_id`
  - `tank_code`: `$this->tank->code`
  - `route_code`: `$this->route_code`
  - `tanker_plate`: `$this->tanker_plate`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `session`: `$this->session`
  - `liters`: `$this->liters`
  - `density`: `$this->density`
  - `kg`: `$this->kg`
  - `temperature_c`: `$this->temperature_c`
  - `status`: `$this->status`
  - `monthly_settlement_id`: `$this->monthly_settlement_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['breeder', 'tank']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($f[$field]))`
  - Branch: `if (!empty($f['date_from']))`
  - Branch: `if (!empty($f['date_to']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/deliveries`

- **Route Name**: `dairy-cheese.deliveries.store`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\RegisterDeliveryRequest`
  - **Regole**:
    - `breeder_id`: `['required', 'uuid', $this->existsIn('dairy_breeders')]`
    - `tank_id`: `['required', 'uuid', $this->existsIn('dairy_milk_tanks')]`
    - `collection_date`: `['required', 'date']`
    - `session`: `['required', 'in:morning,evening']`
    - `liters`: `['required', 'numeric', 'gt:0', 'max:100000']`
    - `density`: `['nullable', 'numeric', 'between:1,1.1']`
    - `temperature_c`: `['nullable', 'numeric', 'between:-5,40']`
    - `route_code`: `['nullable', 'string', 'max:40']`
    - `tanker_plate`: `['nullable', 'string', 'max:20']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `tank_id`: `$this->tank_id`
  - `tank_code`: `$this->tank->code`
  - `route_code`: `$this->route_code`
  - `tanker_plate`: `$this->tanker_plate`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `session`: `$this->session`
  - `liters`: `$this->liters`
  - `density`: `$this->density`
  - `kg`: `$this->kg`
  - `temperature_c`: `$this->temperature_c`
  - `status`: `$this->status`
  - `monthly_settlement_id`: `$this->monthly_settlement_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/deliveries/bulk`

- **Route Name**: `dairy-cheese.deliveries.bulk`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@bulk`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\BulkDeliveriesRequest`
  - **Regole**:
    - `rows`: `['required', 'array', 'min:1', 'max:500']`
    - `rows.*.breeder_id`: `['required', 'uuid', $this->existsIn('dairy_breeders')]`
    - `rows.*.tank_id`: `['required', 'uuid', $this->existsIn('dairy_milk_tanks')]`
    - `rows.*.collection_date`: `['required', 'date']`
    - `rows.*.session`: `['required', 'in:morning,evening']`
    - `rows.*.liters`: `['required', 'numeric', 'gt:0', 'max:100000']`
    - `rows.*.density`: `['nullable', 'numeric', 'between:1,1.1']`
    - `rows.*.temperature_c`: `['nullable', 'numeric', 'between:-5,40']`
    - `rows.*.route_code`: `['nullable', 'string', 'max:40']`
    - `rows.*.tanker_plate`: `['nullable', 'string', 'max:20']`
    - `rows.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `tank_id`: `$this->tank_id`
  - `tank_code`: `$this->tank->code`
  - `route_code`: `$this->route_code`
  - `tanker_plate`: `$this->tanker_plate`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `session`: `$this->session`
  - `liters`: `$this->liters`
  - `density`: `$this->density`
  - `kg`: `$this->kg`
  - `temperature_c`: `$this->temperature_c`
  - `status`: `$this->status`
  - `monthly_settlement_id`: `$this->monthly_settlement_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dairy-cheese/deliveries/{id}`

- **Route Name**: `dairy-cheese.deliveries.destroy`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ManageRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->deliveries->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/deliveries/{id}/reject`

- **Route Name**: `dairy-cheese.deliveries.reject`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ManageRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `tank_id`: `$this->tank_id`
  - `tank_code`: `$this->tank->code`
  - `route_code`: `$this->route_code`
  - `tanker_plate`: `$this->tanker_plate`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `session`: `$this->session`
  - `liters`: `$this->liters`
  - `density`: `$this->density`
  - `kg`: `$this->kg`
  - `temperature_c`: `$this->temperature_c`
  - `status`: `$this->status`
  - `monthly_settlement_id`: `$this->monthly_settlement_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['breeder', 'tank']`
- **Service / Action Calls**: `$this->deliveries->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/deliveries/{id}/release`

- **Route Name**: `dairy-cheese.deliveries.release`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\DeliveryController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ManageRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `tank_id`: `$this->tank_id`
  - `tank_code`: `$this->tank->code`
  - `route_code`: `$this->route_code`
  - `tanker_plate`: `$this->tanker_plate`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `session`: `$this->session`
  - `liters`: `$this->liters`
  - `density`: `$this->density`
  - `kg`: `$this->kg`
  - `temperature_c`: `$this->temperature_c`
  - `status`: `$this->status`
  - `monthly_settlement_id`: `$this->monthly_settlement_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['breeder', 'tank']`
- **Service / Action Calls**: `$this->deliveries->release()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/lookups`

- **Route Name**: `dairy-cheese.lookups`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\LookupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->lookups->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lookups->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/pricing-grids`

- **Route Name**: `dairy-cheese.pricing-grids.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\PricingGridController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\PricingGridResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `cheese_type`: `$this->cheese_type`
  - `base_price_per_kg`: `$this->base_price_per_kg`
  - `cheese_milk_supplement_per_kg`: `$this->cheese_milk_supplement_per_kg`
  - `dop_premium_per_kg`: `$this->dop_premium_per_kg`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `is_template`: `$this->tenant_id === null`
  - `tiers`: `array_values(array_map(static fn(array $t): array => ['component' => $t['component'], 'from_value' => $t['from_value'] ?? null, 'to_value' => $t['to_value'] ?? null, 'adjustment_per_kg' => $t['adjustment_per_kg']], (array) $this->tiers))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/pricing-grids`

- **Route Name**: `dairy-cheese.pricing-grids.store`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\PricingGridController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SavePricingGridRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:200']`
    - `jurisdiction`: `['required', 'in:CH,IT']`
    - `cheese_type`: `['nullable', 'in:parmigiano_reggiano_dop,grana_padano_dop,gruyere_aop,sbrinz_aop,alpe_ticinese_dop,generic']`
    - `base_price_per_kg`: `['required', 'numeric', 'min:0', 'max:1000']`
    - `cheese_milk_supplement_per_kg`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `dop_premium_per_kg`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `tiers`: `['nullable', 'array', 'max:100']`
    - `tiers.*.component`: `['required', 'in:fat,protein,tbc,scc,inhibitor,freezing_point,casein,urea']`
    - `tiers.*.from_value`: `['nullable', 'numeric']`
    - `tiers.*.to_value`: `['nullable', 'numeric']`
    - `tiers.*.adjustment_per_kg`: `['required', 'numeric', 'between:-1000,1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\PricingGridResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `cheese_type`: `$this->cheese_type`
  - `base_price_per_kg`: `$this->base_price_per_kg`
  - `cheese_milk_supplement_per_kg`: `$this->cheese_milk_supplement_per_kg`
  - `dop_premium_per_kg`: `$this->dop_premium_per_kg`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `is_template`: `$this->tenant_id === null`
  - `tiers`: `array_values(array_map(static fn(array $t): array => ['component' => $t['component'], 'from_value' => $t['from_value'] ?? null, 'to_value' => $t['to_value'] ?? null, 'adjustment_per_kg' => $t['adjustment_per_kg']], (array) $this->tiers))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/pricing-grids/{id}`

- **Route Name**: `dairy-cheese.pricing-grids.show`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\PricingGridController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\PricingGridResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `cheese_type`: `$this->cheese_type`
  - `base_price_per_kg`: `$this->base_price_per_kg`
  - `cheese_milk_supplement_per_kg`: `$this->cheese_milk_supplement_per_kg`
  - `dop_premium_per_kg`: `$this->dop_premium_per_kg`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `is_template`: `$this->tenant_id === null`
  - `tiers`: `array_values(array_map(static fn(array $t): array => ['component' => $t['component'], 'from_value' => $t['from_value'] ?? null, 'to_value' => $t['to_value'] ?? null, 'adjustment_per_kg' => $t['adjustment_per_kg']], (array) $this->tiers))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dairy-cheese/pricing-grids/{id}`

- **Route Name**: `dairy-cheese.pricing-grids.update`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\PricingGridController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SavePricingGridRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:200']`
    - `jurisdiction`: `['required', 'in:CH,IT']`
    - `cheese_type`: `['nullable', 'in:parmigiano_reggiano_dop,grana_padano_dop,gruyere_aop,sbrinz_aop,alpe_ticinese_dop,generic']`
    - `base_price_per_kg`: `['required', 'numeric', 'min:0', 'max:1000']`
    - `cheese_milk_supplement_per_kg`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `dop_premium_per_kg`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `tiers`: `['nullable', 'array', 'max:100']`
    - `tiers.*.component`: `['required', 'in:fat,protein,tbc,scc,inhibitor,freezing_point,casein,urea']`
    - `tiers.*.from_value`: `['nullable', 'numeric']`
    - `tiers.*.to_value`: `['nullable', 'numeric']`
    - `tiers.*.adjustment_per_kg`: `['required', 'numeric', 'between:-1000,1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\PricingGridResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `jurisdiction`: `$this->jurisdiction`
  - `cheese_type`: `$this->cheese_type`
  - `base_price_per_kg`: `$this->base_price_per_kg`
  - `cheese_milk_supplement_per_kg`: `$this->cheese_milk_supplement_per_kg`
  - `dop_premium_per_kg`: `$this->dop_premium_per_kg`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `is_template`: `$this->tenant_id === null`
  - `tiers`: `array_values(array_map(static fn(array $t): array => ['component' => $t['component'], 'from_value' => $t['from_value'] ?? null, 'to_value' => $t['to_value'] ?? null, 'adjustment_per_kg' => $t['adjustment_per_kg']], (array) $this->tiers))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (MonthlySettlement::query()->where('grid_id', $grid->id)->where('status', '!=', 'draft')->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dairy-cheese/pricing-grids/{id}`

- **Route Name**: `dairy-cheese.pricing-grids.destroy`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\PricingGridController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (MonthlySettlement::query()->where('grid_id', $grid->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/quality-tests`

- **Route Name**: `dairy-cheese.quality-tests.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\QualityTestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ViewRequest`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `breeder_id`: `['nullable', 'uuid']`
    - `tank_id`: `['nullable', 'uuid']`
    - `vat_batch_id`: `['nullable', 'uuid']`
    - `rack_id`: `['nullable', 'uuid']`
    - `period`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `status`: `['nullable', 'string', 'max:20']`
    - `grade`: `['nullable', 'string', 'max:20']`
    - `cheese_type`: `['nullable', 'string', 'max:40']`
    - `care_type`: `['nullable', 'string', 'max:20']`
    - `authority`: `['nullable', 'in:dbmilch,sian']`
    - `overdue`: `['nullable', 'boolean']`
    - `age_min`: `['nullable', 'numeric', 'min:0']`
    - `age_max`: `['nullable', 'numeric', 'min:0']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\QualityTestResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `delivery_id`: `$this->delivery_id`
  - `sample_date`: `$this->sample_date->toDateString()`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `fat_pct`: `$this->fat_pct`
  - `protein_pct`: `$this->protein_pct`
  - `casein_pct`: `$this->casein_pct`
  - `urea_mg_l`: `$this->urea_mg_l`
  - `tbc_cfu_ml`: `$this->tbc_cfu_ml`
  - `scc_cells_ml`: `$this->scc_cells_ml`
  - `freezing_point_c`: `$this->freezing_point_c`
  - `inhibitors`: `$this->inhibitors`
  - `laboratory`: `$this->laboratory`
  - `source_format`: `$this->source_format`
  - `flags`: `app(QualityTestService::class)->flags($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'breeder'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($f['breeder_id']))`
  - Branch: `if (!empty($f['period']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/quality-tests`

- **Route Name**: `dairy-cheese.quality-tests.store`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\QualityTestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SaveQualityTestRequest`
  - **Regole**:
    - `breeder_id`: `['required', 'uuid', $this->existsIn('dairy_breeders')]`
    - `delivery_id`: `['nullable', 'uuid', $this->existsIn('dairy_milk_deliveries')]`
    - `sample_date`: `['required', 'date']`
    - `period_start`: `['nullable', 'date']`
    - `period_end`: `['nullable', 'date', 'after_or_equal:period_start']`
    - `fat_pct`: `['nullable', 'numeric', 'between:0,15']`
    - `protein_pct`: `['nullable', 'numeric', 'between:0,12']`
    - `casein_pct`: `['nullable', 'numeric', 'between:0,10']`
    - `urea_mg_l`: `['nullable', 'numeric', 'between:0,1000']`
    - `tbc_cfu_ml`: `['nullable', 'integer', 'min:0']`
    - `scc_cells_ml`: `['nullable', 'integer', 'min:0']`
    - `freezing_point_c`: `['nullable', 'numeric', 'between:-1.5,0']`
    - `inhibitors`: `['nullable', 'in:negative,positive,not_tested']`
    - `laboratory`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\QualityTestResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `delivery_id`: `$this->delivery_id`
  - `sample_date`: `$this->sample_date->toDateString()`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `fat_pct`: `$this->fat_pct`
  - `protein_pct`: `$this->protein_pct`
  - `casein_pct`: `$this->casein_pct`
  - `urea_mg_l`: `$this->urea_mg_l`
  - `tbc_cfu_ml`: `$this->tbc_cfu_ml`
  - `scc_cells_ml`: `$this->scc_cells_ml`
  - `freezing_point_c`: `$this->freezing_point_c`
  - `inhibitors`: `$this->inhibitors`
  - `laboratory`: `$this->laboratory`
  - `source_format`: `$this->source_format`
  - `flags`: `app(QualityTestService::class)->flags($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'breeder'`
- **Service / Action Calls**: `$this->tests->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/quality-tests/import`

- **Route Name**: `dairy-cheese.quality-tests.import`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\QualityTestController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `commit`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ImportQualityRequest`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('dairy_cheese.import_max_kb', 5120), 'mimes:csv,txt,xml']`
    - `format`: `['required', 'in:suisselab,tsm,aia,aral,generic_csv']`
    - `commit`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $result['committed'] ? $this->message('import_committed') : $this->message('import_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/racks`

- **Route Name**: `dairy-cheese.racks.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\RackController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\RackResource`
  - `id`: `$this->id`
  - `room`: `$this->room`
  - `rack`: `$this->rack`
  - `shelf`: `$this->shelf`
  - `level`: `(int) $this->level`
  - `capacity_wheels`: `(int) $this->capacity_wheels`
  - `occupied_wheels`: `(int) ($this->getAttribute('occupied_count') ?? $this->wheels()->whereIn('status', ['brine', 'aging'])->count())`
  - `overdue_care_count`: `(int) ($this->getAttribute('overdue_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->cellar->racks()`, `$this->cellar->cells()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/racks`

- **Route Name**: `dairy-cheese.racks.store`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\RackController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SaveRackRequest`
  - **Regole**:
    - `room`: `['required', 'string', 'max:60']`
    - `rack`: `['required', 'string', 'max:60']`
    - `shelf`: `['required', 'string', 'max:60']`
    - `level`: `['required', 'integer', 'between:1,99']`
    - `capacity_wheels`: `['required', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\RackResource`
  - `id`: `$this->id`
  - `room`: `$this->room`
  - `rack`: `$this->rack`
  - `shelf`: `$this->shelf`
  - `level`: `(int) $this->level`
  - `capacity_wheels`: `(int) $this->capacity_wheels`
  - `occupied_wheels`: `(int) ($this->getAttribute('occupied_count') ?? $this->wheels()->whereIn('status', ['brine', 'aging'])->count())`
  - `overdue_care_count`: `(int) ($this->getAttribute('overdue_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dairy-cheese/racks/{id}`

- **Route Name**: `dairy-cheese.racks.update`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\RackController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SaveRackRequest`
  - **Regole**:
    - `room`: `['required', 'string', 'max:60']`
    - `rack`: `['required', 'string', 'max:60']`
    - `shelf`: `['required', 'string', 'max:60']`
    - `level`: `['required', 'integer', 'between:1,99']`
    - `capacity_wheels`: `['required', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\RackResource`
  - `id`: `$this->id`
  - `room`: `$this->room`
  - `rack`: `$this->rack`
  - `shelf`: `$this->shelf`
  - `level`: `(int) $this->level`
  - `capacity_wheels`: `(int) $this->capacity_wheels`
  - `occupied_wheels`: `(int) ($this->getAttribute('occupied_count') ?? $this->wheels()->whereIn('status', ['brine', 'aging'])->count())`
  - `overdue_care_count`: `(int) ($this->getAttribute('overdue_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/regulatory/generate`

- **Route Name**: `dairy-cheese.regulatory.generate`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\RegulatoryController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\GenerateRegulatoryRequest`
  - **Regole**:
    - `authority`: `['required', 'in:dbmilch,sian']`
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `format`: `['nullable', 'in:xml,csv']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\SubmissionResource`
  - `id`: `$this->id`
  - `authority`: `$this->authority`
  - `period`: `$this->period`
  - `status`: `$this->status`
  - `format`: `$this->format`
  - `record_count`: `(int) $this->record_count`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `file_name`: `$this->file_name`
  - `validation_errors`: `array_values((array) $this->validation_errors)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/regulatory/preview`

- **Route Name**: `dairy-cheese.regulatory.preview`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\RegulatoryController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\PreviewRegulatoryRequest`
  - **Regole**:
    - `authority`: `['required', 'in:dbmilch,sian']`
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new PreviewRegulatoryDeclarationQuery(Authority::from((string) $request->validated('authority')), (string) $request->validated('period'))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/regulatory/submissions`

- **Route Name**: `dairy-cheese.regulatory.submissions`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\RegulatoryController@submissions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ViewRequest`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `breeder_id`: `['nullable', 'uuid']`
    - `tank_id`: `['nullable', 'uuid']`
    - `vat_batch_id`: `['nullable', 'uuid']`
    - `rack_id`: `['nullable', 'uuid']`
    - `period`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `status`: `['nullable', 'string', 'max:20']`
    - `grade`: `['nullable', 'string', 'max:20']`
    - `cheese_type`: `['nullable', 'string', 'max:40']`
    - `care_type`: `['nullable', 'string', 'max:20']`
    - `authority`: `['nullable', 'in:dbmilch,sian']`
    - `overdue`: `['nullable', 'boolean']`
    - `age_min`: `['nullable', 'numeric', 'min:0']`
    - `age_max`: `['nullable', 'numeric', 'min:0']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\SubmissionResource`
  - `id`: `$this->id`
  - `authority`: `$this->authority`
  - `period`: `$this->period`
  - `status`: `$this->status`
  - `format`: `$this->format`
  - `record_count`: `(int) $this->record_count`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `file_name`: `$this->file_name`
  - `validation_errors`: `array_values((array) $this->validation_errors)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->validated('authority') !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/regulatory/submissions/{id}/download`

- **Route Name**: `dairy-cheese.regulatory.download`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\RegulatoryController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->regulatory->download()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/regulatory/submissions/{id}/mark-submitted`

- **Route Name**: `dairy-cheese.regulatory.mark-submitted`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\RegulatoryController@markSubmitted`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\RegulatoryActionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\SubmissionResource`
  - `id`: `$this->id`
  - `authority`: `$this->authority`
  - `period`: `$this->period`
  - `status`: `$this->status`
  - `format`: `$this->format`
  - `record_count`: `(int) $this->record_count`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `file_name`: `$this->file_name`
  - `validation_errors`: `array_values((array) $this->validation_errors)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->regulatory->markSubmitted()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/settlements`

- **Route Name**: `dairy-cheese.settlements.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\SettlementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ViewRequest`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `breeder_id`: `['nullable', 'uuid']`
    - `tank_id`: `['nullable', 'uuid']`
    - `vat_batch_id`: `['nullable', 'uuid']`
    - `rack_id`: `['nullable', 'uuid']`
    - `period`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `status`: `['nullable', 'string', 'max:20']`
    - `grade`: `['nullable', 'string', 'max:20']`
    - `cheese_type`: `['nullable', 'string', 'max:40']`
    - `care_type`: `['nullable', 'string', 'max:20']`
    - `authority`: `['nullable', 'in:dbmilch,sian']`
    - `overdue`: `['nullable', 'boolean']`
    - `age_min`: `['nullable', 'numeric', 'min:0']`
    - `age_max`: `['nullable', 'numeric', 'min:0']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `period`: `$this->period`
  - `grid_id`: `$this->grid_id`
  - `status`: `$this->status`
  - `total_kg`: `$this->total_kg`
  - `total_liters`: `$this->total_liters`
  - `avg_fat_pct`: `$this->avg_fat_pct`
  - `avg_protein_pct`: `$this->avg_protein_pct`
  - `base_amount`: `$this->base_amount`
  - `quality_adjustment`: `$this->quality_adjustment`
  - `supplement_amount`: `$this->supplement_amount`
  - `penalty_amount`: `$this->penalty_amount`
  - `gross_amount`: `$this->gross_amount`
  - `vat_amount`: `$this->vat_amount`
  - `net_amount`: `$this->net_amount`
  - `currency`: `$this->currency`
  - `document_id`: `$this->document_id`
  - `lines`: `array_values(array_map(static fn(array $l): array => ['component' => $l['component'], 'label_key' => $l['label_key'], 'quantity_kg' => $l['quantity_kg'], 'rate' => $l['rate'], 'amount' => number_format((float) $l['amount'], 2, '.', '')], (array) $this->lines))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'breeder'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($f[$field]))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/settlements/generate`

- **Route Name**: `dairy-cheese.settlements.generate`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\SettlementController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\GenerateSettlementRequest`
  - **Regole**:
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `grid_id`: `['required', 'uuid', 'exists:dairy_milk_pricing_grids,id']`
    - `breeder_ids`: `['nullable', 'array']`
    - `breeder_ids.*`: `['uuid', $this->existsIn('dairy_breeders')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `period`: `$this->period`
  - `grid_id`: `$this->grid_id`
  - `status`: `$this->status`
  - `total_kg`: `$this->total_kg`
  - `total_liters`: `$this->total_liters`
  - `avg_fat_pct`: `$this->avg_fat_pct`
  - `avg_protein_pct`: `$this->avg_protein_pct`
  - `base_amount`: `$this->base_amount`
  - `quality_adjustment`: `$this->quality_adjustment`
  - `supplement_amount`: `$this->supplement_amount`
  - `penalty_amount`: `$this->penalty_amount`
  - `gross_amount`: `$this->gross_amount`
  - `vat_amount`: `$this->vat_amount`
  - `net_amount`: `$this->net_amount`
  - `currency`: `$this->currency`
  - `document_id`: `$this->document_id`
  - `lines`: `array_values(array_map(static fn(array $l): array => ['component' => $l['component'], 'label_key' => $l['label_key'], 'quantity_kg' => $l['quantity_kg'], 'rate' => $l['rate'], 'amount' => number_format((float) $l['amount'], 2, '.', '')], (array) $this->lines))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/settlements/{id}`

- **Route Name**: `dairy-cheese.settlements.show`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\SettlementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `period`: `$this->period`
  - `grid_id`: `$this->grid_id`
  - `status`: `$this->status`
  - `total_kg`: `$this->total_kg`
  - `total_liters`: `$this->total_liters`
  - `avg_fat_pct`: `$this->avg_fat_pct`
  - `avg_protein_pct`: `$this->avg_protein_pct`
  - `base_amount`: `$this->base_amount`
  - `quality_adjustment`: `$this->quality_adjustment`
  - `supplement_amount`: `$this->supplement_amount`
  - `penalty_amount`: `$this->penalty_amount`
  - `gross_amount`: `$this->gross_amount`
  - `vat_amount`: `$this->vat_amount`
  - `net_amount`: `$this->net_amount`
  - `currency`: `$this->currency`
  - `document_id`: `$this->document_id`
  - `lines`: `array_values(array_map(static fn(array $l): array => ['component' => $l['component'], 'label_key' => $l['label_key'], 'quantity_kg' => $l['quantity_kg'], 'rate' => $l['rate'], 'amount' => number_format((float) $l['amount'], 2, '.', '')], (array) $this->lines))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'breeder'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/settlements/{id}/approve`

- **Route Name**: `dairy-cheese.settlements.approve`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\SettlementController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SettleRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `period`: `$this->period`
  - `grid_id`: `$this->grid_id`
  - `status`: `$this->status`
  - `total_kg`: `$this->total_kg`
  - `total_liters`: `$this->total_liters`
  - `avg_fat_pct`: `$this->avg_fat_pct`
  - `avg_protein_pct`: `$this->avg_protein_pct`
  - `base_amount`: `$this->base_amount`
  - `quality_adjustment`: `$this->quality_adjustment`
  - `supplement_amount`: `$this->supplement_amount`
  - `penalty_amount`: `$this->penalty_amount`
  - `gross_amount`: `$this->gross_amount`
  - `vat_amount`: `$this->vat_amount`
  - `net_amount`: `$this->net_amount`
  - `currency`: `$this->currency`
  - `document_id`: `$this->document_id`
  - `lines`: `array_values(array_map(static fn(array $l): array => ['component' => $l['component'], 'label_key' => $l['label_key'], 'quantity_kg' => $l['quantity_kg'], 'rate' => $l['rate'], 'amount' => number_format((float) $l['amount'], 2, '.', '')], (array) $this->lines))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'breeder'`
- **Service / Action Calls**: `$this->settlements->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/settlements/{id}/document`

- **Route Name**: `dairy-cheese.settlements.document`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\SettlementController@document`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SettlementDocumentRequest`
  - **Regole**:
    - `document_type`: `['required', 'in:self_billing,credit_note,invoice']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `breeder_id`: `$this->breeder_id`
  - `breeder_name`: `$this->breeder->name`
  - `period`: `$this->period`
  - `grid_id`: `$this->grid_id`
  - `status`: `$this->status`
  - `total_kg`: `$this->total_kg`
  - `total_liters`: `$this->total_liters`
  - `avg_fat_pct`: `$this->avg_fat_pct`
  - `avg_protein_pct`: `$this->avg_protein_pct`
  - `base_amount`: `$this->base_amount`
  - `quality_adjustment`: `$this->quality_adjustment`
  - `supplement_amount`: `$this->supplement_amount`
  - `penalty_amount`: `$this->penalty_amount`
  - `gross_amount`: `$this->gross_amount`
  - `vat_amount`: `$this->vat_amount`
  - `net_amount`: `$this->net_amount`
  - `currency`: `$this->currency`
  - `document_id`: `$this->document_id`
  - `lines`: `array_values(array_map(static fn(array $l): array => ['component' => $l['component'], 'label_key' => $l['label_key'], 'quantity_kg' => $l['quantity_kg'], 'rate' => $l['rate'], 'amount' => number_format((float) $l['amount'], 2, '.', '')], (array) $this->lines))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'breeder'`
- **Service / Action Calls**: `$this->documents->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/tanks`

- **Route Name**: `dairy-cheese.tanks.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\TankController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `capacity_liters`: `$this->capacity_liters`
  - `current_volume_liters`: `number_format($volume['liters'], 3, '.', '')`
  - `current_weight_kg`: `number_format($volume['kg'], 3, '.', '')`
  - `status`: `$this->status`
  - `last_cleaned_at`: `$this->last_cleaned_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/tanks`

- **Route Name**: `dairy-cheese.tanks.store`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\TankController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SaveTankRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', $this->uniqueIn('dairy_milk_tanks', 'code')]`
    - `name`: `['required', 'string', 'max:200']`
    - `capacity_liters`: `['required', 'numeric', 'min:0', 'max:9999999']`
    - `status`: `['sometimes', 'in:active,cleaning,out_of_service']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `capacity_liters`: `$this->capacity_liters`
  - `current_volume_liters`: `number_format($volume['liters'], 3, '.', '')`
  - `current_weight_kg`: `number_format($volume['kg'], 3, '.', '')`
  - `status`: `$this->status`
  - `last_cleaned_at`: `$this->last_cleaned_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dairy-cheese/tanks/{id}`

- **Route Name**: `dairy-cheese.tanks.update`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\TankController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SaveTankRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', $this->uniqueIn('dairy_milk_tanks', 'code')]`
    - `name`: `['required', 'string', 'max:200']`
    - `capacity_liters`: `['required', 'numeric', 'min:0', 'max:9999999']`
    - `status`: `['sometimes', 'in:active,cleaning,out_of_service']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `capacity_liters`: `$this->capacity_liters`
  - `current_volume_liters`: `number_format($volume['liters'], 3, '.', '')`
  - `current_weight_kg`: `number_format($volume['kg'], 3, '.', '')`
  - `status`: `$this->status`
  - `last_cleaned_at`: `$this->last_cleaned_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/tanks/{id}/clean`

- **Route Name**: `dairy-cheese.tanks.clean`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\TankController@clean`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ManageRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\TankResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `capacity_liters`: `$this->capacity_liters`
  - `current_volume_liters`: `number_format($volume['liters'], 3, '.', '')`
  - `current_weight_kg`: `number_format($volume['kg'], 3, '.', '')`
  - `status`: `$this->status`
  - `last_cleaned_at`: `$this->last_cleaned_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inventory->volume()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->inventory->volume($tank->id)['liters'] > 0)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/traceability`

- **Route Name**: `dairy-cheese.traceability`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\TraceabilityController@trace`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\TraceRequest`
  - **Regole**:
    - `direction`: `['required', 'in:forward,backward']`
    - `type`: `['required', 'in:delivery,test,batch,wheel']`
    - `id`: `['nullable', 'uuid', 'required_without:serial']`
    - `serial`: `['nullable', 'string', 'max:60', 'required_without:id']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new TraceLineageQuery((string) $v['direction'], (string) $v['type'], $v['id'] ?? null, $v['serial'] ?? null)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/traceability/recall-report`

- **Route Name**: `dairy-cheese.traceability.recall`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\TraceabilityController@recall`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `apply`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\RecallReportRequest`
  - **Regole**:
    - `type`: `['required', 'in:delivery,test,batch,wheel']`
    - `id`: `['nullable', 'uuid', 'required_without:serial']`
    - `serial`: `['nullable', 'string', 'max:60', 'required_without:id']`
    - `reason`: `['required', 'string', 'max:2000']`
    - `apply`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\WheelResource`
  - `id`: `$this->id`
  - `serial`: `$this->serial`
  - `vat_batch_id`: `$this->vat_batch_id`
  - `vat_batch_code`: `$this->batch->code`
  - `cheese_type`: `$this->batch->cheese_type`
  - `rack_id`: `$this->rack_id`
  - `room`: `$this->rack?->room`
  - `rack`: `$this->rack?->rack`
  - `shelf`: `$this->rack?->shelf`
  - `position`: `$this->position`
  - `status`: `$this->status`
  - `grade`: `$this->grade`
  - `branded`: `(bool) $this->branded`
  - `branded_at`: `$this->branded_at?->toIso8601String()`
  - `production_date`: `$this->batch->production_date->toDateString()`
  - `age_months`: `number_format($m['age_months'], 2, '.', '')`
  - `initial_weight_kg`: `$this->initial_weight_kg`
  - `current_weight_kg`: `number_format($m['current_kg'], 3, '.', '')`
  - `theoretical_weight_kg`: `number_format($m['theoretical_kg'], 3, '.', '')`
  - `weight_loss_pct`: `number_format($m['loss_pct'], 3, '.', '')`
  - `theoretical_weight_loss_pct`: `number_format($m['theoretical_loss_pct'], 3, '.', '')`
  - `sold_at`: `$this->sold_at?->toIso8601String()`
  - `sold_weight_kg`: `$this->sold_weight_kg`
  - `sale_variance_kg`: `$this->sale_variance_kg`
  - `customer_name`: `$this->customer_name`
  - `customer_id`: `$this->customer_id`
  - `invoice_ref`: `$this->invoice_ref`
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\VatBatchResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `cheese_type`: `$this->cheese_type`
  - `status`: `$this->status`
  - `production_date`: `$this->production_date->toDateString()`
  - `vat_number`: `$this->vat_number`
  - `milk_kg`: `$this->milk_kg`
  - `starter_culture`: `$this->starter_culture`
  - `starter_amount`: `$this->starter_amount`
  - `rennet_type`: `$this->rennet_type`
  - `rennet_ml`: `$this->rennet_ml`
  - `ph_log`: `array_values((array) $this->ph_log)`
  - `curd_yield_kg`: `$this->curd_yield_kg`
  - `fresh_yield_24h_kg`: `$this->fresh_yield_24h_kg`
  - `fresh_yield_24h_pct`: `$this->fresh_yield_24h_pct`
  - `final_aged_yield_kg`: `$this->final_aged_yield_kg`
  - `final_aged_yield_pct`: `$this->final_aged_yield_pct`
  - `plaque_prefix`: `$this->plaque_prefix`
  - `plaque_from`: `$this->plaque_from`
  - `plaque_to`: `$this->plaque_to`
  - `wheels_count`: `(int) $this->wheels_count`
  - `tank_usages`: `$this->tankUsages->map(static fn($u): array => ['tank_id' => $u->tank_id, 'tank_code' => $u->tank->code, 'liters' => $u->liters, 'kg' => $u->kg])->values()->all()`
  - `composition`: `$composition`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/vat-batches`

- **Route Name**: `dairy-cheese.vat-batches.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\VatBatchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ViewRequest`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `breeder_id`: `['nullable', 'uuid']`
    - `tank_id`: `['nullable', 'uuid']`
    - `vat_batch_id`: `['nullable', 'uuid']`
    - `rack_id`: `['nullable', 'uuid']`
    - `period`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `status`: `['nullable', 'string', 'max:20']`
    - `grade`: `['nullable', 'string', 'max:20']`
    - `cheese_type`: `['nullable', 'string', 'max:40']`
    - `care_type`: `['nullable', 'string', 'max:20']`
    - `authority`: `['nullable', 'in:dbmilch,sian']`
    - `overdue`: `['nullable', 'boolean']`
    - `age_min`: `['nullable', 'numeric', 'min:0']`
    - `age_max`: `['nullable', 'numeric', 'min:0']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\VatBatchResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `cheese_type`: `$this->cheese_type`
  - `status`: `$this->status`
  - `production_date`: `$this->production_date->toDateString()`
  - `vat_number`: `$this->vat_number`
  - `milk_kg`: `$this->milk_kg`
  - `starter_culture`: `$this->starter_culture`
  - `starter_amount`: `$this->starter_amount`
  - `rennet_type`: `$this->rennet_type`
  - `rennet_ml`: `$this->rennet_ml`
  - `ph_log`: `array_values((array) $this->ph_log)`
  - `curd_yield_kg`: `$this->curd_yield_kg`
  - `fresh_yield_24h_kg`: `$this->fresh_yield_24h_kg`
  - `fresh_yield_24h_pct`: `$this->fresh_yield_24h_pct`
  - `final_aged_yield_kg`: `$this->final_aged_yield_kg`
  - `final_aged_yield_pct`: `$this->final_aged_yield_pct`
  - `plaque_prefix`: `$this->plaque_prefix`
  - `plaque_from`: `$this->plaque_from`
  - `plaque_to`: `$this->plaque_to`
  - `wheels_count`: `(int) $this->wheels_count`
  - `tank_usages`: `$this->tankUsages->map(static fn($u): array => ['tank_id' => $u->tank_id, 'tank_code' => $u->tank->code, 'liters' => $u->liters, 'kg' => $u->kg])->values()->all()`
  - `composition`: `$composition`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tankUsages.tank', 'draws.breeder']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($f[$field]))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/vat-batches`

- **Route Name**: `dairy-cheese.vat-batches.store`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\VatBatchController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\CreateVatBatchRequest`
  - **Regole**:
    - `cheese_type`: `['required', 'in:parmigiano_reggiano_dop,grana_padano_dop,gruyere_aop,sbrinz_aop,alpe_ticinese_dop,generic']`
    - `production_date`: `['required', 'date']`
    - `vat_number`: `['nullable', 'string', 'max:40']`
    - `tank_usages`: `['required', 'array', 'min:1', 'max:20']`
    - `tank_usages.*.tank_id`: `['required', 'uuid', $this->existsIn('dairy_milk_tanks')]`
    - `tank_usages.*.liters`: `['required', 'numeric', 'gt:0', 'max:1000000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\VatBatchResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `cheese_type`: `$this->cheese_type`
  - `status`: `$this->status`
  - `production_date`: `$this->production_date->toDateString()`
  - `vat_number`: `$this->vat_number`
  - `milk_kg`: `$this->milk_kg`
  - `starter_culture`: `$this->starter_culture`
  - `starter_amount`: `$this->starter_amount`
  - `rennet_type`: `$this->rennet_type`
  - `rennet_ml`: `$this->rennet_ml`
  - `ph_log`: `array_values((array) $this->ph_log)`
  - `curd_yield_kg`: `$this->curd_yield_kg`
  - `fresh_yield_24h_kg`: `$this->fresh_yield_24h_kg`
  - `fresh_yield_24h_pct`: `$this->fresh_yield_24h_pct`
  - `final_aged_yield_kg`: `$this->final_aged_yield_kg`
  - `final_aged_yield_pct`: `$this->final_aged_yield_pct`
  - `plaque_prefix`: `$this->plaque_prefix`
  - `plaque_from`: `$this->plaque_from`
  - `plaque_to`: `$this->plaque_to`
  - `wheels_count`: `(int) $this->wheels_count`
  - `tank_usages`: `$this->tankUsages->map(static fn($u): array => ['tank_id' => $u->tank_id, 'tank_code' => $u->tank->code, 'liters' => $u->liters, 'kg' => $u->kg])->values()->all()`
  - `composition`: `$composition`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/vat-batches/{id}`

- **Route Name**: `dairy-cheese.vat-batches.show`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\VatBatchController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\VatBatchResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `cheese_type`: `$this->cheese_type`
  - `status`: `$this->status`
  - `production_date`: `$this->production_date->toDateString()`
  - `vat_number`: `$this->vat_number`
  - `milk_kg`: `$this->milk_kg`
  - `starter_culture`: `$this->starter_culture`
  - `starter_amount`: `$this->starter_amount`
  - `rennet_type`: `$this->rennet_type`
  - `rennet_ml`: `$this->rennet_ml`
  - `ph_log`: `array_values((array) $this->ph_log)`
  - `curd_yield_kg`: `$this->curd_yield_kg`
  - `fresh_yield_24h_kg`: `$this->fresh_yield_24h_kg`
  - `fresh_yield_24h_pct`: `$this->fresh_yield_24h_pct`
  - `final_aged_yield_kg`: `$this->final_aged_yield_kg`
  - `final_aged_yield_pct`: `$this->final_aged_yield_pct`
  - `plaque_prefix`: `$this->plaque_prefix`
  - `plaque_from`: `$this->plaque_from`
  - `plaque_to`: `$this->plaque_to`
  - `wheels_count`: `(int) $this->wheels_count`
  - `tank_usages`: `$this->tankUsages->map(static fn($u): array => ['tank_id' => $u->tank_id, 'tank_code' => $u->tank->code, 'liters' => $u->liters, 'kg' => $u->kg])->values()->all()`
  - `composition`: `$composition`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/vat-batches/{id}/complete`

- **Route Name**: `dairy-cheese.vat-batches.complete`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\VatBatchController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\CompleteVatBatchRequest`
  - **Regole**:
    - `fresh_yield_24h_kg`: `['required', 'numeric', 'gt:0']`
    - `plaque_prefix`: `['nullable', 'string', 'max:20', 'regex:/^[A-Za-z0-9\-]*$/']`
    - `plaque_from`: `['required', 'integer', 'min:1', 'max:99999999']`
    - `plaque_to`: `['required', 'integer', 'gte:plaque_from', 'max:99999999']`
    - `wheels`: `['nullable', 'array']`
    - `wheels.*.weight_kg`: `['required_with:wheels', 'numeric', 'gt:0', 'max:200']`
    - `wheels_count`: `['nullable', 'integer', 'min:1']`
    - `initial_weight_kg`: `['nullable', 'numeric', 'gt:0', 'max:200', 'required_without:wheels']`
    - `rack_id`: `['nullable', 'uuid', $this->existsIn('dairy_aging_racks')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\VatBatchResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `cheese_type`: `$this->cheese_type`
  - `status`: `$this->status`
  - `production_date`: `$this->production_date->toDateString()`
  - `vat_number`: `$this->vat_number`
  - `milk_kg`: `$this->milk_kg`
  - `starter_culture`: `$this->starter_culture`
  - `starter_amount`: `$this->starter_amount`
  - `rennet_type`: `$this->rennet_type`
  - `rennet_ml`: `$this->rennet_ml`
  - `ph_log`: `array_values((array) $this->ph_log)`
  - `curd_yield_kg`: `$this->curd_yield_kg`
  - `fresh_yield_24h_kg`: `$this->fresh_yield_24h_kg`
  - `fresh_yield_24h_pct`: `$this->fresh_yield_24h_pct`
  - `final_aged_yield_kg`: `$this->final_aged_yield_kg`
  - `final_aged_yield_pct`: `$this->final_aged_yield_pct`
  - `plaque_prefix`: `$this->plaque_prefix`
  - `plaque_from`: `$this->plaque_from`
  - `plaque_to`: `$this->plaque_to`
  - `wheels_count`: `(int) $this->wheels_count`
  - `tank_usages`: `$this->tankUsages->map(static fn($u): array => ['tank_id' => $u->tank_id, 'tank_code' => $u->tank->code, 'liters' => $u->liters, 'kg' => $u->kg])->values()->all()`
  - `composition`: `$composition`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dairy-cheese/vat-batches/{id}/process`

- **Route Name**: `dairy-cheese.vat-batches.process`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\VatBatchController@process`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ProcessVatBatchRequest`
  - **Regole**:
    - `starter_culture`: `['nullable', 'string', 'max:120']`
    - `starter_amount`: `['nullable', 'numeric', 'min:0']`
    - `rennet_type`: `['nullable', 'string', 'max:120']`
    - `rennet_ml`: `['nullable', 'numeric', 'min:0']`
    - `ph_log`: `['nullable', 'array', 'max:200']`
    - `ph_log.*.at`: `['required', 'date']`
    - `ph_log.*.ph`: `['required', 'numeric', 'between:3,8']`
    - `ph_log.*.temperature_c`: `['nullable', 'numeric', 'between:0,100']`
    - `curd_yield_kg`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\VatBatchResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `cheese_type`: `$this->cheese_type`
  - `status`: `$this->status`
  - `production_date`: `$this->production_date->toDateString()`
  - `vat_number`: `$this->vat_number`
  - `milk_kg`: `$this->milk_kg`
  - `starter_culture`: `$this->starter_culture`
  - `starter_amount`: `$this->starter_amount`
  - `rennet_type`: `$this->rennet_type`
  - `rennet_ml`: `$this->rennet_ml`
  - `ph_log`: `array_values((array) $this->ph_log)`
  - `curd_yield_kg`: `$this->curd_yield_kg`
  - `fresh_yield_24h_kg`: `$this->fresh_yield_24h_kg`
  - `fresh_yield_24h_pct`: `$this->fresh_yield_24h_pct`
  - `final_aged_yield_kg`: `$this->final_aged_yield_kg`
  - `final_aged_yield_pct`: `$this->final_aged_yield_pct`
  - `plaque_prefix`: `$this->plaque_prefix`
  - `plaque_from`: `$this->plaque_from`
  - `plaque_to`: `$this->plaque_to`
  - `wheels_count`: `(int) $this->wheels_count`
  - `tank_usages`: `$this->tankUsages->map(static fn($u): array => ['tank_id' => $u->tank_id, 'tank_code' => $u->tank->code, 'liters' => $u->liters, 'kg' => $u->kg])->values()->all()`
  - `composition`: `$composition`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->batches->process()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/weight-loss-curves`

- **Route Name**: `dairy-cheese.curves.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\CurveController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\CurveResource`
  - `id`: `$this->id`
  - `cheese_type`: `$this->cheese_type`
  - `name`: `$this->name`
  - `is_template`: `$this->tenant_id === null`
  - `points`: `array_values(array_map(static fn(array $p): array => ['age_months' => (float) $p['age_months'], 'loss_pct' => (float) $p['loss_pct']], (array) $this->points))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/weight-loss-curves`

- **Route Name**: `dairy-cheese.curves.store`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\CurveController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SaveCurveRequest`
  - **Regole**:
    - `cheese_type`: `['required', 'in:parmigiano_reggiano_dop,grana_padano_dop,gruyere_aop,sbrinz_aop,alpe_ticinese_dop,generic']`
    - `name`: `['required', 'string', 'max:200']`
    - `points`: `['required', 'array', 'min:1', 'max:60']`
    - `points.*.age_months`: `['required', 'numeric', 'min:0', 'max:120', 'distinct']`
    - `points.*.loss_pct`: `['required', 'numeric', 'between:0,60']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\CurveResource`
  - `id`: `$this->id`
  - `cheese_type`: `$this->cheese_type`
  - `name`: `$this->name`
  - `is_template`: `$this->tenant_id === null`
  - `points`: `array_values(array_map(static fn(array $p): array => ['age_months' => (float) $p['age_months'], 'loss_pct' => (float) $p['loss_pct']], (array) $this->points))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->metrics->flush()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dairy-cheese/weight-loss-curves/{id}`

- **Route Name**: `dairy-cheese.curves.update`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\CurveController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SaveCurveRequest`
  - **Regole**:
    - `cheese_type`: `['required', 'in:parmigiano_reggiano_dop,grana_padano_dop,gruyere_aop,sbrinz_aop,alpe_ticinese_dop,generic']`
    - `name`: `['required', 'string', 'max:200']`
    - `points`: `['required', 'array', 'min:1', 'max:60']`
    - `points.*.age_months`: `['required', 'numeric', 'min:0', 'max:120', 'distinct']`
    - `points.*.loss_pct`: `['required', 'numeric', 'between:0,60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\CurveResource`
  - `id`: `$this->id`
  - `cheese_type`: `$this->cheese_type`
  - `name`: `$this->name`
  - `is_template`: `$this->tenant_id === null`
  - `points`: `array_values(array_map(static fn(array $p): array => ['age_months' => (float) $p['age_months'], 'loss_pct' => (float) $p['loss_pct']], (array) $this->points))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->metrics->flush()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($curve->tenant_id === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/wheels`

- **Route Name**: `dairy-cheese.wheels.index`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\ViewRequest`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `breeder_id`: `['nullable', 'uuid']`
    - `tank_id`: `['nullable', 'uuid']`
    - `vat_batch_id`: `['nullable', 'uuid']`
    - `rack_id`: `['nullable', 'uuid']`
    - `period`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `status`: `['nullable', 'string', 'max:20']`
    - `grade`: `['nullable', 'string', 'max:20']`
    - `cheese_type`: `['nullable', 'string', 'max:40']`
    - `care_type`: `['nullable', 'string', 'max:20']`
    - `authority`: `['nullable', 'in:dbmilch,sian']`
    - `overdue`: `['nullable', 'boolean']`
    - `age_min`: `['nullable', 'numeric', 'min:0']`
    - `age_max`: `['nullable', 'numeric', 'min:0']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\WheelResource`
  - `id`: `$this->id`
  - `serial`: `$this->serial`
  - `vat_batch_id`: `$this->vat_batch_id`
  - `vat_batch_code`: `$this->batch->code`
  - `cheese_type`: `$this->batch->cheese_type`
  - `rack_id`: `$this->rack_id`
  - `room`: `$this->rack?->room`
  - `rack`: `$this->rack?->rack`
  - `shelf`: `$this->rack?->shelf`
  - `position`: `$this->position`
  - `status`: `$this->status`
  - `grade`: `$this->grade`
  - `branded`: `(bool) $this->branded`
  - `branded_at`: `$this->branded_at?->toIso8601String()`
  - `production_date`: `$this->batch->production_date->toDateString()`
  - `age_months`: `number_format($m['age_months'], 2, '.', '')`
  - `initial_weight_kg`: `$this->initial_weight_kg`
  - `current_weight_kg`: `number_format($m['current_kg'], 3, '.', '')`
  - `theoretical_weight_kg`: `number_format($m['theoretical_kg'], 3, '.', '')`
  - `weight_loss_pct`: `number_format($m['loss_pct'], 3, '.', '')`
  - `theoretical_weight_loss_pct`: `number_format($m['theoretical_loss_pct'], 3, '.', '')`
  - `sold_at`: `$this->sold_at?->toIso8601String()`
  - `sold_weight_kg`: `$this->sold_weight_kg`
  - `sale_variance_kg`: `$this->sale_variance_kg`
  - `customer_name`: `$this->customer_name`
  - `customer_id`: `$this->customer_id`
  - `invoice_ref`: `$this->invoice_ref`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->wheels->query()`, `$this->wheels->totals()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/wheels/sell`

- **Route Name**: `dairy-cheese.wheels.sell`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@sell`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\SellWheelsRequest`
  - **Regole**:
    - `wheel_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `wheel_ids.*`: `['uuid', $this->existsIn('dairy_cheese_aging_wheels')]`
    - `customer_id`: `['nullable', 'uuid', $this->existsIn('contacts')]`
    - `customer_name`: `['required', 'string', 'max:200']`
    - `weights`: `['required', 'array']`
    - `weights.*`: `['numeric', 'gt:0', 'max:200']`
    - `invoice_ref`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\WheelResource`
  - `id`: `$this->id`
  - `serial`: `$this->serial`
  - `vat_batch_id`: `$this->vat_batch_id`
  - `vat_batch_code`: `$this->batch->code`
  - `cheese_type`: `$this->batch->cheese_type`
  - `rack_id`: `$this->rack_id`
  - `room`: `$this->rack?->room`
  - `rack`: `$this->rack?->rack`
  - `shelf`: `$this->rack?->shelf`
  - `position`: `$this->position`
  - `status`: `$this->status`
  - `grade`: `$this->grade`
  - `branded`: `(bool) $this->branded`
  - `branded_at`: `$this->branded_at?->toIso8601String()`
  - `production_date`: `$this->batch->production_date->toDateString()`
  - `age_months`: `number_format($m['age_months'], 2, '.', '')`
  - `initial_weight_kg`: `$this->initial_weight_kg`
  - `current_weight_kg`: `number_format($m['current_kg'], 3, '.', '')`
  - `theoretical_weight_kg`: `number_format($m['theoretical_kg'], 3, '.', '')`
  - `weight_loss_pct`: `number_format($m['loss_pct'], 3, '.', '')`
  - `theoretical_weight_loss_pct`: `number_format($m['theoretical_loss_pct'], 3, '.', '')`
  - `sold_at`: `$this->sold_at?->toIso8601String()`
  - `sold_weight_kg`: `$this->sold_weight_kg`
  - `sale_variance_kg`: `$this->sale_variance_kg`
  - `customer_name`: `$this->customer_name`
  - `customer_id`: `$this->customer_id`
  - `invoice_ref`: `$this->invoice_ref`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dairy-cheese/wheels/{id}`

- **Route Name**: `dairy-cheese.wheels.show`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\WheelResource`
  - `id`: `$this->id`
  - `serial`: `$this->serial`
  - `vat_batch_id`: `$this->vat_batch_id`
  - `vat_batch_code`: `$this->batch->code`
  - `cheese_type`: `$this->batch->cheese_type`
  - `rack_id`: `$this->rack_id`
  - `room`: `$this->rack?->room`
  - `rack`: `$this->rack?->rack`
  - `shelf`: `$this->rack?->shelf`
  - `position`: `$this->position`
  - `status`: `$this->status`
  - `grade`: `$this->grade`
  - `branded`: `(bool) $this->branded`
  - `branded_at`: `$this->branded_at?->toIso8601String()`
  - `production_date`: `$this->batch->production_date->toDateString()`
  - `age_months`: `number_format($m['age_months'], 2, '.', '')`
  - `initial_weight_kg`: `$this->initial_weight_kg`
  - `current_weight_kg`: `number_format($m['current_kg'], 3, '.', '')`
  - `theoretical_weight_kg`: `number_format($m['theoretical_kg'], 3, '.', '')`
  - `weight_loss_pct`: `number_format($m['loss_pct'], 3, '.', '')`
  - `theoretical_weight_loss_pct`: `number_format($m['theoretical_loss_pct'], 3, '.', '')`
  - `sold_at`: `$this->sold_at?->toIso8601String()`
  - `sold_weight_kg`: `$this->sold_weight_kg`
  - `sale_variance_kg`: `$this->sale_variance_kg`
  - `customer_name`: `$this->customer_name`
  - `customer_id`: `$this->customer_id`
  - `invoice_ref`: `$this->invoice_ref`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['batch', 'rack']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/wheels/{id}/grade`

- **Route Name**: `dairy-cheese.wheels.grade`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@grade`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `branded`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\GradeWheelRequest`
  - **Regole**:
    - `grade`: `['required', 'in:first_category,second_category,discard']`
    - `branded`: `['required', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\WheelResource`
  - `id`: `$this->id`
  - `serial`: `$this->serial`
  - `vat_batch_id`: `$this->vat_batch_id`
  - `vat_batch_code`: `$this->batch->code`
  - `cheese_type`: `$this->batch->cheese_type`
  - `rack_id`: `$this->rack_id`
  - `room`: `$this->rack?->room`
  - `rack`: `$this->rack?->rack`
  - `shelf`: `$this->rack?->shelf`
  - `position`: `$this->position`
  - `status`: `$this->status`
  - `grade`: `$this->grade`
  - `branded`: `(bool) $this->branded`
  - `branded_at`: `$this->branded_at?->toIso8601String()`
  - `production_date`: `$this->batch->production_date->toDateString()`
  - `age_months`: `number_format($m['age_months'], 2, '.', '')`
  - `initial_weight_kg`: `$this->initial_weight_kg`
  - `current_weight_kg`: `number_format($m['current_kg'], 3, '.', '')`
  - `theoretical_weight_kg`: `number_format($m['theoretical_kg'], 3, '.', '')`
  - `weight_loss_pct`: `number_format($m['loss_pct'], 3, '.', '')`
  - `theoretical_weight_loss_pct`: `number_format($m['theoretical_loss_pct'], 3, '.', '')`
  - `sold_at`: `$this->sold_at?->toIso8601String()`
  - `sold_weight_kg`: `$this->sold_weight_kg`
  - `sale_variance_kg`: `$this->sale_variance_kg`
  - `customer_name`: `$this->customer_name`
  - `customer_id`: `$this->customer_id`
  - `invoice_ref`: `$this->invoice_ref`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'batch'`
- **Service / Action Calls**: `$this->wheels->grade()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/wheels/{id}/move`

- **Route Name**: `dairy-cheese.wheels.move`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@move`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\MoveWheelRequest`
  - **Regole**:
    - `rack_id`: `['required', 'uuid', $this->existsIn('dairy_aging_racks')]`
    - `position`: `['nullable', 'integer', 'min:1', 'max:100000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\WheelResource`
  - `id`: `$this->id`
  - `serial`: `$this->serial`
  - `vat_batch_id`: `$this->vat_batch_id`
  - `vat_batch_code`: `$this->batch->code`
  - `cheese_type`: `$this->batch->cheese_type`
  - `rack_id`: `$this->rack_id`
  - `room`: `$this->rack?->room`
  - `rack`: `$this->rack?->rack`
  - `shelf`: `$this->rack?->shelf`
  - `position`: `$this->position`
  - `status`: `$this->status`
  - `grade`: `$this->grade`
  - `branded`: `(bool) $this->branded`
  - `branded_at`: `$this->branded_at?->toIso8601String()`
  - `production_date`: `$this->batch->production_date->toDateString()`
  - `age_months`: `number_format($m['age_months'], 2, '.', '')`
  - `initial_weight_kg`: `$this->initial_weight_kg`
  - `current_weight_kg`: `number_format($m['current_kg'], 3, '.', '')`
  - `theoretical_weight_kg`: `number_format($m['theoretical_kg'], 3, '.', '')`
  - `weight_loss_pct`: `number_format($m['loss_pct'], 3, '.', '')`
  - `theoretical_weight_loss_pct`: `number_format($m['theoretical_loss_pct'], 3, '.', '')`
  - `sold_at`: `$this->sold_at?->toIso8601String()`
  - `sold_weight_kg`: `$this->sold_weight_kg`
  - `sale_variance_kg`: `$this->sale_variance_kg`
  - `customer_name`: `$this->customer_name`
  - `customer_id`: `$this->customer_id`
  - `invoice_ref`: `$this->invoice_ref`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'batch'`
- **Service / Action Calls**: `$this->wheels->move()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dairy-cheese/wheels/{id}/weigh`

- **Route Name**: `dairy-cheese.wheels.weigh`
- **Action**: `Modules\DairyCheeseManufacturing\Http\Controllers\WheelController@weigh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dairy_cheese`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DairyCheeseManufacturing\Http\Requests\WeighWheelRequest`
  - **Regole**:
    - `weight_kg`: `['required', 'numeric', 'gt:0', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DairyCheeseManufacturing\Http\Resources\WheelResource`
  - `id`: `$this->id`
  - `serial`: `$this->serial`
  - `vat_batch_id`: `$this->vat_batch_id`
  - `vat_batch_code`: `$this->batch->code`
  - `cheese_type`: `$this->batch->cheese_type`
  - `rack_id`: `$this->rack_id`
  - `room`: `$this->rack?->room`
  - `rack`: `$this->rack?->rack`
  - `shelf`: `$this->rack?->shelf`
  - `position`: `$this->position`
  - `status`: `$this->status`
  - `grade`: `$this->grade`
  - `branded`: `(bool) $this->branded`
  - `branded_at`: `$this->branded_at?->toIso8601String()`
  - `production_date`: `$this->batch->production_date->toDateString()`
  - `age_months`: `number_format($m['age_months'], 2, '.', '')`
  - `initial_weight_kg`: `$this->initial_weight_kg`
  - `current_weight_kg`: `number_format($m['current_kg'], 3, '.', '')`
  - `theoretical_weight_kg`: `number_format($m['theoretical_kg'], 3, '.', '')`
  - `weight_loss_pct`: `number_format($m['loss_pct'], 3, '.', '')`
  - `theoretical_weight_loss_pct`: `number_format($m['theoretical_loss_pct'], 3, '.', '')`
  - `sold_at`: `$this->sold_at?->toIso8601String()`
  - `sold_weight_kg`: `$this->sold_weight_kg`
  - `sale_variance_kg`: `$this->sale_variance_kg`
  - `customer_name`: `$this->customer_name`
  - `customer_id`: `$this->customer_id`
  - `invoice_ref`: `$this->invoice_ref`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'batch'`
- **Service / Action Calls**: `$this->wheels->weigh()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

