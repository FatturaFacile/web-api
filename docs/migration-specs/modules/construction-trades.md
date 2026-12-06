# Modulo: CONSTRUCTION TRADES

Totale endpoint: **46**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/construction-trades/bids` | `api.v1.construction-trades.bids.index` | `Modules\ConstructionTrades\Http\Controllers\BidController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/bids` | `api.v1.construction-trades.bids.store` | `Modules\ConstructionTrades\Http\Controllers\BidController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/bids/{id}` | `api.v1.construction-trades.bids.show` | `Modules\ConstructionTrades\Http\Controllers\BidController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `PUT` | `/api/v1/construction-trades/bids/{id}` | `api.v1.construction-trades.bids.update` | `Modules\ConstructionTrades\Http\Controllers\BidController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/bids/{id}/billings` | `api.v1.construction-trades.bids.billings.index` | `Modules\ConstructionTrades\Http\Controllers\BidProgressController@billings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/bids/{id}/billings` | `api.v1.construction-trades.bids.billings.store` | `Modules\ConstructionTrades\Http\Controllers\BidProgressController@storeBilling` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/bids/{id}/budget-control` | `api.v1.construction-trades.bids.budget-control` | `Modules\ConstructionTrades\Http\Controllers\BidProgressController@budgetControl` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/bids/{id}/measurements` | `api.v1.construction-trades.bids.measurements.store` | `Modules\ConstructionTrades\Http\Controllers\BidProgressController@storeMeasurement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/bids/{id}/positions` | `api.v1.construction-trades.bids.positions.store` | `Modules\ConstructionTrades\Http\Controllers\BidController@storePosition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `DELETE` | `/api/v1/construction-trades/bids/{id}/positions/{positionId}` | `api.v1.construction-trades.bids.positions.destroy` | `Modules\ConstructionTrades\Http\Controllers\BidController@destroyPosition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/bids/{id}/settlement` | `api.v1.construction-trades.bids.settlement` | `Modules\ConstructionTrades\Http\Controllers\BidProgressController@settlement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/bids/{id}/settlement/approve` | `api.v1.construction-trades.bids.settlement.approve` | `Modules\ConstructionTrades\Http\Controllers\BidProgressController@approveSettlement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/bids/{id}/site-costs` | `api.v1.construction-trades.bids.site-costs.index` | `Modules\ConstructionTrades\Http\Controllers\BidProgressController@siteCosts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/bids/{id}/site-costs` | `api.v1.construction-trades.bids.site-costs.store` | `Modules\ConstructionTrades\Http\Controllers\BidProgressController@storeSiteCost` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/bids/{id}/status` | `api.v1.construction-trades.bids.status` | `Modules\ConstructionTrades\Http\Controllers\BidController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/bids/{id}/tender-specification` | `api.v1.construction-trades.bids.tender-specification` | `Modules\ConstructionTrades\Http\Controllers\BidController@tenderSpecification` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `PUT` | `/api/v1/construction-trades/diary/{id}` | `api.v1.construction-trades.diary.update` | `Modules\ConstructionTrades\Http\Controllers\SiteLogController@updateDiary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/price-lists` | `api.v1.construction-trades.price-lists.index` | `Modules\ConstructionTrades\Http\Controllers\PriceListController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/price-lists` | `api.v1.construction-trades.price-lists.store` | `Modules\ConstructionTrades\Http\Controllers\PriceListController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/price-lists/{id}` | `api.v1.construction-trades.price-lists.show` | `Modules\ConstructionTrades\Http\Controllers\PriceListController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `PUT` | `/api/v1/construction-trades/price-lists/{id}` | `api.v1.construction-trades.price-lists.update` | `Modules\ConstructionTrades\Http\Controllers\PriceListController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/price-lists/{id}/import` | `api.v1.construction-trades.price-lists.import` | `Modules\ConstructionTrades\Http\Controllers\PriceListController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/price-lists/{id}/items` | `api.v1.construction-trades.price-lists.items.store` | `Modules\ConstructionTrades\Http\Controllers\PriceListController@storeItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/site-documents/expiring` | `api.v1.construction-trades.site-documents.expiring` | `Modules\ConstructionTrades\Http\Controllers\SiteLogController@expiring` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `DELETE` | `/api/v1/construction-trades/site-documents/{id}` | `api.v1.construction-trades.site-documents.destroy` | `Modules\ConstructionTrades\Http\Controllers\SiteLogController@destroyDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/sites/{id}/diary` | `api.v1.construction-trades.sites.diary.index` | `Modules\ConstructionTrades\Http\Controllers\SiteLogController@diary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/sites/{id}/diary` | `api.v1.construction-trades.sites.diary.store` | `Modules\ConstructionTrades\Http\Controllers\SiteLogController@storeDiary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/sites/{id}/documents` | `api.v1.construction-trades.sites.documents.index` | `Modules\ConstructionTrades\Http\Controllers\SiteLogController@documents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/sites/{id}/documents` | `api.v1.construction-trades.sites.documents.store` | `Modules\ConstructionTrades\Http\Controllers\SiteLogController@storeDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/sites/{id}/subcontracts` | `api.v1.construction-trades.sites.subcontracts.index` | `Modules\ConstructionTrades\Http\Controllers\SubcontractController@forSite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/sites/{id}/subcontracts` | `api.v1.construction-trades.sites.subcontracts.store` | `Modules\ConstructionTrades\Http\Controllers\SubcontractController@storeForSite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/sites/{id}/worker-access` | `api.v1.construction-trades.sites.worker-access` | `Modules\ConstructionTrades\Http\Controllers\SiteLogController@workerAccess` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/subcontractors` | `api.v1.construction-trades.subcontractors.index` | `Modules\ConstructionTrades\Http\Controllers\SubcontractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/subcontractors` | `api.v1.construction-trades.subcontractors.store` | `Modules\ConstructionTrades\Http\Controllers\SubcontractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `PUT` | `/api/v1/construction-trades/subcontractors/{id}` | `api.v1.construction-trades.subcontractors.update` | `Modules\ConstructionTrades\Http\Controllers\SubcontractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/subcontracts/{id}` | `api.v1.construction-trades.subcontracts.show` | `Modules\ConstructionTrades\Http\Controllers\SubcontractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/subcontracts/{id}/certifications` | `api.v1.construction-trades.subcontracts.certifications.store` | `Modules\ConstructionTrades\Http\Controllers\SubcontractController@certify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/subcontracts/{id}/status` | `api.v1.construction-trades.subcontracts.status` | `Modules\ConstructionTrades\Http\Controllers\SubcontractController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/work-cycles` | `api.v1.construction-trades.work-cycles.index` | `Modules\ConstructionTrades\Http\Controllers\WorkCycleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction-trades/work-cycles` | `api.v1.construction-trades.work-cycles.store` | `Modules\ConstructionTrades\Http\Controllers\WorkCycleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `GET|HEAD` | `/api/v1/construction-trades/work-cycles/{id}` | `api.v1.construction-trades.work-cycles.show` | `Modules\ConstructionTrades\Http\Controllers\WorkCycleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades` |
| `POST` | `/api/v1/construction/sites` | `api.v1.construction.sites.store` | `Modules\ConstructionTrades\Http\Controllers\ConstructionSiteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction` |
| `GET|HEAD` | `/api/v1/construction/sites/{id}` | `api.v1.construction.sites.show` | `Modules\ConstructionTrades\Http\Controllers\ConstructionSiteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction` |
| `PUT` | `/api/v1/construction/sites/{id}` | `api.v1.construction.sites.update` | `Modules\ConstructionTrades\Http\Controllers\ConstructionSiteController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction` |
| `PATCH` | `/api/v1/construction/sites/{id}` | `api.v1.construction.sites.patch` | `Modules\ConstructionTrades\Http\Controllers\ConstructionSiteController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction` |
| `DELETE` | `/api/v1/construction/sites/{id}` | `api.v1.construction.sites.destroy` | `Modules\ConstructionTrades\Http\Controllers\ConstructionSiteController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/construction-trades/bids`

