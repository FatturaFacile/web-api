# Modulo: VAN SALES AND FIELD FORCE

Totale endpoint: **27**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/van-selling/config` | `api.v1.van-selling.config` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanSellingConfigController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/customers/{contactId}/field-dossier` | `api.v1.van-selling.customers.field-dossier` | `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@customerDossier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/customers/{contactId}/unblock-credit` | `api.v1.van-selling.customers.unblock-credit` | `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@unblockCredit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/gs1-parse` | `api.v1.van-selling.gs1-parse` | `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@parseGs1` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/load-manifests` | `api.v1.van-selling.load-manifests.index` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanLoadManifestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/load-manifests` | `api.v1.van-selling.load-manifests.store` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanLoadManifestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/load-manifests/replenishment-suggestions` | `api.v1.van-selling.load-manifests.replenishment-suggestions` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanLoadManifestController@replenishmentSuggestions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/load-manifests/{id}` | `api.v1.van-selling.load-manifests.show` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanLoadManifestController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/load-manifests/{id}/issue-global-ddt` | `api.v1.van-selling.load-manifests.issue-global-ddt` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanLoadManifestController@issueGlobalDdt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/offline-sync` | `api.v1.van-selling.offline-sync` | `Modules\VanSalesAndFieldForce\Http\Controllers\InFieldVisitAndSyncController@offlineSync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/route-plans` | `api.v1.van-selling.route-plans.index` | `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/route-plans` | `api.v1.van-selling.route-plans.store` | `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/route-plans/{id}` | `api.v1.van-selling.route-plans.show` | `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/settlements` | `api.v1.van-selling.settlements.index` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanEndOfDaySettlementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/settlements` | `api.v1.van-selling.settlements.store` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanEndOfDaySettlementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/settlements/preview` | `api.v1.van-selling.settlements.preview` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanEndOfDaySettlementController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/settlements/{id}` | `api.v1.van-selling.settlements.show` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanEndOfDaySettlementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/vans` | `api.v1.van-selling.vans.index` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/vans` | `api.v1.van-selling.vans.store` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/vans/{id}` | `api.v1.van-selling.vans.show` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `PUT` | `/api/v1/van-selling/vans/{id}` | `api.v1.van-selling.vans.update` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/vans/{id}/reserve-sectional-batch` | `api.v1.van-selling.vans.reserve-sectional-batch` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@reserveSectionalBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/vans/{id}/temperature` | `api.v1.van-selling.vans.temperature` | `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@recordTemperature` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/visits` | `api.v1.van-selling.visits.index` | `Modules\VanSalesAndFieldForce\Http\Controllers\InFieldVisitAndSyncController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `POST` | `/api/v1/van-selling/visits` | `api.v1.van-selling.visits.store` | `Modules\VanSalesAndFieldForce\Http\Controllers\InFieldVisitAndSyncController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/visits/{id}` | `api.v1.van-selling.visits.show` | `Modules\VanSalesAndFieldForce\Http\Controllers\InFieldVisitAndSyncController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |
| `GET|HEAD` | `/api/v1/van-selling/visits/{id}/thermal-print` | `api.v1.van-selling.visits.thermal-print` | `Modules\VanSalesAndFieldForce\Http\Controllers\InFieldVisitAndSyncController@thermalPrint` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/van-selling/config`

- **Route Name**: `api.v1.van-selling.config`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanSellingConfigController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['ui_copy' => is_array($uiCopy) ? $uiCopy : [], 'regulatory' => is_array($regulatory) ? $regulatory : [], 'van_statuses' => $this->mapEnumOptions(VanWarehouseStatus::values(), is_array($statuses) ? $statuses : []), 'manifest_statuses' => $this->mapEnumOptions(LoadManifestStatus::values(), is_array($statuses) ? $statuses : []), 'visit_modes' => $this->mapEnumOptions(VisitMode::values(), is_array($statuses) ? $statuses : []), 'visit_outcomes' => $this->mapEnumOptions(VisitOutcomeStatus::values(), is_array($statuses) ? $statuses : [])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VanWarehouse::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/customers/{contactId}/field-dossier`

- **Route Name**: `api.v1.van-selling.customers.field-dossier`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@customerDossier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `contactId`
- **Query/Input Estratti**:
  - `proposed_amount` (default: `0`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->dossierHandler->handle(new GetCustomerFastReorderAndCreditQuery($this->tenantId(), $contactId, $proposedAmount))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VanWarehouse::class`
- **Service / Action Calls**: `$this->dossierHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/customers/{contactId}/unblock-credit`

- **Route Name**: `api.v1.van-selling.customers.unblock-credit`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@unblockCredit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `contactId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\UnblockCustomerCreditRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid']`
    - `amount`: `['required', 'numeric', 'gt:0']`
    - `payment_method`: `['required', Rule::in(CollectionMethod::values())]`
    - `reference`: `['nullable', 'string', 'max:80']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', VanWarehouse::class`
- **Service / Action Calls**: `$this->unblockHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/gs1-parse`

- **Route Name**: `api.v1.van-selling.gs1-parse`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@parseGs1`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\Gs1ParseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `barcode`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $result->toArray()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VanWarehouse::class`
- **Service / Action Calls**: `$this->gs1Parser->parse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/load-manifests`

- **Route Name**: `api.v1.van-selling.load-manifests.index`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanLoadManifestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `van_warehouse_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanLoadManifestResource`
  - `id`: `(string) $this->id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_name`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->name)`
  - `manifest_number`: `$this->manifest_number`
  - `load_date`: `$this->load_date->toDateString()`
  - `weekday_iso`: `$this->weekday_iso`
  - `route_code`: `$this->route_code`
  - `depot_warehouse_id`: `$this->depot_warehouse_id`
  - `global_ddt_id`: `$this->global_ddt_id`
  - `global_ddt_number`: `$this->global_ddt_number`
  - `global_ddt_causal`: `$this->global_ddt_causal`
  - `regulatory_reference`: `$this->regulatory_reference`
  - `self_addressed_company_name`: `$this->self_addressed_company_name`
  - `departure_temp_celsius`: `$this->departure_temp_celsius`
  - `cold_chain_compliant`: `$this->cold_chain_compliant`
  - `status`: `$this->status->value`
  - `lines`: `$this->lines ?? []`
  - `replenishment_suggestions`: `$this->replenishment_suggestions ?? []`
  - `empties_loaded`: `$this->empties_loaded ?? []`
  - `total_packages`: `$this->total_packages`
  - `total_gross_weight_kg`: `$this->total_gross_weight_kg`
  - `total_net_value`: `$this->total_net_value`
  - `currency`: `$this->currency`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VanLoadManifest::class`
