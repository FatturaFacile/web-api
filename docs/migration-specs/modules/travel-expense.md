# Modulo: TRAVEL EXPENSE

Totale endpoint: **35**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/travel/rates/defaults` | `api.v1.travel.rates.defaults` | `Modules\TravelExpense\Http\Controllers\RateController@seedDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `GET|HEAD` | `/api/v1/travel/rates/mileage` | `api.v1.travel.rates.mileage.index` | `Modules\TravelExpense\Http\Controllers\RateController@mileageIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/rates/mileage` | `api.v1.travel.rates.mileage.store` | `Modules\TravelExpense\Http\Controllers\RateController@mileageStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `PUT` | `/api/v1/travel/rates/mileage/{id}` | `api.v1.travel.rates.mileage.update` | `Modules\TravelExpense\Http\Controllers\RateController@mileageUpdate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `DELETE` | `/api/v1/travel/rates/mileage/{id}` | `api.v1.travel.rates.mileage.destroy` | `Modules\TravelExpense\Http\Controllers\RateController@mileageDestroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `GET|HEAD` | `/api/v1/travel/rates/per-diem` | `api.v1.travel.rates.per-diem.index` | `Modules\TravelExpense\Http\Controllers\RateController@perDiemIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/rates/per-diem` | `api.v1.travel.rates.per-diem.store` | `Modules\TravelExpense\Http\Controllers\RateController@perDiemStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `PUT` | `/api/v1/travel/rates/per-diem/{id}` | `api.v1.travel.rates.per-diem.update` | `Modules\TravelExpense\Http\Controllers\RateController@perDiemUpdate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `DELETE` | `/api/v1/travel/rates/per-diem/{id}` | `api.v1.travel.rates.per-diem.destroy` | `Modules\TravelExpense\Http\Controllers\RateController@perDiemDestroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `GET|HEAD` | `/api/v1/travel/trips` | `api.v1.travel.trips.index` | `Modules\TravelExpense\Http\Controllers\TripController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips` | `api.v1.travel.trips.store` | `Modules\TravelExpense\Http\Controllers\TripController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `GET|HEAD` | `/api/v1/travel/trips/{id}` | `api.v1.travel.trips.show` | `Modules\TravelExpense\Http\Controllers\TripController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `PUT` | `/api/v1/travel/trips/{id}` | `api.v1.travel.trips.update` | `Modules\TravelExpense\Http\Controllers\TripController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `DELETE` | `/api/v1/travel/trips/{id}` | `api.v1.travel.trips.destroy` | `Modules\TravelExpense\Http\Controllers\TripController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/advance-paid` | `api.v1.travel.trips.advance-paid` | `Modules\TravelExpense\Http\Controllers\TripWorkflowController@advancePaid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/approve` | `api.v1.travel.trips.approve` | `Modules\TravelExpense\Http\Controllers\TripWorkflowController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/complete` | `api.v1.travel.trips.complete` | `Modules\TravelExpense\Http\Controllers\TripWorkflowController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `GET|HEAD` | `/api/v1/travel/trips/{id}/expenses` | `api.v1.travel.expenses.index` | `Modules\TravelExpense\Http\Controllers\TripExpenseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/expenses` | `api.v1.travel.expenses.store` | `Modules\TravelExpense\Http\Controllers\TripExpenseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `DELETE` | `/api/v1/travel/trips/{id}/expenses/{itemId}` | `api.v1.travel.expenses.destroy` | `Modules\TravelExpense\Http\Controllers\TripExpenseController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/legs` | `api.v1.travel.legs.store` | `Modules\TravelExpense\Http\Controllers\LegController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `PUT` | `/api/v1/travel/trips/{id}/legs/{itemId}` | `api.v1.travel.legs.update` | `Modules\TravelExpense\Http\Controllers\LegController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `DELETE` | `/api/v1/travel/trips/{id}/legs/{itemId}` | `api.v1.travel.legs.destroy` | `Modules\TravelExpense\Http\Controllers\LegController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/mileage-claims` | `api.v1.travel.mileage-claims.store` | `Modules\TravelExpense\Http\Controllers\MileageClaimController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `PUT` | `/api/v1/travel/trips/{id}/mileage-claims/{itemId}` | `api.v1.travel.mileage-claims.update` | `Modules\TravelExpense\Http\Controllers\MileageClaimController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `DELETE` | `/api/v1/travel/trips/{id}/mileage-claims/{itemId}` | `api.v1.travel.mileage-claims.destroy` | `Modules\TravelExpense\Http\Controllers\MileageClaimController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `GET|HEAD` | `/api/v1/travel/trips/{id}/per-diem` | `api.v1.travel.per-diem.index` | `Modules\TravelExpense\Http\Controllers\PerDiemController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `PUT` | `/api/v1/travel/trips/{id}/per-diem` | `api.v1.travel.per-diem.calculate` | `Modules\TravelExpense\Http\Controllers\PerDiemController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/reconcile` | `api.v1.travel.trips.reconcile` | `Modules\TravelExpense\Http\Controllers\TripWorkflowController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `GET|HEAD` | `/api/v1/travel/trips/{id}/reconciliation` | `api.v1.travel.trips.reconciliation` | `Modules\TravelExpense\Http\Controllers\TripReportController@reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/reject` | `api.v1.travel.trips.reject` | `Modules\TravelExpense\Http\Controllers\TripWorkflowController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/reopen` | `api.v1.travel.trips.reopen` | `Modules\TravelExpense\Http\Controllers\TripWorkflowController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `GET|HEAD` | `/api/v1/travel/trips/{id}/report` | `api.v1.travel.trips.report` | `Modules\TravelExpense\Http\Controllers\TripReportController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/submit` | `api.v1.travel.trips.submit` | `Modules\TravelExpense\Http\Controllers\TripWorkflowController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |
| `POST` | `/api/v1/travel/trips/{id}/withdraw` | `api.v1.travel.trips.withdraw` | `Modules\TravelExpense\Http\Controllers\TripWorkflowController@withdraw` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/travel/rates/defaults`

- **Route Name**: `api.v1.travel.rates.defaults`
- **Action**: `Modules\TravelExpense\Http\Controllers\RateController@seedDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\SeedRatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::in(TravelTrip::Jurisdictions)]`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->rates->seedDefaults($this->tenantId(), (string) $request->validated('jurisdiction'), (int) $request->validated('year'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TravelPerDiemRate::class`
- **Service / Action Calls**: `$this->rates->seedDefaults()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/travel/rates/mileage`

