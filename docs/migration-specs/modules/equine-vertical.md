# Modulo: EQUINE VERTICAL

Totale endpoint: **44**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/equine/compliance` | `equine.compliance` | `Modules\EquineVertical\Http\Controllers\DossierController@compliance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/cryo/map` | `equine.cryo.map` | `Modules\EquineVertical\Http\Controllers\CryoController@map` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/cryo/shipments` | `equine.cryo.shipments.index` | `Modules\EquineVertical\Http\Controllers\CryoController@shipments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/cryo/shipments` | `equine.cryo.shipments.store` | `Modules\EquineVertical\Http\Controllers\CryoController@ship` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `PUT` | `/api/v1/equine/cryo/shipments/{id}` | `equine.cryo.shipments.update` | `Modules\EquineVertical\Http\Controllers\CryoController@updateShipment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/cryo/straws` | `equine.cryo.straws` | `Modules\EquineVertical\Http\Controllers\CryoController@straws` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/dictionary` | `equine.dictionary.alias` | `Modules\EquineVertical\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/dossiers` | `equine.dossiers.index` | `Modules\EquineVertical\Http\Controllers\DossierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/dossiers` | `equine.dossiers.store` | `Modules\EquineVertical\Http\Controllers\DossierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/dossiers/{id}` | `equine.dossiers.show` | `Modules\EquineVertical\Http\Controllers\DossierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `PUT` | `/api/v1/equine/dossiers/{id}` | `equine.dossiers.update` | `Modules\EquineVertical\Http\Controllers\DossierController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/dossiers/{id}/food-chain` | `equine.dossiers.food-chain` | `Modules\EquineVertical\Http\Controllers\DossierController@foodChain` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `PUT` | `/api/v1/equine/dossiers/{id}/shares` | `equine.dossiers.shares` | `Modules\EquineVertical\Http\Controllers\DossierController@shares` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/farrier-logs` | `equine.farrier-logs.store` | `Modules\EquineVertical\Http\Controllers\FarrierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/farrier/schedule` | `equine.farrier.schedule` | `Modules\EquineVertical\Http\Controllers\FarrierController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/medication-lots` | `equine.medication-lots.index` | `Modules\EquineVertical\Http\Controllers\MedicationController@lots` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/medication-lots` | `equine.medication-lots.store` | `Modules\EquineVertical\Http\Controllers\MedicationController@storeLot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/medications` | `equine.medications.index` | `Modules\EquineVertical\Http\Controllers\MedicationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/medications` | `equine.medications.store` | `Modules\EquineVertical\Http\Controllers\MedicationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/medications/preview` | `equine.medications.preview` | `Modules\EquineVertical\Http\Controllers\MedicationController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/ppe/{id}` | `equine.ppe.show` | `Modules\EquineVertical\Http\Controllers\ClinicalController@showPpe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/ppe/{id}/complete` | `equine.ppe.complete` | `Modules\EquineVertical\Http\Controllers\ClinicalController@completePpe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/ppe/{id}/report` | `equine.ppe.report` | `Modules\EquineVertical\Http\Controllers\ClinicalController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/reproduction/cycles` | `equine.cycles.index` | `Modules\EquineVertical\Http\Controllers\ReproductionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/reproduction/cycles` | `equine.cycles.store` | `Modules\EquineVertical\Http\Controllers\ReproductionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/reproduction/cycles/{id}` | `equine.cycles.show` | `Modules\EquineVertical\Http\Controllers\ReproductionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/reproduction/cycles/{id}/exams` | `equine.cycles.exam` | `Modules\EquineVertical\Http\Controllers\ReproductionController@exam` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/reproduction/cycles/{id}/foaling` | `equine.cycles.foaling` | `Modules\EquineVertical\Http\Controllers\ReproductionController@foaling` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/stable/boxes` | `equine.stable.boxes.index` | `Modules\EquineVertical\Http\Controllers\StableController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/stable/boxes` | `equine.stable.boxes.store` | `Modules\EquineVertical\Http\Controllers\StableController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `PUT` | `/api/v1/equine/stable/boxes/{id}` | `equine.stable.boxes.update` | `Modules\EquineVertical\Http\Controllers\StableController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/stable/boxes/{id}/assign` | `equine.stable.boxes.assign` | `Modules\EquineVertical\Http\Controllers\StableController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/stable/diary` | `equine.stable.diary.index` | `Modules\EquineVertical\Http\Controllers\StableController@diary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/stable/diary` | `equine.stable.diary.store` | `Modules\EquineVertical\Http\Controllers\StableController@addDiary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/stable/feeding-sheet` | `equine.stable.feeding-sheet` | `Modules\EquineVertical\Http\Controllers\StableController@feedingSheet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/substances` | `equine.substances.index` | `Modules\EquineVertical\Http\Controllers\MedicationController@substances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/syndicate/expenses` | `equine.syndicate.expenses.store` | `Modules\EquineVertical\Http\Controllers\BillingController@addExpense` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/syndicate/invoices` | `equine.syndicate.invoices.store` | `Modules\EquineVertical\Http\Controllers\BillingController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/syndicate/preview` | `equine.syndicate.preview` | `Modules\EquineVertical\Http\Controllers\BillingController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/visits` | `equine.visits.index` | `Modules\EquineVertical\Http\Controllers\ClinicalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/visits` | `equine.visits.store` | `Modules\EquineVertical\Http\Controllers\ClinicalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/equine/visits/{id}` | `equine.visits.show` | `Modules\EquineVertical\Http\Controllers\ClinicalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `POST` | `/api/v1/equine/visits/{id}/ppe` | `equine.ppe.save` | `Modules\EquineVertical\Http\Controllers\ClinicalController@savePpe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |
| `GET|HEAD` | `/api/v1/verticals/equine/dictionary` | `equine.dictionary` | `Modules\EquineVertical\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/equine/compliance`

- **Route Name**: `equine.compliance`
- **Action**: `Modules\EquineVertical\Http\Controllers\DossierController@compliance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dashboard(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/cryo/map`