- **Route Name**: `api.v1.construction-trades.bids.index`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `search`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Bid::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/bids`

- **Route Name**: `api.v1.construction-trades.bids.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SaveBidRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `construction_site_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('construction_sites')]`
    - `contact_id`: `[$presence, 'uuid', $this->tenantOwns('contacts')]`
    - `title`: `[$presence, 'string', 'max:200']`
    - `language`: `[$presence, Rule::in(PriceList::Languages)]`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `tax_rate`: `[$presence, 'decimal:0,2', 'min:0', 'max:100']`
    - `discount_percentage`: `['sometimes', 'decimal:0,2', 'min:0', 'max:100']`
    - `retention_percentage`: `['sometimes', 'decimal:0,2', 'min:0', 'max:100']`
    - `labour_hour_rate`: `['sometimes', 'decimal:0,2', 'min:0']`
    - `valid_until`: `['sometimes', 'nullable', 'date']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Bid::class`
- **Service / Action Calls**: `$this->trades->createBid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/bids/{id}`

- **Route Name**: `api.v1.construction-trades.bids.show`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['positions', 'billings']`
- **Service / Action Calls**: `$this->trades->bidNet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/construction-trades/bids/{id}`

- **Route Name**: `api.v1.construction-trades.bids.update`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SaveBidRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `construction_site_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('construction_sites')]`
    - `contact_id`: `[$presence, 'uuid', $this->tenantOwns('contacts')]`
    - `title`: `[$presence, 'string', 'max:200']`
    - `language`: `[$presence, Rule::in(PriceList::Languages)]`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `tax_rate`: `[$presence, 'decimal:0,2', 'min:0', 'max:100']`
    - `discount_percentage`: `['sometimes', 'decimal:0,2', 'min:0', 'max:100']`
    - `retention_percentage`: `['sometimes', 'decimal:0,2', 'min:0', 'max:100']`
    - `labour_hour_rate`: `['sometimes', 'decimal:0,2', 'min:0']`
    - `valid_until`: `['sometimes', 'nullable', 'date']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trades->updateBid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/bids/{id}/billings`

- **Route Name**: `api.v1.construction-trades.bids.billings.index`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidProgressController@billings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/bids/{id}/billings`