- **Route Name**: `api.v1.travel.rates.mileage.index`
- **Action**: `Modules\TravelExpense\Http\Controllers\RateController@mileageIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `jurisdiction`
  - `year`
  - `vehicle_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\MileageRateResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction`
  - `year`: `$this->year`
  - `vehicle_type`: `$this->vehicle_type`
  - `currency`: `$this->currency`
  - `rate_per_km`: `$this->rate_per_km`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TravelMileageRate::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/rates/mileage`

- **Route Name**: `api.v1.travel.rates.mileage.store`
- **Action**: `Modules\TravelExpense\Http\Controllers\RateController@mileageStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\MileageRateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::in(TravelTrip::Jurisdictions)]`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `vehicle_type`: `['required', Rule::in(TravelMileageRate::VehicleTypes)]`
    - `currency`: `['required', Rule::in(['EUR', 'CHF'])]`
    - `rate_per_km`: `['required', 'numeric', 'min:0', 'max:999']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\MileageRateResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction`
  - `year`: `$this->year`
  - `vehicle_type`: `$this->vehicle_type`
  - `currency`: `$this->currency`
  - `rate_per_km`: `$this->rate_per_km`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TravelMileageRate::class`
- **Service / Action Calls**: `$this->rates->createMileageRate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/travel/rates/mileage/{id}`

- **Route Name**: `api.v1.travel.rates.mileage.update`
- **Action**: `Modules\TravelExpense\Http\Controllers\RateController@mileageUpdate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\MileageRateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::in(TravelTrip::Jurisdictions)]`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `vehicle_type`: `['required', Rule::in(TravelMileageRate::VehicleTypes)]`
    - `currency`: `['required', Rule::in(['EUR', 'CHF'])]`
    - `rate_per_km`: `['required', 'numeric', 'min:0', 'max:999']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\MileageRateResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction`
  - `year`: `$this->year`
  - `vehicle_type`: `$this->vehicle_type`
  - `currency`: `$this->currency`
  - `rate_per_km`: `$this->rate_per_km`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rate`