- **Eager Loading (`with`/`load`)**: `'vanWarehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/load-manifests`

- **Route Name**: `api.v1.van-selling.load-manifests.store`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanLoadManifestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\VanLoadManifestStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `van_warehouse_id`: `['required', 'uuid']`
    - `load_date`: `['nullable', 'date']`
    - `route_code`: `['nullable', 'string', 'max:40']`
    - `depot_warehouse_id`: `['nullable', 'uuid']`
    - `global_ddt_causal`: `['nullable', 'string', 'max:80']`
    - `departure_temp_celsius`: `['nullable', 'numeric', 'min:-40', 'max:40']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:1000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.lot_number`: `['nullable', 'string', 'max:80']`
    - `lines.*.expiry_date`: `['nullable', 'date']`
    - `lines.*.is_variable_weight`: `['nullable', 'boolean']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.packages_count`: `['nullable', 'integer', 'min:1']`
    - `lines.*.gross_weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `empties_loaded`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanLoadManifestResource`
  - `id`: `(string) $this->id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_name`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->name)`
  - `manifest_number`: `$this->manifest_number`
  - `load_date`: `$this->load_date->toDateString()`
  - `weekday_iso`: `$this->weekday_iso`
  - `route_code`: `$this->route_code`
  - `depot_warehouse_id`: `$this->depot_warehouse_id`
  - `global_ddt_id`: `$this->global_ddt_id`
  - `global_ddt_number`: `$this->global_ddt_number`
  - `global_ddt_causal`: `$this->global_ddt_causal`
  - `regulatory_reference`: `$this->regulatory_reference`
  - `self_addressed_company_name`: `$this->self_addressed_company_name`
  - `departure_temp_celsius`: `$this->departure_temp_celsius`
  - `cold_chain_compliant`: `$this->cold_chain_compliant`
  - `status`: `$this->status->value`
  - `lines`: `$this->lines ?? []`
  - `replenishment_suggestions`: `$this->replenishment_suggestions ?? []`
  - `empties_loaded`: `$this->empties_loaded ?? []`
  - `total_packages`: `$this->total_packages`
  - `total_gross_weight_kg`: `$this->total_gross_weight_kg`
  - `total_net_value`: `$this->total_net_value`
  - `currency`: `$this->currency`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', VanLoadManifest::class`
- **Eager Loading (`with`/`load`)**: `'vanWarehouse'`
- **Service / Action Calls**: `$this->manifestService->createManifest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/load-manifests/replenishment-suggestions`

- **Route Name**: `api.v1.van-selling.load-manifests.replenishment-suggestions`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanLoadManifestController@replenishmentSuggestions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `van_warehouse_id` (default: `''`)
  - `weekday_iso` (default: `now(`)
  - `route_code`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $suggestions])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VanLoadManifest::class`
- **Service / Action Calls**: `$this->suggestionHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/load-manifests/{id}`

- **Route Name**: `api.v1.van-selling.load-manifests.show`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanLoadManifestController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanLoadManifestResource`
  - `id`: `(string) $this->id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_name`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->name)`
  - `manifest_number`: `$this->manifest_number`
  - `load_date`: `$this->load_date->toDateString()`
  - `weekday_iso`: `$this->weekday_iso`
  - `route_code`: `$this->route_code`
  - `depot_warehouse_id`: `$this->depot_warehouse_id`
  - `global_ddt_id`: `$this->global_ddt_id`
  - `global_ddt_number`: `$this->global_ddt_number`
  - `global_ddt_causal`: `$this->global_ddt_causal`
  - `regulatory_reference`: `$this->regulatory_reference`
  - `self_addressed_company_name`: `$this->self_addressed_company_name`
  - `departure_temp_celsius`: `$this->departure_temp_celsius`
  - `cold_chain_compliant`: `$this->cold_chain_compliant`
  - `status`: `$this->status->value`
  - `lines`: `$this->lines ?? []`
  - `replenishment_suggestions`: `$this->replenishment_suggestions ?? []`
  - `empties_loaded`: `$this->empties_loaded ?? []`
  - `total_packages`: `$this->total_packages`
  - `total_gross_weight_kg`: `$this->total_gross_weight_kg`
  - `total_net_value`: `$this->total_net_value`
  - `currency`: `$this->currency`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $manifest`
- **Eager Loading (`with`/`load`)**: `'vanWarehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/load-manifests/{id}/issue-global-ddt`

- **Route Name**: `api.v1.van-selling.load-manifests.issue-global-ddt`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanLoadManifestController@issueGlobalDdt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanLoadManifestResource`
  - `id`: `(string) $this->id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_name`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->name)`
  - `manifest_number`: `$this->manifest_number`
  - `load_date`: `$this->load_date->toDateString()`
  - `weekday_iso`: `$this->weekday_iso`
  - `route_code`: `$this->route_code`
  - `depot_warehouse_id`: `$this->depot_warehouse_id`
  - `global_ddt_id`: `$this->global_ddt_id`
  - `global_ddt_number`: `$this->global_ddt_number`
  - `global_ddt_causal`: `$this->global_ddt_causal`
  - `regulatory_reference`: `$this->regulatory_reference`
  - `self_addressed_company_name`: `$this->self_addressed_company_name`
  - `departure_temp_celsius`: `$this->departure_temp_celsius`
  - `cold_chain_compliant`: `$this->cold_chain_compliant`
  - `status`: `$this->status->value`
  - `lines`: `$this->lines ?? []`
  - `replenishment_suggestions`: `$this->replenishment_suggestions ?? []`
  - `empties_loaded`: `$this->empties_loaded ?? []`
  - `total_packages`: `$this->total_packages`
  - `total_gross_weight_kg`: `$this->total_gross_weight_kg`
  - `total_net_value`: `$this->total_net_value`
  - `currency`: `$this->currency`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $manifest`
- **Service / Action Calls**: `$this->issueDdtHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/offline-sync`

- **Route Name**: `api.v1.van-selling.offline-sync`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\InFieldVisitAndSyncController@offlineSync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\OfflineDeltaSyncRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `van_warehouse_id`: `['required', 'uuid']`
    - `client_sync_version`: `['nullable', 'integer', 'min:0']`
    - `visits`: `['nullable', 'array']`
    - `temperature_logs`: `['nullable', 'array']`
    - `temperature_logs.*.temp_celsius`: `['required_with:temperature_logs', 'numeric', 'min:-40', 'max:50']`
    - `temperature_logs.*.recorded_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', VanVisitOutcome::class`
