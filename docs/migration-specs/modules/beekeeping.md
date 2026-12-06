# Modulo: BEEKEEPING

Totale endpoint: **49**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/beekeeping/apiaries` | `beekeeping.apiaries.index` | `Modules\Beekeeping\Http\Controllers\ApiaryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/apiaries` | `beekeeping.apiaries.store` | `Modules\Beekeeping\Http\Controllers\ApiaryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/apiaries/{id}` | `beekeeping.apiaries.show` | `Modules\Beekeeping\Http\Controllers\ApiaryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `PUT` | `/api/v1/beekeeping/apiaries/{id}` | `beekeeping.apiaries.update` | `Modules\Beekeeping\Http\Controllers\ApiaryController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `DELETE` | `/api/v1/beekeeping/apiaries/{id}` | `beekeeping.apiaries.destroy` | `Modules\Beekeeping\Http\Controllers\ApiaryController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/apiaries/{id}/locks` | `beekeeping.apiaries.locks` | `Modules\Beekeeping\Http\Controllers\VarroaController@locks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/batches` | `beekeeping.batches.index` | `Modules\Beekeeping\Http\Controllers\HoneyController@batches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/batches` | `beekeeping.batches.store` | `Modules\Beekeeping\Http\Controllers\HoneyController@storeBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/batches/{id}` | `beekeeping.batches.show` | `Modules\Beekeeping\Http\Controllers\HoneyController@showBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `PUT` | `/api/v1/beekeeping/batches/{id}/analysis` | `beekeeping.batches.analysis` | `Modules\Beekeeping\Http\Controllers\HoneyController@analysis` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/batches/{id}/jarring` | `beekeeping.batches.jarring` | `Modules\Beekeeping\Http\Controllers\HoneyController@jar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/census` | `beekeeping.census.index` | `Modules\Beekeeping\Http\Controllers\CensusController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/census/generate` | `beekeeping.census.generate` | `Modules\Beekeeping\Http\Controllers\CensusController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/census/{id}/export/csv` | `beekeeping.census.csv` | `Modules\Beekeeping\Http\Controllers\CensusController@csv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/census/{id}/export/xml` | `beekeeping.census.xml` | `Modules\Beekeeping\Http\Controllers\CensusController@xml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/census/{id}/submit` | `beekeeping.census.submit` | `Modules\Beekeeping\Http\Controllers\CensusController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/dashboard` | `beekeeping.dashboard` | `Modules\Beekeeping\Http\Controllers\DashboardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/documents/batches/{id}/haccp` | `beekeeping.documents.haccp` | `Modules\Beekeeping\Http\Controllers\DocumentController@haccp` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/documents/census/{id}` | `beekeeping.documents.census` | `Modules\Beekeeping\Http\Controllers\DocumentController@census` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/documents/hive-qr-sheet` | `beekeeping.documents.qr-sheet` | `Modules\Beekeeping\Http\Controllers\DocumentController@qrSheet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/documents/jarring-runs/{id}/label` | `beekeeping.documents.jar-label` | `Modules\Beekeeping\Http\Controllers\DocumentController@jarLabel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/documents/movements/{id}` | `beekeeping.documents.movement` | `Modules\Beekeeping\Http\Controllers\DocumentController@movement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/documents/varroa-register` | `beekeeping.documents.varroa-register` | `Modules\Beekeeping\Http\Controllers\DocumentController@varroaRegister` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/hives` | `beekeeping.hives.index` | `Modules\Beekeeping\Http\Controllers\HiveController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/hives` | `beekeeping.hives.store` | `Modules\Beekeeping\Http\Controllers\HiveController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/hives/by-qr/{token}` | `beekeeping.hives.by-qr` | `Modules\Beekeeping\Http\Controllers\HiveController@byQr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/hives/{id}` | `beekeeping.hives.show` | `Modules\Beekeeping\Http\Controllers\HiveController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `PUT` | `/api/v1/beekeeping/hives/{id}` | `beekeeping.hives.update` | `Modules\Beekeeping\Http\Controllers\HiveController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `DELETE` | `/api/v1/beekeeping/hives/{id}` | `beekeeping.hives.destroy` | `Modules\Beekeeping\Http\Controllers\HiveController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/hives/{id}/inspections` | `beekeeping.inspections.index` | `Modules\Beekeeping\Http\Controllers\InspectionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/hives/{id}/inspections` | `beekeeping.inspections.store` | `Modules\Beekeeping\Http\Controllers\InspectionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/inspections/batch` | `beekeeping.inspections.batch` | `Modules\Beekeeping\Http\Controllers\InspectionController@batch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/intakes` | `beekeeping.intakes.index` | `Modules\Beekeeping\Http\Controllers\HoneyController@intakes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/intakes` | `beekeeping.intakes.store` | `Modules\Beekeeping\Http\Controllers\HoneyController@storeIntake` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/lookups` | `beekeeping.lookups` | `Modules\Beekeeping\Http\Controllers\LookupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/map` | `beekeeping.map` | `Modules\Beekeeping\Http\Controllers\DashboardController@map` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/movements` | `beekeeping.movements.index` | `Modules\Beekeeping\Http\Controllers\MovementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/movements` | `beekeeping.movements.store` | `Modules\Beekeeping\Http\Controllers\MovementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/movements/{id}` | `beekeeping.movements.show` | `Modules\Beekeeping\Http\Controllers\MovementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/movements/{id}/status` | `beekeeping.movements.status` | `Modules\Beekeeping\Http\Controllers\MovementController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/tax/profile` | `beekeeping.tax.profile` | `Modules\Beekeeping\Http\Controllers\TaxController@profile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `PUT` | `/api/v1/beekeeping/tax/profile` | `beekeeping.tax.profile.save` | `Modules\Beekeeping\Http\Controllers\TaxController@saveProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/tax/quote` | `beekeeping.tax.quote` | `Modules\Beekeeping\Http\Controllers\TaxController@quote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping,read` |
| `GET|HEAD` | `/api/v1/beekeeping/traceability/backward/{lotCode}` | `beekeeping.traceability.backward` | `Modules\Beekeeping\Http\Controllers\TraceabilityController@backward` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/traceability/forward` | `beekeeping.traceability.forward` | `Modules\Beekeeping\Http\Controllers\TraceabilityController@forward` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/varroa/counts` | `beekeeping.varroa.counts.index` | `Modules\Beekeeping\Http\Controllers\VarroaController@counts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/varroa/counts` | `beekeeping.varroa.counts.store` | `Modules\Beekeeping\Http\Controllers\VarroaController@storeCount` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `GET|HEAD` | `/api/v1/beekeeping/varroa/treatments` | `beekeeping.varroa.treatments.index` | `Modules\Beekeeping\Http\Controllers\VarroaController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |
| `POST` | `/api/v1/beekeeping/varroa/treatments` | `beekeeping.varroa.treatments.store` | `Modules\Beekeeping\Http\Controllers\VarroaController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/beekeeping/apiaries`