- **Service / Action Calls**: `$this->rates->updateMileageRate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/travel/rates/mileage/{id}`

- **Route Name**: `api.v1.travel.rates.mileage.destroy`
- **Action**: `Modules\TravelExpense\Http\Controllers\RateController@mileageDestroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $rate`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/travel/rates/per-diem`

- **Route Name**: `api.v1.travel.rates.per-diem.index`
- **Action**: `Modules\TravelExpense\Http\Controllers\RateController@perDiemIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `jurisdiction`
  - `year`
  - `scope`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\PerDiemRateResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction`
  - `year`: `$this->year`
  - `scope`: `$this->scope`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `daily_amount`: `$this->daily_amount`
  - `tax_free_daily_amount`: `$this->tax_free_daily_amount`
  - `lodging_deduction_percent`: `$this->lodging_deduction_percent`
  - `breakfast_deduction_percent`: `$this->breakfast_deduction_percent`
  - `meal_deduction_percent`: `$this->meal_deduction_percent`
  - `deduct_each_meal`: `$this->deduct_each_meal`
  - `half_day_min_hours`: `$this->half_day_min_hours`
  - `full_day_min_hours`: `$this->full_day_min_hours`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TravelPerDiemRate::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/rates/per-diem`

- **Route Name**: `api.v1.travel.rates.per-diem.store`
- **Action**: `Modules\TravelExpense\Http\Controllers\RateController@perDiemStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\PerDiemRateRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('country'))) {
    $this->merge(['country' => strtoupper($this->input('country'))]);
}`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::in(TravelTrip::Jurisdictions)]`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `scope`: `['required', Rule::in(TravelPerDiemRate::Scopes)]`
    - `country`: `['nullable', 'string', 'size:2', 'alpha']`
    - `currency`: `['required', Rule::in(['EUR', 'CHF'])]`
    - `daily_amount`: `['required', 'numeric', 'min:0', 'max:999999']`
    - `tax_free_daily_amount`: `['nullable', 'numeric', 'min:0', 'max:999999']`
    - `lodging_deduction_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `breakfast_deduction_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `meal_deduction_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `deduct_each_meal`: `['nullable', 'boolean']`
    - `half_day_min_hours`: `['nullable', 'integer', 'min:1', 'max:24']`
    - `full_day_min_hours`: `['nullable', 'integer', 'min:1', 'max:24', 'gte:half_day_min_hours']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\PerDiemRateResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction`
  - `year`: `$this->year`
  - `scope`: `$this->scope`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `daily_amount`: `$this->daily_amount`
  - `tax_free_daily_amount`: `$this->tax_free_daily_amount`
  - `lodging_deduction_percent`: `$this->lodging_deduction_percent`
  - `breakfast_deduction_percent`: `$this->breakfast_deduction_percent`
  - `meal_deduction_percent`: `$this->meal_deduction_percent`
  - `deduct_each_meal`: `$this->deduct_each_meal`
  - `half_day_min_hours`: `$this->half_day_min_hours`
  - `full_day_min_hours`: `$this->full_day_min_hours`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TravelPerDiemRate::class`
- **Service / Action Calls**: `$this->rates->createPerDiemRate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/travel/rates/per-diem/{id}`

- **Route Name**: `api.v1.travel.rates.per-diem.update`
- **Action**: `Modules\TravelExpense\Http\Controllers\RateController@perDiemUpdate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\PerDiemRateRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('country'))) {
    $this->merge(['country' => strtoupper($this->input('country'))]);
}`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::in(TravelTrip::Jurisdictions)]`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `scope`: `['required', Rule::in(TravelPerDiemRate::Scopes)]`
    - `country`: `['nullable', 'string', 'size:2', 'alpha']`
    - `currency`: `['required', Rule::in(['EUR', 'CHF'])]`
    - `daily_amount`: `['required', 'numeric', 'min:0', 'max:999999']`
    - `tax_free_daily_amount`: `['nullable', 'numeric', 'min:0', 'max:999999']`
    - `lodging_deduction_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `breakfast_deduction_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `meal_deduction_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `deduct_each_meal`: `['nullable', 'boolean']`
    - `half_day_min_hours`: `['nullable', 'integer', 'min:1', 'max:24']`
    - `full_day_min_hours`: `['nullable', 'integer', 'min:1', 'max:24', 'gte:half_day_min_hours']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\PerDiemRateResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction`
  - `year`: `$this->year`
  - `scope`: `$this->scope`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `daily_amount`: `$this->daily_amount`
  - `tax_free_daily_amount`: `$this->tax_free_daily_amount`
  - `lodging_deduction_percent`: `$this->lodging_deduction_percent`
  - `breakfast_deduction_percent`: `$this->breakfast_deduction_percent`
  - `meal_deduction_percent`: `$this->meal_deduction_percent`
  - `deduct_each_meal`: `$this->deduct_each_meal`
  - `half_day_min_hours`: `$this->half_day_min_hours`
  - `full_day_min_hours`: `$this->full_day_min_hours`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rate`