- **Route Name**: `equine.cryo.map`
- **Action**: `Modules\EquineVertical\Http\Controllers\CryoController@map`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->cryoMap(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/cryo/shipments`

- **Route Name**: `equine.cryo.shipments.index`
- **Action**: `Modules\EquineVertical\Http\Controllers\CryoController@shipments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\ShipmentResource`
  - `id`: `$this->id`
  - `straw_id`: `$this->straw_id`
  - `quantity`: `$this->quantity`
  - `recipient_name`: `$this->recipient_name`
  - `carrier`: `$this->carrier`
  - `tracking_code`: `$this->tracking_code`
  - `cooled`: `$this->cooled`
  - `status`: `$this->status->value`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/cryo/shipments`

- **Route Name**: `equine.cryo.shipments.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\CryoController@ship`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\ShipmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `straw_id`: `['required', 'uuid', $this->inTenant('equine_cryo_straws')]`
    - `quantity`: `['required', 'integer', 'min:1', 'max:100000']`
    - `recipient_name`: `['required', 'string', 'max:160']`
    - `carrier`: `['nullable', 'string', 'max:80']`
    - `tracking_code`: `['nullable', 'string', 'max:80']`
    - `dispatched_at`: `['nullable', 'date']`
    - `cooled`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\ShipmentResource`
  - `id`: `$this->id`
  - `straw_id`: `$this->straw_id`
  - `quantity`: `$this->quantity`
  - `recipient_name`: `$this->recipient_name`
  - `carrier`: `$this->carrier`
  - `tracking_code`: `$this->tracking_code`
  - `cooled`: `$this->cooled`
  - `status`: `$this->status->value`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/equine/cryo/shipments/{id}`

- **Route Name**: `equine.cryo.shipments.update`
- **Action**: `Modules\EquineVertical\Http\Controllers\CryoController@updateShipment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\ShipmentStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::enum(ShipmentStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\ShipmentResource`
  - `id`: `$this->id`
  - `straw_id`: `$this->straw_id`
  - `quantity`: `$this->quantity`
  - `recipient_name`: `$this->recipient_name`
  - `carrier`: `$this->carrier`
  - `tracking_code`: `$this->tracking_code`
  - `cooled`: `$this->cooled`
  - `status`: `$this->status->value`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/cryo/straws`

- **Route Name**: `equine.cryo.straws`
- **Action**: `Modules\EquineVertical\Http\Controllers\CryoController@straws`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\CryoStrawRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', Rule::enum(CryoAction::class)]`
    - `quantity`: `['required', 'integer', 'min:0', 'max:100000']`
    - `straw_id`: `[$add ? 'nullable' : 'required', 'uuid', $this->inTenant('equine_cryo_straws')]`
    - `tank_code`: `[$add ? 'required' : 'nullable', 'string', 'max:40']`
    - `canister_number`: `[$add ? 'required' : 'nullable', 'string', 'max:20']`
    - `goblet_color_code`: `[$add ? 'required' : 'nullable', 'string', 'max:20']`
    - `stallion_name`: `[$add ? 'required' : 'nullable', 'string', 'max:120']`
    - `stallion_ueln`: `['nullable', 'string', 'size:15', 'regex:' . config('equine_vertical.identifiers.ueln_pattern')]`
    - `batch_code`: `[$add ? 'required' : 'nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\StrawResource`
  - `id`: `$this->id`
  - `tank_code`: `$this->tank_code`
  - `canister_number`: `$this->canister_number`
  - `goblet_color_code`: `$this->goblet_color_code`
  - `stallion_name`: `$this->stallion_name`
  - `stallion_ueln`: `$this->stallion_ueln`
  - `batch_code`: `$this->batch_code`
  - `straws_available`: `$this->straws_available`
  - `straws_reserved`: `$this->straws_reserved`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/dictionary`

- **Route Name**: `equine.dictionary.alias`
- **Action**: `Modules\EquineVertical\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $catalog->catalogs()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/dossiers`

- **Route Name**: `equine.dossiers.index`
- **Action**: `Modules\EquineVertical\Http\Controllers\DossierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/dossiers`

- **Route Name**: `equine.dossiers.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\DossierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\SaveDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `sex`: `['sometimes', Rule::enum(Sex::class)]`
    - `birth_date`: `['nullable', 'date']`
    - `breed`: `['nullable', 'string', 'max:80']`
    - `coat_color`: `['nullable', 'string', 'max:60']`
    - `jurisdiction`: `['sometimes', Rule::in((array) config('equine_vertical.jurisdictions'))]`
    - `owner_customer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `ueln_code`: `['nullable', 'string', 'size:15', 'regex:' . config('equine_vertical.identifiers.ueln_pattern')]`
    - `microchip_code`: `['nullable', 'string', 'size:15', 'regex:' . config('equine_vertical.identifiers.microchip_pattern')]`
    - `passport_number`: `['nullable', 'string', 'max:40']`
    - `passport_authority`: `['nullable', Rule::enum(PassportAuthority::class)]`
    - `food_chain_status`: `[$this->isMethod('POST') ? 'sometimes' : 'prohibited', Rule::enum(FoodChainStatus::class)]`
    - `last_fei_flu_vaccination_date`: `['nullable', 'date']`
    - `next_fei_flu_due_date`: `['nullable', 'date']`
    - `last_ehv_vaccination_date`: `['nullable', 'date']`
    - `next_ehv_due_date`: `['nullable', 'date']`
    - `last_coggins_test_date`: `['nullable', 'date']`
    - `next_coggins_due_date`: `['nullable', 'date']`
    - `next_deworming_due_date`: `['nullable', 'date']`
    - `next_dentistry_due_date`: `['nullable', 'date']`
    - `next_farrier_due_date`: `['nullable', 'date']`
    - `stall_box_id`: `['nullable', 'uuid', $this->inTenant('equine_stable_boxes')]`
    - `paddock_id`: `['nullable', 'uuid', $this->inTenant('equine_stable_boxes')]`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `fei_silhouette_markings`: `['nullable', 'array']`
    - `fei_silhouette_markings.coat_color`: `['nullable', 'string', 'max:60']`
    - `fei_silhouette_markings.whorls`: `['nullable', 'array', 'max:50']`
    - `fei_silhouette_markings.whorls.*.x`: `$point`
    - `fei_silhouette_markings.whorls.*.y`: `$point`
    - `fei_silhouette_markings.whorls.*.note`: `['nullable', 'string', 'max:200']`
    - `fei_silhouette_markings.socks`: `['nullable', 'array', 'max:50']`
    - `fei_silhouette_markings.socks.*.limb`: `['required', 'in:LF,RF,LH,RH']`
    - `fei_silhouette_markings.socks.*.x`: `$point`
    - `fei_silhouette_markings.socks.*.y`: `$point`
    - `fei_silhouette_markings.socks.*.note`: `['nullable', 'string', 'max:200']`
    - `fei_silhouette_markings.scars`: `['nullable', 'array', 'max:50']`
    - `fei_silhouette_markings.scars.*.x`: `$point`
    - `fei_silhouette_markings.scars.*.y`: `$point`
    - `fei_silhouette_markings.scars.*.note`: `['nullable', 'string', 'max:200']`
    - `fei_silhouette_markings.lameness`: `['nullable', 'array']`
    - `fei_silhouette_markings.lameness.LF`: `['nullable', 'integer', 'between:0,5']`
    - `fei_silhouette_markings.lameness.RF`: `['nullable', 'integer', 'between:0,5']`
    - `fei_silhouette_markings.lameness.LH`: `['nullable', 'integer', 'between:0,5']`
    - `fei_silhouette_markings.lameness.RH`: `['nullable', 'integer', 'between:0,5']`
    - `feeding_plan`: `['nullable', 'array']`
    - `feeding_plan.hay_kg`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `feeding_plan.oats_kg`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `feeding_plan.electrolytes`: `['nullable', 'string', 'max:200']`
    - `feeding_plan.supplements`: `['nullable', 'array', 'max:30']`
    - `feeding_plan.supplements.*.name`: `['required', 'string', 'max:80']`
    - `feeding_plan.supplements.*.quantity`: `['nullable', 'numeric', 'min:0']`
    - `feeding_plan.supplements.*.unit`: `['nullable', 'string', 'max:20']`
    - `feeding_plan.schedule`: `['nullable', 'array']`
    - `feeding_plan.schedule.morning`: `['nullable', 'array', 'max:20']`
    - `feeding_plan.schedule.noon`: `['nullable', 'array', 'max:20']`
    - `feeding_plan.schedule.evening`: `['nullable', 'array', 'max:20']`
    - `feeding_plan.schedule.*.*.feed`: `['required', 'string', 'max:80']`
    - `feeding_plan.schedule.*.*.quantity`: `['nullable', 'string', 'max:40']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `sex`: `$this->sex->value`
  - `birth_date`: `$date($this->birth_date)`
  - `breed`: `$this->breed`
  - `coat_color`: `$this->coat_color`
  - `jurisdiction`: `$this->jurisdiction`
  - `owner_customer_id`: `$this->owner_customer_id`
  - `ueln_code`: `$this->ueln_code`
  - `microchip_code`: `$this->microchip_code`
  - `passport_number`: `$this->passport_number`
  - `passport_authority`: `$this->passport_authority?->value`
  - `food_chain_status`: `$this->food_chain_status->value`
  - `food_chain_locked`: `$this->food_chain_status === FoodChainStatus::NON_DPA`
  - `fei_silhouette_markings`: `$this->fei_silhouette_markings`
  - `last_fei_flu_vaccination_date`: `$date($this->last_fei_flu_vaccination_date)`
  - `next_fei_flu_due_date`: `$date($this->next_fei_flu_due_date)`
  - `last_ehv_vaccination_date`: `$date($this->last_ehv_vaccination_date)`
  - `next_ehv_due_date`: `$date($this->next_ehv_due_date)`
  - `last_coggins_test_date`: `$date($this->last_coggins_test_date)`
  - `next_coggins_due_date`: `$date($this->next_coggins_due_date)`
  - `next_deworming_due_date`: `$date($this->next_deworming_due_date)`
  - `next_dentistry_due_date`: `$date($this->next_dentistry_due_date)`
  - `next_farrier_due_date`: `$date($this->next_farrier_due_date)`
  - `stall_box_id`: `$this->stall_box_id`
  - `paddock_id`: `$this->paddock_id`
  - `feeding_plan`: `$this->feeding_plan`
  - `passport_endorsements`: `$this->passport_endorsements ?? []`
  - `antidoping_clearance_at`: `$this->antidoping_clearance_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `shares`: `$this->whenLoaded('shares', fn(): array => $this->shares->filter(static fn(CoOwnershipShare $share): bool => $share->valid_to === null || $share->valid_to->isFuture() || $share->valid_to->isToday())->map(static fn(CoOwnershipShare $share): array => ['id' => $share->id, 'owner_customer_id' => $share->owner_customer_id, 'owner_name' => $planner->ownerName($share->owner), 'ownership_percentage' => (string) $share->ownership_percentage, 'is_syndicate_manager' => $share->is_syndicate_manager, 'valid_from' => $share->valid_from->toDateString(), 'valid_to' => $share->valid_to?->toDateString()])->values()->all())`
  - `compliance`: `app(DossierQueries::class)->complianceOf($this->resource)`
  - `visits`: `$this->whenLoaded('visits', fn() => VisitResource::collection($this->visits))`
  - `medications`: `$this->whenLoaded('medications', fn() => MedicationResource::collection($this->medications))`
  - `farrier_logs`: `$this->whenLoaded('farrierLogs', fn() => FarrierLogResource::collection($this->farrierLogs))`
  - `reproduction_cycles`: `$this->whenLoaded('reproductionCycles', fn() => CycleResource::collection($this->reproductionCycles))`
  - `unbilled_total_net`: `$this->when($this->resource->offsetExists('unbilled_total_net'), fn(): mixed => $this->resource->getAttribute('unbilled_total_net'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\VisitResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `visit_type`: `$this->visit_type->value`
    - `visited_at`: `$this->visited_at->toIso8601String()`
    - `veterinarian_name`: `$this->veterinarian_name`
    - `clinical_notes`: `$this->clinical_notes`
    - `lameness`: `$this->lameness`
    - `hospitalization_status`: `$this->hospitalization_status->value`
    - `admitted_at`: `$this->admitted_at?->toIso8601String()`
    - `discharged_at`: `$this->discharged_at?->toIso8601String()`
    - `discharge_summary`: `$this->discharge_summary`
    - `fee_net`: `(string) $this->fee_net`
    - `vat_rate`: `(string) $this->vat_rate`
    - `ppe_exam_id`: `$this->relationLoaded('ppe') ? $this->ppe?->id : null`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\MedicationResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `visit_id`: `$this->visit_id`
    - `substance_code`: `$this->substance_code`
    - `route`: `$this->route->value`
    - `dose_ml`: `(string) $this->dose_ml`
    - `lot_id`: `$this->lot_id`
    - `lot_code`: `$this->lot_code`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `detection_time_hours`: `$this->detection_time_hours`
    - `withdrawal_time_hours`: `$this->withdrawal_time_hours`
    - `fei_antidoping_clearance_at`: `$this->fei_antidoping_clearance_at?->toIso8601String()`
    - `food_chain_status`: `$this->food_chain_status->value`
    - `meat_withdrawal_until`: `$this->meat_withdrawal_until?->toDateString()`
    - `passport_endorsed`: `$this->passport_endorsed`
    - `rev_channel`: `$this->rev_channel->value`
    - `rev_status`: `$this->rev_status->value`
    - `rev_protocol_number`: `$this->rev_protocol_number`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\FarrierLogResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `service_type`: `$this->service_type->value`
    - `interval_weeks`: `$this->interval_weeks`
    - `next_due_date`: `$this->next_due_date->toDateString()`
    - `farrier_name`: `$this->farrier_name`
    - `notes`: `$this->notes`
    - `fee_net`: `(string) $this->fee_net`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\CycleResource`**:
    - `id`: `$this->id`
    - `mare_dossier_id`: `$this->mare_dossier_id`
    - `mare_name`: `$this->relationLoaded('mare') ? $this->mare?->name : null`
    - `stallion_dossier_id`: `$this->stallion_dossier_id`
    - `stallion_name`: `$this->stallion_name`
    - `stallion_ueln`: `$this->stallion_ueln`
    - `contract_type`: `$this->contract_type->value`
    - `season_year`: `$this->season_year`
    - `contract_fee_net`: `(string) $this->contract_fee_net`
    - `lfg_status`: `$this->lfg_status->value`
    - `lfg_deadline_at`: `$this->lfg_deadline_at?->toIso8601String()`
    - `insemination_at`: `$this->insemination_at?->toIso8601String()`
    - `ai_type`: `$this->ai_type?->value`
    - `pregnancy_checks`: `$this->pregnancy_checks ?? []`
    - `foaled_at`: `$this->foaled_at?->toIso8601String()`
    - `live_foal`: `$this->live_foal`
    - `alive_at_48h`: `$this->alive_at_48h`
    - `exams`: `$this->whenLoaded('exams', fn(): array => $this->exams->sortBy('examined_on')->values()->map(static fn(FollicularExam $exam): array => ['id' => $exam->id, 'examined_on' => $exam->examined_on->toDateString(), 'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm, 'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm, 'uterine_edema_grade' => $exam->uterine_edema_grade, 'ovulation_induction_drug' => $exam->ovulation_induction_drug, 'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(), 'inseminated' => $exam->inseminated, 'ai_type' => $exam->ai_type?->value, 'straw_id' => $exam->straw_id, 'notes' => $exam->notes])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/dossiers/{id}`

- **Route Name**: `equine.dossiers.show`
- **Action**: `Modules\EquineVertical\Http\Controllers\DossierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `sex`: `$this->sex->value`
  - `birth_date`: `$date($this->birth_date)`
  - `breed`: `$this->breed`
  - `coat_color`: `$this->coat_color`
  - `jurisdiction`: `$this->jurisdiction`
  - `owner_customer_id`: `$this->owner_customer_id`
  - `ueln_code`: `$this->ueln_code`
  - `microchip_code`: `$this->microchip_code`
  - `passport_number`: `$this->passport_number`
  - `passport_authority`: `$this->passport_authority?->value`
  - `food_chain_status`: `$this->food_chain_status->value`
  - `food_chain_locked`: `$this->food_chain_status === FoodChainStatus::NON_DPA`
  - `fei_silhouette_markings`: `$this->fei_silhouette_markings`
  - `last_fei_flu_vaccination_date`: `$date($this->last_fei_flu_vaccination_date)`
  - `next_fei_flu_due_date`: `$date($this->next_fei_flu_due_date)`
  - `last_ehv_vaccination_date`: `$date($this->last_ehv_vaccination_date)`
  - `next_ehv_due_date`: `$date($this->next_ehv_due_date)`
  - `last_coggins_test_date`: `$date($this->last_coggins_test_date)`
  - `next_coggins_due_date`: `$date($this->next_coggins_due_date)`
  - `next_deworming_due_date`: `$date($this->next_deworming_due_date)`
  - `next_dentistry_due_date`: `$date($this->next_dentistry_due_date)`
  - `next_farrier_due_date`: `$date($this->next_farrier_due_date)`
  - `stall_box_id`: `$this->stall_box_id`
  - `paddock_id`: `$this->paddock_id`
  - `feeding_plan`: `$this->feeding_plan`
  - `passport_endorsements`: `$this->passport_endorsements ?? []`
  - `antidoping_clearance_at`: `$this->antidoping_clearance_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `shares`: `$this->whenLoaded('shares', fn(): array => $this->shares->filter(static fn(CoOwnershipShare $share): bool => $share->valid_to === null || $share->valid_to->isFuture() || $share->valid_to->isToday())->map(static fn(CoOwnershipShare $share): array => ['id' => $share->id, 'owner_customer_id' => $share->owner_customer_id, 'owner_name' => $planner->ownerName($share->owner), 'ownership_percentage' => (string) $share->ownership_percentage, 'is_syndicate_manager' => $share->is_syndicate_manager, 'valid_from' => $share->valid_from->toDateString(), 'valid_to' => $share->valid_to?->toDateString()])->values()->all())`
  - `compliance`: `app(DossierQueries::class)->complianceOf($this->resource)`
  - `visits`: `$this->whenLoaded('visits', fn() => VisitResource::collection($this->visits))`
  - `medications`: `$this->whenLoaded('medications', fn() => MedicationResource::collection($this->medications))`
  - `farrier_logs`: `$this->whenLoaded('farrierLogs', fn() => FarrierLogResource::collection($this->farrierLogs))`
  - `reproduction_cycles`: `$this->whenLoaded('reproductionCycles', fn() => CycleResource::collection($this->reproductionCycles))`
  - `unbilled_total_net`: `$this->when($this->resource->offsetExists('unbilled_total_net'), fn(): mixed => $this->resource->getAttribute('unbilled_total_net'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\VisitResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `visit_type`: `$this->visit_type->value`
    - `visited_at`: `$this->visited_at->toIso8601String()`
    - `veterinarian_name`: `$this->veterinarian_name`
    - `clinical_notes`: `$this->clinical_notes`
    - `lameness`: `$this->lameness`
    - `hospitalization_status`: `$this->hospitalization_status->value`
    - `admitted_at`: `$this->admitted_at?->toIso8601String()`
    - `discharged_at`: `$this->discharged_at?->toIso8601String()`
    - `discharge_summary`: `$this->discharge_summary`
    - `fee_net`: `(string) $this->fee_net`
    - `vat_rate`: `(string) $this->vat_rate`
    - `ppe_exam_id`: `$this->relationLoaded('ppe') ? $this->ppe?->id : null`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\MedicationResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `visit_id`: `$this->visit_id`
    - `substance_code`: `$this->substance_code`
    - `route`: `$this->route->value`
    - `dose_ml`: `(string) $this->dose_ml`
    - `lot_id`: `$this->lot_id`
    - `lot_code`: `$this->lot_code`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `detection_time_hours`: `$this->detection_time_hours`
    - `withdrawal_time_hours`: `$this->withdrawal_time_hours`
    - `fei_antidoping_clearance_at`: `$this->fei_antidoping_clearance_at?->toIso8601String()`
    - `food_chain_status`: `$this->food_chain_status->value`
    - `meat_withdrawal_until`: `$this->meat_withdrawal_until?->toDateString()`
    - `passport_endorsed`: `$this->passport_endorsed`
    - `rev_channel`: `$this->rev_channel->value`
    - `rev_status`: `$this->rev_status->value`
    - `rev_protocol_number`: `$this->rev_protocol_number`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\FarrierLogResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `service_type`: `$this->service_type->value`
    - `interval_weeks`: `$this->interval_weeks`
    - `next_due_date`: `$this->next_due_date->toDateString()`
    - `farrier_name`: `$this->farrier_name`
    - `notes`: `$this->notes`
    - `fee_net`: `(string) $this->fee_net`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\CycleResource`**:
    - `id`: `$this->id`
    - `mare_dossier_id`: `$this->mare_dossier_id`
    - `mare_name`: `$this->relationLoaded('mare') ? $this->mare?->name : null`
    - `stallion_dossier_id`: `$this->stallion_dossier_id`
    - `stallion_name`: `$this->stallion_name`
    - `stallion_ueln`: `$this->stallion_ueln`
    - `contract_type`: `$this->contract_type->value`
    - `season_year`: `$this->season_year`
    - `contract_fee_net`: `(string) $this->contract_fee_net`
    - `lfg_status`: `$this->lfg_status->value`
    - `lfg_deadline_at`: `$this->lfg_deadline_at?->toIso8601String()`
    - `insemination_at`: `$this->insemination_at?->toIso8601String()`
    - `ai_type`: `$this->ai_type?->value`
    - `pregnancy_checks`: `$this->pregnancy_checks ?? []`
    - `foaled_at`: `$this->foaled_at?->toIso8601String()`
    - `live_foal`: `$this->live_foal`
    - `alive_at_48h`: `$this->alive_at_48h`
    - `exams`: `$this->whenLoaded('exams', fn(): array => $this->exams->sortBy('examined_on')->values()->map(static fn(FollicularExam $exam): array => ['id' => $exam->id, 'examined_on' => $exam->examined_on->toDateString(), 'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm, 'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm, 'uterine_edema_grade' => $exam->uterine_edema_grade, 'ovulation_induction_drug' => $exam->ovulation_induction_drug, 'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(), 'inseminated' => $exam->inseminated, 'ai_type' => $exam->ai_type?->value, 'straw_id' => $exam->straw_id, 'notes' => $exam->notes])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/equine/dossiers/{id}`

- **Route Name**: `equine.dossiers.update`
- **Action**: `Modules\EquineVertical\Http\Controllers\DossierController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\SaveDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `sex`: `['sometimes', Rule::enum(Sex::class)]`
    - `birth_date`: `['nullable', 'date']`
    - `breed`: `['nullable', 'string', 'max:80']`
    - `coat_color`: `['nullable', 'string', 'max:60']`
    - `jurisdiction`: `['sometimes', Rule::in((array) config('equine_vertical.jurisdictions'))]`
    - `owner_customer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `ueln_code`: `['nullable', 'string', 'size:15', 'regex:' . config('equine_vertical.identifiers.ueln_pattern')]`
    - `microchip_code`: `['nullable', 'string', 'size:15', 'regex:' . config('equine_vertical.identifiers.microchip_pattern')]`
    - `passport_number`: `['nullable', 'string', 'max:40']`
    - `passport_authority`: `['nullable', Rule::enum(PassportAuthority::class)]`
    - `food_chain_status`: `[$this->isMethod('POST') ? 'sometimes' : 'prohibited', Rule::enum(FoodChainStatus::class)]`
    - `last_fei_flu_vaccination_date`: `['nullable', 'date']`
    - `next_fei_flu_due_date`: `['nullable', 'date']`
    - `last_ehv_vaccination_date`: `['nullable', 'date']`
    - `next_ehv_due_date`: `['nullable', 'date']`
    - `last_coggins_test_date`: `['nullable', 'date']`
    - `next_coggins_due_date`: `['nullable', 'date']`
    - `next_deworming_due_date`: `['nullable', 'date']`
    - `next_dentistry_due_date`: `['nullable', 'date']`
    - `next_farrier_due_date`: `['nullable', 'date']`
    - `stall_box_id`: `['nullable', 'uuid', $this->inTenant('equine_stable_boxes')]`
    - `paddock_id`: `['nullable', 'uuid', $this->inTenant('equine_stable_boxes')]`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `fei_silhouette_markings`: `['nullable', 'array']`
    - `fei_silhouette_markings.coat_color`: `['nullable', 'string', 'max:60']`
    - `fei_silhouette_markings.whorls`: `['nullable', 'array', 'max:50']`
    - `fei_silhouette_markings.whorls.*.x`: `$point`
    - `fei_silhouette_markings.whorls.*.y`: `$point`
    - `fei_silhouette_markings.whorls.*.note`: `['nullable', 'string', 'max:200']`
    - `fei_silhouette_markings.socks`: `['nullable', 'array', 'max:50']`
    - `fei_silhouette_markings.socks.*.limb`: `['required', 'in:LF,RF,LH,RH']`
    - `fei_silhouette_markings.socks.*.x`: `$point`
    - `fei_silhouette_markings.socks.*.y`: `$point`
    - `fei_silhouette_markings.socks.*.note`: `['nullable', 'string', 'max:200']`
    - `fei_silhouette_markings.scars`: `['nullable', 'array', 'max:50']`
    - `fei_silhouette_markings.scars.*.x`: `$point`
    - `fei_silhouette_markings.scars.*.y`: `$point`
    - `fei_silhouette_markings.scars.*.note`: `['nullable', 'string', 'max:200']`
    - `fei_silhouette_markings.lameness`: `['nullable', 'array']`
    - `fei_silhouette_markings.lameness.LF`: `['nullable', 'integer', 'between:0,5']`
    - `fei_silhouette_markings.lameness.RF`: `['nullable', 'integer', 'between:0,5']`
    - `fei_silhouette_markings.lameness.LH`: `['nullable', 'integer', 'between:0,5']`
    - `fei_silhouette_markings.lameness.RH`: `['nullable', 'integer', 'between:0,5']`
    - `feeding_plan`: `['nullable', 'array']`
    - `feeding_plan.hay_kg`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `feeding_plan.oats_kg`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `feeding_plan.electrolytes`: `['nullable', 'string', 'max:200']`
    - `feeding_plan.supplements`: `['nullable', 'array', 'max:30']`
    - `feeding_plan.supplements.*.name`: `['required', 'string', 'max:80']`
    - `feeding_plan.supplements.*.quantity`: `['nullable', 'numeric', 'min:0']`
    - `feeding_plan.supplements.*.unit`: `['nullable', 'string', 'max:20']`
    - `feeding_plan.schedule`: `['nullable', 'array']`
    - `feeding_plan.schedule.morning`: `['nullable', 'array', 'max:20']`
    - `feeding_plan.schedule.noon`: `['nullable', 'array', 'max:20']`
    - `feeding_plan.schedule.evening`: `['nullable', 'array', 'max:20']`
    - `feeding_plan.schedule.*.*.feed`: `['required', 'string', 'max:80']`
    - `feeding_plan.schedule.*.*.quantity`: `['nullable', 'string', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `sex`: `$this->sex->value`
  - `birth_date`: `$date($this->birth_date)`
  - `breed`: `$this->breed`
  - `coat_color`: `$this->coat_color`
  - `jurisdiction`: `$this->jurisdiction`
  - `owner_customer_id`: `$this->owner_customer_id`
  - `ueln_code`: `$this->ueln_code`
  - `microchip_code`: `$this->microchip_code`
  - `passport_number`: `$this->passport_number`
  - `passport_authority`: `$this->passport_authority?->value`
  - `food_chain_status`: `$this->food_chain_status->value`
  - `food_chain_locked`: `$this->food_chain_status === FoodChainStatus::NON_DPA`
  - `fei_silhouette_markings`: `$this->fei_silhouette_markings`
  - `last_fei_flu_vaccination_date`: `$date($this->last_fei_flu_vaccination_date)`
  - `next_fei_flu_due_date`: `$date($this->next_fei_flu_due_date)`
  - `last_ehv_vaccination_date`: `$date($this->last_ehv_vaccination_date)`
  - `next_ehv_due_date`: `$date($this->next_ehv_due_date)`
  - `last_coggins_test_date`: `$date($this->last_coggins_test_date)`
  - `next_coggins_due_date`: `$date($this->next_coggins_due_date)`
  - `next_deworming_due_date`: `$date($this->next_deworming_due_date)`
  - `next_dentistry_due_date`: `$date($this->next_dentistry_due_date)`
  - `next_farrier_due_date`: `$date($this->next_farrier_due_date)`
  - `stall_box_id`: `$this->stall_box_id`
  - `paddock_id`: `$this->paddock_id`
  - `feeding_plan`: `$this->feeding_plan`
  - `passport_endorsements`: `$this->passport_endorsements ?? []`
  - `antidoping_clearance_at`: `$this->antidoping_clearance_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `shares`: `$this->whenLoaded('shares', fn(): array => $this->shares->filter(static fn(CoOwnershipShare $share): bool => $share->valid_to === null || $share->valid_to->isFuture() || $share->valid_to->isToday())->map(static fn(CoOwnershipShare $share): array => ['id' => $share->id, 'owner_customer_id' => $share->owner_customer_id, 'owner_name' => $planner->ownerName($share->owner), 'ownership_percentage' => (string) $share->ownership_percentage, 'is_syndicate_manager' => $share->is_syndicate_manager, 'valid_from' => $share->valid_from->toDateString(), 'valid_to' => $share->valid_to?->toDateString()])->values()->all())`
  - `compliance`: `app(DossierQueries::class)->complianceOf($this->resource)`
  - `visits`: `$this->whenLoaded('visits', fn() => VisitResource::collection($this->visits))`
  - `medications`: `$this->whenLoaded('medications', fn() => MedicationResource::collection($this->medications))`
  - `farrier_logs`: `$this->whenLoaded('farrierLogs', fn() => FarrierLogResource::collection($this->farrierLogs))`
  - `reproduction_cycles`: `$this->whenLoaded('reproductionCycles', fn() => CycleResource::collection($this->reproductionCycles))`
  - `unbilled_total_net`: `$this->when($this->resource->offsetExists('unbilled_total_net'), fn(): mixed => $this->resource->getAttribute('unbilled_total_net'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\VisitResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `visit_type`: `$this->visit_type->value`
    - `visited_at`: `$this->visited_at->toIso8601String()`
    - `veterinarian_name`: `$this->veterinarian_name`
    - `clinical_notes`: `$this->clinical_notes`
    - `lameness`: `$this->lameness`
    - `hospitalization_status`: `$this->hospitalization_status->value`
    - `admitted_at`: `$this->admitted_at?->toIso8601String()`
    - `discharged_at`: `$this->discharged_at?->toIso8601String()`
    - `discharge_summary`: `$this->discharge_summary`
    - `fee_net`: `(string) $this->fee_net`
    - `vat_rate`: `(string) $this->vat_rate`
    - `ppe_exam_id`: `$this->relationLoaded('ppe') ? $this->ppe?->id : null`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\MedicationResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `visit_id`: `$this->visit_id`
    - `substance_code`: `$this->substance_code`
    - `route`: `$this->route->value`
    - `dose_ml`: `(string) $this->dose_ml`
    - `lot_id`: `$this->lot_id`
    - `lot_code`: `$this->lot_code`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `detection_time_hours`: `$this->detection_time_hours`
    - `withdrawal_time_hours`: `$this->withdrawal_time_hours`
    - `fei_antidoping_clearance_at`: `$this->fei_antidoping_clearance_at?->toIso8601String()`
    - `food_chain_status`: `$this->food_chain_status->value`
    - `meat_withdrawal_until`: `$this->meat_withdrawal_until?->toDateString()`
    - `passport_endorsed`: `$this->passport_endorsed`
    - `rev_channel`: `$this->rev_channel->value`
    - `rev_status`: `$this->rev_status->value`
    - `rev_protocol_number`: `$this->rev_protocol_number`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\FarrierLogResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `service_type`: `$this->service_type->value`
    - `interval_weeks`: `$this->interval_weeks`
    - `next_due_date`: `$this->next_due_date->toDateString()`
    - `farrier_name`: `$this->farrier_name`
    - `notes`: `$this->notes`
    - `fee_net`: `(string) $this->fee_net`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\CycleResource`**:
    - `id`: `$this->id`
    - `mare_dossier_id`: `$this->mare_dossier_id`
    - `mare_name`: `$this->relationLoaded('mare') ? $this->mare?->name : null`
    - `stallion_dossier_id`: `$this->stallion_dossier_id`
    - `stallion_name`: `$this->stallion_name`
    - `stallion_ueln`: `$this->stallion_ueln`
    - `contract_type`: `$this->contract_type->value`
    - `season_year`: `$this->season_year`
    - `contract_fee_net`: `(string) $this->contract_fee_net`
    - `lfg_status`: `$this->lfg_status->value`
    - `lfg_deadline_at`: `$this->lfg_deadline_at?->toIso8601String()`
    - `insemination_at`: `$this->insemination_at?->toIso8601String()`
    - `ai_type`: `$this->ai_type?->value`
    - `pregnancy_checks`: `$this->pregnancy_checks ?? []`
    - `foaled_at`: `$this->foaled_at?->toIso8601String()`
    - `live_foal`: `$this->live_foal`
    - `alive_at_48h`: `$this->alive_at_48h`
    - `exams`: `$this->whenLoaded('exams', fn(): array => $this->exams->sortBy('examined_on')->values()->map(static fn(FollicularExam $exam): array => ['id' => $exam->id, 'examined_on' => $exam->examined_on->toDateString(), 'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm, 'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm, 'uterine_edema_grade' => $exam->uterine_edema_grade, 'ovulation_induction_drug' => $exam->ovulation_induction_drug, 'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(), 'inseminated' => $exam->inseminated, 'ai_type' => $exam->ai_type?->value, 'straw_id' => $exam->straw_id, 'notes' => $exam->notes])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/dossiers/{id}/food-chain`

- **Route Name**: `equine.dossiers.food-chain`
- **Action**: `Modules\EquineVertical\Http\Controllers\DossierController@foodChain`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\FoodChainRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `food_chain_status`: `['required', Rule::enum(FoodChainStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `sex`: `$this->sex->value`
  - `birth_date`: `$date($this->birth_date)`
  - `breed`: `$this->breed`
  - `coat_color`: `$this->coat_color`
  - `jurisdiction`: `$this->jurisdiction`
  - `owner_customer_id`: `$this->owner_customer_id`
  - `ueln_code`: `$this->ueln_code`
  - `microchip_code`: `$this->microchip_code`
  - `passport_number`: `$this->passport_number`
  - `passport_authority`: `$this->passport_authority?->value`
  - `food_chain_status`: `$this->food_chain_status->value`
  - `food_chain_locked`: `$this->food_chain_status === FoodChainStatus::NON_DPA`
  - `fei_silhouette_markings`: `$this->fei_silhouette_markings`
  - `last_fei_flu_vaccination_date`: `$date($this->last_fei_flu_vaccination_date)`
  - `next_fei_flu_due_date`: `$date($this->next_fei_flu_due_date)`
  - `last_ehv_vaccination_date`: `$date($this->last_ehv_vaccination_date)`
  - `next_ehv_due_date`: `$date($this->next_ehv_due_date)`
  - `last_coggins_test_date`: `$date($this->last_coggins_test_date)`
  - `next_coggins_due_date`: `$date($this->next_coggins_due_date)`
  - `next_deworming_due_date`: `$date($this->next_deworming_due_date)`
  - `next_dentistry_due_date`: `$date($this->next_dentistry_due_date)`
  - `next_farrier_due_date`: `$date($this->next_farrier_due_date)`
  - `stall_box_id`: `$this->stall_box_id`
  - `paddock_id`: `$this->paddock_id`
  - `feeding_plan`: `$this->feeding_plan`
  - `passport_endorsements`: `$this->passport_endorsements ?? []`
  - `antidoping_clearance_at`: `$this->antidoping_clearance_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `shares`: `$this->whenLoaded('shares', fn(): array => $this->shares->filter(static fn(CoOwnershipShare $share): bool => $share->valid_to === null || $share->valid_to->isFuture() || $share->valid_to->isToday())->map(static fn(CoOwnershipShare $share): array => ['id' => $share->id, 'owner_customer_id' => $share->owner_customer_id, 'owner_name' => $planner->ownerName($share->owner), 'ownership_percentage' => (string) $share->ownership_percentage, 'is_syndicate_manager' => $share->is_syndicate_manager, 'valid_from' => $share->valid_from->toDateString(), 'valid_to' => $share->valid_to?->toDateString()])->values()->all())`
  - `compliance`: `app(DossierQueries::class)->complianceOf($this->resource)`
  - `visits`: `$this->whenLoaded('visits', fn() => VisitResource::collection($this->visits))`
  - `medications`: `$this->whenLoaded('medications', fn() => MedicationResource::collection($this->medications))`
  - `farrier_logs`: `$this->whenLoaded('farrierLogs', fn() => FarrierLogResource::collection($this->farrierLogs))`
  - `reproduction_cycles`: `$this->whenLoaded('reproductionCycles', fn() => CycleResource::collection($this->reproductionCycles))`
  - `unbilled_total_net`: `$this->when($this->resource->offsetExists('unbilled_total_net'), fn(): mixed => $this->resource->getAttribute('unbilled_total_net'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\VisitResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `visit_type`: `$this->visit_type->value`
    - `visited_at`: `$this->visited_at->toIso8601String()`
    - `veterinarian_name`: `$this->veterinarian_name`
    - `clinical_notes`: `$this->clinical_notes`
    - `lameness`: `$this->lameness`
    - `hospitalization_status`: `$this->hospitalization_status->value`
    - `admitted_at`: `$this->admitted_at?->toIso8601String()`
    - `discharged_at`: `$this->discharged_at?->toIso8601String()`
    - `discharge_summary`: `$this->discharge_summary`
    - `fee_net`: `(string) $this->fee_net`
    - `vat_rate`: `(string) $this->vat_rate`
    - `ppe_exam_id`: `$this->relationLoaded('ppe') ? $this->ppe?->id : null`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\MedicationResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `visit_id`: `$this->visit_id`
    - `substance_code`: `$this->substance_code`
    - `route`: `$this->route->value`
    - `dose_ml`: `(string) $this->dose_ml`
    - `lot_id`: `$this->lot_id`
    - `lot_code`: `$this->lot_code`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `detection_time_hours`: `$this->detection_time_hours`
    - `withdrawal_time_hours`: `$this->withdrawal_time_hours`
    - `fei_antidoping_clearance_at`: `$this->fei_antidoping_clearance_at?->toIso8601String()`
    - `food_chain_status`: `$this->food_chain_status->value`
    - `meat_withdrawal_until`: `$this->meat_withdrawal_until?->toDateString()`
    - `passport_endorsed`: `$this->passport_endorsed`
    - `rev_channel`: `$this->rev_channel->value`
    - `rev_status`: `$this->rev_status->value`
    - `rev_protocol_number`: `$this->rev_protocol_number`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\FarrierLogResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `service_type`: `$this->service_type->value`
    - `interval_weeks`: `$this->interval_weeks`
    - `next_due_date`: `$this->next_due_date->toDateString()`
    - `farrier_name`: `$this->farrier_name`
    - `notes`: `$this->notes`
    - `fee_net`: `(string) $this->fee_net`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\CycleResource`**:
    - `id`: `$this->id`
    - `mare_dossier_id`: `$this->mare_dossier_id`
    - `mare_name`: `$this->relationLoaded('mare') ? $this->mare?->name : null`
    - `stallion_dossier_id`: `$this->stallion_dossier_id`
    - `stallion_name`: `$this->stallion_name`
    - `stallion_ueln`: `$this->stallion_ueln`
    - `contract_type`: `$this->contract_type->value`
    - `season_year`: `$this->season_year`
    - `contract_fee_net`: `(string) $this->contract_fee_net`
    - `lfg_status`: `$this->lfg_status->value`
    - `lfg_deadline_at`: `$this->lfg_deadline_at?->toIso8601String()`
    - `insemination_at`: `$this->insemination_at?->toIso8601String()`
    - `ai_type`: `$this->ai_type?->value`
    - `pregnancy_checks`: `$this->pregnancy_checks ?? []`
    - `foaled_at`: `$this->foaled_at?->toIso8601String()`
    - `live_foal`: `$this->live_foal`
    - `alive_at_48h`: `$this->alive_at_48h`
    - `exams`: `$this->whenLoaded('exams', fn(): array => $this->exams->sortBy('examined_on')->values()->map(static fn(FollicularExam $exam): array => ['id' => $exam->id, 'examined_on' => $exam->examined_on->toDateString(), 'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm, 'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm, 'uterine_edema_grade' => $exam->uterine_edema_grade, 'ovulation_induction_drug' => $exam->ovulation_induction_drug, 'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(), 'inseminated' => $exam->inseminated, 'ai_type' => $exam->ai_type?->value, 'straw_id' => $exam->straw_id, 'notes' => $exam->notes])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/equine/dossiers/{id}/shares`

- **Route Name**: `equine.dossiers.shares`
- **Action**: `Modules\EquineVertical\Http\Controllers\DossierController@shares`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\SharesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `shares`: `['required', 'array', 'min:1', 'max:50']`
    - `shares.*.owner_customer_id`: `['required', 'uuid', $this->inTenant('contacts')]`
    - `shares.*.ownership_percentage`: `['required', 'numeric', 'gt:0', 'max:100']`
    - `shares.*.is_syndicate_manager`: `['nullable', 'boolean']`
    - `shares.*.valid_from`: `['nullable', 'date']`
    - `shares.*.valid_to`: `['nullable', 'date', 'after_or_equal:shares.*.valid_from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\DossierResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `sex`: `$this->sex->value`
  - `birth_date`: `$date($this->birth_date)`
  - `breed`: `$this->breed`
  - `coat_color`: `$this->coat_color`
  - `jurisdiction`: `$this->jurisdiction`
  - `owner_customer_id`: `$this->owner_customer_id`
  - `ueln_code`: `$this->ueln_code`
  - `microchip_code`: `$this->microchip_code`
  - `passport_number`: `$this->passport_number`
  - `passport_authority`: `$this->passport_authority?->value`
  - `food_chain_status`: `$this->food_chain_status->value`
  - `food_chain_locked`: `$this->food_chain_status === FoodChainStatus::NON_DPA`
  - `fei_silhouette_markings`: `$this->fei_silhouette_markings`
  - `last_fei_flu_vaccination_date`: `$date($this->last_fei_flu_vaccination_date)`
  - `next_fei_flu_due_date`: `$date($this->next_fei_flu_due_date)`
  - `last_ehv_vaccination_date`: `$date($this->last_ehv_vaccination_date)`
  - `next_ehv_due_date`: `$date($this->next_ehv_due_date)`
  - `last_coggins_test_date`: `$date($this->last_coggins_test_date)`
  - `next_coggins_due_date`: `$date($this->next_coggins_due_date)`
  - `next_deworming_due_date`: `$date($this->next_deworming_due_date)`
  - `next_dentistry_due_date`: `$date($this->next_dentistry_due_date)`
  - `next_farrier_due_date`: `$date($this->next_farrier_due_date)`
  - `stall_box_id`: `$this->stall_box_id`
  - `paddock_id`: `$this->paddock_id`
  - `feeding_plan`: `$this->feeding_plan`
  - `passport_endorsements`: `$this->passport_endorsements ?? []`
  - `antidoping_clearance_at`: `$this->antidoping_clearance_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `shares`: `$this->whenLoaded('shares', fn(): array => $this->shares->filter(static fn(CoOwnershipShare $share): bool => $share->valid_to === null || $share->valid_to->isFuture() || $share->valid_to->isToday())->map(static fn(CoOwnershipShare $share): array => ['id' => $share->id, 'owner_customer_id' => $share->owner_customer_id, 'owner_name' => $planner->ownerName($share->owner), 'ownership_percentage' => (string) $share->ownership_percentage, 'is_syndicate_manager' => $share->is_syndicate_manager, 'valid_from' => $share->valid_from->toDateString(), 'valid_to' => $share->valid_to?->toDateString()])->values()->all())`
  - `compliance`: `app(DossierQueries::class)->complianceOf($this->resource)`
  - `visits`: `$this->whenLoaded('visits', fn() => VisitResource::collection($this->visits))`
  - `medications`: `$this->whenLoaded('medications', fn() => MedicationResource::collection($this->medications))`
  - `farrier_logs`: `$this->whenLoaded('farrierLogs', fn() => FarrierLogResource::collection($this->farrierLogs))`
  - `reproduction_cycles`: `$this->whenLoaded('reproductionCycles', fn() => CycleResource::collection($this->reproductionCycles))`
  - `unbilled_total_net`: `$this->when($this->resource->offsetExists('unbilled_total_net'), fn(): mixed => $this->resource->getAttribute('unbilled_total_net'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\VisitResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `visit_type`: `$this->visit_type->value`
    - `visited_at`: `$this->visited_at->toIso8601String()`
    - `veterinarian_name`: `$this->veterinarian_name`
    - `clinical_notes`: `$this->clinical_notes`
    - `lameness`: `$this->lameness`
    - `hospitalization_status`: `$this->hospitalization_status->value`
    - `admitted_at`: `$this->admitted_at?->toIso8601String()`
    - `discharged_at`: `$this->discharged_at?->toIso8601String()`
    - `discharge_summary`: `$this->discharge_summary`
    - `fee_net`: `(string) $this->fee_net`
    - `vat_rate`: `(string) $this->vat_rate`
    - `ppe_exam_id`: `$this->relationLoaded('ppe') ? $this->ppe?->id : null`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\MedicationResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `visit_id`: `$this->visit_id`
    - `substance_code`: `$this->substance_code`
    - `route`: `$this->route->value`
    - `dose_ml`: `(string) $this->dose_ml`
    - `lot_id`: `$this->lot_id`
    - `lot_code`: `$this->lot_code`
    - `administered_at`: `$this->administered_at->toIso8601String()`
    - `detection_time_hours`: `$this->detection_time_hours`
    - `withdrawal_time_hours`: `$this->withdrawal_time_hours`
    - `fei_antidoping_clearance_at`: `$this->fei_antidoping_clearance_at?->toIso8601String()`
    - `food_chain_status`: `$this->food_chain_status->value`
    - `meat_withdrawal_until`: `$this->meat_withdrawal_until?->toDateString()`
    - `passport_endorsed`: `$this->passport_endorsed`
    - `rev_channel`: `$this->rev_channel->value`
    - `rev_status`: `$this->rev_status->value`
    - `rev_protocol_number`: `$this->rev_protocol_number`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\FarrierLogResource`**:
    - `id`: `$this->id`
    - `dossier_id`: `$this->dossier_id`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `service_type`: `$this->service_type->value`
    - `interval_weeks`: `$this->interval_weeks`
    - `next_due_date`: `$this->next_due_date->toDateString()`
    - `farrier_name`: `$this->farrier_name`
    - `notes`: `$this->notes`
    - `fee_net`: `(string) $this->fee_net`
  - **Nested Resource `Modules\EquineVertical\Http\Resources\CycleResource`**:
    - `id`: `$this->id`
    - `mare_dossier_id`: `$this->mare_dossier_id`
    - `mare_name`: `$this->relationLoaded('mare') ? $this->mare?->name : null`
    - `stallion_dossier_id`: `$this->stallion_dossier_id`
    - `stallion_name`: `$this->stallion_name`
    - `stallion_ueln`: `$this->stallion_ueln`
    - `contract_type`: `$this->contract_type->value`
    - `season_year`: `$this->season_year`
    - `contract_fee_net`: `(string) $this->contract_fee_net`
    - `lfg_status`: `$this->lfg_status->value`
    - `lfg_deadline_at`: `$this->lfg_deadline_at?->toIso8601String()`
    - `insemination_at`: `$this->insemination_at?->toIso8601String()`
    - `ai_type`: `$this->ai_type?->value`
    - `pregnancy_checks`: `$this->pregnancy_checks ?? []`
    - `foaled_at`: `$this->foaled_at?->toIso8601String()`
    - `live_foal`: `$this->live_foal`
    - `alive_at_48h`: `$this->alive_at_48h`
    - `exams`: `$this->whenLoaded('exams', fn(): array => $this->exams->sortBy('examined_on')->values()->map(static fn(FollicularExam $exam): array => ['id' => $exam->id, 'examined_on' => $exam->examined_on->toDateString(), 'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm, 'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm, 'uterine_edema_grade' => $exam->uterine_edema_grade, 'ovulation_induction_drug' => $exam->ovulation_induction_drug, 'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(), 'inseminated' => $exam->inseminated, 'ai_type' => $exam->ai_type?->value, 'straw_id' => $exam->straw_id, 'notes' => $exam->notes])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/farrier-logs`

- **Route Name**: `equine.farrier-logs.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\FarrierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\FarrierLogRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['required', 'uuid', $this->inTenant('equine_patient_dossiers')]`
    - `performed_on`: `['required', 'date']`
    - `service_type`: `['required', Rule::enum(FarrierServiceType::class)]`
    - `interval_weeks`: `['nullable', 'integer', 'between:' . config('equine_vertical.farrier.min_interval_weeks') . ',' . config('equine_vertical.farrier.max_interval_weeks')]`
    - `farrier_name`: `['nullable', 'string', 'max:120']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `fee_net`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `vat_rate`: `['nullable', 'numeric', 'between:0,100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\FarrierLogResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `performed_on`: `$this->performed_on->toDateString()`
  - `service_type`: `$this->service_type->value`
  - `interval_weeks`: `$this->interval_weeks`
  - `next_due_date`: `$this->next_due_date->toDateString()`
  - `farrier_name`: `$this->farrier_name`
  - `notes`: `$this->notes`
  - `fee_net`: `(string) $this->fee_net`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/farrier/schedule`

- **Route Name**: `equine.farrier.schedule`
- **Action**: `Modules\EquineVertical\Http\Controllers\FarrierController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->farrierSchedule(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/medication-lots`

- **Route Name**: `equine.medication-lots.index`
- **Action**: `Modules\EquineVertical\Http\Controllers\MedicationController@lots`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\LotResource`
  - `id`: `$this->id`
  - `location_type`: `$this->location_type->value`
  - `location_label`: `$this->location_label`
  - `product_name`: `$this->product_name`
  - `substance_code`: `$this->substance_code`
  - `lot_code`: `$this->lot_code`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `ml_total`: `(string) $this->ml_total`
  - `ml_remaining`: `(string) $this->ml_remaining`
  - `unit_cost_per_ml`: `(string) $this->unit_cost_per_ml`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/medication-lots`

- **Route Name**: `equine.medication-lots.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\MedicationController@storeLot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\StoreLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `location_type`: `['required', Rule::enum(LotLocation::class)]`
    - `location_label`: `['nullable', 'string', 'max:120']`
    - `product_name`: `['required', 'string', 'max:160']`
    - `substance_code`: `['required', 'string', 'max:60']`
    - `lot_code`: `['required', 'string', 'max:60']`
    - `expires_on`: `['nullable', 'date']`
    - `ml_total`: `['required', 'numeric', 'gt:0', 'max:1000000', 'decimal:0,3']`
    - `unit_cost_per_ml`: `['nullable', 'numeric', 'min:0', 'max:100000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\LotResource`
  - `id`: `$this->id`
  - `location_type`: `$this->location_type->value`
  - `location_label`: `$this->location_label`
  - `product_name`: `$this->product_name`
  - `substance_code`: `$this->substance_code`
  - `lot_code`: `$this->lot_code`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `ml_total`: `(string) $this->ml_total`
  - `ml_remaining`: `(string) $this->ml_remaining`
  - `unit_cost_per_ml`: `(string) $this->unit_cost_per_ml`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/medications`

- **Route Name**: `equine.medications.index`
- **Action**: `Modules\EquineVertical\Http\Controllers\MedicationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/medications`

- **Route Name**: `equine.medications.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\MedicationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\AdministerMedicationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['required', 'uuid', $this->inTenant('equine_patient_dossiers')]`
    - `visit_id`: `['nullable', 'uuid', $this->inTenant('equine_clinical_visits')]`
    - `substance_code`: `['required', 'string', 'max:60']`
    - `route`: `['required', Rule::enum(AdministrationRoute::class)]`
    - `dose_ml`: `['required', 'numeric', 'gt:0', 'max:100000', 'decimal:0,3']`
    - `lot_id`: `['nullable', 'uuid', $this->inTenant('equine_medication_lots')]`
    - `administered_at`: `['nullable', 'date']`
    - `prescription_note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\MedicationResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `visit_id`: `$this->visit_id`
  - `substance_code`: `$this->substance_code`
  - `route`: `$this->route->value`
  - `dose_ml`: `(string) $this->dose_ml`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `administered_at`: `$this->administered_at->toIso8601String()`
  - `detection_time_hours`: `$this->detection_time_hours`
  - `withdrawal_time_hours`: `$this->withdrawal_time_hours`
  - `fei_antidoping_clearance_at`: `$this->fei_antidoping_clearance_at?->toIso8601String()`
  - `food_chain_status`: `$this->food_chain_status->value`
  - `meat_withdrawal_until`: `$this->meat_withdrawal_until?->toDateString()`
  - `passport_endorsed`: `$this->passport_endorsed`
  - `rev_channel`: `$this->rev_channel->value`
  - `rev_status`: `$this->rev_status->value`
  - `rev_protocol_number`: `$this->rev_protocol_number`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/equine/medications/preview`

- **Route Name**: `equine.medications.preview`
- **Action**: `Modules\EquineVertical\Http\Controllers\MedicationController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\MedicationPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['required', 'uuid', $this->inTenant('equine_patient_dossiers')]`
    - `substance_code`: `['required', 'string', 'max:60']`
    - `route`: `['required', Rule::enum(AdministrationRoute::class)]`
    - `dose_ml`: `['nullable', 'numeric', 'gt:0', 'max:100000']`
    - `administered_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->preview($data['dossier_id'], $data['substance_code'], $data['route'], (string) ($data['administered_at'] ?? now()->toIso8601String())), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/ppe/{id}`

- **Route Name**: `equine.ppe.show`
- **Action**: `Modules\EquineVertical\Http\Controllers\ClinicalController@showPpe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\PpeResource`
  - `__raw__`: `['id' => $this->id, 'visit_id' => $this->visit_id, 'dossier_id' => $this->dossier_id, 'status' => $this->status->value, 'stages_completed' => array_values(array_diff(PpeStage::values(), app(PpeProtocol::class)->incompleteStages($stages))), 'buyer_name' => $this->buyer_name, 'buyer_contact_id' => $this->buyer_contact_id, 'insurance_notes' => $this->insurance_notes, 'suitability' => $this->suitability?->value, 'final_assessment' => $this->final_assessment, 'signed_by' => $this->signed_by, 'signed_at' => $this->signed_at?->toIso8601String(), 'report_hash' => $this->report_hash] + $stages`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/ppe/{id}/complete`

- **Route Name**: `equine.ppe.complete`
- **Action**: `Modules\EquineVertical\Http\Controllers\ClinicalController@completePpe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\CompletePpeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `suitability`: `['required', Rule::enum(PpeSuitability::class)]`
    - `final_assessment`: `['required', 'string', 'max:10000']`
    - `signed_by`: `['required', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\PpeResource`
  - `__raw__`: `['id' => $this->id, 'visit_id' => $this->visit_id, 'dossier_id' => $this->dossier_id, 'status' => $this->status->value, 'stages_completed' => array_values(array_diff(PpeStage::values(), app(PpeProtocol::class)->incompleteStages($stages))), 'buyer_name' => $this->buyer_name, 'buyer_contact_id' => $this->buyer_contact_id, 'insurance_notes' => $this->insurance_notes, 'suitability' => $this->suitability?->value, 'final_assessment' => $this->final_assessment, 'signed_by' => $this->signed_by, 'signed_at' => $this->signed_at?->toIso8601String(), 'report_hash' => $this->report_hash] + $stages`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/ppe/{id}/report`

- **Route Name**: `equine.ppe.report`
- **Action**: `Modules\EquineVertical\Http\Controllers\ClinicalController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->report($ppe), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/reproduction/cycles`

- **Route Name**: `equine.cycles.index`
- **Action**: `Modules\EquineVertical\Http\Controllers\ReproductionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `mare_dossier_id`: `$this->mare_dossier_id`
  - `mare_name`: `$this->relationLoaded('mare') ? $this->mare?->name : null`
  - `stallion_dossier_id`: `$this->stallion_dossier_id`
  - `stallion_name`: `$this->stallion_name`
  - `stallion_ueln`: `$this->stallion_ueln`
  - `contract_type`: `$this->contract_type->value`
  - `season_year`: `$this->season_year`
  - `contract_fee_net`: `(string) $this->contract_fee_net`
  - `lfg_status`: `$this->lfg_status->value`
  - `lfg_deadline_at`: `$this->lfg_deadline_at?->toIso8601String()`
  - `insemination_at`: `$this->insemination_at?->toIso8601String()`
  - `ai_type`: `$this->ai_type?->value`
  - `pregnancy_checks`: `$this->pregnancy_checks ?? []`
  - `foaled_at`: `$this->foaled_at?->toIso8601String()`
  - `live_foal`: `$this->live_foal`
  - `alive_at_48h`: `$this->alive_at_48h`
  - `exams`: `$this->whenLoaded('exams', fn(): array => $this->exams->sortBy('examined_on')->values()->map(static fn(FollicularExam $exam): array => ['id' => $exam->id, 'examined_on' => $exam->examined_on->toDateString(), 'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm, 'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm, 'uterine_edema_grade' => $exam->uterine_edema_grade, 'ovulation_induction_drug' => $exam->ovulation_induction_drug, 'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(), 'inseminated' => $exam->inseminated, 'ai_type' => $exam->ai_type?->value, 'straw_id' => $exam->straw_id, 'notes' => $exam->notes])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/reproduction/cycles`

- **Route Name**: `equine.cycles.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\ReproductionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\CreateCycleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mare_dossier_id`: `['required', 'uuid', $this->inTenant('equine_patient_dossiers')]`
    - `stallion_dossier_id`: `['nullable', 'uuid', $this->inTenant('equine_patient_dossiers')]`
    - `stallion_name`: `['nullable', 'string', 'max:120']`
    - `stallion_ueln`: `['nullable', 'string', 'size:15', 'regex:' . config('equine_vertical.identifiers.ueln_pattern')]`
    - `contract_type`: `['required', Rule::enum(BreedingContractType::class)]`
    - `season_year`: `['required', 'integer', 'between:2000,2100']`
    - `contract_fee_net`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `vat_rate`: `['nullable', 'numeric', 'between:0,100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `mare_dossier_id`: `$this->mare_dossier_id`
  - `mare_name`: `$this->relationLoaded('mare') ? $this->mare?->name : null`
  - `stallion_dossier_id`: `$this->stallion_dossier_id`
  - `stallion_name`: `$this->stallion_name`
  - `stallion_ueln`: `$this->stallion_ueln`
  - `contract_type`: `$this->contract_type->value`
  - `season_year`: `$this->season_year`
  - `contract_fee_net`: `(string) $this->contract_fee_net`
  - `lfg_status`: `$this->lfg_status->value`
  - `lfg_deadline_at`: `$this->lfg_deadline_at?->toIso8601String()`
  - `insemination_at`: `$this->insemination_at?->toIso8601String()`
  - `ai_type`: `$this->ai_type?->value`
  - `pregnancy_checks`: `$this->pregnancy_checks ?? []`
  - `foaled_at`: `$this->foaled_at?->toIso8601String()`
  - `live_foal`: `$this->live_foal`
  - `alive_at_48h`: `$this->alive_at_48h`
  - `exams`: `$this->whenLoaded('exams', fn(): array => $this->exams->sortBy('examined_on')->values()->map(static fn(FollicularExam $exam): array => ['id' => $exam->id, 'examined_on' => $exam->examined_on->toDateString(), 'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm, 'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm, 'uterine_edema_grade' => $exam->uterine_edema_grade, 'ovulation_induction_drug' => $exam->ovulation_induction_drug, 'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(), 'inseminated' => $exam->inseminated, 'ai_type' => $exam->ai_type?->value, 'straw_id' => $exam->straw_id, 'notes' => $exam->notes])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['mare', 'exams']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/reproduction/cycles/{id}`

- **Route Name**: `equine.cycles.show`
- **Action**: `Modules\EquineVertical\Http\Controllers\ReproductionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `mare_dossier_id`: `$this->mare_dossier_id`
  - `mare_name`: `$this->relationLoaded('mare') ? $this->mare?->name : null`
  - `stallion_dossier_id`: `$this->stallion_dossier_id`
  - `stallion_name`: `$this->stallion_name`
  - `stallion_ueln`: `$this->stallion_ueln`
  - `contract_type`: `$this->contract_type->value`
  - `season_year`: `$this->season_year`
  - `contract_fee_net`: `(string) $this->contract_fee_net`
  - `lfg_status`: `$this->lfg_status->value`
  - `lfg_deadline_at`: `$this->lfg_deadline_at?->toIso8601String()`
  - `insemination_at`: `$this->insemination_at?->toIso8601String()`
  - `ai_type`: `$this->ai_type?->value`
  - `pregnancy_checks`: `$this->pregnancy_checks ?? []`
  - `foaled_at`: `$this->foaled_at?->toIso8601String()`
  - `live_foal`: `$this->live_foal`
  - `alive_at_48h`: `$this->alive_at_48h`
  - `exams`: `$this->whenLoaded('exams', fn(): array => $this->exams->sortBy('examined_on')->values()->map(static fn(FollicularExam $exam): array => ['id' => $exam->id, 'examined_on' => $exam->examined_on->toDateString(), 'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm, 'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm, 'uterine_edema_grade' => $exam->uterine_edema_grade, 'ovulation_induction_drug' => $exam->ovulation_induction_drug, 'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(), 'inseminated' => $exam->inseminated, 'ai_type' => $exam->ai_type?->value, 'straw_id' => $exam->straw_id, 'notes' => $exam->notes])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/reproduction/cycles/{id}/exams`

- **Route Name**: `equine.cycles.exam`
- **Action**: `Modules\EquineVertical\Http\Controllers\ReproductionController@exam`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\RecordExamRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `examined_on`: `['required', 'date']`
    - `left_ovary_follicle_mm`: `['nullable', 'numeric', 'between:0,120']`
    - `right_ovary_follicle_mm`: `['nullable', 'numeric', 'between:0,120']`
    - `uterine_edema_grade`: `['nullable', 'integer', 'between:0,' . config('equine_vertical.reproduction.uterine_edema_max')]`
    - `ovulation_induction_drug`: `['nullable', 'string', 'max:80']`
    - `ovulation_induction_at`: `['nullable', 'date']`
    - `inseminated`: `['nullable', 'boolean']`
    - `ai_type`: `['nullable', 'required_if:inseminated,true', Rule::enum(AiType::class)]`
    - `straw_id`: `['nullable', 'uuid', $this->inTenant('equine_cryo_straws')]`
    - `insemination_at`: `['nullable', 'date']`
    - `pregnancy_check`: `['nullable', 'array']`
    - `pregnancy_check.day`: `['required_with:pregnancy_check', 'integer', 'in:' . implode(',', (array) config('equine_vertical.reproduction.pregnancy_check_days'))]`
    - `pregnancy_check.positive`: `['nullable', 'boolean']`
    - `pregnancy_check.twins`: `['nullable', 'boolean']`
    - `pregnancy_check.twin_reduction`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `mare_dossier_id`: `$this->mare_dossier_id`
  - `mare_name`: `$this->relationLoaded('mare') ? $this->mare?->name : null`
  - `stallion_dossier_id`: `$this->stallion_dossier_id`
  - `stallion_name`: `$this->stallion_name`
  - `stallion_ueln`: `$this->stallion_ueln`
  - `contract_type`: `$this->contract_type->value`
  - `season_year`: `$this->season_year`
  - `contract_fee_net`: `(string) $this->contract_fee_net`
  - `lfg_status`: `$this->lfg_status->value`
  - `lfg_deadline_at`: `$this->lfg_deadline_at?->toIso8601String()`
  - `insemination_at`: `$this->insemination_at?->toIso8601String()`
  - `ai_type`: `$this->ai_type?->value`
  - `pregnancy_checks`: `$this->pregnancy_checks ?? []`
  - `foaled_at`: `$this->foaled_at?->toIso8601String()`
  - `live_foal`: `$this->live_foal`
  - `alive_at_48h`: `$this->alive_at_48h`
  - `exams`: `$this->whenLoaded('exams', fn(): array => $this->exams->sortBy('examined_on')->values()->map(static fn(FollicularExam $exam): array => ['id' => $exam->id, 'examined_on' => $exam->examined_on->toDateString(), 'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm, 'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm, 'uterine_edema_grade' => $exam->uterine_edema_grade, 'ovulation_induction_drug' => $exam->ovulation_induction_drug, 'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(), 'inseminated' => $exam->inseminated, 'ai_type' => $exam->ai_type?->value, 'straw_id' => $exam->straw_id, 'notes' => $exam->notes])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'mare'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/reproduction/cycles/{id}/foaling`

- **Route Name**: `equine.cycles.foaling`
- **Action**: `Modules\EquineVertical\Http\Controllers\ReproductionController@foaling`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\FoalingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `foaled_at`: `['required', 'date']`
    - `live_foal`: `['required', 'boolean']`
    - `alive_at_48h`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `mare_dossier_id`: `$this->mare_dossier_id`
  - `mare_name`: `$this->relationLoaded('mare') ? $this->mare?->name : null`
  - `stallion_dossier_id`: `$this->stallion_dossier_id`
  - `stallion_name`: `$this->stallion_name`
  - `stallion_ueln`: `$this->stallion_ueln`
  - `contract_type`: `$this->contract_type->value`
  - `season_year`: `$this->season_year`
  - `contract_fee_net`: `(string) $this->contract_fee_net`
  - `lfg_status`: `$this->lfg_status->value`
  - `lfg_deadline_at`: `$this->lfg_deadline_at?->toIso8601String()`
  - `insemination_at`: `$this->insemination_at?->toIso8601String()`
  - `ai_type`: `$this->ai_type?->value`
  - `pregnancy_checks`: `$this->pregnancy_checks ?? []`
  - `foaled_at`: `$this->foaled_at?->toIso8601String()`
  - `live_foal`: `$this->live_foal`
  - `alive_at_48h`: `$this->alive_at_48h`
  - `exams`: `$this->whenLoaded('exams', fn(): array => $this->exams->sortBy('examined_on')->values()->map(static fn(FollicularExam $exam): array => ['id' => $exam->id, 'examined_on' => $exam->examined_on->toDateString(), 'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm, 'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm, 'uterine_edema_grade' => $exam->uterine_edema_grade, 'ovulation_induction_drug' => $exam->ovulation_induction_drug, 'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(), 'inseminated' => $exam->inseminated, 'ai_type' => $exam->ai_type?->value, 'straw_id' => $exam->straw_id, 'notes' => $exam->notes])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['mare', 'exams']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/stable/boxes`

- **Route Name**: `equine.stable.boxes.index`
- **Action**: `Modules\EquineVertical\Http\Controllers\StableController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->boxes(), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/stable/boxes`

- **Route Name**: `equine.stable.boxes.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\StableController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\SaveBoxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `box_code`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'string', 'max:40']`
    - `zone`: `[$required, Rule::enum(BoxZone::class)]`
    - `status`: `['sometimes', Rule::enum(BoxStatus::class)]`
    - `capacity_note`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\BoxResource`
  - `id`: `$this->id`
  - `box_code`: `$this->box_code`
  - `zone`: `$this->zone->value`
  - `status`: `$this->status->value`
  - `capacity_note`: `$this->capacity_note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/equine/stable/boxes/{id}`

- **Route Name**: `equine.stable.boxes.update`
- **Action**: `Modules\EquineVertical\Http\Controllers\StableController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\SaveBoxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `box_code`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'string', 'max:40']`
    - `zone`: `[$required, Rule::enum(BoxZone::class)]`
    - `status`: `['sometimes', Rule::enum(BoxStatus::class)]`
    - `capacity_note`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\BoxResource`
  - `id`: `$this->id`
  - `box_code`: `$this->box_code`
  - `zone`: `$this->zone->value`
  - `status`: `$this->status->value`
  - `capacity_note`: `$this->capacity_note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/stable/boxes/{id}/assign`

- **Route Name**: `equine.stable.boxes.assign`
- **Action**: `Modules\EquineVertical\Http\Controllers\StableController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\AssignBoxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['present', 'nullable', 'uuid', $this->inTenant('equine_patient_dossiers')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\BoxResource`
  - `id`: `$this->id`
  - `box_code`: `$this->box_code`
  - `zone`: `$this->zone->value`
  - `status`: `$this->status->value`
  - `capacity_note`: `$this->capacity_note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/stable/diary`

- **Route Name**: `equine.stable.diary.index`
- **Action**: `Modules\EquineVertical\Http\Controllers\StableController@diary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\DiaryResource`
  - `id`: `$this->id`
  - `box_id`: `$this->box_id`
  - `dossier_id`: `$this->dossier_id`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `entry`: `$this->entry`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/stable/diary`

- **Route Name**: `equine.stable.diary.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\StableController@addDiary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\DiaryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `box_id`: `['required', 'uuid', $this->inTenant('equine_stable_boxes')]`
    - `dossier_id`: `['nullable', 'uuid', $this->inTenant('equine_patient_dossiers')]`
    - `entry_date`: `['required', 'date']`
    - `entry`: `['required', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\DiaryResource`
  - `id`: `$this->id`
  - `box_id`: `$this->box_id`
  - `dossier_id`: `$this->dossier_id`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `entry`: `$this->entry`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/stable/feeding-sheet`

- **Route Name**: `equine.stable.feeding-sheet`
- **Action**: `Modules\EquineVertical\Http\Controllers\StableController@feedingSheet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->feedingSheet(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/substances`

- **Route Name**: `equine.substances.index`
- **Action**: `Modules\EquineVertical\Http\Controllers\MedicationController@substances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($catalog->substances(request()->query('category') === null ? null : (string) request()->query('category')), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/syndicate/expenses`

- **Route Name**: `equine.syndicate.expenses.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\BillingController@addExpense`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\ExpenseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['required', 'uuid', $this->inTenant('equine_patient_dossiers')]`
    - `source`: `['required', Rule::enum(ExpenseSource::class)]`
    - `description`: `['required', 'string', 'max:255']`
    - `expense_date`: `['required', 'date']`
    - `amount_net`: `['required', 'numeric', 'gt:0', 'max:9999999']`
    - `vat_rate`: `['nullable', 'numeric', 'between:0,100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\ExpenseResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `source`: `$this->source->value`
  - `description`: `$this->description`
  - `expense_date`: `$this->expense_date->toDateString()`
  - `amount_net`: `(string) $this->amount_net`
  - `vat_rate`: `(string) $this->vat_rate`
  - `billed`: `$this->billed_at !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/equine/syndicate/invoices`

- **Route Name**: `equine.syndicate.invoices.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\BillingController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\GenerateInvoicesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['required', 'uuid', $this->inTenant('equine_patient_dossiers')]`
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($handler->generate(new GenerateSyndicateSplitInvoicesForHorseCommand($data['dossier_id'], $data['from'], $data['to'], $this->userId())), $this->message('invoices_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/syndicate/preview`

- **Route Name**: `equine.syndicate.preview`
- **Action**: `Modules\EquineVertical\Http\Controllers\BillingController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\SyndicatePreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['required', 'uuid', $this->inTenant('equine_patient_dossiers')]`
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($queries->preview($data['dossier_id'], $data['from'], $data['to']), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/visits`

- **Route Name**: `equine.visits.index`
- **Action**: `Modules\EquineVertical\Http\Controllers\ClinicalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/visits`

- **Route Name**: `equine.visits.store`
- **Action**: `Modules\EquineVertical\Http\Controllers\ClinicalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\RecordVisitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['dossier_id' => ['required', 'uuid', $this->inTenant('equine_patient_dossiers')], 'visit_type' => ['required', Rule::enum(VisitType::class)], 'visited_at' => ['required', 'date'], 'veterinarian_name' => ['nullable', 'string', 'max:120'], 'clinical_notes' => ['nullable', 'string', 'max:10000'], 'hospitalization_status' => ['nullable', Rule::enum(HospitalizationStatus::class)], 'admitted_at' => ['nullable', 'date'], 'discharged_at' => ['nullable', 'date'], 'discharge_summary' => ['nullable', 'string', 'max:10000'], 'fee_net' => ['nullable', 'numeric', 'min:0', 'max:9999999'], 'vat_rate' => ['nullable', 'numeric', 'between:0,100']] + $this->lamenessRules();`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `visit_type`: `$this->visit_type->value`
  - `visited_at`: `$this->visited_at->toIso8601String()`
  - `veterinarian_name`: `$this->veterinarian_name`
  - `clinical_notes`: `$this->clinical_notes`
  - `lameness`: `$this->lameness`
  - `hospitalization_status`: `$this->hospitalization_status->value`
  - `admitted_at`: `$this->admitted_at?->toIso8601String()`
  - `discharged_at`: `$this->discharged_at?->toIso8601String()`
  - `discharge_summary`: `$this->discharge_summary`
  - `fee_net`: `(string) $this->fee_net`
  - `vat_rate`: `(string) $this->vat_rate`
  - `ppe_exam_id`: `$this->relationLoaded('ppe') ? $this->ppe?->id : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/equine/visits/{id}`

- **Route Name**: `equine.visits.show`
- **Action**: `Modules\EquineVertical\Http\Controllers\ClinicalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `visit_type`: `$this->visit_type->value`
  - `visited_at`: `$this->visited_at->toIso8601String()`
  - `veterinarian_name`: `$this->veterinarian_name`
  - `clinical_notes`: `$this->clinical_notes`
  - `lameness`: `$this->lameness`
  - `hospitalization_status`: `$this->hospitalization_status->value`
  - `admitted_at`: `$this->admitted_at?->toIso8601String()`
  - `discharged_at`: `$this->discharged_at?->toIso8601String()`
  - `discharge_summary`: `$this->discharge_summary`
  - `fee_net`: `(string) $this->fee_net`
  - `vat_rate`: `(string) $this->vat_rate`
  - `ppe_exam_id`: `$this->relationLoaded('ppe') ? $this->ppe?->id : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/equine/visits/{id}/ppe`

- **Route Name**: `equine.ppe.save`
- **Action**: `Modules\EquineVertical\Http\Controllers\ClinicalController@savePpe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EquineVertical\Http\Requests\SavePpeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `buyer_name`: `['nullable', 'string', 'max:160']`
    - `buyer_contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `insurance_notes`: `['nullable', 'string', 'max:5000']`
    - `stage_1_rest`: `['nullable', 'array']`
    - `stage_2_movement`: `['nullable', 'array']`
    - `stage_3_flexion`: `['nullable', 'array']`
    - `stage_3_flexion.tests`: `['nullable', 'array', 'max:40']`
    - `stage_3_flexion.tests.*.limb`: `['required', 'in:LF,RF,LH,RH']`
    - `stage_3_flexion.tests.*.test`: `['required', 'string', 'max:40']`
    - `stage_3_flexion.tests.*.baseline_aaep`: `['required', 'integer', 'between:0,5']`
    - `stage_3_flexion.tests.*.post_flexion_aaep`: `['required', 'integer', 'between:0,5']`
    - `stage_4_exercise`: `['nullable', 'array']`
    - `stage_4_exercise.mode`: `['nullable', 'in:LUNGE,RIDDEN']`
    - `stage_4_exercise.respiratory_noise`: `['nullable', 'boolean']`
    - `stage_4_exercise.recovery_heart_rate_bpm`: `['nullable', 'integer', 'between:10,300']`
    - `stage_5_radiography`: `['nullable', 'array']`
    - `stage_5_radiography.projections`: `['nullable', 'array', 'max:60']`
    - `stage_5_radiography.projections.*.code`: `['required', 'string', 'max:60']`
    - `stage_5_radiography.projections.*.done`: `['required', 'boolean']`
    - `stage_5_radiography.projections.*.finding`: `['nullable', 'string', 'max:2000']`
    - `stage_5_radiography.endoscopy`: `['nullable', 'array']`
    - `stage_5_radiography.endoscopy.laryngeal_grade`: `['nullable', 'in:I,II,III,IV']`
    - `stage_5_radiography.endoscopy.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EquineVertical\Http\Resources\PpeResource`
  - `__raw__`: `['id' => $this->id, 'visit_id' => $this->visit_id, 'dossier_id' => $this->dossier_id, 'status' => $this->status->value, 'stages_completed' => array_values(array_diff(PpeStage::values(), app(PpeProtocol::class)->incompleteStages($stages))), 'buyer_name' => $this->buyer_name, 'buyer_contact_id' => $this->buyer_contact_id, 'insurance_notes' => $this->insurance_notes, 'suitability' => $this->suitability?->value, 'final_assessment' => $this->final_assessment, 'signed_by' => $this->signed_by, 'signed_at' => $this->signed_at?->toIso8601String(), 'report_hash' => $this->report_hash] + $stages`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/equine/dictionary`

- **Route Name**: `equine.dictionary`
- **Action**: `Modules\EquineVertical\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:equine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $catalog->catalogs()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