- **Service / Action Calls**: `$this->syncHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/route-plans`

- **Route Name**: `api.v1.van-selling.route-plans.index`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `van_warehouse_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\FieldRoutePlanResource`
  - `id`: `(string) $this->id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_load_manifest_id`: `$this->van_load_manifest_id`
  - `route_code`: `$this->route_code`
  - `name`: `$this->name`
  - `plan_date`: `$this->plan_date->toDateString()`
  - `weekday_iso`: `$this->weekday_iso`
  - `is_recurring`: `$this->is_recurring`
  - `salesperson_user_id`: `$this->salesperson_user_id`
  - `salesperson_name`: `$this->salesperson_name`
  - `territory_zone`: `$this->territory_zone`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `stops`: `$this->stops ?? []`
  - `total_stops`: `$this->total_stops`
  - `completed_stops`: `$this->completed_stops`
  - `sync_version`: `$this->sync_version`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FieldRoutePlan::class`
- **Eager Loading (`with`/`load`)**: `'vanWarehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/route-plans`

- **Route Name**: `api.v1.van-selling.route-plans.store`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\FieldRoutePlanStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `van_warehouse_id`: `['required', 'uuid']`
    - `van_load_manifest_id`: `['nullable', 'uuid']`
    - `route_code`: `['required', 'string', 'max:40']`
    - `name`: `['required', 'string', 'max:160']`
    - `plan_date`: `['required', 'date']`
    - `is_recurring`: `['boolean']`
    - `salesperson_name`: `['nullable', 'string', 'max:140']`
    - `territory_zone`: `['nullable', 'string', 'max:100']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `stops`: `['required', 'array', 'min:1']`
    - `stops.*.sequence`: `['required', 'integer', 'min:1']`
    - `stops.*.contact_id`: `['required', 'uuid']`
    - `stops.*.customer_name`: `['nullable', 'string', 'max:160']`
    - `stops.*.address`: `['nullable', 'string', 'max:255']`
    - `stops.*.visit_mode`: `['nullable', 'string', 'max:30']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\FieldRoutePlanResource`
  - `id`: `(string) $this->id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_load_manifest_id`: `$this->van_load_manifest_id`
  - `route_code`: `$this->route_code`
  - `name`: `$this->name`
  - `plan_date`: `$this->plan_date->toDateString()`
  - `weekday_iso`: `$this->weekday_iso`
  - `is_recurring`: `$this->is_recurring`
  - `salesperson_user_id`: `$this->salesperson_user_id`
  - `salesperson_name`: `$this->salesperson_name`
  - `territory_zone`: `$this->territory_zone`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `stops`: `$this->stops ?? []`
  - `total_stops`: `$this->total_stops`
  - `completed_stops`: `$this->completed_stops`
  - `sync_version`: `$this->sync_version`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FieldRoutePlan::class`
- **Eager Loading (`with`/`load`)**: `'vanWarehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/route-plans/{id}`

- **Route Name**: `api.v1.van-selling.route-plans.show`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\FieldRouteAndCatalogController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\FieldRoutePlanResource`
  - `id`: `(string) $this->id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_load_manifest_id`: `$this->van_load_manifest_id`
  - `route_code`: `$this->route_code`
  - `name`: `$this->name`
  - `plan_date`: `$this->plan_date->toDateString()`
  - `weekday_iso`: `$this->weekday_iso`
  - `is_recurring`: `$this->is_recurring`
  - `salesperson_user_id`: `$this->salesperson_user_id`
  - `salesperson_name`: `$this->salesperson_name`
  - `territory_zone`: `$this->territory_zone`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `stops`: `$this->stops ?? []`
  - `total_stops`: `$this->total_stops`
  - `completed_stops`: `$this->completed_stops`
  - `sync_version`: `$this->sync_version`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $plan`
- **Eager Loading (`with`/`load`)**: `'vanWarehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/settlements`

- **Route Name**: `api.v1.van-selling.settlements.index`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanEndOfDaySettlementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `van_warehouse_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanEodSettlementResource`
  - `id`: `(string) $this->id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_load_manifest_id`: `$this->van_load_manifest_id`
  - `field_route_plan_id`: `$this->field_route_plan_id`
  - `settlement_number`: `$this->settlement_number`
  - `settlement_date`: `$this->settlement_date->toDateString()`
  - `status`: `$this->status->value`
  - `stock_reconciliation_lines`: `$this->stock_reconciliation_lines ?? []`
  - `total_loaded_qty`: `$this->total_loaded_qty`
  - `total_sold_qty`: `$this->total_sold_qty`
  - `total_returned_damaged_qty`: `$this->total_returned_damaged_qty`
  - `total_freebies_qty`: `$this->total_freebies_qty`
  - `total_remaining_qty`: `$this->total_remaining_qty`
  - `total_keep_onboard_qty`: `$this->total_keep_onboard_qty`
  - `total_unload_central_qty`: `$this->total_unload_central_qty`
  - `empties_reconciliation`: `$this->empties_reconciliation ?? []`
  - `cold_chain_summary`: `$this->cold_chain_summary ?? []`
  - `opening_cash_float`: `$this->opening_cash_float`
  - `collected_cash_amount`: `$this->collected_cash_amount`
  - `collected_pos_card_amount`: `$this->collected_pos_card_amount`
  - `collected_twint_amount`: `$this->collected_twint_amount`
  - `collected_cheque_amount`: `$this->collected_cheque_amount`
  - `collected_bank_transfer_amount`: `$this->collected_bank_transfer_amount`
  - `expected_cash_remittance`: `$this->expected_cash_remittance`
  - `counted_cash_remittance`: `$this->counted_cash_remittance`
  - `cash_discrepancy_amount`: `$this->cash_discrepancy_amount`
  - `total_remittance_amount`: `$this->total_remittance_amount`
  - `deposit_slip_number`: `$this->deposit_slip_number`
  - `treasury_deposited`: `$this->treasury_deposited`
  - `central_warehouse_unloaded`: `$this->central_warehouse_unloaded`
  - `currency`: `$this->currency`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VanEodSettlement::class`
- **Eager Loading (`with`/`load`)**: `'vanWarehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/settlements`