- **Service / Action Calls**: `$this->rates->updatePerDiemRate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/travel/rates/per-diem/{id}`

- **Route Name**: `api.v1.travel.rates.per-diem.destroy`
- **Action**: `Modules\TravelExpense\Http\Controllers\RateController@perDiemDestroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $rate`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/travel/trips`

- **Route Name**: `api.v1.travel.trips.index`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `search` (default: `''`)
  - `user_id`
  - `status`
  - `date_from`
  - `date_to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', TravelTrip::class`
- **Eager Loading (`with`/`load`)**: `'employee'`
- **Service / Action Calls**: `$this->policy->isManager()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips`

- **Route Name**: `api.v1.travel.trips.store`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\TripRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `purpose`: `['required', 'string', 'max:500']`
    - `destination_city`: `['required', 'string', 'max:120']`
    - `destination_country`: `['required', 'string', 'size:2', 'alpha']`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `departure_time`: `['nullable', 'date_format:H:i']`
    - `return_time`: `['nullable', 'date_format:H:i']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `rate_jurisdiction`: `['nullable', Rule::in(TravelTrip::Jurisdictions)]`
    - `estimated_budget`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `advance_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', TravelTrip::class`
- **Eager Loading (`with`/`load`)**: `'employee'`
- **Service / Action Calls**: `$this->policy->isManager()`, `$this->trips->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employeeId !== $this->userId() && !$this->policy->isManager($request->user()))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/travel/trips/{id}`

- **Route Name**: `api.v1.travel.trips.show`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $trip`
- **Eager Loading (`with`/`load`)**: `['employee', 'legs', 'perDiemDays', 'mileageClaims']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/travel/trips/{id}`

- **Route Name**: `api.v1.travel.trips.update`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\TripRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `purpose`: `['required', 'string', 'max:500']`
    - `destination_city`: `['required', 'string', 'max:120']`
    - `destination_country`: `['required', 'string', 'size:2', 'alpha']`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `departure_time`: `['nullable', 'date_format:H:i']`
    - `return_time`: `['nullable', 'date_format:H:i']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `rate_jurisdiction`: `['nullable', Rule::in(TravelTrip::Jurisdictions)]`
    - `estimated_budget`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `advance_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Eager Loading (`with`/`load`)**: `'employee'`
- **Service / Action Calls**: `$this->trips->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/travel/trips/{id}`

- **Route Name**: `api.v1.travel.trips.destroy`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $trip`
- **Service / Action Calls**: `$this->trips->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/advance-paid`

- **Route Name**: `api.v1.travel.trips.advance-paid`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripWorkflowController@advancePaid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\AdvancePaidRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `paid_at`: `['required', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'settle', $trip`
- **Service / Action Calls**: `$this->trips->markAdvancePaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/approve`

- **Route Name**: `api.v1.travel.trips.approve`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripWorkflowController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\ApproveTripRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `advance_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $trip`
- **Service / Action Calls**: `$this->trips->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/complete`