- **Route Name**: `beekeeping.apiaries.index`
- **Action**: `Modules\Beekeeping\Http\Controllers\ApiaryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\ApiaryResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `municipality`: `$this->municipality`
  - `province_canton`: `$this->province_canton`
  - `registry_code`: `$this->registry_code`
  - `apiary_type`: `$this->apiary_type`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `altitude_m`: `$this->altitude_m`
  - `foraging_radius_m`: `$this->foraging_radius_m`
  - `flora_notes`: `$this->flora_notes`
  - `blooming_calendar`: `$this->blooming_calendar`
  - `weather_notes`: `$this->weather_notes`
  - `is_active`: `$this->is_active`
  - `hives_count`: `$this->whenCounted('hives')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/apiaries`

- **Route Name**: `beekeeping.apiaries.store`
- **Action**: `Modules\Beekeeping\Http\Controllers\ApiaryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\SaveApiaryRequest`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', $code]`
    - `name`: `[$required, 'string', 'max:200']`
    - `country`: `[$required, Rule::enum(Country::class)]`
    - `municipality`: `['nullable', 'string', 'max:120']`
    - `province_canton`: `['nullable', 'string', 'max:4']`
    - `registry_code`: `['nullable', 'string', 'max:60']`
    - `apiary_type`: `['sometimes', Rule::enum(ApiaryType::class)]`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `altitude_m`: `['nullable', 'integer', 'between:-100,5000']`
    - `foraging_radius_m`: `['sometimes', 'integer', 'between:100,10000']`
    - `flora_notes`: `['nullable', 'string', 'max:2000']`
    - `blooming_calendar`: `['nullable', 'string', 'max:2000']`
    - `weather_notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\ApiaryResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `municipality`: `$this->municipality`
  - `province_canton`: `$this->province_canton`
  - `registry_code`: `$this->registry_code`
  - `apiary_type`: `$this->apiary_type`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `altitude_m`: `$this->altitude_m`
  - `foraging_radius_m`: `$this->foraging_radius_m`
  - `flora_notes`: `$this->flora_notes`
  - `blooming_calendar`: `$this->blooming_calendar`
  - `weather_notes`: `$this->weather_notes`
  - `is_active`: `$this->is_active`
  - `hives_count`: `$this->whenCounted('hives')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/apiaries/{id}`

- **Route Name**: `beekeeping.apiaries.show`
- **Action**: `Modules\Beekeeping\Http\Controllers\ApiaryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\ApiaryResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `municipality`: `$this->municipality`
  - `province_canton`: `$this->province_canton`
  - `registry_code`: `$this->registry_code`
  - `apiary_type`: `$this->apiary_type`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `altitude_m`: `$this->altitude_m`
  - `foraging_radius_m`: `$this->foraging_radius_m`
  - `flora_notes`: `$this->flora_notes`
  - `blooming_calendar`: `$this->blooming_calendar`
  - `weather_notes`: `$this->weather_notes`
  - `is_active`: `$this->is_active`
  - `hives_count`: `$this->whenCounted('hives')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/beekeeping/apiaries/{id}`

