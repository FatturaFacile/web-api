# Modulo: EYEWEAR MANUFACTURING

Totale endpoint: **49**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `PUT` | `/api/v1/eyewear/bom-rules/{id}` | `eyewear.bom-rules.update` | `Modules\EyewearManufacturing\Http\Controllers\BomController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `DELETE` | `/api/v1/eyewear/bom-rules/{id}` | `eyewear.bom-rules.destroy` | `Modules\EyewearManufacturing\Http\Controllers\BomController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `DELETE` | `/api/v1/eyewear/calibers/{id}` | `eyewear.calibers.destroy` | `Modules\EyewearManufacturing\Http\Controllers\ModelController@destroyCaliber` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `PUT` | `/api/v1/eyewear/colorways/{id}` | `eyewear.colorways.update` | `Modules\EyewearManufacturing\Http\Controllers\ModelController@updateColorway` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `DELETE` | `/api/v1/eyewear/colorways/{id}` | `eyewear.colorways.destroy` | `Modules\EyewearManufacturing\Http\Controllers\ModelController@destroyColorway` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/compliance` | `eyewear.compliance.index` | `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/compliance/generate` | `eyewear.compliance.generate` | `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/compliance/{id}` | `eyewear.compliance.show` | `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/compliance/{id}/declaration` | `eyewear.compliance.declaration` | `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@declaration` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/compliance/{id}/leaflet` | `eyewear.compliance.leaflet` | `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@leaflet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/compliance/{id}/udi-labels` | `eyewear.compliance.labels` | `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@labels` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/dashboard/stats` | `eyewear.dashboard.stats` | `Modules\EyewearManufacturing\Http\Controllers\OverviewController@stats` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/lots` | `eyewear.lots.index` | `Modules\EyewearManufacturing\Http\Controllers\LotController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/lots` | `eyewear.lots.store` | `Modules\EyewearManufacturing\Http\Controllers\LotController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/lots/explode` | `eyewear.lots.explode` | `Modules\EyewearManufacturing\Http\Controllers\LotController@explode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/lots/{id}` | `eyewear.lots.show` | `Modules\EyewearManufacturing\Http\Controllers\LotController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/lots/{id}/laser-export` | `eyewear.lots.laser-export` | `Modules\EyewearManufacturing\Http\Controllers\LotController@laserExport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/lots/{id}/transfer` | `eyewear.lots.transfer` | `Modules\EyewearManufacturing\Http\Controllers\LotController@transfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/models` | `eyewear.models.index` | `Modules\EyewearManufacturing\Http\Controllers\ModelController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/models` | `eyewear.models.store` | `Modules\EyewearManufacturing\Http\Controllers\ModelController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/models/{id}` | `eyewear.models.show` | `Modules\EyewearManufacturing\Http\Controllers\ModelController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `PUT` | `/api/v1/eyewear/models/{id}` | `eyewear.models.update` | `Modules\EyewearManufacturing\Http\Controllers\ModelController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `DELETE` | `/api/v1/eyewear/models/{id}` | `eyewear.models.destroy` | `Modules\EyewearManufacturing\Http\Controllers\ModelController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/models/{id}/bom-matrix` | `eyewear.bom-matrix` | `Modules\EyewearManufacturing\Http\Controllers\BomController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/models/{id}/bom-rules` | `eyewear.bom-rules.index` | `Modules\EyewearManufacturing\Http\Controllers\BomController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/models/{id}/bom-rules` | `eyewear.bom-rules.store` | `Modules\EyewearManufacturing\Http\Controllers\BomController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/models/{id}/calibers` | `eyewear.calibers.store` | `Modules\EyewearManufacturing\Http\Controllers\ModelController@addCaliber` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/models/{id}/colorways` | `eyewear.colorways.store` | `Modules\EyewearManufacturing\Http\Controllers\ModelController@storeColorway` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/models/{id}/laser-preview` | `eyewear.laser-preview` | `Modules\EyewearManufacturing\Http\Controllers\VariantController@laserPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/models/{id}/variants/generate` | `eyewear.variants.generate` | `Modules\EyewearManufacturing\Http\Controllers\VariantController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/pop-rules` | `eyewear.pop-rules.index` | `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@popRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/pop-rules` | `eyewear.pop-rules.store` | `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@storePopRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `PUT` | `/api/v1/eyewear/pop-rules/{id}` | `eyewear.pop-rules.update` | `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@updatePopRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `DELETE` | `/api/v1/eyewear/pop-rules/{id}` | `eyewear.pop-rules.destroy` | `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@destroyPopRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/reference` | `eyewear.reference` | `Modules\EyewearManufacturing\Http\Controllers\OverviewController@reference` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/sample-bags` | `eyewear.sample-bags.index` | `Modules\EyewearManufacturing\Http\Controllers\SampleBagController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/sample-bags` | `eyewear.sample-bags.store` | `Modules\EyewearManufacturing\Http\Controllers\SampleBagController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/sample-bags/{id}` | `eyewear.sample-bags.show` | `Modules\EyewearManufacturing\Http\Controllers\SampleBagController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/sample-bags/{id}/reconcile` | `eyewear.sample-bags.reconcile` | `Modules\EyewearManufacturing\Http\Controllers\SampleBagController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/trade-fair/catalog` | `eyewear.trade-fair.catalog` | `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/trade-fair/lookup` | `eyewear.trade-fair.lookup` | `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/trade-fair/orders` | `eyewear.trade-fair.orders.index` | `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@orders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/trade-fair/orders` | `eyewear.trade-fair.orders.store` | `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/trade-fair/orders/{id}` | `eyewear.trade-fair.orders.show` | `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@showOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `POST` | `/api/v1/eyewear/trade-fair/preview` | `eyewear.trade-fair.preview` | `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/transfers/{id}/ddt` | `eyewear.transfers.ddt` | `Modules\EyewearManufacturing\Http\Controllers\LotController@ddt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/variants` | `eyewear.variants.index` | `Modules\EyewearManufacturing\Http\Controllers\VariantController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `PUT` | `/api/v1/eyewear/variants/{id}` | `eyewear.variants.update` | `Modules\EyewearManufacturing\Http\Controllers\VariantController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |
| `GET|HEAD` | `/api/v1/eyewear/work-in-progress` | `eyewear.wip` | `Modules\EyewearManufacturing\Http\Controllers\OverviewController@workInProgress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `PUT /api/v1/eyewear/bom-rules/{id}`

- **Route Name**: `eyewear.bom-rules.update`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\BomController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\SaveBomRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `colorway_id`: `['nullable', 'uuid', $this->inTenant('eyewear_colorways')]`
    - `caliber_id`: `['nullable', 'uuid', $this->inTenant('eyewear_caliber_sizes')]`
    - `component_type`: `['required', Rule::in(BomComponentType::values())]`
    - `component_code`: `['required', 'string', 'max:80']`
    - `description`: `['nullable', 'string', 'max:200']`
    - `product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `thickness_mm`: `['nullable', 'numeric', 'min:0.1', 'max:30']`
    - `quantity_per_unit`: `['required', 'numeric', 'gt:0', 'max:100000']`
    - `yield_factor`: `['nullable', 'numeric', 'gt:0', 'max:1']`
    - `unit`: `['nullable', 'string', 'max:12']`
    - `galvanic_finish`: `['nullable', Rule::in(GalvanicFinish::values())]`
    - `surface_treatment_ref`: `['nullable', 'uuid']`
    - `stock_on_hand`: `['nullable', 'integer', 'min:0', 'max:100000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\BomRuleResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `colorway_id`: `$this->colorway_id`
  - `caliber_id`: `$this->caliber_id`
  - `component_type`: `$this->component_type->value`
  - `component_code`: `$this->component_code`
  - `description`: `$this->description`
  - `product_id`: `$this->product_id`
  - `thickness_mm`: `$this->thickness_mm`
  - `quantity_per_unit`: `$this->quantity_per_unit`
  - `yield_factor`: `$this->yield_factor`
  - `unit`: `$this->unit`
  - `galvanic_finish`: `$this->galvanic_finish`
  - `surface_treatment_ref`: `$this->surface_treatment_ref`
  - `stock_on_hand`: `$this->stock_on_hand`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/eyewear/bom-rules/{id}`