- **Route Name**: `api.v1.travel.trips.complete`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripWorkflowController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->trips->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/travel/trips/{id}/expenses`

- **Route Name**: `api.v1.travel.expenses.index`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripExpenseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->reconciliation->summarize($trip)['expenses']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $trip`
- **Service / Action Calls**: `$this->reconciliation->summarize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/expenses`

- **Route Name**: `api.v1.travel.expenses.store`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripExpenseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\LinkExpenseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `expense_id`: `['required', 'uuid', $this->tenantOwns('expenses')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['trip_id' => $link->trip_id, 'expense_id' => $link->expense_id]], Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->expenses->link()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/travel/trips/{id}/expenses/{itemId}`

- **Route Name**: `api.v1.travel.expenses.destroy`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripExpenseController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->expenses->unlink()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/legs`

- **Route Name**: `api.v1.travel.legs.store`
- **Action**: `Modules\TravelExpense\Http\Controllers\LegController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\LegRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `leg_type`: `['required', Rule::in(TravelLeg::Types)]`
    - `sequence`: `['nullable', 'integer', 'min:1', 'max:999']`
    - `from_location`: `['nullable', 'string', 'max:150']`
    - `to_location`: `['required', 'string', 'max:150']`
    - `departs_at`: `['nullable', 'date']`
    - `arrives_at`: `['nullable', 'date', 'after_or_equal:departs_at']`
    - `provider`: `['nullable', 'string', 'max:150']`
    - `booking_reference`: `['nullable', 'string', 'max:60']`
    - `booking_status`: `['nullable', Rule::in(TravelLeg::BookingStatuses)]`
    - `booked_cost`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\LegResource`
  - `id`: `$this->id`
  - `trip_id`: `$this->trip_id`
  - `sequence`: `$this->sequence`
  - `leg_type`: `$this->leg_type`
  - `from_location`: `$this->from_location`
  - `to_location`: `$this->to_location`
  - `departs_at`: `$this->departs_at?->toIso8601String()`
  - `arrives_at`: `$this->arrives_at?->toIso8601String()`
  - `provider`: `$this->provider`
  - `booking_reference`: `$this->booking_reference`
  - `booking_status`: `$this->booking_status`
  - `booked_cost`: `$this->booked_cost`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->itinerary->addLeg()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/travel/trips/{id}/legs/{itemId}`