- **Route Name**: `api.v1.van-selling.settlements.store`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanEndOfDaySettlementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\VanEodSettlementStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `van_warehouse_id`: `['required', 'uuid']`
    - `van_load_manifest_id`: `['nullable', 'uuid']`
    - `field_route_plan_id`: `['nullable', 'uuid']`
    - `settlement_date`: `['nullable', 'date']`
    - `stock_reconciliation_lines`: `['nullable', 'array']`
    - `empties_reconciliation`: `['nullable', 'array']`
    - `opening_cash_float`: `['nullable', 'numeric', 'min:0']`
    - `collected_cash_amount`: `['nullable', 'numeric', 'min:0']`
    - `collected_pos_card_amount`: `['nullable', 'numeric', 'min:0']`
    - `collected_twint_amount`: `['nullable', 'numeric', 'min:0']`
    - `collected_cheque_amount`: `['nullable', 'numeric', 'min:0']`
    - `collected_bank_transfer_amount`: `['nullable', 'numeric', 'min:0']`
    - `counted_cash_remittance`: `['nullable', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanEodSettlementResource`
  - `id`: `(string) $this->id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_load_manifest_id`: `$this->van_load_manifest_id`
  - `field_route_plan_id`: `$this->field_route_plan_id`
  - `settlement_number`: `$this->settlement_number`
  - `settlement_date`: `$this->settlement_date->toDateString()`
  - `status`: `$this->status->value`
  - `stock_reconciliation_lines`: `$this->stock_reconciliation_lines ?? []`
  - `total_loaded_qty`: `$this->total_loaded_qty`
  - `total_sold_qty`: `$this->total_sold_qty`
  - `total_returned_damaged_qty`: `$this->total_returned_damaged_qty`
  - `total_freebies_qty`: `$this->total_freebies_qty`
  - `total_remaining_qty`: `$this->total_remaining_qty`
  - `total_keep_onboard_qty`: `$this->total_keep_onboard_qty`
  - `total_unload_central_qty`: `$this->total_unload_central_qty`
  - `empties_reconciliation`: `$this->empties_reconciliation ?? []`
  - `cold_chain_summary`: `$this->cold_chain_summary ?? []`
  - `opening_cash_float`: `$this->opening_cash_float`
  - `collected_cash_amount`: `$this->collected_cash_amount`
  - `collected_pos_card_amount`: `$this->collected_pos_card_amount`
  - `collected_twint_amount`: `$this->collected_twint_amount`
  - `collected_cheque_amount`: `$this->collected_cheque_amount`
  - `collected_bank_transfer_amount`: `$this->collected_bank_transfer_amount`
  - `expected_cash_remittance`: `$this->expected_cash_remittance`
  - `counted_cash_remittance`: `$this->counted_cash_remittance`
  - `cash_discrepancy_amount`: `$this->cash_discrepancy_amount`
  - `total_remittance_amount`: `$this->total_remittance_amount`
  - `deposit_slip_number`: `$this->deposit_slip_number`
  - `treasury_deposited`: `$this->treasury_deposited`
  - `central_warehouse_unloaded`: `$this->central_warehouse_unloaded`
  - `currency`: `$this->currency`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', VanEodSettlement::class`
- **Service / Action Calls**: `$this->completeHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/settlements/preview`

- **Route Name**: `api.v1.van-selling.settlements.preview`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanEndOfDaySettlementController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\VanEodSettlementPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `van_warehouse_id`: `['required', 'uuid']`
    - `van_load_manifest_id`: `['nullable', 'uuid']`
    - `settlement_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->settlementService->preview($this->tenantId(), (string) $validated['van_warehouse_id'], $validated['van_load_manifest_id'] ?? null, $validated['settlement_date'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VanEodSettlement::class`
- **Service / Action Calls**: `$this->settlementService->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/settlements/{id}`

- **Route Name**: `api.v1.van-selling.settlements.show`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanEndOfDaySettlementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanEodSettlementResource`
  - `id`: `(string) $this->id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_load_manifest_id`: `$this->van_load_manifest_id`
  - `field_route_plan_id`: `$this->field_route_plan_id`
  - `settlement_number`: `$this->settlement_number`
  - `settlement_date`: `$this->settlement_date->toDateString()`
  - `status`: `$this->status->value`
  - `stock_reconciliation_lines`: `$this->stock_reconciliation_lines ?? []`
  - `total_loaded_qty`: `$this->total_loaded_qty`
  - `total_sold_qty`: `$this->total_sold_qty`
  - `total_returned_damaged_qty`: `$this->total_returned_damaged_qty`
  - `total_freebies_qty`: `$this->total_freebies_qty`
  - `total_remaining_qty`: `$this->total_remaining_qty`
  - `total_keep_onboard_qty`: `$this->total_keep_onboard_qty`
  - `total_unload_central_qty`: `$this->total_unload_central_qty`
  - `empties_reconciliation`: `$this->empties_reconciliation ?? []`
  - `cold_chain_summary`: `$this->cold_chain_summary ?? []`
  - `opening_cash_float`: `$this->opening_cash_float`
  - `collected_cash_amount`: `$this->collected_cash_amount`
  - `collected_pos_card_amount`: `$this->collected_pos_card_amount`
  - `collected_twint_amount`: `$this->collected_twint_amount`
  - `collected_cheque_amount`: `$this->collected_cheque_amount`
  - `collected_bank_transfer_amount`: `$this->collected_bank_transfer_amount`
  - `expected_cash_remittance`: `$this->expected_cash_remittance`
  - `counted_cash_remittance`: `$this->counted_cash_remittance`
  - `cash_discrepancy_amount`: `$this->cash_discrepancy_amount`
  - `total_remittance_amount`: `$this->total_remittance_amount`
  - `deposit_slip_number`: `$this->deposit_slip_number`
  - `treasury_deposited`: `$this->treasury_deposited`
  - `central_warehouse_unloaded`: `$this->central_warehouse_unloaded`
  - `currency`: `$this->currency`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $settlement`