- **Route Name**: `eyewear.bom-rules.destroy`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\BomController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('bom_rule_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/eyewear/calibers/{id}`

- **Route Name**: `eyewear.calibers.destroy`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ModelController@destroyCaliber`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('caliber_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eyewear/colorways/{id}`

- **Route Name**: `eyewear.colorways.update`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ModelController@updateColorway`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\SaveColorwayRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:20', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `name`: `['required', 'string', 'max:80']`
    - `front_color`: `['nullable', 'string', 'max:60']`
    - `temple_color`: `['nullable', 'string', 'max:60']`
    - `front_image_url`: `['nullable', 'url', 'max:500']`
    - `three_quarter_image_url`: `['nullable', 'url', 'max:500']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\ColorwayResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `front_color`: `$this->front_color`
  - `temple_color`: `$this->temple_color`
  - `front_image_url`: `$this->front_image_url`
  - `three_quarter_image_url`: `$this->three_quarter_image_url`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/eyewear/colorways/{id}`

- **Route Name**: `eyewear.colorways.destroy`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ModelController@destroyColorway`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('colorway_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/compliance`

- **Route Name**: `eyewear.compliance.index`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\ComplianceRecordResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model_name`: `$this->relationLoaded('model') ? $this->model?->name : null`
  - `framework`: `$this->framework->value`
  - `standard`: `$this->standard`
  - `filter_category`: `$this->filter_category`
  - `declaration_number`: `$this->declaration_number`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `declaration`: `$this->declaration`
  - `udi_labels_count`: `count($this->udi_labels ?? [])`
  - `leaflet_locales`: `array_keys($this->leaflet ?? [])`
  - `udi_labels`: `$this->when($request->route('id') !== null, $this->udi_labels)`
  - `leaflet`: `$this->when($request->route('id') !== null, $this->leaflet)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eyewear/compliance/generate`

- **Route Name**: `eyewear.compliance.generate`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\GenerateComplianceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `model_id`: `['required', 'uuid', $this->inTenant('eyewear_collection_models')]`
    - `issued_on`: `['nullable', 'date']`
    - `locales`: `['nullable', 'array', 'max:4']`
    - `locales.*`: `['string', Rule::in((array) config('eyewear.leaflet_locales'))]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\ComplianceRecordResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model_name`: `$this->relationLoaded('model') ? $this->model?->name : null`
  - `framework`: `$this->framework->value`
  - `standard`: `$this->standard`
  - `filter_category`: `$this->filter_category`
  - `declaration_number`: `$this->declaration_number`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `declaration`: `$this->declaration`
  - `udi_labels_count`: `count($this->udi_labels ?? [])`
  - `leaflet_locales`: `array_keys($this->leaflet ?? [])`
  - `udi_labels`: `$this->when($request->route('id') !== null, $this->udi_labels)`
  - `leaflet`: `$this->when($request->route('id') !== null, $this->leaflet)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/compliance/{id}`

- **Route Name**: `eyewear.compliance.show`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\ComplianceRecordResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model_name`: `$this->relationLoaded('model') ? $this->model?->name : null`
  - `framework`: `$this->framework->value`
  - `standard`: `$this->standard`
  - `filter_category`: `$this->filter_category`
  - `declaration_number`: `$this->declaration_number`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `declaration`: `$this->declaration`
  - `udi_labels_count`: `count($this->udi_labels ?? [])`
  - `leaflet_locales`: `array_keys($this->leaflet ?? [])`
  - `udi_labels`: `$this->when($request->route('id') !== null, $this->udi_labels)`
  - `leaflet`: `$this->when($request->route('id') !== null, $this->leaflet)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/compliance/{id}/declaration`

- **Route Name**: `eyewear.compliance.declaration`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@declaration`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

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

### `GET|HEAD /api/v1/eyewear/compliance/{id}/leaflet`

- **Route Name**: `eyewear.compliance.leaflet`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@leaflet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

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

### `GET|HEAD /api/v1/eyewear/compliance/{id}/udi-labels`

- **Route Name**: `eyewear.compliance.labels`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ComplianceController@labels`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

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

### `GET|HEAD /api/v1/eyewear/dashboard/stats`

- **Route Name**: `eyewear.dashboard.stats`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\OverviewController@stats`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->stats(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/lots`

- **Route Name**: `eyewear.lots.index`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\LotController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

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

### `POST /api/v1/eyewear/lots`

- **Route Name**: `eyewear.lots.store`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\LotController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\LaunchLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `model_id`: `['required', 'uuid', $this->inTenant('eyewear_collection_models')]`
    - `colorway_id`: `['required', 'uuid', $this->inTenant('eyewear_colorways')]`
    - `caliber_id`: `['required', 'uuid', $this->inTenant('eyewear_caliber_sizes')]`
    - `quantity`: `['required', 'integer', 'min:1', 'max:1000000']`
    - `lens_type`: `['nullable', Rule::in(LensType::values())]`
    - `planned_start`: `['nullable', 'date']`
    - `allow_shortfall`: `['nullable', 'boolean']`
    - `stages`: `['nullable', 'array', 'max:7']`
    - `stages.*.stage`: `['required', Rule::in(ProductionStage::values())]`
    - `stages.*.subcontractor_contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\ProductionLotResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_id`: `$this->model_id`
  - `colorway_id`: `$this->colorway_id`
  - `caliber_id`: `$this->caliber_id`
  - `model_name`: `$this->relationLoaded('model') ? $this->model?->name : null`
  - `colorway_code`: `$this->relationLoaded('colorway') ? $this->colorway?->code : null`
  - `caliber_label`: `$this->relationLoaded('caliber') ? $this->caliber?->label : null`
  - `lens_type`: `$this->lens_type`
  - `quantity_planned`: `$this->quantity_planned`
  - `quantity_start`: `$this->quantity_start`
  - `quantity_good`: `$this->quantity_good`
  - `quantity_scrap`: `$this->quantity_scrap`
  - `status`: `$this->status->value`
  - `current_stage`: `$this->current_stage`
  - `planned_start`: `$this->planned_start?->toDateString()`
  - `eta`: `$this->eta?->toDateString()`
  - `requirements`: `$this->requirements ?? []`
  - `shortfalls`: `$this->shortfalls ?? []`
  - `stages`: `$this->relationLoaded('stages') ? LotStageResource::collection($this->stages->sortBy('sequence')->values()) : []`
  - `transfers`: `$this->relationLoaded('transfers') ? StageTransferResource::collection($this->transfers->sortBy('created_at')->values()) : []`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\LotStageResource`**:
    - `id`: `$this->id`
    - `lot_id`: `$this->lot_id`
    - `sequence`: `$this->sequence`
    - `stage`: `$this->stage->value`
    - `status`: `$this->status->value`
    - `subcontractor_contact_id`: `$this->subcontractor_contact_id`
    - `subcontractor_name`: `$this->relationLoaded('subcontractor') ? ContactLabel::of($this->subcontractor) : null`
    - `quantity_in`: `$this->quantity_in`
    - `quantity_out`: `$this->quantity_out`
    - `scrap_quantity`: `$this->scrap_quantity`
    - `scrap_percent`: `$this->scrap_percent`
    - `expected_scrap_percent`: `$this->expected_scrap_percent`
    - `scrap_variance`: `round(max(0.0, (float) $this->scrap_percent - (float) $this->expected_scrap_percent), 2)`
    - `scrap_alert`: `$this->status === StageStatus::DONE && (float) $this->scrap_percent - (float) $this->expected_scrap_percent > (float) config('eyewear.scrap_variance_alert_points')`
    - `expected_end`: `$this->expected_end?->toDateString()`
    - `started_at`: `$this->started_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\StageTransferResource`**:
    - `id`: `$this->id`
    - `lot_id`: `$this->lot_id`
    - `from_stage_id`: `$this->from_stage_id`
    - `to_stage_id`: `$this->to_stage_id`
    - `from_contact_id`: `$this->from_contact_id`
    - `to_contact_id`: `$this->to_contact_id`
    - `from_name`: `$this->relationLoaded('fromContact') ? ContactLabel::of($this->fromContact) : null`
    - `to_name`: `$this->relationLoaded('toContact') ? ContactLabel::of($this->toContact) : null`
    - `quantity`: `$this->quantity`
    - `scrap_quantity`: `$this->scrap_quantity`
    - `ddt_type`: `$this->ddt_type->value`
    - `ddt_number`: `$this->ddt_number`
    - `issued_at`: `$this->issued_at?->toIso8601String()`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/eyewear/lots/explode`

- **Route Name**: `eyewear.lots.explode`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\LotController@explode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\LaunchLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `model_id`: `['required', 'uuid', $this->inTenant('eyewear_collection_models')]`
    - `colorway_id`: `['required', 'uuid', $this->inTenant('eyewear_colorways')]`
    - `caliber_id`: `['required', 'uuid', $this->inTenant('eyewear_caliber_sizes')]`
    - `quantity`: `['required', 'integer', 'min:1', 'max:1000000']`
    - `lens_type`: `['nullable', Rule::in(LensType::values())]`
    - `planned_start`: `['nullable', 'date']`
    - `allow_shortfall`: `['nullable', 'boolean']`
    - `stages`: `['nullable', 'array', 'max:7']`
    - `stages.*.stage`: `['required', Rule::in(ProductionStage::values())]`
    - `stages.*.subcontractor_contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/lots/{id}`

- **Route Name**: `eyewear.lots.show`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\LotController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\ProductionLotResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_id`: `$this->model_id`
  - `colorway_id`: `$this->colorway_id`
  - `caliber_id`: `$this->caliber_id`
  - `model_name`: `$this->relationLoaded('model') ? $this->model?->name : null`
  - `colorway_code`: `$this->relationLoaded('colorway') ? $this->colorway?->code : null`
  - `caliber_label`: `$this->relationLoaded('caliber') ? $this->caliber?->label : null`
  - `lens_type`: `$this->lens_type`
  - `quantity_planned`: `$this->quantity_planned`
  - `quantity_start`: `$this->quantity_start`
  - `quantity_good`: `$this->quantity_good`
  - `quantity_scrap`: `$this->quantity_scrap`
  - `status`: `$this->status->value`
  - `current_stage`: `$this->current_stage`
  - `planned_start`: `$this->planned_start?->toDateString()`
  - `eta`: `$this->eta?->toDateString()`
  - `requirements`: `$this->requirements ?? []`
  - `shortfalls`: `$this->shortfalls ?? []`
  - `stages`: `$this->relationLoaded('stages') ? LotStageResource::collection($this->stages->sortBy('sequence')->values()) : []`
  - `transfers`: `$this->relationLoaded('transfers') ? StageTransferResource::collection($this->transfers->sortBy('created_at')->values()) : []`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\LotStageResource`**:
    - `id`: `$this->id`
    - `lot_id`: `$this->lot_id`
    - `sequence`: `$this->sequence`
    - `stage`: `$this->stage->value`
    - `status`: `$this->status->value`
    - `subcontractor_contact_id`: `$this->subcontractor_contact_id`
    - `subcontractor_name`: `$this->relationLoaded('subcontractor') ? ContactLabel::of($this->subcontractor) : null`
    - `quantity_in`: `$this->quantity_in`
    - `quantity_out`: `$this->quantity_out`
    - `scrap_quantity`: `$this->scrap_quantity`
    - `scrap_percent`: `$this->scrap_percent`
    - `expected_scrap_percent`: `$this->expected_scrap_percent`
    - `scrap_variance`: `round(max(0.0, (float) $this->scrap_percent - (float) $this->expected_scrap_percent), 2)`
    - `scrap_alert`: `$this->status === StageStatus::DONE && (float) $this->scrap_percent - (float) $this->expected_scrap_percent > (float) config('eyewear.scrap_variance_alert_points')`
    - `expected_end`: `$this->expected_end?->toDateString()`
    - `started_at`: `$this->started_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\StageTransferResource`**:
    - `id`: `$this->id`
    - `lot_id`: `$this->lot_id`
    - `from_stage_id`: `$this->from_stage_id`
    - `to_stage_id`: `$this->to_stage_id`
    - `from_contact_id`: `$this->from_contact_id`
    - `to_contact_id`: `$this->to_contact_id`
    - `from_name`: `$this->relationLoaded('fromContact') ? ContactLabel::of($this->fromContact) : null`
    - `to_name`: `$this->relationLoaded('toContact') ? ContactLabel::of($this->toContact) : null`
    - `quantity`: `$this->quantity`
    - `scrap_quantity`: `$this->scrap_quantity`
    - `ddt_type`: `$this->ddt_type->value`
    - `ddt_number`: `$this->ddt_number`
    - `issued_at`: `$this->issued_at?->toIso8601String()`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/lots/{id}/laser-export`

- **Route Name**: `eyewear.lots.laser-export`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\LotController@laserExport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format` (default: `'CSV'`)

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

### `POST /api/v1/eyewear/lots/{id}/transfer`

- **Route Name**: `eyewear.lots.transfer`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\LotController@transfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\TransferStageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stage_id`: `['required', 'uuid', $this->inTenant('eyewear_lot_stages')]`
    - `quantity_out`: `['required', 'integer', 'min:1', 'max:1000000']`
    - `scrap_quantity`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `next_subcontractor_contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `direct`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:300']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\StageTransferResource`
  - `id`: `$this->id`
  - `lot_id`: `$this->lot_id`
  - `from_stage_id`: `$this->from_stage_id`
  - `to_stage_id`: `$this->to_stage_id`
  - `from_contact_id`: `$this->from_contact_id`
  - `to_contact_id`: `$this->to_contact_id`
  - `from_name`: `$this->relationLoaded('fromContact') ? ContactLabel::of($this->fromContact) : null`
  - `to_name`: `$this->relationLoaded('toContact') ? ContactLabel::of($this->toContact) : null`
  - `quantity`: `$this->quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `ddt_type`: `$this->ddt_type->value`
  - `ddt_number`: `$this->ddt_number`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `notes`: `$this->notes`
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\LotStageResource`
  - `id`: `$this->id`
  - `lot_id`: `$this->lot_id`
  - `sequence`: `$this->sequence`
  - `stage`: `$this->stage->value`
  - `status`: `$this->status->value`
  - `subcontractor_contact_id`: `$this->subcontractor_contact_id`
  - `subcontractor_name`: `$this->relationLoaded('subcontractor') ? ContactLabel::of($this->subcontractor) : null`
  - `quantity_in`: `$this->quantity_in`
  - `quantity_out`: `$this->quantity_out`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `scrap_percent`: `$this->scrap_percent`
  - `expected_scrap_percent`: `$this->expected_scrap_percent`
  - `scrap_variance`: `round(max(0.0, (float) $this->scrap_percent - (float) $this->expected_scrap_percent), 2)`
  - `scrap_alert`: `$this->status === StageStatus::DONE && (float) $this->scrap_percent - (float) $this->expected_scrap_percent > (float) config('eyewear.scrap_variance_alert_points')`
  - `expected_end`: `$this->expected_end?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\ProductionLotResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `model_id`: `$this->model_id`
  - `colorway_id`: `$this->colorway_id`
  - `caliber_id`: `$this->caliber_id`
  - `model_name`: `$this->relationLoaded('model') ? $this->model?->name : null`
  - `colorway_code`: `$this->relationLoaded('colorway') ? $this->colorway?->code : null`
  - `caliber_label`: `$this->relationLoaded('caliber') ? $this->caliber?->label : null`
  - `lens_type`: `$this->lens_type`
  - `quantity_planned`: `$this->quantity_planned`
  - `quantity_start`: `$this->quantity_start`
  - `quantity_good`: `$this->quantity_good`
  - `quantity_scrap`: `$this->quantity_scrap`
  - `status`: `$this->status->value`
  - `current_stage`: `$this->current_stage`
  - `planned_start`: `$this->planned_start?->toDateString()`
  - `eta`: `$this->eta?->toDateString()`
  - `requirements`: `$this->requirements ?? []`
  - `shortfalls`: `$this->shortfalls ?? []`
  - `stages`: `$this->relationLoaded('stages') ? LotStageResource::collection($this->stages->sortBy('sequence')->values()) : []`
  - `transfers`: `$this->relationLoaded('transfers') ? StageTransferResource::collection($this->transfers->sortBy('created_at')->values()) : []`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\LotStageResource`**:
    - `id`: `$this->id`
    - `lot_id`: `$this->lot_id`
    - `sequence`: `$this->sequence`
    - `stage`: `$this->stage->value`
    - `status`: `$this->status->value`
    - `subcontractor_contact_id`: `$this->subcontractor_contact_id`
    - `subcontractor_name`: `$this->relationLoaded('subcontractor') ? ContactLabel::of($this->subcontractor) : null`
    - `quantity_in`: `$this->quantity_in`
    - `quantity_out`: `$this->quantity_out`
    - `scrap_quantity`: `$this->scrap_quantity`
    - `scrap_percent`: `$this->scrap_percent`
    - `expected_scrap_percent`: `$this->expected_scrap_percent`
    - `scrap_variance`: `round(max(0.0, (float) $this->scrap_percent - (float) $this->expected_scrap_percent), 2)`
    - `scrap_alert`: `$this->status === StageStatus::DONE && (float) $this->scrap_percent - (float) $this->expected_scrap_percent > (float) config('eyewear.scrap_variance_alert_points')`
    - `expected_end`: `$this->expected_end?->toDateString()`
    - `started_at`: `$this->started_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\StageTransferResource`**:
    - `id`: `$this->id`
    - `lot_id`: `$this->lot_id`
    - `from_stage_id`: `$this->from_stage_id`
    - `to_stage_id`: `$this->to_stage_id`
    - `from_contact_id`: `$this->from_contact_id`
    - `to_contact_id`: `$this->to_contact_id`
    - `from_name`: `$this->relationLoaded('fromContact') ? ContactLabel::of($this->fromContact) : null`
    - `to_name`: `$this->relationLoaded('toContact') ? ContactLabel::of($this->toContact) : null`
    - `quantity`: `$this->quantity`
    - `scrap_quantity`: `$this->scrap_quantity`
    - `ddt_type`: `$this->ddt_type->value`
    - `ddt_number`: `$this->ddt_number`
    - `issued_at`: `$this->issued_at?->toIso8601String()`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/models`

- **Route Name**: `eyewear.models.index`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ModelController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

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

### `POST /api/v1/eyewear/models`

- **Route Name**: `eyewear.models.store`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ModelController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\SaveModelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `name`: `['required', 'string', 'max:120']`
    - `brand`: `['required', 'string', 'max:80']`
    - `collection`: `['nullable', 'string', 'max:120']`
    - `regulatory_class`: `['required', Rule::in(RegulatoryClass::values())]`
    - `material`: `['required', Rule::in(FrameMaterial::values())]`
    - `basic_udi_di`: `['nullable', 'string', 'max:40']`
    - `eudamed_reference`: `['nullable', 'string', 'max:60']`
    - `iso_standard`: `['nullable', 'string', 'max:30']`
    - `country_of_origin`: `['nullable', Rule::in((array) config('eyewear.origins'))]`
    - `laser_template_left`: `['nullable', 'string', 'max:200']`
    - `laser_template_right`: `['nullable', 'string', 'max:200']`
    - `product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\CollectionModelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `brand`: `$this->brand`
  - `collection`: `$this->collection`
  - `regulatory_class`: `$this->regulatory_class->value`
  - `material`: `$this->material->value`
  - `basic_udi_di`: `$this->basic_udi_di`
  - `eudamed_reference`: `$this->eudamed_reference`
  - `iso_standard`: `$this->iso_standard`
  - `country_of_origin`: `$this->country_of_origin`
  - `laser_template_left`: `$this->laser_template_left`
  - `laser_template_right`: `$this->laser_template_right`
  - `product_id`: `$this->product_id`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `calibers_count`: `$this->calibers_count ?? null`
  - `colorways_count`: `$this->colorways_count ?? null`
  - `variants_count`: `$this->variants_count ?? null`
  - `calibers`: `$this->relationLoaded('calibers') ? CaliberResource::collection($this->calibers->sortBy('lens_width')->values()) : []`
  - `colorways`: `$this->relationLoaded('colorways') ? ColorwayResource::collection($this->colorways->sortBy('code')->values()) : []`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\CaliberResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `lens_width`: `$this->lens_width`
    - `bridge`: `$this->bridge`
    - `temple_length`: `$this->temple_length`
    - `base_curve`: `$this->base_curve`
    - `label`: `$this->label`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\ColorwayResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `front_color`: `$this->front_color`
    - `temple_color`: `$this->temple_color`
    - `front_image_url`: `$this->front_image_url`
    - `three_quarter_image_url`: `$this->three_quarter_image_url`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/models/{id}`

- **Route Name**: `eyewear.models.show`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ModelController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\CollectionModelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `brand`: `$this->brand`
  - `collection`: `$this->collection`
  - `regulatory_class`: `$this->regulatory_class->value`
  - `material`: `$this->material->value`
  - `basic_udi_di`: `$this->basic_udi_di`
  - `eudamed_reference`: `$this->eudamed_reference`
  - `iso_standard`: `$this->iso_standard`
  - `country_of_origin`: `$this->country_of_origin`
  - `laser_template_left`: `$this->laser_template_left`
  - `laser_template_right`: `$this->laser_template_right`
  - `product_id`: `$this->product_id`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `calibers_count`: `$this->calibers_count ?? null`
  - `colorways_count`: `$this->colorways_count ?? null`
  - `variants_count`: `$this->variants_count ?? null`
  - `calibers`: `$this->relationLoaded('calibers') ? CaliberResource::collection($this->calibers->sortBy('lens_width')->values()) : []`
  - `colorways`: `$this->relationLoaded('colorways') ? ColorwayResource::collection($this->colorways->sortBy('code')->values()) : []`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\CaliberResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `lens_width`: `$this->lens_width`
    - `bridge`: `$this->bridge`
    - `temple_length`: `$this->temple_length`
    - `base_curve`: `$this->base_curve`
    - `label`: `$this->label`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\ColorwayResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `front_color`: `$this->front_color`
    - `temple_color`: `$this->temple_color`
    - `front_image_url`: `$this->front_image_url`
    - `three_quarter_image_url`: `$this->three_quarter_image_url`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eyewear/models/{id}`

- **Route Name**: `eyewear.models.update`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ModelController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\SaveModelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `name`: `['required', 'string', 'max:120']`
    - `brand`: `['required', 'string', 'max:80']`
    - `collection`: `['nullable', 'string', 'max:120']`
    - `regulatory_class`: `['required', Rule::in(RegulatoryClass::values())]`
    - `material`: `['required', Rule::in(FrameMaterial::values())]`
    - `basic_udi_di`: `['nullable', 'string', 'max:40']`
    - `eudamed_reference`: `['nullable', 'string', 'max:60']`
    - `iso_standard`: `['nullable', 'string', 'max:30']`
    - `country_of_origin`: `['nullable', Rule::in((array) config('eyewear.origins'))]`
    - `laser_template_left`: `['nullable', 'string', 'max:200']`
    - `laser_template_right`: `['nullable', 'string', 'max:200']`
    - `product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\CollectionModelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `brand`: `$this->brand`
  - `collection`: `$this->collection`
  - `regulatory_class`: `$this->regulatory_class->value`
  - `material`: `$this->material->value`
  - `basic_udi_di`: `$this->basic_udi_di`
  - `eudamed_reference`: `$this->eudamed_reference`
  - `iso_standard`: `$this->iso_standard`
  - `country_of_origin`: `$this->country_of_origin`
  - `laser_template_left`: `$this->laser_template_left`
  - `laser_template_right`: `$this->laser_template_right`
  - `product_id`: `$this->product_id`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `calibers_count`: `$this->calibers_count ?? null`
  - `colorways_count`: `$this->colorways_count ?? null`
  - `variants_count`: `$this->variants_count ?? null`
  - `calibers`: `$this->relationLoaded('calibers') ? CaliberResource::collection($this->calibers->sortBy('lens_width')->values()) : []`
  - `colorways`: `$this->relationLoaded('colorways') ? ColorwayResource::collection($this->colorways->sortBy('code')->values()) : []`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\CaliberResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `lens_width`: `$this->lens_width`
    - `bridge`: `$this->bridge`
    - `temple_length`: `$this->temple_length`
    - `base_curve`: `$this->base_curve`
    - `label`: `$this->label`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\ColorwayResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `front_color`: `$this->front_color`
    - `temple_color`: `$this->temple_color`
    - `front_image_url`: `$this->front_image_url`
    - `three_quarter_image_url`: `$this->three_quarter_image_url`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/eyewear/models/{id}`

- **Route Name**: `eyewear.models.destroy`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ModelController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('model_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/models/{id}/bom-matrix`

- **Route Name**: `eyewear.bom-matrix`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\BomController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->bomMatrix($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/models/{id}/bom-rules`

- **Route Name**: `eyewear.bom-rules.index`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\BomController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\BomRuleResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `colorway_id`: `$this->colorway_id`
  - `caliber_id`: `$this->caliber_id`
  - `component_type`: `$this->component_type->value`
  - `component_code`: `$this->component_code`
  - `description`: `$this->description`
  - `product_id`: `$this->product_id`
  - `thickness_mm`: `$this->thickness_mm`
  - `quantity_per_unit`: `$this->quantity_per_unit`
  - `yield_factor`: `$this->yield_factor`
  - `unit`: `$this->unit`
  - `galvanic_finish`: `$this->galvanic_finish`
  - `surface_treatment_ref`: `$this->surface_treatment_ref`
  - `stock_on_hand`: `$this->stock_on_hand`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eyewear/models/{id}/bom-rules`

- **Route Name**: `eyewear.bom-rules.store`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\BomController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\SaveBomRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `colorway_id`: `['nullable', 'uuid', $this->inTenant('eyewear_colorways')]`
    - `caliber_id`: `['nullable', 'uuid', $this->inTenant('eyewear_caliber_sizes')]`
    - `component_type`: `['required', Rule::in(BomComponentType::values())]`
    - `component_code`: `['required', 'string', 'max:80']`
    - `description`: `['nullable', 'string', 'max:200']`
    - `product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `thickness_mm`: `['nullable', 'numeric', 'min:0.1', 'max:30']`
    - `quantity_per_unit`: `['required', 'numeric', 'gt:0', 'max:100000']`
    - `yield_factor`: `['nullable', 'numeric', 'gt:0', 'max:1']`
    - `unit`: `['nullable', 'string', 'max:12']`
    - `galvanic_finish`: `['nullable', Rule::in(GalvanicFinish::values())]`
    - `surface_treatment_ref`: `['nullable', 'uuid']`
    - `stock_on_hand`: `['nullable', 'integer', 'min:0', 'max:100000000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\BomRuleResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `colorway_id`: `$this->colorway_id`
  - `caliber_id`: `$this->caliber_id`
  - `component_type`: `$this->component_type->value`
  - `component_code`: `$this->component_code`
  - `description`: `$this->description`
  - `product_id`: `$this->product_id`
  - `thickness_mm`: `$this->thickness_mm`
  - `quantity_per_unit`: `$this->quantity_per_unit`
  - `yield_factor`: `$this->yield_factor`
  - `unit`: `$this->unit`
  - `galvanic_finish`: `$this->galvanic_finish`
  - `surface_treatment_ref`: `$this->surface_treatment_ref`
  - `stock_on_hand`: `$this->stock_on_hand`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/eyewear/models/{id}/calibers`

- **Route Name**: `eyewear.calibers.store`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ModelController@addCaliber`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\SaveCaliberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `label`: `['required_without:lens_width', 'nullable', 'string', 'max:20']`
    - `lens_width`: `['required_without:label', 'nullable', 'integer', 'min:20', 'max:80']`
    - `bridge`: `['required_with:lens_width', 'nullable', 'integer', 'min:8', 'max:30']`
    - `temple_length`: `['required_with:lens_width', 'nullable', 'integer', 'min:90', 'max:180']`
    - `base_curve`: `['nullable', 'numeric', 'min:0', 'max:15']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\CaliberResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `lens_width`: `$this->lens_width`
  - `bridge`: `$this->bridge`
  - `temple_length`: `$this->temple_length`
  - `base_curve`: `$this->base_curve`
  - `label`: `$this->label`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/eyewear/models/{id}/colorways`

- **Route Name**: `eyewear.colorways.store`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\ModelController@storeColorway`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\SaveColorwayRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:20', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `name`: `['required', 'string', 'max:80']`
    - `front_color`: `['nullable', 'string', 'max:60']`
    - `temple_color`: `['nullable', 'string', 'max:60']`
    - `front_image_url`: `['nullable', 'url', 'max:500']`
    - `three_quarter_image_url`: `['nullable', 'url', 'max:500']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\ColorwayResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `front_color`: `$this->front_color`
  - `temple_color`: `$this->temple_color`
  - `front_image_url`: `$this->front_image_url`
  - `three_quarter_image_url`: `$this->three_quarter_image_url`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/eyewear/models/{id}/laser-preview`

- **Route Name**: `eyewear.laser-preview`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\VariantController@laserPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\LaserPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `colorway_id`: `['required', 'uuid', $this->inTenant('eyewear_colorways')]`
    - `caliber_id`: `['required', 'uuid', $this->inTenant('eyewear_caliber_sizes')]`
    - `lens_type`: `['nullable', Rule::in(LensType::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->laserPreview($id, (string) $request->validated('colorway_id'), (string) $request->validated('caliber_id'), $request->validated('lens_type')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eyewear/models/{id}/variants/generate`

- **Route Name**: `eyewear.variants.generate`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\VariantController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\GenerateVariantMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `colorway_ids`: `['nullable', 'array', 'max:100']`
    - `colorway_ids.*`: `['uuid', $this->inTenant('eyewear_colorways')]`
    - `caliber_ids`: `['nullable', 'array', 'max:100']`
    - `caliber_ids.*`: `['uuid', $this->inTenant('eyewear_caliber_sizes')]`
    - `lens_types`: `['nullable', 'array', 'max:12']`
    - `lens_types.*`: `['string', Rule::in(LensType::values())]`
    - `unit_price`: `['nullable', 'numeric', 'min:0', 'max:100000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\VariantResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `colorway_id`: `$this->colorway_id`
  - `caliber_id`: `$this->caliber_id`
  - `colorway_code`: `$this->relationLoaded('colorway') ? $this->colorway?->code : null`
  - `colorway_name`: `$this->relationLoaded('colorway') ? $this->colorway?->name : null`
  - `caliber_label`: `$this->relationLoaded('caliber') ? $this->caliber?->label : null`
  - `lens_type`: `$this->lens_type->value`
  - `filter_category`: `$this->lens_type->filterCategory()`
  - `sku`: `$this->sku`
  - `ean13`: `$this->ean13`
  - `udi_di`: `$this->udi_di`
  - `udi_payload`: `$this->udi_payload`
  - `hangtag_barcode`: `$this->hangtag_barcode`
  - `laser_left`: `$this->laser_left`
  - `laser_right`: `$this->laser_right`
  - `front_image_url`: `$this->front_image_url`
  - `three_quarter_image_url`: `$this->three_quarter_image_url`
  - `stock_on_hand`: `$this->stock_on_hand`
  - `outlet_stock`: `$this->outlet_stock`
  - `next_lot_eta`: `$this->next_lot_eta?->toDateString()`
  - `unit_price`: `$this->unit_price`
  - `availability`: `$this->stock_on_hand >= (int) config('eyewear.ready_to_ship_threshold') ? 'READY_TO_SHIP' : ($this->next_lot_eta !== null ? 'IN_PRODUCTION' : 'OUT_OF_STOCK')`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/pop-rules`

- **Route Name**: `eyewear.pop-rules.index`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@popRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\PopRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `display_type`: `$this->display_type->value`
  - `min_quantity`: `$this->min_quantity`
  - `min_amount`: `$this->min_amount`
  - `min_distinct_models`: `$this->min_distinct_models`
  - `free_units`: `$this->free_units`
  - `product_id`: `$this->product_id`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eyewear/pop-rules`

- **Route Name**: `eyewear.pop-rules.store`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@storePopRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\SavePopRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `display_type`: `['required', Rule::in(PopDisplayType::values())]`
    - `min_quantity`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `min_amount`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `min_distinct_models`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `free_units`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\PopRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `display_type`: `$this->display_type->value`
  - `min_quantity`: `$this->min_quantity`
  - `min_amount`: `$this->min_amount`
  - `min_distinct_models`: `$this->min_distinct_models`
  - `free_units`: `$this->free_units`
  - `product_id`: `$this->product_id`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/eyewear/pop-rules/{id}`

- **Route Name**: `eyewear.pop-rules.update`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@updatePopRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\SavePopRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `display_type`: `['required', Rule::in(PopDisplayType::values())]`
    - `min_quantity`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `min_amount`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `min_distinct_models`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `free_units`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\PopRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `display_type`: `$this->display_type->value`
  - `min_quantity`: `$this->min_quantity`
  - `min_amount`: `$this->min_amount`
  - `min_distinct_models`: `$this->min_distinct_models`
  - `free_units`: `$this->free_units`
  - `product_id`: `$this->product_id`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/eyewear/pop-rules/{id}`

- **Route Name**: `eyewear.pop-rules.destroy`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@destroyPopRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('pop_rule_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/reference`

- **Route Name**: `eyewear.reference`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\OverviewController@reference`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->reference(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/sample-bags`

- **Route Name**: `eyewear.sample-bags.index`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\SampleBagController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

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

### `POST /api/v1/eyewear/sample-bags`

- **Route Name**: `eyewear.sample-bags.store`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\SampleBagController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\AssignSampleBagRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agent_name`: `['required', 'string', 'max:120']`
    - `agent_contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `campaign`: `['required', Rule::in((array) config('eyewear.campaigns'))]`
    - `campaign_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `items`: `['required', 'array', 'min:1', 'max:500']`
    - `items.*.variant_id`: `['required', 'uuid', $this->inTenant('eyewear_colorway_variants')]`
    - `items.*.tray_number`: `['nullable', 'integer', 'min:1', 'max:99']`
    - `items.*.quantity`: `['nullable', 'integer', 'min:1', 'max:50']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\SampleBagResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `agent_contact_id`: `$this->agent_contact_id`
  - `agent_name`: `$this->agent_name`
  - `campaign`: `$this->campaign`
  - `campaign_year`: `$this->campaign_year`
  - `status`: `$this->status->value`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `outlet_warehouse_id`: `$this->outlet_warehouse_id`
  - `missing_resolution`: `$this->missing_resolution?->value`
  - `invoice_id`: `$this->invoice_id`
  - `missing_amount`: `$this->missing_amount`
  - `commission_deduction`: `$this->commission_deduction`
  - `items_count`: `$this->items_count ?? null`
  - `open_items_count`: `$this->open_items_count ?? null`
  - `items`: `$this->relationLoaded('items') ? SampleBagItemResource::collection($this->items) : []`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\SampleBagItemResource`**:
    - `id`: `$this->id`
    - `bag_id`: `$this->bag_id`
    - `variant_id`: `$this->variant_id`
    - `sku`: `$this->relationLoaded('variant') ? $this->variant?->sku : null`
    - `tray_number`: `$this->tray_number`
    - `barcode`: `$this->barcode`
    - `status`: `$this->status->value`
    - `unit_price`: `$this->unit_price`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/sample-bags/{id}`

- **Route Name**: `eyewear.sample-bags.show`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\SampleBagController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\SampleBagResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `agent_contact_id`: `$this->agent_contact_id`
  - `agent_name`: `$this->agent_name`
  - `campaign`: `$this->campaign`
  - `campaign_year`: `$this->campaign_year`
  - `status`: `$this->status->value`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `outlet_warehouse_id`: `$this->outlet_warehouse_id`
  - `missing_resolution`: `$this->missing_resolution?->value`
  - `invoice_id`: `$this->invoice_id`
  - `missing_amount`: `$this->missing_amount`
  - `commission_deduction`: `$this->commission_deduction`
  - `items_count`: `$this->items_count ?? null`
  - `open_items_count`: `$this->open_items_count ?? null`
  - `items`: `$this->relationLoaded('items') ? SampleBagItemResource::collection($this->items) : []`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\SampleBagItemResource`**:
    - `id`: `$this->id`
    - `bag_id`: `$this->bag_id`
    - `variant_id`: `$this->variant_id`
    - `sku`: `$this->relationLoaded('variant') ? $this->variant?->sku : null`
    - `tray_number`: `$this->tray_number`
    - `barcode`: `$this->barcode`
    - `status`: `$this->status->value`
    - `unit_price`: `$this->unit_price`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eyewear/sample-bags/{id}/reconcile`

- **Route Name**: `eyewear.sample-bags.reconcile`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\SampleBagController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\ReconcileSampleBagRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolutions`: `['nullable', 'array', 'max:1000']`
    - `resolutions.*.barcode`: `['required', 'string', 'max:60']`
    - `resolutions.*.status`: `['required', Rule::in(array_values(array_diff(BagItemStatus::values(), [BagItemStatus::IN_CONSIGNMENT->value])))]`
    - `close`: `['nullable', 'boolean']`
    - `outlet_warehouse_id`: `['nullable', 'uuid', $this->inTenant('warehouses')]`
    - `missing_resolution`: `['nullable', Rule::in(MissingResolution::values())]`
    - `customer_contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\SampleBagResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `agent_contact_id`: `$this->agent_contact_id`
  - `agent_name`: `$this->agent_name`
  - `campaign`: `$this->campaign`
  - `campaign_year`: `$this->campaign_year`
  - `status`: `$this->status->value`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `outlet_warehouse_id`: `$this->outlet_warehouse_id`
  - `missing_resolution`: `$this->missing_resolution?->value`
  - `invoice_id`: `$this->invoice_id`
  - `missing_amount`: `$this->missing_amount`
  - `commission_deduction`: `$this->commission_deduction`
  - `items_count`: `$this->items_count ?? null`
  - `open_items_count`: `$this->open_items_count ?? null`
  - `items`: `$this->relationLoaded('items') ? SampleBagItemResource::collection($this->items) : []`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\SampleBagItemResource`**:
    - `id`: `$this->id`
    - `bag_id`: `$this->bag_id`
    - `variant_id`: `$this->variant_id`
    - `sku`: `$this->relationLoaded('variant') ? $this->variant?->sku : null`
    - `tray_number`: `$this->tray_number`
    - `barcode`: `$this->barcode`
    - `status`: `$this->status->value`
    - `unit_price`: `$this->unit_price`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/trade-fair/catalog`

- **Route Name**: `eyewear.trade-fair.catalog`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->catalog(GetEyewearMatrixCatalogQuery::fromArray($request->query())), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/trade-fair/lookup`

- **Route Name**: `eyewear.trade-fair.lookup`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `barcode` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\VariantResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `colorway_id`: `$this->colorway_id`
  - `caliber_id`: `$this->caliber_id`
  - `colorway_code`: `$this->relationLoaded('colorway') ? $this->colorway?->code : null`
  - `colorway_name`: `$this->relationLoaded('colorway') ? $this->colorway?->name : null`
  - `caliber_label`: `$this->relationLoaded('caliber') ? $this->caliber?->label : null`
  - `lens_type`: `$this->lens_type->value`
  - `filter_category`: `$this->lens_type->filterCategory()`
  - `sku`: `$this->sku`
  - `ean13`: `$this->ean13`
  - `udi_di`: `$this->udi_di`
  - `udi_payload`: `$this->udi_payload`
  - `hangtag_barcode`: `$this->hangtag_barcode`
  - `laser_left`: `$this->laser_left`
  - `laser_right`: `$this->laser_right`
  - `front_image_url`: `$this->front_image_url`
  - `three_quarter_image_url`: `$this->three_quarter_image_url`
  - `stock_on_hand`: `$this->stock_on_hand`
  - `outlet_stock`: `$this->outlet_stock`
  - `next_lot_eta`: `$this->next_lot_eta?->toDateString()`
  - `unit_price`: `$this->unit_price`
  - `availability`: `$this->stock_on_hand >= (int) config('eyewear.ready_to_ship_threshold') ? 'READY_TO_SHIP' : ($this->next_lot_eta !== null ? 'IN_PRODUCTION' : 'OUT_OF_STOCK')`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/trade-fair/orders`

- **Route Name**: `eyewear.trade-fair.orders.index`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@orders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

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

### `POST /api/v1/eyewear/trade-fair/orders`

- **Route Name**: `eyewear.trade-fair.orders.store`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\SubmitTradeOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `campaign`: `['nullable', Rule::in((array) config('eyewear.campaigns'))]`
    - `lines`: `['required', 'array', 'min:1', 'max:300']`
    - `lines.*.variant_id`: `['required_without:lines.*.barcode', 'nullable', 'uuid', $this->inTenant('eyewear_colorway_variants')]`
    - `lines.*.barcode`: `['required_without:lines.*.variant_id', 'nullable', 'string', 'max:60']`
    - `lines.*.quantity`: `['required', 'integer', 'min:1', 'max:10000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\TradeOrderResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `customer_name`: `$this->relationLoaded('customer') ? ContactLabel::of($this->customer) : null`
  - `campaign`: `$this->campaign`
  - `status`: `$this->status->value`
  - `total_quantity`: `$this->total_quantity`
  - `total_amount`: `$this->total_amount`
  - `pop_assignments`: `$this->pop_assignments ?? []`
  - `lines_count`: `$this->lines_count ?? null`
  - `lines`: `$this->relationLoaded('lines') ? TradeOrderLineResource::collection($this->lines) : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\TradeOrderLineResource`**:
    - `id`: `$this->id`
    - `variant_id`: `$this->variant_id`
    - `sku`: `$this->relationLoaded('variant') ? $this->variant?->sku : null`
    - `pop_rule_id`: `$this->pop_rule_id`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `ready_quantity`: `$this->ready_quantity`
    - `production_quantity`: `$this->production_quantity`
    - `eta`: `$this->eta?->toDateString()`
    - `unit_price`: `$this->unit_price`
    - `is_free`: `$this->is_free`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/trade-fair/orders/{id}`

- **Route Name**: `eyewear.trade-fair.orders.show`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@showOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\TradeOrderResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `customer_name`: `$this->relationLoaded('customer') ? ContactLabel::of($this->customer) : null`
  - `campaign`: `$this->campaign`
  - `status`: `$this->status->value`
  - `total_quantity`: `$this->total_quantity`
  - `total_amount`: `$this->total_amount`
  - `pop_assignments`: `$this->pop_assignments ?? []`
  - `lines_count`: `$this->lines_count ?? null`
  - `lines`: `$this->relationLoaded('lines') ? TradeOrderLineResource::collection($this->lines) : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\EyewearManufacturing\Http\Resources\TradeOrderLineResource`**:
    - `id`: `$this->id`
    - `variant_id`: `$this->variant_id`
    - `sku`: `$this->relationLoaded('variant') ? $this->variant?->sku : null`
    - `pop_rule_id`: `$this->pop_rule_id`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `ready_quantity`: `$this->ready_quantity`
    - `production_quantity`: `$this->production_quantity`
    - `eta`: `$this->eta?->toDateString()`
    - `unit_price`: `$this->unit_price`
    - `is_free`: `$this->is_free`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eyewear/trade-fair/preview`

- **Route Name**: `eyewear.trade-fair.preview`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\TradeFairController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\PreviewTradeOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['required', 'array', 'min:1', 'max:300']`
    - `lines.*.variant_id`: `['required_without:lines.*.barcode', 'nullable', 'uuid', $this->inTenant('eyewear_colorway_variants')]`
    - `lines.*.barcode`: `['required_without:lines.*.variant_id', 'nullable', 'string', 'max:60']`
    - `lines.*.quantity`: `['required', 'integer', 'min:1', 'max:10000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->preview((array) $request->validated('lines')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/transfers/{id}/ddt`

- **Route Name**: `eyewear.transfers.ddt`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\LotController@ddt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->query('format') === 'html')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/variants`

- **Route Name**: `eyewear.variants.index`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\VariantController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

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

### `PUT /api/v1/eyewear/variants/{id}`

- **Route Name**: `eyewear.variants.update`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\VariantController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EyewearManufacturing\Http\Requests\UpdateVariantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stock_on_hand`: `['sometimes', 'integer', 'min:0', 'max:1000000']`
    - `outlet_stock`: `['sometimes', 'integer', 'min:0', 'max:1000000']`
    - `unit_price`: `['sometimes', 'numeric', 'min:0', 'max:100000']`
    - `next_lot_eta`: `['sometimes', 'nullable', 'date']`
    - `front_image_url`: `['sometimes', 'nullable', 'url', 'max:500']`
    - `three_quarter_image_url`: `['sometimes', 'nullable', 'url', 'max:500']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\EyewearManufacturing\Http\Resources\VariantResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `colorway_id`: `$this->colorway_id`
  - `caliber_id`: `$this->caliber_id`
  - `colorway_code`: `$this->relationLoaded('colorway') ? $this->colorway?->code : null`
  - `colorway_name`: `$this->relationLoaded('colorway') ? $this->colorway?->name : null`
  - `caliber_label`: `$this->relationLoaded('caliber') ? $this->caliber?->label : null`
  - `lens_type`: `$this->lens_type->value`
  - `filter_category`: `$this->lens_type->filterCategory()`
  - `sku`: `$this->sku`
  - `ean13`: `$this->ean13`
  - `udi_di`: `$this->udi_di`
  - `udi_payload`: `$this->udi_payload`
  - `hangtag_barcode`: `$this->hangtag_barcode`
  - `laser_left`: `$this->laser_left`
  - `laser_right`: `$this->laser_right`
  - `front_image_url`: `$this->front_image_url`
  - `three_quarter_image_url`: `$this->three_quarter_image_url`
  - `stock_on_hand`: `$this->stock_on_hand`
  - `outlet_stock`: `$this->outlet_stock`
  - `next_lot_eta`: `$this->next_lot_eta?->toDateString()`
  - `unit_price`: `$this->unit_price`
  - `availability`: `$this->stock_on_hand >= (int) config('eyewear.ready_to_ship_threshold') ? 'READY_TO_SHIP' : ($this->next_lot_eta !== null ? 'IN_PRODUCTION' : 'OUT_OF_STOCK')`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eyewear/work-in-progress`

- **Route Name**: `eyewear.wip`
- **Action**: `Modules\EyewearManufacturing\Http\Controllers\OverviewController@workInProgress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:eyewear`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->workInProgress(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