- **Route Name**: `api.v1.travel.legs.update`
- **Action**: `Modules\TravelExpense\Http\Controllers\LegController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\LegRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `leg_type`: `['required', Rule::in(TravelLeg::Types)]`
    - `sequence`: `['nullable', 'integer', 'min:1', 'max:999']`
    - `from_location`: `['nullable', 'string', 'max:150']`
    - `to_location`: `['required', 'string', 'max:150']`
    - `departs_at`: `['nullable', 'date']`
    - `arrives_at`: `['nullable', 'date', 'after_or_equal:departs_at']`
    - `provider`: `['nullable', 'string', 'max:150']`
    - `booking_reference`: `['nullable', 'string', 'max:60']`
    - `booking_status`: `['nullable', Rule::in(TravelLeg::BookingStatuses)]`
    - `booked_cost`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\LegResource`
  - `id`: `$this->id`
  - `trip_id`: `$this->trip_id`
  - `sequence`: `$this->sequence`
  - `leg_type`: `$this->leg_type`
  - `from_location`: `$this->from_location`
  - `to_location`: `$this->to_location`
  - `departs_at`: `$this->departs_at?->toIso8601String()`
  - `arrives_at`: `$this->arrives_at?->toIso8601String()`
  - `provider`: `$this->provider`
  - `booking_reference`: `$this->booking_reference`
  - `booking_status`: `$this->booking_status`
  - `booked_cost`: `$this->booked_cost`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->itinerary->updateLeg()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/travel/trips/{id}/legs/{itemId}`

- **Route Name**: `api.v1.travel.legs.destroy`
- **Action**: `Modules\TravelExpense\Http\Controllers\LegController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->itinerary->removeLeg()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/mileage-claims`

- **Route Name**: `api.v1.travel.mileage-claims.store`
- **Action**: `Modules\TravelExpense\Http\Controllers\MileageClaimController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\MileageClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `travel_date`: `['required', 'date_format:Y-m-d']`
    - `from_location`: `['required', 'string', 'max:150']`
    - `to_location`: `['required', 'string', 'max:150']`
    - `vehicle_type`: `['required', Rule::in(TravelMileageRate::VehicleTypes)]`
    - `round_trip`: `['nullable', 'boolean']`
    - `distance_km`: `['required', 'numeric', 'gt:0', 'max:99999']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\MileageClaimResource`
  - `id`: `$this->id`
  - `trip_id`: `$this->trip_id`
  - `travel_date`: `$this->travel_date->toDateString()`
  - `from_location`: `$this->from_location`
  - `to_location`: `$this->to_location`
  - `vehicle_type`: `$this->vehicle_type`
  - `round_trip`: `$this->round_trip`
  - `distance_km`: `$this->distance_km`
  - `rate_per_km`: `$this->rate_per_km`
  - `currency`: `$this->currency`
  - `amount`: `$this->amount`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->mileage->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/travel/trips/{id}/mileage-claims/{itemId}`

- **Route Name**: `api.v1.travel.mileage-claims.update`
- **Action**: `Modules\TravelExpense\Http\Controllers\MileageClaimController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\MileageClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `travel_date`: `['required', 'date_format:Y-m-d']`
    - `from_location`: `['required', 'string', 'max:150']`
    - `to_location`: `['required', 'string', 'max:150']`
    - `vehicle_type`: `['required', Rule::in(TravelMileageRate::VehicleTypes)]`
    - `round_trip`: `['nullable', 'boolean']`
    - `distance_km`: `['required', 'numeric', 'gt:0', 'max:99999']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\MileageClaimResource`
  - `id`: `$this->id`
  - `trip_id`: `$this->trip_id`
  - `travel_date`: `$this->travel_date->toDateString()`
  - `from_location`: `$this->from_location`
  - `to_location`: `$this->to_location`
  - `vehicle_type`: `$this->vehicle_type`
  - `round_trip`: `$this->round_trip`
  - `distance_km`: `$this->distance_km`
  - `rate_per_km`: `$this->rate_per_km`
  - `currency`: `$this->currency`
  - `amount`: `$this->amount`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->mileage->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/travel/trips/{id}/mileage-claims/{itemId}`

- **Route Name**: `api.v1.travel.mileage-claims.destroy`
- **Action**: `Modules\TravelExpense\Http\Controllers\MileageClaimController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->mileage->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/travel/trips/{id}/per-diem`

- **Route Name**: `api.v1.travel.per-diem.index`
- **Action**: `Modules\TravelExpense\Http\Controllers\PerDiemController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $trip`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/travel/trips/{id}/per-diem`

- **Route Name**: `api.v1.travel.per-diem.calculate`
- **Action**: `Modules\TravelExpense\Http\Controllers\PerDiemController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\PerDiemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `days`: `['nullable', 'array', 'max:366']`
    - `days.*.day`: `['required_with:days', 'date_format:Y-m-d', 'distinct']`
    - `days.*.breakfast_provided`: `['nullable', 'boolean']`
    - `days.*.lunch_provided`: `['nullable', 'boolean']`
    - `days.*.dinner_provided`: `['nullable', 'boolean']`
    - `days.*.lodging_provided`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->perDiem->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (is_array($days))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/reconcile`

- **Route Name**: `api.v1.travel.trips.reconcile`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripWorkflowController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'settle', $trip`
- **Service / Action Calls**: `$this->trips->reconcile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/travel/trips/{id}/reconciliation`

- **Route Name**: `api.v1.travel.trips.reconciliation`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripReportController@reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->reconciliation->summarize($trip)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $trip`
- **Service / Action Calls**: `$this->reconciliation->summarize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/reject`

- **Route Name**: `api.v1.travel.trips.reject`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripWorkflowController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TravelExpense\Http\Requests\RejectTripRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $trip`
- **Service / Action Calls**: `$this->trips->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/reopen`

- **Route Name**: `api.v1.travel.trips.reopen`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripWorkflowController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->trips->reopen()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/travel/trips/{id}/report`