- **Eager Loading (`with`/`load`)**: `'vanWarehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/vans`

- **Route Name**: `api.v1.van-selling.vans.index`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanWarehouseResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `license_plate`: `$this->license_plate`
  - `vehicle_make_model`: `$this->vehicle_make_model`
  - `warehouse_id`: `$this->warehouse_id`
  - `depot_warehouse_id`: `$this->depot_warehouse_id`
  - `driver_user_id`: `$this->driver_user_id`
  - `driver_name`: `$this->driver_name`
  - `has_cold_chain`: `$this->has_cold_chain`
  - `min_temp_celsius`: `$this->min_temp_celsius`
  - `max_temp_celsius`: `$this->max_temp_celsius`
  - `current_temp_celsius`: `$this->current_temp_celsius`
  - `last_temp_recorded_at`: `$this->last_temp_recorded_at?->toIso8601String()`
  - `temp_alert_active`: `$this->temp_alert_active`
  - `invoice_sectional_code`: `$this->invoice_sectional_code`
  - `invoice_next_number`: `$this->invoice_next_number`
  - `ddt_sectional_code`: `$this->ddt_sectional_code`
  - `ddt_next_number`: `$this->ddt_next_number`
  - `receipt_sectional_code`: `$this->receipt_sectional_code`
  - `receipt_next_number`: `$this->receipt_next_number`
  - `fiscal_year`: `$this->fiscal_year`
  - `printer_profile`: `$this->printer_profile->value`
  - `printer_brand`: `$this->printer_brand`
  - `printer_mac_address`: `$this->printer_mac_address`
  - `status`: `$this->status->value`
  - `current_stock_snapshot`: `$this->current_stock_snapshot ?? []`
  - `empties_onboard_snapshot`: `$this->empties_onboard_snapshot ?? []`
  - `temperature_log`: `$this->temperature_log ?? []`
  - `sync_version`: `$this->sync_version`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VanWarehouse::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/vans`

- **Route Name**: `api.v1.van-selling.vans.store`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\VanWarehouseStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40']`
    - `name`: `['required', 'string', 'max:160']`
    - `license_plate`: `['required', 'string', 'max:32']`
    - `vehicle_make_model`: `['nullable', 'string', 'max:120']`
    - `driver_user_id`: `['nullable', 'uuid']`
    - `driver_name`: `['nullable', 'string', 'max:140']`
    - `depot_warehouse_id`: `['nullable', 'uuid']`
    - `has_cold_chain`: `['boolean']`
    - `min_temp_celsius`: `['nullable', 'numeric', 'min:-40', 'max:30']`
    - `max_temp_celsius`: `['nullable', 'numeric', 'min:-40', 'max:30']`
    - `current_temp_celsius`: `['nullable', 'numeric', 'min:-40', 'max:40']`
    - `invoice_sectional_code`: `['nullable', 'string', 'max:32']`
    - `ddt_sectional_code`: `['nullable', 'string', 'max:32']`
    - `receipt_sectional_code`: `['nullable', 'string', 'max:32']`
    - `fiscal_year`: `['nullable', 'integer', 'min:2024', 'max:2035']`
    - `printer_profile`: `['nullable', Rule::in(ThermalPrinterProfile::values())]`
    - `printer_brand`: `['nullable', 'string', 'max:40']`
    - `printer_mac_address`: `['nullable', 'string', 'max:40']`
    - `status`: `['nullable', Rule::in(VanWarehouseStatus::values())]`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanWarehouseResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `license_plate`: `$this->license_plate`
  - `vehicle_make_model`: `$this->vehicle_make_model`
  - `warehouse_id`: `$this->warehouse_id`
  - `depot_warehouse_id`: `$this->depot_warehouse_id`
  - `driver_user_id`: `$this->driver_user_id`
  - `driver_name`: `$this->driver_name`
  - `has_cold_chain`: `$this->has_cold_chain`
  - `min_temp_celsius`: `$this->min_temp_celsius`
  - `max_temp_celsius`: `$this->max_temp_celsius`
  - `current_temp_celsius`: `$this->current_temp_celsius`
  - `last_temp_recorded_at`: `$this->last_temp_recorded_at?->toIso8601String()`
  - `temp_alert_active`: `$this->temp_alert_active`
  - `invoice_sectional_code`: `$this->invoice_sectional_code`
  - `invoice_next_number`: `$this->invoice_next_number`
  - `ddt_sectional_code`: `$this->ddt_sectional_code`
  - `ddt_next_number`: `$this->ddt_next_number`
  - `receipt_sectional_code`: `$this->receipt_sectional_code`
  - `receipt_next_number`: `$this->receipt_next_number`
  - `fiscal_year`: `$this->fiscal_year`
  - `printer_profile`: `$this->printer_profile->value`
  - `printer_brand`: `$this->printer_brand`
  - `printer_mac_address`: `$this->printer_mac_address`
  - `status`: `$this->status->value`
  - `current_stock_snapshot`: `$this->current_stock_snapshot ?? []`
  - `empties_onboard_snapshot`: `$this->empties_onboard_snapshot ?? []`
  - `temperature_log`: `$this->temperature_log ?? []`
  - `sync_version`: `$this->sync_version`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', VanWarehouse::class`
- **Service / Action Calls**: `$this->createHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/vans/{id}`