- **Route Name**: `api.v1.construction-trades.bids.billings.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidProgressController@storeBilling`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\BidOperationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$position = ['uuid', Rule::exists('ct_bid_positions', 'id')->where('bid_id', $this->route('id'))];
return match ((string) $this->route()?->getName()) {
    'api.v1.construction-trades.bids.status' => ['status' => ['required', 'string', 'in:draft,submitted,accepted,rejected']],
    'api.v1.construction-trades.bids.measurements.store' => ['bid_position_id' => ['required', ...$position], 'measured_on' => ['required', 'date'], 'quantity' => ['required', 'decimal:0,4', 'not_in:0'], 'note' => ['nullable', 'string', 'max:500']],
    'api.v1.construction-trades.bids.billings.store' => ['kind' => ['required', 'string', 'in:partial,final'], 'basis' => ['required_if:kind,partial', 'string', 'in:percentage,measured'], 'percentage' => ['required_if:basis,percentage', 'nullable', 'decimal:0,4', 'gt:0', 'max:100'], 'date' => ['required', 'date']],
    'api.v1.construction-trades.bids.site-costs.store' => ['bid_position_id' => ['nullable', ...$position], 'cost_type' => ['required', Rule::in(SiteCost::Types)], 'cost_date' => ['required', 'date'], 'worker_user_id' => ['nullable', 'uuid', 'required_if:cost_type,labour', $this->tenantMember()], 'description' => ['required', 'string', 'max:500'], 'quantity' => ['required', 'decimal:0,4', 'gt:0'], 'unit_cost' => ['required', 'decimal:0,4', 'min:0']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trades->bill()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/bids/{id}/budget-control`

- **Route Name**: `api.v1.construction-trades.bids.budget-control`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidProgressController@budgetControl`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->trades->budgetControl($this->find($id, 'view'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trades->budgetControl()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/bids/{id}/measurements`

- **Route Name**: `api.v1.construction-trades.bids.measurements.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidProgressController@storeMeasurement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\BidOperationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$position = ['uuid', Rule::exists('ct_bid_positions', 'id')->where('bid_id', $this->route('id'))];
return match ((string) $this->route()?->getName()) {
    'api.v1.construction-trades.bids.status' => ['status' => ['required', 'string', 'in:draft,submitted,accepted,rejected']],
    'api.v1.construction-trades.bids.measurements.store' => ['bid_position_id' => ['required', ...$position], 'measured_on' => ['required', 'date'], 'quantity' => ['required', 'decimal:0,4', 'not_in:0'], 'note' => ['nullable', 'string', 'max:500']],
    'api.v1.construction-trades.bids.billings.store' => ['kind' => ['required', 'string', 'in:partial,final'], 'basis' => ['required_if:kind,partial', 'string', 'in:percentage,measured'], 'percentage' => ['required_if:basis,percentage', 'nullable', 'decimal:0,4', 'gt:0', 'max:100'], 'date' => ['required', 'date']],
    'api.v1.construction-trades.bids.site-costs.store' => ['bid_position_id' => ['nullable', ...$position], 'cost_type' => ['required', Rule::in(SiteCost::Types)], 'cost_date' => ['required', 'date'], 'worker_user_id' => ['nullable', 'uuid', 'required_if:cost_type,labour', $this->tenantMember()], 'description' => ['required', 'string', 'max:500'], 'quantity' => ['required', 'decimal:0,4', 'gt:0'], 'unit_cost' => ['required', 'decimal:0,4', 'min:0']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trades->recordMeasurement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/bids/{id}/positions`

- **Route Name**: `api.v1.construction-trades.bids.positions.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidController@storePosition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\StorePositionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `price_item_id`: `['nullable', 'uuid', 'prohibits:work_cycle_id', $this->tenantExists('ct_price_items')]`
    - `work_cycle_id`: `['nullable', 'uuid', $this->tenantExists('ct_work_cycles')]`
    - `position_code`: `[$manual || $this->filled('work_cycle_id') ? 'required' : 'nullable', 'string', 'max:40']`
    - `description`: `[$manual ? 'required' : 'nullable', 'string', 'max:4000']`
    - `unit`: `[$manual ? 'required' : 'nullable', 'string', 'max:10']`
    - `quantity`: `['required', 'decimal:0,4', 'gt:0']`
    - `unit_price`: `[$manual ? 'required' : 'nullable', 'decimal:0,4', 'min:0']`
    - `labour_minutes`: `['nullable', 'decimal:0,2', 'min:0']`
    - `material_cost`: `['nullable', 'decimal:0,4', 'min:0']`
    - `machine_cost`: `['nullable', 'decimal:0,4', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trades->addWorkCycle()`, `$this->trades->addPosition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/construction-trades/bids/{id}/positions/{positionId}`

- **Route Name**: `api.v1.construction-trades.bids.positions.destroy`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidController@destroyPosition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`, `positionId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trades->removePosition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/bids/{id}/settlement`

- **Route Name**: `api.v1.construction-trades.bids.settlement`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidProgressController@settlement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->trades->settlement($this->find($id, 'view'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trades->settlement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/bids/{id}/settlement/approve`

- **Route Name**: `api.v1.construction-trades.bids.settlement.approve`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidProgressController@approveSettlement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->trades->settlement($bid)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trades->approveSettlement()`, `$this->trades->settlement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/bids/{id}/site-costs`

- **Route Name**: `api.v1.construction-trades.bids.site-costs.index`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidProgressController@siteCosts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/bids/{id}/site-costs`

- **Route Name**: `api.v1.construction-trades.bids.site-costs.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidProgressController@storeSiteCost`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\BidOperationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$position = ['uuid', Rule::exists('ct_bid_positions', 'id')->where('bid_id', $this->route('id'))];
return match ((string) $this->route()?->getName()) {
    'api.v1.construction-trades.bids.status' => ['status' => ['required', 'string', 'in:draft,submitted,accepted,rejected']],
    'api.v1.construction-trades.bids.measurements.store' => ['bid_position_id' => ['required', ...$position], 'measured_on' => ['required', 'date'], 'quantity' => ['required', 'decimal:0,4', 'not_in:0'], 'note' => ['nullable', 'string', 'max:500']],
    'api.v1.construction-trades.bids.billings.store' => ['kind' => ['required', 'string', 'in:partial,final'], 'basis' => ['required_if:kind,partial', 'string', 'in:percentage,measured'], 'percentage' => ['required_if:basis,percentage', 'nullable', 'decimal:0,4', 'gt:0', 'max:100'], 'date' => ['required', 'date']],
    'api.v1.construction-trades.bids.site-costs.store' => ['bid_position_id' => ['nullable', ...$position], 'cost_type' => ['required', Rule::in(SiteCost::Types)], 'cost_date' => ['required', 'date'], 'worker_user_id' => ['nullable', 'uuid', 'required_if:cost_type,labour', $this->tenantMember()], 'description' => ['required', 'string', 'max:500'], 'quantity' => ['required', 'decimal:0,4', 'gt:0'], 'unit_cost' => ['required', 'decimal:0,4', 'min:0']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trades->recordCost()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/bids/{id}/status`

- **Route Name**: `api.v1.construction-trades.bids.status`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\BidOperationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$position = ['uuid', Rule::exists('ct_bid_positions', 'id')->where('bid_id', $this->route('id'))];
return match ((string) $this->route()?->getName()) {
    'api.v1.construction-trades.bids.status' => ['status' => ['required', 'string', 'in:draft,submitted,accepted,rejected']],
    'api.v1.construction-trades.bids.measurements.store' => ['bid_position_id' => ['required', ...$position], 'measured_on' => ['required', 'date'], 'quantity' => ['required', 'decimal:0,4', 'not_in:0'], 'note' => ['nullable', 'string', 'max:500']],
    'api.v1.construction-trades.bids.billings.store' => ['kind' => ['required', 'string', 'in:partial,final'], 'basis' => ['required_if:kind,partial', 'string', 'in:percentage,measured'], 'percentage' => ['required_if:basis,percentage', 'nullable', 'decimal:0,4', 'gt:0', 'max:100'], 'date' => ['required', 'date']],
    'api.v1.construction-trades.bids.site-costs.store' => ['bid_position_id' => ['nullable', ...$position], 'cost_type' => ['required', Rule::in(SiteCost::Types)], 'cost_date' => ['required', 'date'], 'worker_user_id' => ['nullable', 'uuid', 'required_if:cost_type,labour', $this->tenantMember()], 'description' => ['required', 'string', 'max:500'], 'quantity' => ['required', 'decimal:0,4', 'gt:0'], 'unit_cost' => ['required', 'decimal:0,4', 'min:0']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trades->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/bids/{id}/tender-specification`

- **Route Name**: `api.v1.construction-trades.bids.tender-specification`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\BidController@tenderSpecification`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `with_prices` (default: `true`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['positions', 'contact']`
- **Service / Action Calls**: `$this->trades->bidNet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/construction-trades/diary/{id}`

- **Route Name**: `api.v1.construction-trades.diary.update`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SiteLogController@updateDiary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SiteManagementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.construction-trades.', '', (string) $this->route()?->getName())) {
    'subcontractors.store', 'subcontractors.update' => ['name' => [$presence, 'string', 'max:190'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'tax_id' => ['sometimes', 'nullable', 'string', 'max:40'], 'trade' => ['sometimes', 'nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(Subcontractor::Statuses)], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'sites.subcontracts.store' => ['subcontractor_id' => ['required', 'uuid', $this->tenantOwns('ct_subcontractors')], 'bid_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_bids')], 'description' => ['required', 'string', 'max:500'], 'contract_amount' => ['required', 'decimal:0,2', 'gt:0'], 'starts_on' => ['sometimes', 'nullable', 'date'], 'ends_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']],
    'subcontracts.certifications.store' => ['certified_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'description' => ['required', 'string', 'max:500']],
    'subcontracts.status' => ['status' => ['required', 'string', Rule::in(['completed', 'cancelled'])]],
    'sites.diary.index', 'sites.documents.index' => [],
    'sites.diary.store', 'diary.update' => ['entry_date' => $this->isMethod('POST') ? ['required', 'date'] : ['prohibited'], 'weather' => ['sometimes', 'nullable', 'string', 'max:100'], 'workers_present' => [$presence, 'integer', 'min:0', 'max:5000'], 'work_performed' => [$presence, 'string', 'max:5000'], 'incidents' => ['sometimes', 'nullable', 'string', 'max:5000']],
    'sites.documents.store' => ['kind' => ['required', 'string', Rule::in(SiteDocument::Kinds)], 'title' => ['required', 'string', 'max:255'], 'subcontractor_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_subcontractors')], 'dms_document_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')], 'issued_on' => ['sometimes', 'nullable', 'date'], 'expires_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:issued_on'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'site-documents.expiring' => ['within_days' => ['required', 'integer', 'min:0', 'max:3650']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $entry`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/price-lists`

- **Route Name**: `api.v1.construction-trades.price-lists.index`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\PriceListController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PriceList::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/price-lists`

- **Route Name**: `api.v1.construction-trades.price-lists.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\PriceListController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SavePriceListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:150']`
    - `source`: `[$presence, Rule::in(PriceList::Sources)]`
    - `edition`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `license_reference`: `['nullable', 'string', 'max:150', Rule::requiredIf(fn(): bool => in_array($this->input('source'), ['npk', 'crb', 'asip'], true))]`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `languages`: `[$presence, 'array', 'min:1']`
    - `languages.*`: `['string', 'distinct', Rule::in(PriceList::Languages)]`
    - `valid_from`: `['sometimes', 'nullable', 'date']`
    - `valid_to`: `['sometimes', 'nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PriceList::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/price-lists/{id}`

- **Route Name**: `api.v1.construction-trades.price-lists.show`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\PriceListController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $list`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/construction-trades/price-lists/{id}`

- **Route Name**: `api.v1.construction-trades.price-lists.update`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\PriceListController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SavePriceListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:150']`
    - `source`: `[$presence, Rule::in(PriceList::Sources)]`
    - `edition`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `license_reference`: `['nullable', 'string', 'max:150', Rule::requiredIf(fn(): bool => in_array($this->input('source'), ['npk', 'crb', 'asip'], true))]`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `languages`: `[$presence, 'array', 'min:1']`
    - `languages.*`: `['string', 'distinct', Rule::in(PriceList::Languages)]`
    - `valid_from`: `['sometimes', 'nullable', 'date']`
    - `valid_to`: `['sometimes', 'nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $list`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/price-lists/{id}/import`

- **Route Name**: `api.v1.construction-trades.price-lists.import`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\PriceListController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\ImportPriceListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:csv,txt', 'max:20480']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $importer->import($list, (string) $request->file('file')?->getRealPath())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $list`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/price-lists/{id}/items`

- **Route Name**: `api.v1.construction-trades.price-lists.items.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\PriceListController@storeItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SavePriceItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `position_code`: `['required', 'string', 'max:40', Rule::unique('ct_price_items', 'position_code')->where('price_list_id', $this->route('id'))]`
    - `parent_code`: `['nullable', 'string', 'max:40']`
    - `unit`: `['required', 'string', 'max:10']`
    - `unit_price`: `['required', 'decimal:0,4', 'min:0']`
    - `labour_minutes`: `['nullable', 'decimal:0,2', 'min:0']`
    - `material_cost`: `['nullable', 'decimal:0,4', 'min:0']`
    - `machine_cost`: `['nullable', 'decimal:0,4', 'min:0']`
    - `descriptions`: `['required', 'array:de,fr,it,en', 'min:1']`
    - `descriptions.*`: `['string', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $list`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/site-documents/expiring`

- **Route Name**: `api.v1.construction-trades.site-documents.expiring`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SiteLogController@expiring`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SiteManagementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.construction-trades.', '', (string) $this->route()?->getName())) {
    'subcontractors.store', 'subcontractors.update' => ['name' => [$presence, 'string', 'max:190'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'tax_id' => ['sometimes', 'nullable', 'string', 'max:40'], 'trade' => ['sometimes', 'nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(Subcontractor::Statuses)], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'sites.subcontracts.store' => ['subcontractor_id' => ['required', 'uuid', $this->tenantOwns('ct_subcontractors')], 'bid_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_bids')], 'description' => ['required', 'string', 'max:500'], 'contract_amount' => ['required', 'decimal:0,2', 'gt:0'], 'starts_on' => ['sometimes', 'nullable', 'date'], 'ends_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']],
    'subcontracts.certifications.store' => ['certified_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'description' => ['required', 'string', 'max:500']],
    'subcontracts.status' => ['status' => ['required', 'string', Rule::in(['completed', 'cancelled'])]],
    'sites.diary.index', 'sites.documents.index' => [],
    'sites.diary.store', 'diary.update' => ['entry_date' => $this->isMethod('POST') ? ['required', 'date'] : ['prohibited'], 'weather' => ['sometimes', 'nullable', 'string', 'max:100'], 'workers_present' => [$presence, 'integer', 'min:0', 'max:5000'], 'work_performed' => [$presence, 'string', 'max:5000'], 'incidents' => ['sometimes', 'nullable', 'string', 'max:5000']],
    'sites.documents.store' => ['kind' => ['required', 'string', Rule::in(SiteDocument::Kinds)], 'title' => ['required', 'string', 'max:255'], 'subcontractor_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_subcontractors')], 'dms_document_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')], 'issued_on' => ['sometimes', 'nullable', 'date'], 'expires_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:issued_on'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'site-documents.expiring' => ['within_days' => ['required', 'integer', 'min:0', 'max:3650']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->management->expiringDocuments((int) $request->validated('within_days'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SiteDocument::class`
- **Service / Action Calls**: `$this->management->expiringDocuments()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/construction-trades/site-documents/{id}`

- **Route Name**: `api.v1.construction-trades.site-documents.destroy`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SiteLogController@destroyDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $document`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/sites/{id}/diary`

- **Route Name**: `api.v1.construction-trades.sites.diary.index`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SiteLogController@diary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/sites/{id}/diary`

- **Route Name**: `api.v1.construction-trades.sites.diary.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SiteLogController@storeDiary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SiteManagementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.construction-trades.', '', (string) $this->route()?->getName())) {
    'subcontractors.store', 'subcontractors.update' => ['name' => [$presence, 'string', 'max:190'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'tax_id' => ['sometimes', 'nullable', 'string', 'max:40'], 'trade' => ['sometimes', 'nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(Subcontractor::Statuses)], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'sites.subcontracts.store' => ['subcontractor_id' => ['required', 'uuid', $this->tenantOwns('ct_subcontractors')], 'bid_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_bids')], 'description' => ['required', 'string', 'max:500'], 'contract_amount' => ['required', 'decimal:0,2', 'gt:0'], 'starts_on' => ['sometimes', 'nullable', 'date'], 'ends_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']],
    'subcontracts.certifications.store' => ['certified_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'description' => ['required', 'string', 'max:500']],
    'subcontracts.status' => ['status' => ['required', 'string', Rule::in(['completed', 'cancelled'])]],
    'sites.diary.index', 'sites.documents.index' => [],
    'sites.diary.store', 'diary.update' => ['entry_date' => $this->isMethod('POST') ? ['required', 'date'] : ['prohibited'], 'weather' => ['sometimes', 'nullable', 'string', 'max:100'], 'workers_present' => [$presence, 'integer', 'min:0', 'max:5000'], 'work_performed' => [$presence, 'string', 'max:5000'], 'incidents' => ['sometimes', 'nullable', 'string', 'max:5000']],
    'sites.documents.store' => ['kind' => ['required', 'string', Rule::in(SiteDocument::Kinds)], 'title' => ['required', 'string', 'max:255'], 'subcontractor_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_subcontractors')], 'dms_document_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')], 'issued_on' => ['sometimes', 'nullable', 'date'], 'expires_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:issued_on'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'site-documents.expiring' => ['within_days' => ['required', 'integer', 'min:0', 'max:3650']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->management->writeDiary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/sites/{id}/documents`

- **Route Name**: `api.v1.construction-trades.sites.documents.index`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SiteLogController@documents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'subcontractor'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/sites/{id}/documents`

- **Route Name**: `api.v1.construction-trades.sites.documents.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SiteLogController@storeDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SiteManagementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.construction-trades.', '', (string) $this->route()?->getName())) {
    'subcontractors.store', 'subcontractors.update' => ['name' => [$presence, 'string', 'max:190'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'tax_id' => ['sometimes', 'nullable', 'string', 'max:40'], 'trade' => ['sometimes', 'nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(Subcontractor::Statuses)], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'sites.subcontracts.store' => ['subcontractor_id' => ['required', 'uuid', $this->tenantOwns('ct_subcontractors')], 'bid_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_bids')], 'description' => ['required', 'string', 'max:500'], 'contract_amount' => ['required', 'decimal:0,2', 'gt:0'], 'starts_on' => ['sometimes', 'nullable', 'date'], 'ends_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']],
    'subcontracts.certifications.store' => ['certified_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'description' => ['required', 'string', 'max:500']],
    'subcontracts.status' => ['status' => ['required', 'string', Rule::in(['completed', 'cancelled'])]],
    'sites.diary.index', 'sites.documents.index' => [],
    'sites.diary.store', 'diary.update' => ['entry_date' => $this->isMethod('POST') ? ['required', 'date'] : ['prohibited'], 'weather' => ['sometimes', 'nullable', 'string', 'max:100'], 'workers_present' => [$presence, 'integer', 'min:0', 'max:5000'], 'work_performed' => [$presence, 'string', 'max:5000'], 'incidents' => ['sometimes', 'nullable', 'string', 'max:5000']],
    'sites.documents.store' => ['kind' => ['required', 'string', Rule::in(SiteDocument::Kinds)], 'title' => ['required', 'string', 'max:255'], 'subcontractor_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_subcontractors')], 'dms_document_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')], 'issued_on' => ['sometimes', 'nullable', 'date'], 'expires_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:issued_on'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'site-documents.expiring' => ['within_days' => ['required', 'integer', 'min:0', 'max:3650']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/sites/{id}/subcontracts`

- **Route Name**: `api.v1.construction-trades.sites.subcontracts.index`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SubcontractController@forSite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'subcontractor'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/sites/{id}/subcontracts`

- **Route Name**: `api.v1.construction-trades.sites.subcontracts.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SubcontractController@storeForSite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SiteManagementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.construction-trades.', '', (string) $this->route()?->getName())) {
    'subcontractors.store', 'subcontractors.update' => ['name' => [$presence, 'string', 'max:190'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'tax_id' => ['sometimes', 'nullable', 'string', 'max:40'], 'trade' => ['sometimes', 'nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(Subcontractor::Statuses)], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'sites.subcontracts.store' => ['subcontractor_id' => ['required', 'uuid', $this->tenantOwns('ct_subcontractors')], 'bid_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_bids')], 'description' => ['required', 'string', 'max:500'], 'contract_amount' => ['required', 'decimal:0,2', 'gt:0'], 'starts_on' => ['sometimes', 'nullable', 'date'], 'ends_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']],
    'subcontracts.certifications.store' => ['certified_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'description' => ['required', 'string', 'max:500']],
    'subcontracts.status' => ['status' => ['required', 'string', Rule::in(['completed', 'cancelled'])]],
    'sites.diary.index', 'sites.documents.index' => [],
    'sites.diary.store', 'diary.update' => ['entry_date' => $this->isMethod('POST') ? ['required', 'date'] : ['prohibited'], 'weather' => ['sometimes', 'nullable', 'string', 'max:100'], 'workers_present' => [$presence, 'integer', 'min:0', 'max:5000'], 'work_performed' => [$presence, 'string', 'max:5000'], 'incidents' => ['sometimes', 'nullable', 'string', 'max:5000']],
    'sites.documents.store' => ['kind' => ['required', 'string', Rule::in(SiteDocument::Kinds)], 'title' => ['required', 'string', 'max:255'], 'subcontractor_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_subcontractors')], 'dms_document_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')], 'issued_on' => ['sometimes', 'nullable', 'date'], 'expires_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:issued_on'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'site-documents.expiring' => ['within_days' => ['required', 'integer', 'min:0', 'max:3650']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'subcontractor'`
- **Service / Action Calls**: `$this->management->createSubcontract()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/sites/{id}/worker-access`

- **Route Name**: `api.v1.construction-trades.sites.worker-access`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SiteLogController@workerAccess`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SiteWorkerAccessRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `access_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->management->assertWorkerAccess($site, (string) $request->validated('employee_id'), $request->validated('access_date'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->management->assertWorkerAccess()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/subcontractors`

- **Route Name**: `api.v1.construction-trades.subcontractors.index`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SubcontractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Subcontractor::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/subcontractors`

- **Route Name**: `api.v1.construction-trades.subcontractors.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SubcontractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SiteManagementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.construction-trades.', '', (string) $this->route()?->getName())) {
    'subcontractors.store', 'subcontractors.update' => ['name' => [$presence, 'string', 'max:190'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'tax_id' => ['sometimes', 'nullable', 'string', 'max:40'], 'trade' => ['sometimes', 'nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(Subcontractor::Statuses)], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'sites.subcontracts.store' => ['subcontractor_id' => ['required', 'uuid', $this->tenantOwns('ct_subcontractors')], 'bid_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_bids')], 'description' => ['required', 'string', 'max:500'], 'contract_amount' => ['required', 'decimal:0,2', 'gt:0'], 'starts_on' => ['sometimes', 'nullable', 'date'], 'ends_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']],
    'subcontracts.certifications.store' => ['certified_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'description' => ['required', 'string', 'max:500']],
    'subcontracts.status' => ['status' => ['required', 'string', Rule::in(['completed', 'cancelled'])]],
    'sites.diary.index', 'sites.documents.index' => [],
    'sites.diary.store', 'diary.update' => ['entry_date' => $this->isMethod('POST') ? ['required', 'date'] : ['prohibited'], 'weather' => ['sometimes', 'nullable', 'string', 'max:100'], 'workers_present' => [$presence, 'integer', 'min:0', 'max:5000'], 'work_performed' => [$presence, 'string', 'max:5000'], 'incidents' => ['sometimes', 'nullable', 'string', 'max:5000']],
    'sites.documents.store' => ['kind' => ['required', 'string', Rule::in(SiteDocument::Kinds)], 'title' => ['required', 'string', 'max:255'], 'subcontractor_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_subcontractors')], 'dms_document_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')], 'issued_on' => ['sometimes', 'nullable', 'date'], 'expires_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:issued_on'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'site-documents.expiring' => ['within_days' => ['required', 'integer', 'min:0', 'max:3650']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Subcontractor::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/construction-trades/subcontractors/{id}`

- **Route Name**: `api.v1.construction-trades.subcontractors.update`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SubcontractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SiteManagementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.construction-trades.', '', (string) $this->route()?->getName())) {
    'subcontractors.store', 'subcontractors.update' => ['name' => [$presence, 'string', 'max:190'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'tax_id' => ['sometimes', 'nullable', 'string', 'max:40'], 'trade' => ['sometimes', 'nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(Subcontractor::Statuses)], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'sites.subcontracts.store' => ['subcontractor_id' => ['required', 'uuid', $this->tenantOwns('ct_subcontractors')], 'bid_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_bids')], 'description' => ['required', 'string', 'max:500'], 'contract_amount' => ['required', 'decimal:0,2', 'gt:0'], 'starts_on' => ['sometimes', 'nullable', 'date'], 'ends_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']],
    'subcontracts.certifications.store' => ['certified_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'description' => ['required', 'string', 'max:500']],
    'subcontracts.status' => ['status' => ['required', 'string', Rule::in(['completed', 'cancelled'])]],
    'sites.diary.index', 'sites.documents.index' => [],
    'sites.diary.store', 'diary.update' => ['entry_date' => $this->isMethod('POST') ? ['required', 'date'] : ['prohibited'], 'weather' => ['sometimes', 'nullable', 'string', 'max:100'], 'workers_present' => [$presence, 'integer', 'min:0', 'max:5000'], 'work_performed' => [$presence, 'string', 'max:5000'], 'incidents' => ['sometimes', 'nullable', 'string', 'max:5000']],
    'sites.documents.store' => ['kind' => ['required', 'string', Rule::in(SiteDocument::Kinds)], 'title' => ['required', 'string', 'max:255'], 'subcontractor_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_subcontractors')], 'dms_document_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')], 'issued_on' => ['sometimes', 'nullable', 'date'], 'expires_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:issued_on'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'site-documents.expiring' => ['within_days' => ['required', 'integer', 'min:0', 'max:3650']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $subcontractor`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/subcontracts/{id}`

- **Route Name**: `api.v1.construction-trades.subcontracts.show`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SubcontractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['subcontractor', 'certifications']`
- **Service / Action Calls**: `$this->management->subcontractTotals()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/subcontracts/{id}/certifications`

- **Route Name**: `api.v1.construction-trades.subcontracts.certifications.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SubcontractController@certify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SiteManagementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.construction-trades.', '', (string) $this->route()?->getName())) {
    'subcontractors.store', 'subcontractors.update' => ['name' => [$presence, 'string', 'max:190'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'tax_id' => ['sometimes', 'nullable', 'string', 'max:40'], 'trade' => ['sometimes', 'nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(Subcontractor::Statuses)], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'sites.subcontracts.store' => ['subcontractor_id' => ['required', 'uuid', $this->tenantOwns('ct_subcontractors')], 'bid_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_bids')], 'description' => ['required', 'string', 'max:500'], 'contract_amount' => ['required', 'decimal:0,2', 'gt:0'], 'starts_on' => ['sometimes', 'nullable', 'date'], 'ends_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']],
    'subcontracts.certifications.store' => ['certified_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'description' => ['required', 'string', 'max:500']],
    'subcontracts.status' => ['status' => ['required', 'string', Rule::in(['completed', 'cancelled'])]],
    'sites.diary.index', 'sites.documents.index' => [],
    'sites.diary.store', 'diary.update' => ['entry_date' => $this->isMethod('POST') ? ['required', 'date'] : ['prohibited'], 'weather' => ['sometimes', 'nullable', 'string', 'max:100'], 'workers_present' => [$presence, 'integer', 'min:0', 'max:5000'], 'work_performed' => [$presence, 'string', 'max:5000'], 'incidents' => ['sometimes', 'nullable', 'string', 'max:5000']],
    'sites.documents.store' => ['kind' => ['required', 'string', Rule::in(SiteDocument::Kinds)], 'title' => ['required', 'string', 'max:255'], 'subcontractor_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_subcontractors')], 'dms_document_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')], 'issued_on' => ['sometimes', 'nullable', 'date'], 'expires_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:issued_on'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'site-documents.expiring' => ['within_days' => ['required', 'integer', 'min:0', 'max:3650']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->management->certify()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/subcontracts/{id}/status`

- **Route Name**: `api.v1.construction-trades.subcontracts.status`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\SubcontractController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SiteManagementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.construction-trades.', '', (string) $this->route()?->getName())) {
    'subcontractors.store', 'subcontractors.update' => ['name' => [$presence, 'string', 'max:190'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'tax_id' => ['sometimes', 'nullable', 'string', 'max:40'], 'trade' => ['sometimes', 'nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(Subcontractor::Statuses)], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'sites.subcontracts.store' => ['subcontractor_id' => ['required', 'uuid', $this->tenantOwns('ct_subcontractors')], 'bid_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_bids')], 'description' => ['required', 'string', 'max:500'], 'contract_amount' => ['required', 'decimal:0,2', 'gt:0'], 'starts_on' => ['sometimes', 'nullable', 'date'], 'ends_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']],
    'subcontracts.certifications.store' => ['certified_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'description' => ['required', 'string', 'max:500']],
    'subcontracts.status' => ['status' => ['required', 'string', Rule::in(['completed', 'cancelled'])]],
    'sites.diary.index', 'sites.documents.index' => [],
    'sites.diary.store', 'diary.update' => ['entry_date' => $this->isMethod('POST') ? ['required', 'date'] : ['prohibited'], 'weather' => ['sometimes', 'nullable', 'string', 'max:100'], 'workers_present' => [$presence, 'integer', 'min:0', 'max:5000'], 'work_performed' => [$presence, 'string', 'max:5000'], 'incidents' => ['sometimes', 'nullable', 'string', 'max:5000']],
    'sites.documents.store' => ['kind' => ['required', 'string', Rule::in(SiteDocument::Kinds)], 'title' => ['required', 'string', 'max:255'], 'subcontractor_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('ct_subcontractors')], 'dms_document_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')], 'issued_on' => ['sometimes', 'nullable', 'date'], 'expires_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:issued_on'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'site-documents.expiring' => ['within_days' => ['required', 'integer', 'min:0', 'max:3650']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->management->closeSubcontract()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/work-cycles`

- **Route Name**: `api.v1.construction-trades.work-cycles.index`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\WorkCycleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WorkCycle::class`
- **Eager Loading (`with`/`load`)**: `'steps'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction-trades/work-cycles`

- **Route Name**: `api.v1.construction-trades.work-cycles.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\WorkCycleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SaveWorkCycleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150']`
    - `unit`: `['required', 'string', 'max:10']`
    - `descriptions`: `['required', 'array:de,fr,it,en', 'min:1']`
    - `descriptions.*`: `['string', 'max:4000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `steps`: `['required', 'array', 'min:1', 'max:50']`
    - `steps.*.price_item_id`: `['nullable', 'uuid', $this->tenantExists('ct_price_items')]`
    - `steps.*.descriptions`: `['required', 'array:de,fr,it,en', 'min:1']`
    - `steps.*.descriptions.*`: `['string', 'max:4000']`
    - `steps.*.quantity_factor`: `['nullable', 'decimal:0,4', 'gt:0']`
    - `steps.*.unit_price`: `['required', 'decimal:0,4', 'min:0']`
    - `steps.*.labour_minutes`: `['nullable', 'decimal:0,2', 'min:0']`
    - `steps.*.material_cost`: `['nullable', 'decimal:0,4', 'min:0']`
    - `steps.*.machine_cost`: `['nullable', 'decimal:0,4', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Policy / Authorize**: `'create', WorkCycle::class`
- **Eager Loading (`with`/`load`)**: `'steps'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction-trades/work-cycles/{id}`

- **Route Name**: `api.v1.construction-trades.work-cycles.show`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\WorkCycleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction_trades`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConstructionTrades\Http\Resources\TradesResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $cycle`
- **Eager Loading (`with`/`load`)**: `'steps'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction/sites`

- **Route Name**: `api.v1.construction.sites.store`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\ConstructionSiteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SaveConstructionSiteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `client_id`: `[$presence, 'uuid', $this->tenantOwns('contacts')]`
    - `code`: `[$presence, 'string', 'max:50', Rule::unique('construction_sites', 'code')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `name`: `[$presence, 'string', 'max:255']`
    - `address`: `[$presence, 'string', 'max:255']`
    - `sia_norm_reference`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `npk_code`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `start_date`: `['sometimes', 'nullable', 'date']`
    - `estimated_end_date`: `['sometimes', 'nullable', 'date', 'after_or_equal:start_date']`
    - `status`: `['sometimes', Rule::in(self::Statuses)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Illuminate\Http\Resources\Json\JsonResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ConstructionSite::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction/sites/{id}`

- **Route Name**: `api.v1.construction.sites.show`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\ConstructionSiteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Illuminate\Http\Resources\Json\JsonResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'client'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/construction/sites/{id}`

- **Route Name**: `api.v1.construction.sites.update`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\ConstructionSiteController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SaveConstructionSiteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `client_id`: `[$presence, 'uuid', $this->tenantOwns('contacts')]`
    - `code`: `[$presence, 'string', 'max:50', Rule::unique('construction_sites', 'code')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `name`: `[$presence, 'string', 'max:255']`
    - `address`: `[$presence, 'string', 'max:255']`
    - `sia_norm_reference`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `npk_code`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `start_date`: `['sometimes', 'nullable', 'date']`
    - `estimated_end_date`: `['sometimes', 'nullable', 'date', 'after_or_equal:start_date']`
    - `status`: `['sometimes', Rule::in(self::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Illuminate\Http\Resources\Json\JsonResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/construction/sites/{id}`

- **Route Name**: `api.v1.construction.sites.patch`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\ConstructionSiteController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConstructionTrades\Http\Requests\SaveConstructionSiteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `client_id`: `[$presence, 'uuid', $this->tenantOwns('contacts')]`
    - `code`: `[$presence, 'string', 'max:50', Rule::unique('construction_sites', 'code')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `name`: `[$presence, 'string', 'max:255']`
    - `address`: `[$presence, 'string', 'max:255']`
    - `sia_norm_reference`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `npk_code`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `start_date`: `['sometimes', 'nullable', 'date']`
    - `estimated_end_date`: `['sometimes', 'nullable', 'date', 'after_or_equal:start_date']`
    - `status`: `['sometimes', Rule::in(self::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Illuminate\Http\Resources\Json\JsonResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/construction/sites/{id}`

- **Route Name**: `api.v1.construction.sites.destroy`
- **Action**: `Modules\ConstructionTrades\Http\Controllers\ConstructionSiteController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($site->progressBillings()->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