- **Route Name**: `api.v1.travel.trips.report`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripReportController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $trip`
- **Eager Loading (`with`/`load`)**: `['employee', 'legs', 'perDiemDays', 'mileageClaims']`
- **Service / Action Calls**: `$this->reports->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/submit`

- **Route Name**: `api.v1.travel.trips.submit`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripWorkflowController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->trips->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/travel/trips/{id}/withdraw`

- **Route Name**: `api.v1.travel.trips.withdraw`
- **Action**: `Modules\TravelExpense\Http\Controllers\TripWorkflowController@withdraw`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:travel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TravelExpense\Http\Resources\TripResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `user_id`: `$this->user_id`
  - `employee`: `$this->whenLoaded('employee', fn(): ?array => $this->employee === null ? null : ['id' => $this->employee->id, 'name' => $this->employee->name])`
  - `purpose`: `$this->purpose`
  - `destination_city`: `$this->destination_city`
  - `destination_country`: `$this->destination_country`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `departure_time`: `$this->departure_time`
  - `return_time`: `$this->return_time`
  - `currency`: `$this->currency`
  - `rate_jurisdiction`: `$this->rate_jurisdiction`
  - `estimated_budget`: `$this->estimated_budget`
  - `advance_amount`: `$this->advance_amount`
  - `advance_paid_at`: `$this->advance_paid_at?->toDateString()`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `reconciled_by`: `$this->reconciled_by`
  - `reconciled_expenses_total`: `$this->reconciled_expenses_total`
  - `reconciled_per_diem_total`: `$this->reconciled_per_diem_total`
  - `reconciled_mileage_total`: `$this->reconciled_mileage_total`
  - `reconciled_advance_total`: `$this->reconciled_advance_total`
  - `reconciled_balance`: `$this->reconciled_balance`
  - `reconciled_direction`: `$this->reconciled_direction`
  - `legs`: `LegResource::collection($this->whenLoaded('legs'))`
  - `per_diem_days`: `PerDiemDayResource::collection($this->whenLoaded('perDiemDays'))`
  - `mileage_claims`: `MileageClaimResource::collection($this->whenLoaded('mileageClaims'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\LegResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `sequence`: `$this->sequence`
    - `leg_type`: `$this->leg_type`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `departs_at`: `$this->departs_at?->toIso8601String()`
    - `arrives_at`: `$this->arrives_at?->toIso8601String()`
    - `provider`: `$this->provider`
    - `booking_reference`: `$this->booking_reference`
    - `booking_status`: `$this->booking_status`
    - `booked_cost`: `$this->booked_cost`
    - `currency`: `$this->currency`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\PerDiemDayResource`**:
    - `id`: `$this->id`
    - `day`: `$this->day->toDateString()`
    - `hours_away`: `$this->hours_away`
    - `day_factor`: `$this->day_factor`
    - `breakfast_provided`: `$this->breakfast_provided`
    - `lunch_provided`: `$this->lunch_provided`
    - `dinner_provided`: `$this->dinner_provided`
    - `lodging_provided`: `$this->lodging_provided`
    - `currency`: `$this->currency`
    - `gross_amount`: `$this->gross_amount`
    - `deduction_amount`: `$this->deduction_amount`
    - `amount`: `$this->amount`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_amount`: `$this->taxable_amount`
  - **Nested Resource `Modules\TravelExpense\Http\Resources\MileageClaimResource`**:
    - `id`: `$this->id`
    - `trip_id`: `$this->trip_id`
    - `travel_date`: `$this->travel_date->toDateString()`
    - `from_location`: `$this->from_location`
    - `to_location`: `$this->to_location`
    - `vehicle_type`: `$this->vehicle_type`
    - `round_trip`: `$this->round_trip`
    - `distance_km`: `$this->distance_km`
    - `rate_per_km`: `$this->rate_per_km`
    - `currency`: `$this->currency`
    - `amount`: `$this->amount`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $trip`
- **Service / Action Calls**: `$this->trips->withdraw()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