- **Route Name**: `api.v1.van-selling.vans.show`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanWarehouseResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `license_plate`: `$this->license_plate`
  - `vehicle_make_model`: `$this->vehicle_make_model`
  - `warehouse_id`: `$this->warehouse_id`
  - `depot_warehouse_id`: `$this->depot_warehouse_id`
  - `driver_user_id`: `$this->driver_user_id`
  - `driver_name`: `$this->driver_name`
  - `has_cold_chain`: `$this->has_cold_chain`
  - `min_temp_celsius`: `$this->min_temp_celsius`
  - `max_temp_celsius`: `$this->max_temp_celsius`
  - `current_temp_celsius`: `$this->current_temp_celsius`
  - `last_temp_recorded_at`: `$this->last_temp_recorded_at?->toIso8601String()`
  - `temp_alert_active`: `$this->temp_alert_active`
  - `invoice_sectional_code`: `$this->invoice_sectional_code`
  - `invoice_next_number`: `$this->invoice_next_number`
  - `ddt_sectional_code`: `$this->ddt_sectional_code`
  - `ddt_next_number`: `$this->ddt_next_number`
  - `receipt_sectional_code`: `$this->receipt_sectional_code`
  - `receipt_next_number`: `$this->receipt_next_number`
  - `fiscal_year`: `$this->fiscal_year`
  - `printer_profile`: `$this->printer_profile->value`
  - `printer_brand`: `$this->printer_brand`
  - `printer_mac_address`: `$this->printer_mac_address`
  - `status`: `$this->status->value`
  - `current_stock_snapshot`: `$this->current_stock_snapshot ?? []`
  - `empties_onboard_snapshot`: `$this->empties_onboard_snapshot ?? []`
  - `temperature_log`: `$this->temperature_log ?? []`
  - `sync_version`: `$this->sync_version`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $van`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/van-selling/vans/{id}`

- **Route Name**: `api.v1.van-selling.vans.update`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\VanWarehouseUpdateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:160']`
    - `driver_name`: `['nullable', 'string', 'max:140']`
    - `has_cold_chain`: `['sometimes', 'boolean']`
    - `min_temp_celsius`: `['nullable', 'numeric', 'min:-40', 'max:30']`
    - `max_temp_celsius`: `['nullable', 'numeric', 'min:-40', 'max:30']`
    - `printer_profile`: `['sometimes', Rule::in(ThermalPrinterProfile::values())]`
    - `printer_brand`: `['sometimes', 'string', 'max:40']`
    - `printer_mac_address`: `['nullable', 'string', 'max:40']`
    - `status`: `['sometimes', Rule::in(VanWarehouseStatus::values())]`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanWarehouseResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `license_plate`: `$this->license_plate`
  - `vehicle_make_model`: `$this->vehicle_make_model`
  - `warehouse_id`: `$this->warehouse_id`
  - `depot_warehouse_id`: `$this->depot_warehouse_id`
  - `driver_user_id`: `$this->driver_user_id`
  - `driver_name`: `$this->driver_name`
  - `has_cold_chain`: `$this->has_cold_chain`
  - `min_temp_celsius`: `$this->min_temp_celsius`
  - `max_temp_celsius`: `$this->max_temp_celsius`
  - `current_temp_celsius`: `$this->current_temp_celsius`
  - `last_temp_recorded_at`: `$this->last_temp_recorded_at?->toIso8601String()`
  - `temp_alert_active`: `$this->temp_alert_active`
  - `invoice_sectional_code`: `$this->invoice_sectional_code`
  - `invoice_next_number`: `$this->invoice_next_number`
  - `ddt_sectional_code`: `$this->ddt_sectional_code`
  - `ddt_next_number`: `$this->ddt_next_number`
  - `receipt_sectional_code`: `$this->receipt_sectional_code`
  - `receipt_next_number`: `$this->receipt_next_number`
  - `fiscal_year`: `$this->fiscal_year`
  - `printer_profile`: `$this->printer_profile->value`
  - `printer_brand`: `$this->printer_brand`
  - `printer_mac_address`: `$this->printer_mac_address`
  - `status`: `$this->status->value`
  - `current_stock_snapshot`: `$this->current_stock_snapshot ?? []`
  - `empties_onboard_snapshot`: `$this->empties_onboard_snapshot ?? []`
  - `temperature_log`: `$this->temperature_log ?? []`
  - `sync_version`: `$this->sync_version`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $van`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/vans/{id}/reserve-sectional-batch`

- **Route Name**: `api.v1.van-selling.vans.reserve-sectional-batch`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@reserveSectionalBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\ReserveSectionalBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['required', Rule::in(VanFiscalDocumentType::values())]`
    - `count`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->sectionals->reserveOfflineBatch($van, VanFiscalDocumentType::from((string) $validated['document_type']), (int) ($validated['count'] ?? 25))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $van`
- **Service / Action Calls**: `$this->sectionals->reserveOfflineBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/vans/{id}/temperature`

- **Route Name**: `api.v1.van-selling.vans.temperature`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\VanWarehouseController@recordTemperature`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\VanTemperatureStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `temp_celsius`: `['required', 'numeric', 'min:-40', 'max:50']`
    - `notes`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanWarehouseResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `license_plate`: `$this->license_plate`
  - `vehicle_make_model`: `$this->vehicle_make_model`
  - `warehouse_id`: `$this->warehouse_id`
  - `depot_warehouse_id`: `$this->depot_warehouse_id`
  - `driver_user_id`: `$this->driver_user_id`
  - `driver_name`: `$this->driver_name`
  - `has_cold_chain`: `$this->has_cold_chain`
  - `min_temp_celsius`: `$this->min_temp_celsius`
  - `max_temp_celsius`: `$this->max_temp_celsius`
  - `current_temp_celsius`: `$this->current_temp_celsius`
  - `last_temp_recorded_at`: `$this->last_temp_recorded_at?->toIso8601String()`
  - `temp_alert_active`: `$this->temp_alert_active`
  - `invoice_sectional_code`: `$this->invoice_sectional_code`
  - `invoice_next_number`: `$this->invoice_next_number`
  - `ddt_sectional_code`: `$this->ddt_sectional_code`
  - `ddt_next_number`: `$this->ddt_next_number`
  - `receipt_sectional_code`: `$this->receipt_sectional_code`
  - `receipt_next_number`: `$this->receipt_next_number`
  - `fiscal_year`: `$this->fiscal_year`
  - `printer_profile`: `$this->printer_profile->value`
  - `printer_brand`: `$this->printer_brand`
  - `printer_mac_address`: `$this->printer_mac_address`
  - `status`: `$this->status->value`
  - `current_stock_snapshot`: `$this->current_stock_snapshot ?? []`
  - `empties_onboard_snapshot`: `$this->empties_onboard_snapshot ?? []`
  - `temperature_log`: `$this->temperature_log ?? []`
  - `sync_version`: `$this->sync_version`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $van`