- **Route Name**: `beekeeping.apiaries.update`
- **Action**: `Modules\Beekeeping\Http\Controllers\ApiaryController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\SaveApiaryRequest`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', $code]`
    - `name`: `[$required, 'string', 'max:200']`
    - `country`: `[$required, Rule::enum(Country::class)]`
    - `municipality`: `['nullable', 'string', 'max:120']`
    - `province_canton`: `['nullable', 'string', 'max:4']`
    - `registry_code`: `['nullable', 'string', 'max:60']`
    - `apiary_type`: `['sometimes', Rule::enum(ApiaryType::class)]`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `altitude_m`: `['nullable', 'integer', 'between:-100,5000']`
    - `foraging_radius_m`: `['sometimes', 'integer', 'between:100,10000']`
    - `flora_notes`: `['nullable', 'string', 'max:2000']`
    - `blooming_calendar`: `['nullable', 'string', 'max:2000']`
    - `weather_notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\ApiaryResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `municipality`: `$this->municipality`
  - `province_canton`: `$this->province_canton`
  - `registry_code`: `$this->registry_code`
  - `apiary_type`: `$this->apiary_type`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `altitude_m`: `$this->altitude_m`
  - `foraging_radius_m`: `$this->foraging_radius_m`
  - `flora_notes`: `$this->flora_notes`
  - `blooming_calendar`: `$this->blooming_calendar`
  - `weather_notes`: `$this->weather_notes`
  - `is_active`: `$this->is_active`
  - `hives_count`: `$this->whenCounted('hives')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/beekeeping/apiaries/{id}`

- **Route Name**: `beekeeping.apiaries.destroy`
- **Action**: `Modules\Beekeeping\Http\Controllers\ApiaryController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (Hive::query()->where('apiary_id', $apiary->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/apiaries/{id}/locks`

- **Route Name**: `beekeeping.apiaries.locks`
- **Action**: `Modules\Beekeeping\Http\Controllers\VarroaController@locks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->service->locksOfApiary(Apiary::query()->findOrFail($id)->id))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->locksOfApiary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/batches`

- **Route Name**: `beekeeping.batches.index`
- **Action**: `Modules\Beekeeping\Http\Controllers\HoneyController@batches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `lot_code`: `$this->lot_code`
  - `extracted_on`: `$this->extracted_on->toDateString()`
  - `botanical_origin`: `$this->botanical_origin`
  - `extracted_kg`: `$this->extracted_kg`
  - `hives_harvested`: `$this->hives_harvested`
  - `yield_per_hive_kg`: `$this->yieldPerHiveKg()`
  - `tank_code`: `$this->tank_code`
  - `decanted_on`: `$this->decanted_on?->toDateString()`
  - `moisture_pct`: `$this->moisture_pct`
  - `hmf_mg_kg`: `$this->hmf_mg_kg`
  - `moisture_status`: `$this->quality()->moistureStatus()`
  - `hmf_status`: `$this->quality()->hmfStatus()`
  - `quality_warnings`: `$this->quality()->warnings()`
  - `is_marketable`: `$this->quality()->isMarketable()`
  - `organoleptic_notes`: `$this->organoleptic_notes`
  - `process_notes`: `$this->process_notes`
  - `jarred_kg`: `$this->whenLoaded('jarringRuns', fn(): float => round((float) $this->jarringRuns->sum('net_kg'), 2))`
  - `intakes`: `$this->whenLoaded('intakes', fn() => IntakeResource::collection($this->intakes))`
  - `jarring_runs`: `$this->whenLoaded('jarringRuns', fn() => JarringRunResource::collection($this->jarringRuns))`
  - **Nested Resource `Modules\Beekeeping\Http\Resources\IntakeResource`**:
    - `id`: `$this->id`
    - `apiary_id`: `$this->apiary_id`
    - `extraction_batch_id`: `$this->extraction_batch_id`
    - `harvested_on`: `$this->harvested_on->toDateString()`
    - `botanical_origin`: `$this->botanical_origin`
    - `supers_count`: `$this->supers_count`
    - `gross_weight_kg`: `$this->gross_weight_kg`
    - `net_weight_kg`: `$this->net_weight_kg`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Beekeeping\Http\Resources\JarringRunResource`**:
    - `id`: `$this->id`
    - `extraction_batch_id`: `$this->extraction_batch_id`
    - `jar_lot_code`: `$this->jar_lot_code`
    - `jarred_on`: `$this->jarred_on->toDateString()`
    - `jar_format_g`: `$this->jar_format_g`
    - `jars_count`: `$this->jars_count`
    - `net_kg`: `$this->net_kg`
    - `best_before`: `$this->best_before->toDateString()`
    - `origin_country`: `$this->origin_country`
    - `warehouse_id`: `$this->warehouse_id`
    - `stock_movements`: `$this->stock_movements ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'jarringRuns'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/batches`

- **Route Name**: `beekeeping.batches.store`
- **Action**: `Modules\Beekeeping\Http\Controllers\HoneyController@storeBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\CreateBatchRequest`
  - **Regole**:
    - `intake_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `intake_ids.*`: `['uuid', $this->existsInTenant('bee_super_intakes')]`
    - `extracted_on`: `['required', 'date', 'before_or_equal:today']`
    - `botanical_origin`: `['nullable', Rule::enum(BotanicalOrigin::class)]`
    - `extracted_kg`: `['nullable', 'numeric', 'min:0.01', 'max:99999']`
    - `hives_harvested`: `['nullable', 'integer', 'between:1,2000']`
    - `tank_code`: `['nullable', 'string', 'max:40']`
    - `process_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `lot_code`: `$this->lot_code`
  - `extracted_on`: `$this->extracted_on->toDateString()`
  - `botanical_origin`: `$this->botanical_origin`
  - `extracted_kg`: `$this->extracted_kg`
  - `hives_harvested`: `$this->hives_harvested`
  - `yield_per_hive_kg`: `$this->yieldPerHiveKg()`
  - `tank_code`: `$this->tank_code`
  - `decanted_on`: `$this->decanted_on?->toDateString()`
  - `moisture_pct`: `$this->moisture_pct`
  - `hmf_mg_kg`: `$this->hmf_mg_kg`
  - `moisture_status`: `$this->quality()->moistureStatus()`
  - `hmf_status`: `$this->quality()->hmfStatus()`
  - `quality_warnings`: `$this->quality()->warnings()`
  - `is_marketable`: `$this->quality()->isMarketable()`
  - `organoleptic_notes`: `$this->organoleptic_notes`
  - `process_notes`: `$this->process_notes`
  - `jarred_kg`: `$this->whenLoaded('jarringRuns', fn(): float => round((float) $this->jarringRuns->sum('net_kg'), 2))`
  - `intakes`: `$this->whenLoaded('intakes', fn() => IntakeResource::collection($this->intakes))`
  - `jarring_runs`: `$this->whenLoaded('jarringRuns', fn() => JarringRunResource::collection($this->jarringRuns))`
  - **Nested Resource `Modules\Beekeeping\Http\Resources\IntakeResource`**:
    - `id`: `$this->id`
    - `apiary_id`: `$this->apiary_id`
    - `extraction_batch_id`: `$this->extraction_batch_id`
    - `harvested_on`: `$this->harvested_on->toDateString()`
    - `botanical_origin`: `$this->botanical_origin`
    - `supers_count`: `$this->supers_count`
    - `gross_weight_kg`: `$this->gross_weight_kg`
    - `net_weight_kg`: `$this->net_weight_kg`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Beekeeping\Http\Resources\JarringRunResource`**:
    - `id`: `$this->id`
    - `extraction_batch_id`: `$this->extraction_batch_id`
    - `jar_lot_code`: `$this->jar_lot_code`
    - `jarred_on`: `$this->jarred_on->toDateString()`
    - `jar_format_g`: `$this->jar_format_g`
    - `jars_count`: `$this->jars_count`
    - `net_kg`: `$this->net_kg`
    - `best_before`: `$this->best_before->toDateString()`
    - `origin_country`: `$this->origin_country`
    - `warehouse_id`: `$this->warehouse_id`
    - `stock_movements`: `$this->stock_movements ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['intakes', 'jarringRuns']`
- **Service / Action Calls**: `$this->createBatch->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/batches/{id}`

- **Route Name**: `beekeeping.batches.show`
- **Action**: `Modules\Beekeeping\Http\Controllers\HoneyController@showBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `lot_code`: `$this->lot_code`
  - `extracted_on`: `$this->extracted_on->toDateString()`
  - `botanical_origin`: `$this->botanical_origin`
  - `extracted_kg`: `$this->extracted_kg`
  - `hives_harvested`: `$this->hives_harvested`
  - `yield_per_hive_kg`: `$this->yieldPerHiveKg()`
  - `tank_code`: `$this->tank_code`
  - `decanted_on`: `$this->decanted_on?->toDateString()`
  - `moisture_pct`: `$this->moisture_pct`
  - `hmf_mg_kg`: `$this->hmf_mg_kg`
  - `moisture_status`: `$this->quality()->moistureStatus()`
  - `hmf_status`: `$this->quality()->hmfStatus()`
  - `quality_warnings`: `$this->quality()->warnings()`
  - `is_marketable`: `$this->quality()->isMarketable()`
  - `organoleptic_notes`: `$this->organoleptic_notes`
  - `process_notes`: `$this->process_notes`
  - `jarred_kg`: `$this->whenLoaded('jarringRuns', fn(): float => round((float) $this->jarringRuns->sum('net_kg'), 2))`
  - `intakes`: `$this->whenLoaded('intakes', fn() => IntakeResource::collection($this->intakes))`
  - `jarring_runs`: `$this->whenLoaded('jarringRuns', fn() => JarringRunResource::collection($this->jarringRuns))`
  - **Nested Resource `Modules\Beekeeping\Http\Resources\IntakeResource`**:
    - `id`: `$this->id`
    - `apiary_id`: `$this->apiary_id`
    - `extraction_batch_id`: `$this->extraction_batch_id`
    - `harvested_on`: `$this->harvested_on->toDateString()`
    - `botanical_origin`: `$this->botanical_origin`
    - `supers_count`: `$this->supers_count`
    - `gross_weight_kg`: `$this->gross_weight_kg`
    - `net_weight_kg`: `$this->net_weight_kg`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Beekeeping\Http\Resources\JarringRunResource`**:
    - `id`: `$this->id`
    - `extraction_batch_id`: `$this->extraction_batch_id`
    - `jar_lot_code`: `$this->jar_lot_code`
    - `jarred_on`: `$this->jarred_on->toDateString()`
    - `jar_format_g`: `$this->jar_format_g`
    - `jars_count`: `$this->jars_count`
    - `net_kg`: `$this->net_kg`
    - `best_before`: `$this->best_before->toDateString()`
    - `origin_country`: `$this->origin_country`
    - `warehouse_id`: `$this->warehouse_id`
    - `stock_movements`: `$this->stock_movements ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['intakes', 'jarringRuns']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/beekeeping/batches/{id}/analysis`

- **Route Name**: `beekeeping.batches.analysis`
- **Action**: `Modules\Beekeeping\Http\Controllers\HoneyController@analysis`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\RecordAnalysisRequest`
  - **Regole**:
    - `tank_code`: `['nullable', 'string', 'max:40']`
    - `decanted_on`: `['nullable', 'date']`
    - `moisture_pct`: `['nullable', 'numeric', 'between:10,40']`
    - `hmf_mg_kg`: `['nullable', 'numeric', 'between:0,500']`
    - `organoleptic_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\BatchResource`
  - `id`: `$this->id`
  - `lot_code`: `$this->lot_code`
  - `extracted_on`: `$this->extracted_on->toDateString()`
  - `botanical_origin`: `$this->botanical_origin`
  - `extracted_kg`: `$this->extracted_kg`
  - `hives_harvested`: `$this->hives_harvested`
  - `yield_per_hive_kg`: `$this->yieldPerHiveKg()`
  - `tank_code`: `$this->tank_code`
  - `decanted_on`: `$this->decanted_on?->toDateString()`
  - `moisture_pct`: `$this->moisture_pct`
  - `hmf_mg_kg`: `$this->hmf_mg_kg`
  - `moisture_status`: `$this->quality()->moistureStatus()`
  - `hmf_status`: `$this->quality()->hmfStatus()`
  - `quality_warnings`: `$this->quality()->warnings()`
  - `is_marketable`: `$this->quality()->isMarketable()`
  - `organoleptic_notes`: `$this->organoleptic_notes`
  - `process_notes`: `$this->process_notes`
  - `jarred_kg`: `$this->whenLoaded('jarringRuns', fn(): float => round((float) $this->jarringRuns->sum('net_kg'), 2))`
  - `intakes`: `$this->whenLoaded('intakes', fn() => IntakeResource::collection($this->intakes))`
  - `jarring_runs`: `$this->whenLoaded('jarringRuns', fn() => JarringRunResource::collection($this->jarringRuns))`
  - **Nested Resource `Modules\Beekeeping\Http\Resources\IntakeResource`**:
    - `id`: `$this->id`
    - `apiary_id`: `$this->apiary_id`
    - `extraction_batch_id`: `$this->extraction_batch_id`
    - `harvested_on`: `$this->harvested_on->toDateString()`
    - `botanical_origin`: `$this->botanical_origin`
    - `supers_count`: `$this->supers_count`
    - `gross_weight_kg`: `$this->gross_weight_kg`
    - `net_weight_kg`: `$this->net_weight_kg`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Beekeeping\Http\Resources\JarringRunResource`**:
    - `id`: `$this->id`
    - `extraction_batch_id`: `$this->extraction_batch_id`
    - `jar_lot_code`: `$this->jar_lot_code`
    - `jarred_on`: `$this->jarred_on->toDateString()`
    - `jar_format_g`: `$this->jar_format_g`
    - `jars_count`: `$this->jars_count`
    - `net_kg`: `$this->net_kg`
    - `best_before`: `$this->best_before->toDateString()`
    - `origin_country`: `$this->origin_country`
    - `warehouse_id`: `$this->warehouse_id`
    - `stock_movements`: `$this->stock_movements ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['intakes', 'jarringRuns']`
- **Service / Action Calls**: `$this->honey->recordAnalysis()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/batches/{id}/jarring`

- **Route Name**: `beekeeping.batches.jarring`
- **Action**: `Modules\Beekeeping\Http\Controllers\HoneyController@jar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\RecordJarringRequest`
  - **Regole**:
    - `jarred_on`: `['required', 'date', 'before_or_equal:today']`
    - `jar_format_g`: `['required', 'integer', Rule::in((array) config('beekeeping.jar_formats_g')), 'min:1']`
    - `jars_count`: `['required', 'integer', 'between:1,100000']`
    - `origin_country`: `['nullable', Rule::enum(Country::class)]`
    - `warehouse_id`: `['nullable', 'uuid', $this->existsInTenant('warehouses')]`
    - `jar_product_id`: `['nullable', 'uuid', $this->existsInTenant('products'), 'required_with:warehouse_id']`
    - `cap_product_id`: `['nullable', 'uuid', $this->existsInTenant('products')]`
    - `label_product_id`: `['nullable', 'uuid', $this->existsInTenant('products')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\JarringRunResource`
  - `id`: `$this->id`
  - `extraction_batch_id`: `$this->extraction_batch_id`
  - `jar_lot_code`: `$this->jar_lot_code`
  - `jarred_on`: `$this->jarred_on->toDateString()`
  - `jar_format_g`: `$this->jar_format_g`
  - `jars_count`: `$this->jars_count`
  - `net_kg`: `$this->net_kg`
  - `best_before`: `$this->best_before->toDateString()`
  - `origin_country`: `$this->origin_country`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_movements`: `$this->stock_movements ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recordJarring->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/census`

- **Route Name**: `beekeeping.census.index`
- **Action**: `Modules\Beekeeping\Http\Controllers\CensusController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\CensusResource`
  - `id`: `$this->id`
  - `census_year`: `$this->census_year`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `window_start`: `$this->window_start->toDateString()`
  - `window_end`: `$this->window_end->toDateString()`
  - `total_hives`: `$this->total_hives`
  - `total_nuclei`: `$this->total_nuclei`
  - `snapshot`: `$this->snapshot`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `in_window`: `app(CensusService::class)->isWithinWindow($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/census/generate`

- **Route Name**: `beekeeping.census.generate`
- **Action**: `Modules\Beekeeping\Http\Controllers\CensusController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\GenerateCensusRequest`
  - **Regole**:
    - `census_year`: `['required', 'integer', 'between:2000,2100']`
    - `country`: `['required', Rule::enum(Country::class)]`
    - `submission_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\CensusResource`
  - `id`: `$this->id`
  - `census_year`: `$this->census_year`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `window_start`: `$this->window_start->toDateString()`
  - `window_end`: `$this->window_end->toDateString()`
  - `total_hives`: `$this->total_hives`
  - `total_nuclei`: `$this->total_nuclei`
  - `snapshot`: `$this->snapshot`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `in_window`: `app(CensusService::class)->isWithinWindow($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generator->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/census/{id}/export/csv`

- **Route Name**: `beekeeping.census.csv`
- **Action**: `Modules\Beekeeping\Http\Controllers\CensusController@csv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->census->csv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/census/{id}/export/xml`

- **Route Name**: `beekeeping.census.xml`
- **Action**: `Modules\Beekeeping\Http\Controllers\CensusController@xml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->census->xml()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/census/{id}/submit`

- **Route Name**: `beekeeping.census.submit`
- **Action**: `Modules\Beekeeping\Http\Controllers\CensusController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\SubmitCensusRequest`
  - **Regole**:
    - `submission_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\CensusResource`
  - `id`: `$this->id`
  - `census_year`: `$this->census_year`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `window_start`: `$this->window_start->toDateString()`
  - `window_end`: `$this->window_end->toDateString()`
  - `total_hives`: `$this->total_hives`
  - `total_nuclei`: `$this->total_nuclei`
  - `snapshot`: `$this->snapshot`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `in_window`: `app(CensusService::class)->isWithinWindow($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->census->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/dashboard`

- **Route Name**: `beekeeping.dashboard`
- **Action**: `Modules\Beekeeping\Http\Controllers\DashboardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['apiaries' => Apiary::query()->where('is_active', true)->count(), 'hives' => Hive::query()->where('is_nucleus', false)->whereIn('status', ['active', 'orphaned', 'queenless_cell'])->count(), 'nuclei' => Hive::query()->where('is_nucleus', true)->whereIn('status', ['active', 'orphaned', 'queenless_cell'])->count(), 'orphaned_hives' => Hive::query()->whereIn('status', ['orphaned', 'queenless_cell'])->count(), 'active_withdrawals' => VarroaTreatment::query()->whereDate('treatment_date', '<=', $today)->whereDate('withdrawal_end_date', '>', $today)->count()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/documents/batches/{id}/haccp`

- **Route Name**: `beekeeping.documents.haccp`
- **Action**: `Modules\Beekeeping\Http\Controllers\DocumentController@haccp`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'apiary:id,code'`
- **Service / Action Calls**: `$this->documents->haccpSheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/documents/census/{id}`

- **Route Name**: `beekeeping.documents.census`
- **Action**: `Modules\Beekeeping\Http\Controllers\DocumentController@census`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->censusDeclaration()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/documents/hive-qr-sheet`

- **Route Name**: `beekeeping.documents.qr-sheet`
- **Action**: `Modules\Beekeeping\Http\Controllers\DocumentController@qrSheet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `apiary_id`
  - `hive_ids` (default: `[]`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'apiary:id,code,name'`
- **Service / Action Calls**: `$this->documents->hiveQrSheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/documents/jarring-runs/{id}/label`

- **Route Name**: `beekeeping.documents.jar-label`
- **Action**: `Modules\Beekeeping\Http\Controllers\DocumentController@jarLabel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'batch'`
- **Service / Action Calls**: `$this->documents->jarLabel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/documents/movements/{id}`

- **Route Name**: `beekeeping.documents.movement`
- **Action**: `Modules\Beekeeping\Http\Controllers\DocumentController@movement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['origin', 'destination']`
- **Service / Action Calls**: `$this->documents->movementDocument()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/documents/varroa-register`

- **Route Name**: `beekeeping.documents.varroa-register`
- **Action**: `Modules\Beekeeping\Http\Controllers\DocumentController@varroaRegister`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`
  - `apiary_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'apiary:id,code,name'`
- **Service / Action Calls**: `$this->documents->varroaRegister()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/hives`

- **Route Name**: `beekeeping.hives.index`
- **Action**: `Modules\Beekeeping\Http\Controllers\HiveController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `apiary_id`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\HiveResource`
  - `id`: `$this->id`
  - `apiary_id`: `$this->apiary_id`
  - `code`: `$this->code`
  - `qr_token`: `$this->qr_token`
  - `hive_type`: `$this->hive_type`
  - `origin`: `$this->origin`
  - `status`: `$this->status`
  - `is_nucleus`: `$this->is_nucleus`
  - `queen_year`: `$this->queen_year`
  - `queen_marking_color`: `$this->queen_marking_color`
  - `queen_clipped`: `$this->queen_clipped`
  - `queen_genetic_line`: `$this->queen_genetic_line`
  - `queen_breeder`: `$this->queen_breeder`
  - `queen_pedigree_ref`: `$this->queen_pedigree_ref`
  - `queen_status`: `$this->queen_status`
  - `brood_frames`: `$this->brood_frames`
  - `store_frames`: `$this->store_frames`
  - `supers_count`: `$this->supers_count`
  - `strength_score`: `$this->strength_score`
  - `temperament`: `$this->temperament`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `apiary`: `$this->whenLoaded('apiary', fn(): array => ['id' => $this->apiary->id, 'code' => $this->apiary->code, 'name' => $this->apiary->name])`
  - `withdrawal_lock`: `$this->resource->getAttribute('withdrawal_lock')`
  - `alerts`: `app(ColonyAlertService::class)->alerts(['brood_frames' => $this->brood_frames, 'supers_count' => $this->supers_count, 'strength_score' => $this->strength_score, 'queen_status' => $this->queen_status, 'queen_year' => $this->queen_year])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'apiary:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/hives`

- **Route Name**: `beekeeping.hives.store`
- **Action**: `Modules\Beekeeping\Http\Controllers\HiveController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\SaveHiveRequest`
  - **Regole**:
    - `apiary_id`: `[$required, 'uuid', $this->existsInTenant('bee_apiaries')]`
    - `code`: `[$required, 'string', 'max:40', $code]`
    - `hive_type`: `[$required, Rule::enum(HiveType::class)]`
    - `origin`: `['sometimes', Rule::enum(HiveOrigin::class)]`
    - `status`: `['sometimes', Rule::enum(HiveStatus::class)]`
    - `queen_year`: `['nullable', 'integer', 'between:2000,2100']`
    - `queen_clipped`: `['sometimes', 'boolean']`
    - `queen_genetic_line`: `['nullable', Rule::enum(GeneticLine::class)]`
    - `queen_breeder`: `['nullable', 'string', 'max:120']`
    - `queen_pedigree_ref`: `['nullable', 'string', 'max:120']`
    - `queen_status`: `['sometimes', Rule::enum(QueenStatus::class)]`
    - `brood_frames`: `['sometimes', 'integer', 'between:0,40']`
    - `store_frames`: `['sometimes', 'integer', 'between:0,40']`
    - `supers_count`: `['sometimes', 'integer', 'between:0,12']`
    - `strength_score`: `['sometimes', 'integer', 'between:1,5']`
    - `temperament`: `['nullable', 'string', 'max:20']`
    - `installed_on`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\HiveResource`
  - `id`: `$this->id`
  - `apiary_id`: `$this->apiary_id`
  - `code`: `$this->code`
  - `qr_token`: `$this->qr_token`
  - `hive_type`: `$this->hive_type`
  - `origin`: `$this->origin`
  - `status`: `$this->status`
  - `is_nucleus`: `$this->is_nucleus`
  - `queen_year`: `$this->queen_year`
  - `queen_marking_color`: `$this->queen_marking_color`
  - `queen_clipped`: `$this->queen_clipped`
  - `queen_genetic_line`: `$this->queen_genetic_line`
  - `queen_breeder`: `$this->queen_breeder`
  - `queen_pedigree_ref`: `$this->queen_pedigree_ref`
  - `queen_status`: `$this->queen_status`
  - `brood_frames`: `$this->brood_frames`
  - `store_frames`: `$this->store_frames`
  - `supers_count`: `$this->supers_count`
  - `strength_score`: `$this->strength_score`
  - `temperament`: `$this->temperament`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `apiary`: `$this->whenLoaded('apiary', fn(): array => ['id' => $this->apiary->id, 'code' => $this->apiary->code, 'name' => $this->apiary->name])`
  - `withdrawal_lock`: `$this->resource->getAttribute('withdrawal_lock')`
  - `alerts`: `app(ColonyAlertService::class)->alerts(['brood_frames' => $this->brood_frames, 'supers_count' => $this->supers_count, 'strength_score' => $this->strength_score, 'queen_status' => $this->queen_status, 'queen_year' => $this->queen_year])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'apiary:id,code,name'`
- **Service / Action Calls**: `$this->guard->assertCanPlaceSupers()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ((int) ($data['supers_count'] ?? 0) > 0)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/hives/by-qr/{token}`

- **Route Name**: `beekeeping.hives.by-qr`
- **Action**: `Modules\Beekeeping\Http\Controllers\HiveController@byQr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\HiveResource`
  - `id`: `$this->id`
  - `apiary_id`: `$this->apiary_id`
  - `code`: `$this->code`
  - `qr_token`: `$this->qr_token`
  - `hive_type`: `$this->hive_type`
  - `origin`: `$this->origin`
  - `status`: `$this->status`
  - `is_nucleus`: `$this->is_nucleus`
  - `queen_year`: `$this->queen_year`
  - `queen_marking_color`: `$this->queen_marking_color`
  - `queen_clipped`: `$this->queen_clipped`
  - `queen_genetic_line`: `$this->queen_genetic_line`
  - `queen_breeder`: `$this->queen_breeder`
  - `queen_pedigree_ref`: `$this->queen_pedigree_ref`
  - `queen_status`: `$this->queen_status`
  - `brood_frames`: `$this->brood_frames`
  - `store_frames`: `$this->store_frames`
  - `supers_count`: `$this->supers_count`
  - `strength_score`: `$this->strength_score`
  - `temperament`: `$this->temperament`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `apiary`: `$this->whenLoaded('apiary', fn(): array => ['id' => $this->apiary->id, 'code' => $this->apiary->code, 'name' => $this->apiary->name])`
  - `withdrawal_lock`: `$this->resource->getAttribute('withdrawal_lock')`
  - `alerts`: `app(ColonyAlertService::class)->alerts(['brood_frames' => $this->brood_frames, 'supers_count' => $this->supers_count, 'strength_score' => $this->strength_score, 'queen_status' => $this->queen_status, 'queen_year' => $this->queen_year])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'apiary:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/hives/{id}`

- **Route Name**: `beekeeping.hives.show`
- **Action**: `Modules\Beekeeping\Http\Controllers\HiveController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\HiveResource`
  - `id`: `$this->id`
  - `apiary_id`: `$this->apiary_id`
  - `code`: `$this->code`
  - `qr_token`: `$this->qr_token`
  - `hive_type`: `$this->hive_type`
  - `origin`: `$this->origin`
  - `status`: `$this->status`
  - `is_nucleus`: `$this->is_nucleus`
  - `queen_year`: `$this->queen_year`
  - `queen_marking_color`: `$this->queen_marking_color`
  - `queen_clipped`: `$this->queen_clipped`
  - `queen_genetic_line`: `$this->queen_genetic_line`
  - `queen_breeder`: `$this->queen_breeder`
  - `queen_pedigree_ref`: `$this->queen_pedigree_ref`
  - `queen_status`: `$this->queen_status`
  - `brood_frames`: `$this->brood_frames`
  - `store_frames`: `$this->store_frames`
  - `supers_count`: `$this->supers_count`
  - `strength_score`: `$this->strength_score`
  - `temperament`: `$this->temperament`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `apiary`: `$this->whenLoaded('apiary', fn(): array => ['id' => $this->apiary->id, 'code' => $this->apiary->code, 'name' => $this->apiary->name])`
  - `withdrawal_lock`: `$this->resource->getAttribute('withdrawal_lock')`
  - `alerts`: `app(ColonyAlertService::class)->alerts(['brood_frames' => $this->brood_frames, 'supers_count' => $this->supers_count, 'strength_score' => $this->strength_score, 'queen_status' => $this->queen_status, 'queen_year' => $this->queen_year])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'apiary:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/beekeeping/hives/{id}`

- **Route Name**: `beekeeping.hives.update`
- **Action**: `Modules\Beekeeping\Http\Controllers\HiveController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\SaveHiveRequest`
  - **Regole**:
    - `apiary_id`: `[$required, 'uuid', $this->existsInTenant('bee_apiaries')]`
    - `code`: `[$required, 'string', 'max:40', $code]`
    - `hive_type`: `[$required, Rule::enum(HiveType::class)]`
    - `origin`: `['sometimes', Rule::enum(HiveOrigin::class)]`
    - `status`: `['sometimes', Rule::enum(HiveStatus::class)]`
    - `queen_year`: `['nullable', 'integer', 'between:2000,2100']`
    - `queen_clipped`: `['sometimes', 'boolean']`
    - `queen_genetic_line`: `['nullable', Rule::enum(GeneticLine::class)]`
    - `queen_breeder`: `['nullable', 'string', 'max:120']`
    - `queen_pedigree_ref`: `['nullable', 'string', 'max:120']`
    - `queen_status`: `['sometimes', Rule::enum(QueenStatus::class)]`
    - `brood_frames`: `['sometimes', 'integer', 'between:0,40']`
    - `store_frames`: `['sometimes', 'integer', 'between:0,40']`
    - `supers_count`: `['sometimes', 'integer', 'between:0,12']`
    - `strength_score`: `['sometimes', 'integer', 'between:1,5']`
    - `temperament`: `['nullable', 'string', 'max:20']`
    - `installed_on`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\HiveResource`
  - `id`: `$this->id`
  - `apiary_id`: `$this->apiary_id`
  - `code`: `$this->code`
  - `qr_token`: `$this->qr_token`
  - `hive_type`: `$this->hive_type`
  - `origin`: `$this->origin`
  - `status`: `$this->status`
  - `is_nucleus`: `$this->is_nucleus`
  - `queen_year`: `$this->queen_year`
  - `queen_marking_color`: `$this->queen_marking_color`
  - `queen_clipped`: `$this->queen_clipped`
  - `queen_genetic_line`: `$this->queen_genetic_line`
  - `queen_breeder`: `$this->queen_breeder`
  - `queen_pedigree_ref`: `$this->queen_pedigree_ref`
  - `queen_status`: `$this->queen_status`
  - `brood_frames`: `$this->brood_frames`
  - `store_frames`: `$this->store_frames`
  - `supers_count`: `$this->supers_count`
  - `strength_score`: `$this->strength_score`
  - `temperament`: `$this->temperament`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `apiary`: `$this->whenLoaded('apiary', fn(): array => ['id' => $this->apiary->id, 'code' => $this->apiary->code, 'name' => $this->apiary->name])`
  - `withdrawal_lock`: `$this->resource->getAttribute('withdrawal_lock')`
  - `alerts`: `app(ColonyAlertService::class)->alerts(['brood_frames' => $this->brood_frames, 'supers_count' => $this->supers_count, 'strength_score' => $this->strength_score, 'queen_status' => $this->queen_status, 'queen_year' => $this->queen_year])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'apiary:id,code,name'`
- **Service / Action Calls**: `$this->guard->assertCanPlaceSupers()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['supers_count']) && (int) $data['supers_count'] > $hive->supers_count)`
  - Branch: `if (isset($data['hive_type']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/beekeeping/hives/{id}`

- **Route Name**: `beekeeping.hives.destroy`
- **Action**: `Modules\Beekeeping\Http\Controllers\HiveController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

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

### `GET|HEAD /api/v1/beekeeping/hives/{id}/inspections`

- **Route Name**: `beekeeping.inspections.index`
- **Action**: `Modules\Beekeeping\Http\Controllers\InspectionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `hive_id`: `$this->hive_id`
  - `apiary_id`: `$this->apiary_id`
  - `inspected_at`: `$this->inspected_at->toIso8601String()`
  - `operator_id`: `$this->operator_id`
  - `weather`: `$this->weather`
  - `temperature_c`: `$this->temperature_c`
  - `queen_seen`: `$this->queen_seen`
  - `eggs_present`: `$this->eggs_present`
  - `larvae_present`: `$this->larvae_present`
  - `capped_brood_present`: `$this->capped_brood_present`
  - `brood_frames`: `$this->brood_frames`
  - `store_frames`: `$this->store_frames`
  - `supers_added`: `$this->supers_added`
  - `supers_removed`: `$this->supers_removed`
  - `swarm_cells_found`: `$this->swarm_cells_found`
  - `swarm_cells_destroyed`: `$this->swarm_cells_destroyed`
  - `feeding_type`: `$this->feeding_type`
  - `feeding_kg`: `$this->feeding_kg`
  - `strength_score`: `$this->strength_score`
  - `observations`: `$this->observations`
  - `alerts`: `$this->alerts ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/hives/{id}/inspections`

- **Route Name**: `beekeeping.inspections.store`
- **Action**: `Modules\Beekeeping\Http\Controllers\InspectionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\RecordInspectionRequest`
  - **Regole**:
    - `apiary_id`: `['sometimes', 'uuid', $this->existsInTenant('bee_apiaries')]`
    - `hive_ids`: `['sometimes', 'array', 'min:1', 'max:200']`
    - `hive_ids.*`: `['uuid', $this->existsInTenant('bee_hives')]`
    - `inspected_at`: `['nullable', 'date', 'before_or_equal:now']`
    - `weather`: `['nullable', 'string', 'max:30']`
    - `temperature_c`: `['nullable', 'numeric', 'between:-30,50']`
    - `queen_seen`: `['sometimes', 'boolean']`
    - `eggs_present`: `['sometimes', 'boolean']`
    - `larvae_present`: `['sometimes', 'boolean']`
    - `capped_brood_present`: `['sometimes', 'boolean']`
    - `brood_frames`: `['sometimes', 'integer', 'between:0,40']`
    - `store_frames`: `['sometimes', 'integer', 'between:0,40']`
    - `supers_added`: `['sometimes', 'integer', 'between:0,12']`
    - `supers_removed`: `['sometimes', 'integer', 'between:0,12']`
    - `swarm_cells_found`: `['sometimes', 'integer', 'between:0,60']`
    - `swarm_cells_destroyed`: `['sometimes', 'integer', 'between:0,60', 'lte:swarm_cells_found']`
    - `feeding_type`: `['nullable', Rule::enum(FeedingType::class)]`
    - `feeding_kg`: `['nullable', 'numeric', 'between:0,50', 'required_with:feeding_type']`
    - `strength_score`: `['nullable', 'integer', 'between:1,5']`
    - `observations`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `hive_id`: `$this->hive_id`
  - `apiary_id`: `$this->apiary_id`
  - `inspected_at`: `$this->inspected_at->toIso8601String()`
  - `operator_id`: `$this->operator_id`
  - `weather`: `$this->weather`
  - `temperature_c`: `$this->temperature_c`
  - `queen_seen`: `$this->queen_seen`
  - `eggs_present`: `$this->eggs_present`
  - `larvae_present`: `$this->larvae_present`
  - `capped_brood_present`: `$this->capped_brood_present`
  - `brood_frames`: `$this->brood_frames`
  - `store_frames`: `$this->store_frames`
  - `supers_added`: `$this->supers_added`
  - `supers_removed`: `$this->supers_removed`
  - `swarm_cells_found`: `$this->swarm_cells_found`
  - `swarm_cells_destroyed`: `$this->swarm_cells_destroyed`
  - `feeding_type`: `$this->feeding_type`
  - `feeding_kg`: `$this->feeding_kg`
  - `strength_score`: `$this->strength_score`
  - `observations`: `$this->observations`
  - `alerts`: `$this->alerts ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->record->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/inspections/batch`

- **Route Name**: `beekeeping.inspections.batch`
- **Action**: `Modules\Beekeeping\Http\Controllers\InspectionController@batch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\RecordInspectionRequest`
  - **Regole**:
    - `apiary_id`: `['sometimes', 'uuid', $this->existsInTenant('bee_apiaries')]`
    - `hive_ids`: `['sometimes', 'array', 'min:1', 'max:200']`
    - `hive_ids.*`: `['uuid', $this->existsInTenant('bee_hives')]`
    - `inspected_at`: `['nullable', 'date', 'before_or_equal:now']`
    - `weather`: `['nullable', 'string', 'max:30']`
    - `temperature_c`: `['nullable', 'numeric', 'between:-30,50']`
    - `queen_seen`: `['sometimes', 'boolean']`
    - `eggs_present`: `['sometimes', 'boolean']`
    - `larvae_present`: `['sometimes', 'boolean']`
    - `capped_brood_present`: `['sometimes', 'boolean']`
    - `brood_frames`: `['sometimes', 'integer', 'between:0,40']`
    - `store_frames`: `['sometimes', 'integer', 'between:0,40']`
    - `supers_added`: `['sometimes', 'integer', 'between:0,12']`
    - `supers_removed`: `['sometimes', 'integer', 'between:0,12']`
    - `swarm_cells_found`: `['sometimes', 'integer', 'between:0,60']`
    - `swarm_cells_destroyed`: `['sometimes', 'integer', 'between:0,60', 'lte:swarm_cells_found']`
    - `feeding_type`: `['nullable', Rule::enum(FeedingType::class)]`
    - `feeding_kg`: `['nullable', 'numeric', 'between:0,50', 'required_with:feeding_type']`
    - `strength_score`: `['nullable', 'integer', 'between:1,5']`
    - `observations`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `hive_id`: `$this->hive_id`
  - `apiary_id`: `$this->apiary_id`
  - `inspected_at`: `$this->inspected_at->toIso8601String()`
  - `operator_id`: `$this->operator_id`
  - `weather`: `$this->weather`
  - `temperature_c`: `$this->temperature_c`
  - `queen_seen`: `$this->queen_seen`
  - `eggs_present`: `$this->eggs_present`
  - `larvae_present`: `$this->larvae_present`
  - `capped_brood_present`: `$this->capped_brood_present`
  - `brood_frames`: `$this->brood_frames`
  - `store_frames`: `$this->store_frames`
  - `supers_added`: `$this->supers_added`
  - `supers_removed`: `$this->supers_removed`
  - `swarm_cells_found`: `$this->swarm_cells_found`
  - `swarm_cells_destroyed`: `$this->swarm_cells_destroyed`
  - `feeding_type`: `$this->feeding_type`
  - `feeding_kg`: `$this->feeding_kg`
  - `strength_score`: `$this->strength_score`
  - `observations`: `$this->observations`
  - `alerts`: `$this->alerts ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inspections->recordBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!is_string($apiaryId) || $hiveIds === [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/intakes`

- **Route Name**: `beekeeping.intakes.index`
- **Action**: `Modules\Beekeeping\Http\Controllers\HoneyController@intakes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `pending`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\IntakeResource`
  - `id`: `$this->id`
  - `apiary_id`: `$this->apiary_id`
  - `extraction_batch_id`: `$this->extraction_batch_id`
  - `harvested_on`: `$this->harvested_on->toDateString()`
  - `botanical_origin`: `$this->botanical_origin`
  - `supers_count`: `$this->supers_count`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/intakes`

- **Route Name**: `beekeeping.intakes.store`
- **Action**: `Modules\Beekeeping\Http\Controllers\HoneyController@storeIntake`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\SaveIntakeRequest`
  - **Regole**:
    - `apiary_id`: `['required', 'uuid', $this->existsInTenant('bee_apiaries')]`
    - `harvested_on`: `['required', 'date', 'before_or_equal:today']`
    - `botanical_origin`: `['required', Rule::enum(BotanicalOrigin::class)]`
    - `supers_count`: `['required', 'integer', 'between:1,500']`
    - `gross_weight_kg`: `['required', 'numeric', 'min:0', 'max:99999']`
    - `net_weight_kg`: `['required', 'numeric', 'min:0', 'max:99999', 'lte:gross_weight_kg']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\IntakeResource`
  - `id`: `$this->id`
  - `apiary_id`: `$this->apiary_id`
  - `extraction_batch_id`: `$this->extraction_batch_id`
  - `harvested_on`: `$this->harvested_on->toDateString()`
  - `botanical_origin`: `$this->botanical_origin`
  - `supers_count`: `$this->supers_count`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->honey->recordIntake()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/lookups`

- **Route Name**: `beekeeping.lookups`
- **Action**: `Modules\Beekeeping\Http\Controllers\LookupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['countries' => Country::values(), 'apiary_types' => ApiaryType::values(), 'hive_types' => HiveType::values(), 'hive_origins' => HiveOrigin::values(), 'hive_statuses' => HiveStatus::values(), 'queen_statuses' => QueenStatus::values(), 'genetic_lines' => GeneticLine::values(), 'botanical_origins' => BotanicalOrigin::values(), 'treatment_products' => array_map(static fn(TreatmentProduct $product): array => ['value' => $product->value, 'substance' => config('beekeeping.treatment_products.' . $product->value . '.substance')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/map`

- **Route Name**: `beekeeping.map`
- **Action**: `Modules\Beekeeping\Http\Controllers\DashboardController@map`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->map->handle(new GetApiaryMapQuery()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->map->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/movements`

- **Route Name**: `beekeeping.movements.index`
- **Action**: `Modules\Beekeeping\Http\Controllers\MovementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\MovementResource`
  - `id`: `$this->id`
  - `document_number`: `$this->document_number`
  - `kind`: `$this->kind`
  - `origin_apiary_id`: `$this->origin_apiary_id`
  - `destination_apiary_id`: `$this->destination_apiary_id`
  - `destination_label`: `$this->destination_label`
  - `destination_registry_code`: `$this->destination_registry_code`
  - `counterpart`: `$this->counterpart`
  - `target_flora`: `$this->target_flora`
  - `subject`: `$this->subject`
  - `quantity`: `$this->quantity`
  - `vehicle_plate`: `$this->vehicle_plate`
  - `departure_date`: `$this->departure_date->toDateString()`
  - `arrival_date`: `$this->arrival_date?->toDateString()`
  - `return_date`: `$this->return_date?->toDateString()`
  - `status`: `$this->status`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/movements`

- **Route Name**: `beekeeping.movements.store`
- **Action**: `Modules\Beekeeping\Http\Controllers\MovementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\SaveMovementRequest`
  - **Regole**:
    - `kind`: `['required', Rule::enum(MovementKind::class)]`
    - `origin_apiary_id`: `['required', 'uuid', $this->existsInTenant('bee_apiaries')]`
    - `destination_apiary_id`: `['nullable', 'uuid', $this->existsInTenant('bee_apiaries')]`
    - `destination_label`: `['nullable', 'string', 'max:200']`
    - `destination_registry_code`: `['nullable', 'string', 'max:60']`
    - `counterpart`: `['nullable', 'string', 'max:200']`
    - `target_flora`: `['nullable', Rule::enum(BotanicalOrigin::class)]`
    - `subject`: `['sometimes', Rule::enum(MovementSubject::class)]`
    - `quantity`: `['required', 'integer', 'between:1,2000']`
    - `vehicle_plate`: `['nullable', 'string', 'max:20']`
    - `departure_date`: `['required', 'date']`
    - `return_date`: `['nullable', 'date', 'after_or_equal:departure_date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\MovementResource`
  - `id`: `$this->id`
  - `document_number`: `$this->document_number`
  - `kind`: `$this->kind`
  - `origin_apiary_id`: `$this->origin_apiary_id`
  - `destination_apiary_id`: `$this->destination_apiary_id`
  - `destination_label`: `$this->destination_label`
  - `destination_registry_code`: `$this->destination_registry_code`
  - `counterpart`: `$this->counterpart`
  - `target_flora`: `$this->target_flora`
  - `subject`: `$this->subject`
  - `quantity`: `$this->quantity`
  - `vehicle_plate`: `$this->vehicle_plate`
  - `departure_date`: `$this->departure_date->toDateString()`
  - `arrival_date`: `$this->arrival_date?->toDateString()`
  - `return_date`: `$this->return_date?->toDateString()`
  - `status`: `$this->status`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->movements->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/movements/{id}`

- **Route Name**: `beekeeping.movements.show`
- **Action**: `Modules\Beekeeping\Http\Controllers\MovementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\MovementResource`
  - `id`: `$this->id`
  - `document_number`: `$this->document_number`
  - `kind`: `$this->kind`
  - `origin_apiary_id`: `$this->origin_apiary_id`
  - `destination_apiary_id`: `$this->destination_apiary_id`
  - `destination_label`: `$this->destination_label`
  - `destination_registry_code`: `$this->destination_registry_code`
  - `counterpart`: `$this->counterpart`
  - `target_flora`: `$this->target_flora`
  - `subject`: `$this->subject`
  - `quantity`: `$this->quantity`
  - `vehicle_plate`: `$this->vehicle_plate`
  - `departure_date`: `$this->departure_date->toDateString()`
  - `arrival_date`: `$this->arrival_date?->toDateString()`
  - `return_date`: `$this->return_date?->toDateString()`
  - `status`: `$this->status`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/movements/{id}/status`

- **Route Name**: `beekeeping.movements.status`
- **Action**: `Modules\Beekeeping\Http\Controllers\MovementController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\MovementStatusRequest`
  - **Regole**:
    - `status`: `['required', Rule::enum(MovementStatus::class)]`
    - `arrival_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\MovementResource`
  - `id`: `$this->id`
  - `document_number`: `$this->document_number`
  - `kind`: `$this->kind`
  - `origin_apiary_id`: `$this->origin_apiary_id`
  - `destination_apiary_id`: `$this->destination_apiary_id`
  - `destination_label`: `$this->destination_label`
  - `destination_registry_code`: `$this->destination_registry_code`
  - `counterpart`: `$this->counterpart`
  - `target_flora`: `$this->target_flora`
  - `subject`: `$this->subject`
  - `quantity`: `$this->quantity`
  - `vehicle_plate`: `$this->vehicle_plate`
  - `departure_date`: `$this->departure_date->toDateString()`
  - `arrival_date`: `$this->arrival_date?->toDateString()`
  - `return_date`: `$this->return_date?->toDateString()`
  - `status`: `$this->status`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->movements->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/tax/profile`

- **Route Name**: `beekeeping.tax.profile`
- **Action**: `Modules\Beekeeping\Http\Controllers\TaxController@profile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country` (default: `'IT'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->tax->profile(in_array($country, Country::values(), true) ? $country : 'IT'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tax->profile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/beekeeping/tax/profile`

- **Route Name**: `beekeeping.tax.profile.save`
- **Action**: `Modules\Beekeeping\Http\Controllers\TaxController@saveProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\SaveTaxProfileRequest`
  - `authorize()`: `return Gate::allows('configureTax', TaxProfile::class);`
  - **Regole**:
    - `country`: `['required', Rule::enum(Country::class)]`
    - `regime`: `['required', Rule::enum(TaxRegime::class)]`
    - `annual_turnover`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `compensation_overrides`: `['nullable', 'array']`
    - `compensation_overrides.*`: `['numeric', 'between:0,30']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->tax->profile($profile->country), $this->message('saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tax->saveProfile()`, `$this->tax->profile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/tax/quote`

- **Route Name**: `beekeeping.tax.quote`
- **Action**: `Modules\Beekeeping\Http\Controllers\TaxController@quote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\QuoteTaxRequest`
  - `authorize()`: `return Gate::allows('viewAny', TaxProfile::class);`
  - **Regole**:
    - `country`: `['required', Rule::enum(Country::class)]`
    - `product_kind`: `['required', Rule::enum(ProductKind::class)]`
    - `sale_channel`: `['sometimes', Rule::enum(SaleChannel::class)]`
    - `net_amount`: `['required', 'numeric', 'min:0', 'max:999999999']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->tax->quote((string) $data['country'], (string) $data['product_kind'], (float) $data['net_amount'], (string) ($data['sale_channel'] ?? 'direct')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tax->quote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/traceability/backward/{lotCode}`

- **Route Name**: `beekeeping.traceability.backward`
- **Action**: `Modules\Beekeeping\Http\Controllers\TraceabilityController@backward`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: `lotCode`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->handler->handle(new GetTraceabilityQuery('backward', $lotCode)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->handler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/traceability/forward`

- **Route Name**: `beekeeping.traceability.forward`
- **Action**: `Modules\Beekeeping\Http\Controllers\TraceabilityController@forward`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `type` (default: `'apiary'`)
  - `id` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->handler->handle(new GetTraceabilityQuery('forward', $id, $type)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->handler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($type, ['apiary', 'batch', 'intake'], true) || $id === '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/varroa/counts`

- **Route Name**: `beekeeping.varroa.counts.index`
- **Action**: `Modules\Beekeeping\Http\Controllers\VarroaController@counts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `hive_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(VarroaCount::query()->when(is_string($hiveId) && $hiveId !== '', static fn($query) => $query->where('hive_id', $hiveId))->orderByDesc('counted_on')->limit(200)->get()->map(static fn(VarroaCount $count): array => ['id' => $count->id, 'hive_id' => $count->hive_id, 'treatment_id' => $count->treatment_id, 'counted_on' => $count->counted_on->toDateString(), 'count_type' => $count->count_type, 'mites_per_day' => $count->mites_per_day])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/varroa/counts`

- **Route Name**: `beekeeping.varroa.counts.store`
- **Action**: `Modules\Beekeeping\Http\Controllers\VarroaController@storeCount`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\SaveVarroaCountRequest`
  - **Regole**:
    - `hive_id`: `['required', 'uuid', $this->existsInTenant('bee_hives')]`
    - `treatment_id`: `['nullable', 'uuid', $this->existsInTenant('bee_varroa_treatments')]`
    - `counted_on`: `['required', 'date', 'before_or_equal:today']`
    - `count_type`: `['required', Rule::enum(VarroaCountType::class)]`
    - `mites_per_day`: `['required', 'numeric', 'between:0,10000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(['id' => $count->id, 'mites_per_day' => $count->mites_per_day], $this->message('saved'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/beekeeping/varroa/treatments`

- **Route Name**: `beekeeping.varroa.treatments.index`
- **Action**: `Modules\Beekeeping\Http\Controllers\VarroaController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `apiary_id`
  - `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\TreatmentResource`
  - `id`: `$this->id`
  - `apiary_id`: `$this->apiary_id`
  - `whole_apiary`: `$this->whole_apiary`
  - `treatment_date`: `$this->treatment_date->toDateString()`
  - `treatment_end_date`: `$this->treatment_end_date?->toDateString()`
  - `product`: `$this->product`
  - `active_substance`: `$this->active_substance`
  - `commercial_name`: `$this->commercial_name`
  - `drug_batch`: `$this->drug_batch`
  - `prescription_ref`: `$this->prescription_ref`
  - `veterinarian`: `$this->veterinarian`
  - `dosage`: `$this->dosage`
  - `application_method`: `$this->application_method`
  - `withdrawal_days`: `$this->withdrawal_days`
  - `withdrawal_end_date`: `$this->withdrawal_end_date->toDateString()`
  - `withdrawal_active`: `$this->window()->covers(CarbonImmutable::today())`
  - `notes`: `$this->notes`
  - `hive_ids`: `$this->hive_ids ?? []`
  - `apiary`: `$this->whenLoaded('apiary', fn(): array => ['id' => $this->apiary->id, 'code' => $this->apiary->code, 'name' => $this->apiary->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'apiary:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/beekeeping/varroa/treatments`

- **Route Name**: `beekeeping.varroa.treatments.store`
- **Action**: `Modules\Beekeeping\Http\Controllers\VarroaController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:beekeeping`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Beekeeping\Http\Requests\RegisterTreatmentRequest`
  - **Regole**:
    - `apiary_id`: `['required', 'uuid', $this->existsInTenant('bee_apiaries')]`
    - `whole_apiary`: `['sometimes', 'boolean']`
    - `hive_ids`: `['sometimes', 'array', 'max:500']`
    - `hive_ids.*`: `['uuid', $this->existsInTenant('bee_hives')]`
    - `treatment_date`: `['required', 'date']`
    - `treatment_end_date`: `['nullable', 'date', 'after_or_equal:treatment_date']`
    - `product`: `['required', Rule::enum(TreatmentProduct::class)]`
    - `active_substance`: `['nullable', 'string', 'max:40']`
    - `commercial_name`: `['nullable', 'string', 'max:120']`
    - `drug_batch`: `['nullable', 'string', 'max:60']`
    - `prescription_ref`: `['nullable', 'string', 'max:80']`
    - `veterinarian`: `['nullable', 'string', 'max:120']`
    - `dosage`: `['nullable', 'string', 'max:80']`
    - `application_method`: `['nullable', 'string', 'max:40']`
    - `withdrawal_days`: `['nullable', 'integer', 'between:0,365']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Beekeeping\Http\Resources\TreatmentResource`
  - `id`: `$this->id`
  - `apiary_id`: `$this->apiary_id`
  - `whole_apiary`: `$this->whole_apiary`
  - `treatment_date`: `$this->treatment_date->toDateString()`
  - `treatment_end_date`: `$this->treatment_end_date?->toDateString()`
  - `product`: `$this->product`
  - `active_substance`: `$this->active_substance`
  - `commercial_name`: `$this->commercial_name`
  - `drug_batch`: `$this->drug_batch`
  - `prescription_ref`: `$this->prescription_ref`
  - `veterinarian`: `$this->veterinarian`
  - `dosage`: `$this->dosage`
  - `application_method`: `$this->application_method`
  - `withdrawal_days`: `$this->withdrawal_days`
  - `withdrawal_end_date`: `$this->withdrawal_end_date->toDateString()`
  - `withdrawal_active`: `$this->window()->covers(CarbonImmutable::today())`
  - `notes`: `$this->notes`
  - `hive_ids`: `$this->hive_ids ?? []`
  - `apiary`: `$this->whenLoaded('apiary', fn(): array => ['id' => $this->apiary->id, 'code' => $this->apiary->code, 'name' => $this->apiary->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'apiary:id,code,name'`
- **Service / Action Calls**: `$this->register->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