- **Service / Action Calls**: `$this->vanService->recordTemperature()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/visits`

- **Route Name**: `api.v1.van-selling.visits.index`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\InFieldVisitAndSyncController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `van_warehouse_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanVisitOutcomeResource`
  - `id`: `(string) $this->id`
  - `field_route_plan_id`: `$this->field_route_plan_id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_load_manifest_id`: `$this->van_load_manifest_id`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('contact', function (): string {
    $contact = $this->contact;
    return $contact->company_name ?: trim(($contact->first_name ?? '') . ' ' . ($contact->last_name ?? ''));
})`
  - `stop_sequence`: `$this->stop_sequence`
  - `visit_mode`: `$this->visit_mode->value`
  - `outcome_status`: `$this->outcome_status->value`
  - `no_sale_reason_code`: `$this->no_sale_reason_code`
  - `rescheduled_to`: `$this->rescheduled_to?->toDateString()`
  - `document_type`: `$this->document_type?->value`
  - `fiscal_sectional_code`: `$this->fiscal_sectional_code`
  - `definitive_document_number`: `$this->definitive_document_number`
  - `invoice_id`: `$this->invoice_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `sdi_transmission_status`: `$this->sdi_transmission_status`
  - `qr_bill_generated`: `$this->qr_bill_generated`
  - `qr_bill_reference`: `$this->qr_bill_reference`
  - `credit_check_passed`: `$this->credit_check_passed`
  - `credit_limit_amount`: `$this->credit_limit_amount`
  - `exposure_before_visit`: `$this->exposure_before_visit`
  - `overdue_amount_before_visit`: `$this->overdue_amount_before_visit`
  - `credit_blocked_initially`: `$this->credit_blocked_initially`
  - `unblocked_by_collection`: `$this->unblocked_by_collection`
  - `collected_overdue_amount`: `$this->collected_overdue_amount`
  - `sale_lines`: `$this->sale_lines ?? []`
  - `return_lines`: `$this->return_lines ?? []`
  - `empties_movements`: `$this->empties_movements ?? []`
  - `collections`: `$this->collections ?? []`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `empties_net_deposit_amount`: `$this->empties_net_deposit_amount`
  - `returns_deduction_amount`: `$this->returns_deduction_amount`
  - `total_collected_amount`: `$this->total_collected_amount`
  - `payment_method`: `$this->payment_method`
  - `currency`: `$this->currency`
  - `printer_format`: `$this->printer_format->value`
  - `client_idempotency_key`: `$this->client_idempotency_key`
  - `offline_created_at`: `$this->offline_created_at?->toIso8601String()`
  - `synced_at`: `$this->synced_at?->toIso8601String()`
  - `sync_version`: `$this->sync_version`
  - `visited_at`: `$this->visited_at->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VanVisitOutcome::class`
- **Eager Loading (`with`/`load`)**: `['contact', 'vanWarehouse']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/van-selling/visits`

- **Route Name**: `api.v1.van-selling.visits.store`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\InFieldVisitAndSyncController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\VanSalesAndFieldForce\Http\Requests\VanVisitOutcomeStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `field_route_plan_id`: `['required', 'uuid']`
    - `van_load_manifest_id`: `['nullable', 'uuid']`
    - `contact_id`: `['required', 'uuid']`
    - `stop_sequence`: `['nullable', 'integer', 'min:1']`
    - `visit_mode`: `['nullable', Rule::in(VisitMode::values())]`
    - `outcome_status`: `['required', Rule::in(VisitOutcomeStatus::values())]`
    - `no_sale_reason_code`: `['nullable', 'string', 'max:40']`
    - `rescheduled_to`: `['nullable', 'date']`
    - `document_type`: `['nullable', Rule::in(VanFiscalDocumentType::values())]`
    - `offline_document_number`: `['nullable', 'string', 'max:64']`
    - `credit_override`: `['nullable', 'boolean']`
    - `credit_blocked_initially`: `['nullable', 'boolean']`
    - `unblocked_by_collection`: `['nullable', 'boolean']`
    - `unblocking_payment_id`: `['nullable', 'uuid']`
    - `collected_overdue_amount`: `['nullable', 'numeric', 'min:0']`
    - `sale_lines`: `['nullable', 'array']`
    - `sale_lines.*.product_id`: `['required_with:sale_lines', 'uuid']`
    - `sale_lines.*.quantity`: `['required_with:sale_lines', 'numeric', 'gt:0']`
    - `sale_lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `sale_lines.*.tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `sale_lines.*.lot_number`: `['nullable', 'string', 'max:80']`
    - `sale_lines.*.expiry_date`: `['nullable', 'date']`
    - `sale_lines.*.gs1_barcode`: `['nullable', 'string', 'max:255']`
    - `sale_lines.*.is_variable_weight`: `['nullable', 'boolean']`
    - `sale_lines.*.is_freebie`: `['nullable', 'boolean']`
    - `return_lines`: `['nullable', 'array']`
    - `empties_movements`: `['nullable', 'array']`
    - `collections`: `['nullable', 'array']`
    - `collected_amount`: `['nullable', 'numeric', 'min:0']`
    - `payment_method`: `['nullable', Rule::in(CollectionMethod::values())]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `printer_format`: `['nullable', Rule::in(ThermalPrinterProfile::values())]`
    - `client_idempotency_key`: `['nullable', 'string', 'max:100']`
    - `offline_created_at`: `['nullable', 'date']`
    - `visited_at`: `['nullable', 'date']`
    - `gps_latitude`: `['nullable', 'numeric']`
    - `gps_longitude`: `['nullable', 'numeric']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanVisitOutcomeResource`
  - `id`: `(string) $this->id`
  - `field_route_plan_id`: `$this->field_route_plan_id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_load_manifest_id`: `$this->van_load_manifest_id`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('contact', function (): string {
    $contact = $this->contact;
    return $contact->company_name ?: trim(($contact->first_name ?? '') . ' ' . ($contact->last_name ?? ''));
})`
  - `stop_sequence`: `$this->stop_sequence`
  - `visit_mode`: `$this->visit_mode->value`
  - `outcome_status`: `$this->outcome_status->value`
  - `no_sale_reason_code`: `$this->no_sale_reason_code`
  - `rescheduled_to`: `$this->rescheduled_to?->toDateString()`
  - `document_type`: `$this->document_type?->value`
  - `fiscal_sectional_code`: `$this->fiscal_sectional_code`
  - `definitive_document_number`: `$this->definitive_document_number`
  - `invoice_id`: `$this->invoice_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `sdi_transmission_status`: `$this->sdi_transmission_status`
  - `qr_bill_generated`: `$this->qr_bill_generated`
  - `qr_bill_reference`: `$this->qr_bill_reference`
  - `credit_check_passed`: `$this->credit_check_passed`
  - `credit_limit_amount`: `$this->credit_limit_amount`
  - `exposure_before_visit`: `$this->exposure_before_visit`
  - `overdue_amount_before_visit`: `$this->overdue_amount_before_visit`
  - `credit_blocked_initially`: `$this->credit_blocked_initially`
  - `unblocked_by_collection`: `$this->unblocked_by_collection`
  - `collected_overdue_amount`: `$this->collected_overdue_amount`
  - `sale_lines`: `$this->sale_lines ?? []`
  - `return_lines`: `$this->return_lines ?? []`
  - `empties_movements`: `$this->empties_movements ?? []`
  - `collections`: `$this->collections ?? []`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `empties_net_deposit_amount`: `$this->empties_net_deposit_amount`
  - `returns_deduction_amount`: `$this->returns_deduction_amount`
  - `total_collected_amount`: `$this->total_collected_amount`
  - `payment_method`: `$this->payment_method`
  - `currency`: `$this->currency`
  - `printer_format`: `$this->printer_format->value`
  - `client_idempotency_key`: `$this->client_idempotency_key`
  - `offline_created_at`: `$this->offline_created_at?->toIso8601String()`
  - `synced_at`: `$this->synced_at?->toIso8601String()`
  - `sync_version`: `$this->sync_version`
  - `visited_at`: `$this->visited_at->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', VanVisitOutcome::class`
- **Service / Action Calls**: `$this->visitHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/visits/{id}`

- **Route Name**: `api.v1.van-selling.visits.show`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\InFieldVisitAndSyncController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\VanSalesAndFieldForce\Http\Resources\VanVisitOutcomeResource`
  - `id`: `(string) $this->id`
  - `field_route_plan_id`: `$this->field_route_plan_id`
  - `van_warehouse_id`: `$this->van_warehouse_id`
  - `van_license_plate`: `$this->whenLoaded('vanWarehouse', fn(): ?string => $this->vanWarehouse?->license_plate)`
  - `van_load_manifest_id`: `$this->van_load_manifest_id`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('contact', function (): string {
    $contact = $this->contact;
    return $contact->company_name ?: trim(($contact->first_name ?? '') . ' ' . ($contact->last_name ?? ''));
})`
  - `stop_sequence`: `$this->stop_sequence`
  - `visit_mode`: `$this->visit_mode->value`
  - `outcome_status`: `$this->outcome_status->value`
  - `no_sale_reason_code`: `$this->no_sale_reason_code`
  - `rescheduled_to`: `$this->rescheduled_to?->toDateString()`
  - `document_type`: `$this->document_type?->value`
  - `fiscal_sectional_code`: `$this->fiscal_sectional_code`
  - `definitive_document_number`: `$this->definitive_document_number`
  - `invoice_id`: `$this->invoice_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `sdi_transmission_status`: `$this->sdi_transmission_status`
  - `qr_bill_generated`: `$this->qr_bill_generated`
  - `qr_bill_reference`: `$this->qr_bill_reference`
  - `credit_check_passed`: `$this->credit_check_passed`
  - `credit_limit_amount`: `$this->credit_limit_amount`
  - `exposure_before_visit`: `$this->exposure_before_visit`
  - `overdue_amount_before_visit`: `$this->overdue_amount_before_visit`
  - `credit_blocked_initially`: `$this->credit_blocked_initially`
  - `unblocked_by_collection`: `$this->unblocked_by_collection`
  - `collected_overdue_amount`: `$this->collected_overdue_amount`
  - `sale_lines`: `$this->sale_lines ?? []`
  - `return_lines`: `$this->return_lines ?? []`
  - `empties_movements`: `$this->empties_movements ?? []`
  - `collections`: `$this->collections ?? []`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `empties_net_deposit_amount`: `$this->empties_net_deposit_amount`
  - `returns_deduction_amount`: `$this->returns_deduction_amount`
  - `total_collected_amount`: `$this->total_collected_amount`
  - `payment_method`: `$this->payment_method`
  - `currency`: `$this->currency`
  - `printer_format`: `$this->printer_format->value`
  - `client_idempotency_key`: `$this->client_idempotency_key`
  - `offline_created_at`: `$this->offline_created_at?->toIso8601String()`
  - `synced_at`: `$this->synced_at?->toIso8601String()`
  - `sync_version`: `$this->sync_version`
  - `visited_at`: `$this->visited_at->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $visit`
- **Eager Loading (`with`/`load`)**: `['contact', 'vanWarehouse']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/van-selling/visits/{id}/thermal-print`

- **Route Name**: `api.v1.van-selling.visits.thermal-print`
- **Action**: `Modules\VanSalesAndFieldForce\Http\Controllers\InFieldVisitAndSyncController@thermalPrint`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:van_sales_and_field_force`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $payload->toArray()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $visit`
- **Eager Loading (`with`/`load`)**: `['contact', 'vanWarehouse']`
- **Service / Action Calls**: `$this->printer->buildForVisit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

