# Modulo: PRODUCT CATALOG

Totale endpoint: **23**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/catalog/attributes` | `catalog.attributes.index` | `Modules\ProductCatalog\Http\Controllers\AttributeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `POST` | `/api/v1/catalog/attributes` | `catalog.attributes.store` | `Modules\ProductCatalog\Http\Controllers\AttributeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `PUT` | `/api/v1/catalog/attributes/{id}` | `catalog.attributes.update` | `Modules\ProductCatalog\Http\Controllers\AttributeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `DELETE` | `/api/v1/catalog/attributes/{id}` | `catalog.attributes.destroy` | `Modules\ProductCatalog\Http\Controllers\AttributeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `GET|HEAD` | `/api/v1/catalog/customs-codes` | `catalog.customs-codes` | `Modules\ProductCatalog\Http\Controllers\LookupController@customsCodes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `GET|HEAD` | `/api/v1/catalog/export` | `catalog.export` | `Modules\ProductCatalog\Http\Controllers\TransferController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `POST` | `/api/v1/catalog/import` | `catalog.import` | `Modules\ProductCatalog\Http\Controllers\TransferController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `GET|HEAD` | `/api/v1/catalog/import/schema` | `catalog.import.schema` | `Modules\ProductCatalog\Http\Controllers\TransferController@schema` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `GET|HEAD` | `/api/v1/catalog/import/template` | `catalog.import.template` | `Modules\ProductCatalog\Http\Controllers\TransferController@template` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `POST` | `/api/v1/catalog/kits/explode` | `catalog.kits.explode` | `Modules\ProductCatalog\Http\Controllers\KitController@explodeLines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `GET|HEAD` | `/api/v1/catalog/lookups` | `catalog.lookups` | `Modules\ProductCatalog\Http\Controllers\LookupController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `GET|HEAD` | `/api/v1/catalog/products` | `catalog.products.index` | `Modules\ProductCatalog\Http\Controllers\ProductController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `POST` | `/api/v1/catalog/products` | `catalog.products.store` | `Modules\ProductCatalog\Http\Controllers\ProductController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `GET|HEAD` | `/api/v1/catalog/products/{id}` | `catalog.products.show` | `Modules\ProductCatalog\Http\Controllers\ProductController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `PUT` | `/api/v1/catalog/products/{id}` | `catalog.products.update` | `Modules\ProductCatalog\Http\Controllers\ProductController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `DELETE` | `/api/v1/catalog/products/{id}` | `catalog.products.destroy` | `Modules\ProductCatalog\Http\Controllers\ProductController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `POST` | `/api/v1/catalog/products/{id}/convert` | `catalog.packagings.convert` | `Modules\ProductCatalog\Http\Controllers\PackagingController@convert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `GET|HEAD` | `/api/v1/catalog/products/{id}/explosion` | `catalog.kits.explosion` | `Modules\ProductCatalog\Http\Controllers\KitController@explosion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `PUT` | `/api/v1/catalog/products/{id}/kit-components` | `catalog.kits.components` | `Modules\ProductCatalog\Http\Controllers\KitController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `POST` | `/api/v1/catalog/products/{id}/matrix/generate` | `catalog.matrix.generate` | `Modules\ProductCatalog\Http\Controllers\MatrixController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `POST` | `/api/v1/catalog/products/{id}/matrix/preview` | `catalog.matrix.preview` | `Modules\ProductCatalog\Http\Controllers\MatrixController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `POST` | `/api/v1/catalog/products/{id}/matrix/reprice` | `catalog.matrix.reprice` | `Modules\ProductCatalog\Http\Controllers\MatrixController@reprice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |
| `PUT` | `/api/v1/catalog/products/{id}/packagings` | `catalog.packagings.update` | `Modules\ProductCatalog\Http\Controllers\PackagingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/catalog/attributes`

- **Route Name**: `catalog.attributes.index`
- **Action**: `Modules\ProductCatalog\Http\Controllers\AttributeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ProductCatalog\Http\Resources\AttributeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `sku_token`: `$this->sku_token`
  - `sort_order`: `$this->sort_order`
  - `is_active`: `$this->is_active`
  - `values`: `$this->whenLoaded('values', fn(): array => $this->values->map(static fn(CatalogAttributeValue $value): array => ['id' => $value->id, 'code' => $value->code, 'label' => $value->label, 'sku_token' => $value->sku_token, 'price_delta' => $value->price_delta, 'price_delta_type' => $value->price_delta_type, 'cost_delta' => $value->cost_delta, 'cost_delta_type' => $value->cost_delta_type, 'sort_order' => $value->sort_order, 'is_active' => $value->is_active])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'values'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/attributes`

- **Route Name**: `catalog.attributes.store`
- **Action**: `Modules\ProductCatalog\Http\Controllers\AttributeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\SaveAttributeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `$creating ? ['required', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/', $this->tenantUnique('catalog_attributes', 'code')] : ['prohibited']`
    - `name`: `[$required, 'array']`
    - `name.en`: `[$required, 'string', 'max:80']`
    - `name.*`: `['nullable', 'string', 'max:80']`
    - `sku_token`: `['sometimes', 'nullable', 'string', 'max:8', 'regex:/^[A-Za-z0-9]+$/']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`
    - `values`: `['sometimes', 'array', 'max:200']`
    - `values.*.code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_\-]+$/', 'distinct:ignore_case']`
    - `values.*.label`: `['required', 'array']`
    - `values.*.label.en`: `['required', 'string', 'max:80']`
    - `values.*.label.*`: `['nullable', 'string', 'max:80']`
    - `values.*.sku_token`: `['sometimes', 'nullable', 'string', 'max:10', 'regex:/^[A-Za-z0-9]+$/']`
    - `values.*.price_delta`: `['sometimes', 'nullable', 'numeric', 'min:-999999999', 'max:999999999']`
    - `values.*.price_delta_type`: `['sometimes', 'nullable', Rule::enum(DeltaType::class)]`
    - `values.*.cost_delta`: `['sometimes', 'nullable', 'numeric', 'min:-999999999', 'max:999999999']`
    - `values.*.cost_delta_type`: `['sometimes', 'nullable', Rule::enum(DeltaType::class)]`
    - `values.*.sort_order`: `['sometimes', 'integer', 'min:0']`
    - `values.*.is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ProductCatalog\Http\Resources\AttributeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `sku_token`: `$this->sku_token`
  - `sort_order`: `$this->sort_order`
  - `is_active`: `$this->is_active`
  - `values`: `$this->whenLoaded('values', fn(): array => $this->values->map(static fn(CatalogAttributeValue $value): array => ['id' => $value->id, 'code' => $value->code, 'label' => $value->label, 'sku_token' => $value->sku_token, 'price_delta' => $value->price_delta, 'price_delta_type' => $value->price_delta_type, 'cost_delta' => $value->cost_delta, 'cost_delta_type' => $value->cost_delta_type, 'sort_order' => $value->sort_order, 'is_active' => $value->is_active])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attributes->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/catalog/attributes/{id}`

- **Route Name**: `catalog.attributes.update`
- **Action**: `Modules\ProductCatalog\Http\Controllers\AttributeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\SaveAttributeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `$creating ? ['required', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/', $this->tenantUnique('catalog_attributes', 'code')] : ['prohibited']`
    - `name`: `[$required, 'array']`
    - `name.en`: `[$required, 'string', 'max:80']`
    - `name.*`: `['nullable', 'string', 'max:80']`
    - `sku_token`: `['sometimes', 'nullable', 'string', 'max:8', 'regex:/^[A-Za-z0-9]+$/']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`
    - `values`: `['sometimes', 'array', 'max:200']`
    - `values.*.code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_\-]+$/', 'distinct:ignore_case']`
    - `values.*.label`: `['required', 'array']`
    - `values.*.label.en`: `['required', 'string', 'max:80']`
    - `values.*.label.*`: `['nullable', 'string', 'max:80']`
    - `values.*.sku_token`: `['sometimes', 'nullable', 'string', 'max:10', 'regex:/^[A-Za-z0-9]+$/']`
    - `values.*.price_delta`: `['sometimes', 'nullable', 'numeric', 'min:-999999999', 'max:999999999']`
    - `values.*.price_delta_type`: `['sometimes', 'nullable', Rule::enum(DeltaType::class)]`
    - `values.*.cost_delta`: `['sometimes', 'nullable', 'numeric', 'min:-999999999', 'max:999999999']`
    - `values.*.cost_delta_type`: `['sometimes', 'nullable', Rule::enum(DeltaType::class)]`
    - `values.*.sort_order`: `['sometimes', 'integer', 'min:0']`
    - `values.*.is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProductCatalog\Http\Resources\AttributeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `sku_token`: `$this->sku_token`
  - `sort_order`: `$this->sort_order`
  - `is_active`: `$this->is_active`
  - `values`: `$this->whenLoaded('values', fn(): array => $this->values->map(static fn(CatalogAttributeValue $value): array => ['id' => $value->id, 'code' => $value->code, 'label' => $value->label, 'sku_token' => $value->sku_token, 'price_delta' => $value->price_delta, 'price_delta_type' => $value->price_delta_type, 'cost_delta' => $value->cost_delta, 'cost_delta_type' => $value->cost_delta_type, 'sort_order' => $value->sort_order, 'is_active' => $value->is_active])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attributes->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/catalog/attributes/{id}`

- **Route Name**: `catalog.attributes.destroy`
- **Action**: `Modules\ProductCatalog\Http\Controllers\AttributeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attributes->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/customs-codes`

- **Route Name**: `catalog.customs-codes`
- **Action**: `Modules\ProductCatalog\Http\Controllers\LookupController@customsCodes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($codes, $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/export`

- **Route Name**: `catalog.export`
- **Action**: `Modules\ProductCatalog\Http\Controllers\TransferController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\ListProductsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `kind`: `['sometimes', Rule::in(['catalog', 'variants', 'all'])]`
    - `product_type`: `['sometimes', Rule::enum(ProductType::class)]`
    - `kit_type`: `['sometimes', Rule::enum(KitType::class)]`
    - `category_id`: `['sometimes', 'uuid']`
    - `country_of_origin`: `['sometimes', 'string', 'size:2']`
    - `is_active`: `['sometimes', 'boolean']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `format`: `['sometimes', Rule::in(['csv', 'xlsx'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/import`

- **Route Name**: `catalog.import`
- **Action**: `Modules\ProductCatalog\Http\Controllers\TransferController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\ImportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'extensions:csv,xlsx']`
    - `mode`: `['sometimes', Rule::enum(ImportMode::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($report, $this->message($report['committed'] ? 'imported' : 'validated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/import/schema`

- **Route Name**: `catalog.import.schema`
- **Action**: `Modules\ProductCatalog\Http\Controllers\TransferController@schema`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['columns' => CatalogSpreadsheet::COLUMNS, 'required' => CatalogSpreadsheet::REQUIRED, 'modes' => ImportMode::values(), 'max_rows' => CatalogSpreadsheet::MAX_ROWS], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/import/template`

- **Route Name**: `catalog.import.template`
- **Action**: `Modules\ProductCatalog\Http\Controllers\TransferController@template`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\ListProductsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `kind`: `['sometimes', Rule::in(['catalog', 'variants', 'all'])]`
    - `product_type`: `['sometimes', Rule::enum(ProductType::class)]`
    - `kit_type`: `['sometimes', Rule::enum(KitType::class)]`
    - `category_id`: `['sometimes', 'uuid']`
    - `country_of_origin`: `['sometimes', 'string', 'size:2']`
    - `is_active`: `['sometimes', 'boolean']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `format`: `['sometimes', Rule::in(['csv', 'xlsx'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/kits/explode`

- **Route Name**: `catalog.kits.explode`
- **Action**: `Modules\ProductCatalog\Http\Controllers\KitController@explodeLines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\KitExplodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.product_id`: `['required', 'uuid', $this->tenantExists('products')]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `lines.*.include_optional`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->kits->explodeLines(array_map(static fn(array $line): array => ['product_id' => (string) $line['product_id'], 'quantity' => (string) $line['quantity'], 'include_optional' => (bool) ($line['include_optional'] ?? false)], (array) $request->validated('lines'))), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->kits->explodeLines()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/lookups`

- **Route Name**: `catalog.lookups`
- **Action**: `Modules\ProductCatalog\Http\Controllers\LookupController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['product_types' => ProductType::values(), 'kit_types' => KitType::values(), 'packaging_roles' => PackagingRole::values(), 'rounding_modes' => RoundingMode::values(), 'delta_types' => DeltaType::values(), 'import_modes' => ImportMode::values(), 'units' => UnitOfMeasure::query()->orderBy('code')->get(['id', 'code', 'name'])->map(static fn(UnitOfMeasure $unit): array => ['id' => $unit->id, 'code' => $unit->code, 'name' => $unit->name])->all(), 'vat_codes' => VatCode::query()->whereIn('country_iso', ['IT', 'CH'])->where('is_active', true)->orderBy('country_iso')->orderBy('code')->get()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/products`

- **Route Name**: `catalog.products.index`
- **Action**: `Modules\ProductCatalog\Http\Controllers\ProductController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\ListProductsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `kind`: `['sometimes', Rule::in(['catalog', 'variants', 'all'])]`
    - `product_type`: `['sometimes', Rule::enum(ProductType::class)]`
    - `kit_type`: `['sometimes', Rule::enum(KitType::class)]`
    - `category_id`: `['sometimes', 'uuid']`
    - `country_of_origin`: `['sometimes', 'string', 'size:2']`
    - `is_active`: `['sometimes', 'boolean']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `format`: `['sometimes', Rule::in(['csv', 'xlsx'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->products->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/products`

- **Route Name**: `catalog.products.store`
- **Action**: `Modules\ProductCatalog\Http\Controllers\ProductController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\SaveProductRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sku`: `[$required, 'string', 'max:50', 'regex:/^[A-Za-z0-9._\-\/]+$/', $sku]`
    - `name`: `[$required, 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `product_type`: `['sometimes', Rule::enum(ProductType::class)]`
    - `kit_type`: `['sometimes', 'nullable', Rule::enum(KitType::class)]`
    - `unit_of_measure_id`: `['sometimes', 'nullable', 'uuid', $this->sharedExists('units_of_measure')]`
    - `uom_rounding`: `['sometimes', Rule::enum(RoundingMode::class)]`
    - `uom_precision`: `['sometimes', 'integer', 'min:0', 'max:6']`
    - `barcode`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `cost_price`: `['sometimes', 'numeric', 'min:0', 'max:999999999']`
    - `sale_price`: `['sometimes', 'numeric', 'min:0', 'max:999999999']`
    - `tax_rate`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('product_categories')]`
    - `brand_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('product_brands')]`
    - `track_inventory`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `min_stock`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `price_delta`: `['sometimes', 'nullable', 'numeric', 'min:-999999999', 'max:999999999']`
    - `price_delta_type`: `['sometimes', 'nullable', Rule::enum(DeltaType::class)]`
    - `cost_delta`: `['sometimes', 'nullable', 'numeric', 'min:-999999999', 'max:999999999']`
    - `cost_delta_type`: `['sometimes', 'nullable', Rule::enum(DeltaType::class)]`
    - `price_overridden`: `['sometimes', 'boolean']`
    - `cost_overridden`: `['sometimes', 'boolean']`
    - `vat_code_it_id`: `['sometimes', 'nullable', 'uuid', $this->sharedExists('vat_codes')]`
    - `vat_code_ch_id`: `['sometimes', 'nullable', 'uuid', $this->sharedExists('vat_codes')]`
    - `tares_code`: `['sometimes', 'nullable', 'string', 'regex:/^\d{8}$/']`
    - `generate_barcode`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ProductCatalog\Http\Resources\ProductResource`
  - `id`: `$this->id`
  - `sku`: `$this->sku`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `product_type`: `$this->product_type ?? 'storable'`
  - `kit_type`: `$this->kit_type`
  - `is_variant`: `(bool) $this->is_variant`
  - `parent_id`: `$this->parent_id`
  - `parent_sku`: `$this->whenLoaded('parent', fn(): ?string => $this->parent?->sku)`
  - `variants_count`: `$this->whenCounted('variants')`
  - `attributes`: `$this->is_variant ? $this->optionAttributes() : (object) []`
  - `unit_of_measure_id`: `$this->unit_of_measure_id`
  - `unit_measure`: `$this->unit_measure`
  - `purchase_uom_id`: `$this->purchase_uom_id`
  - `sales_uom_id`: `$this->sales_uom_id`
  - `uom_rounding`: `$this->uom_rounding ?? 'half_up'`
  - `uom_precision`: `(int) ($this->uom_precision ?? 4)`
  - `barcode`: `$this->barcode`
  - `cost_price`: `$this->cost_price`
  - `sale_price`: `$this->sale_price`
  - `tax_rate`: `$this->tax_rate`
  - `price_delta`: `$this->price_delta`
  - `price_delta_type`: `$this->price_delta_type`
  - `cost_delta`: `$this->cost_delta`
  - `cost_delta_type`: `$this->cost_delta_type`
  - `price_overridden`: `(bool) $this->price_overridden`
  - `cost_overridden`: `(bool) $this->cost_overridden`
  - `track_inventory`: `(bool) $this->track_inventory`
  - `is_active`: `(bool) $this->is_active`
  - `category_id`: `$this->category_id`
  - `brand_id`: `$this->brand_id`
  - `min_stock`: `$this->min_stock`
  - `tares_code`: `$this->swiss_hs_code`
  - `taric_code`: `$this->taric_code`
  - `customs_taric_code_id`: `$this->customs_taric_code_id`
  - `country_of_origin`: `$this->country_of_origin`
  - `customs_duty_rate`: `$this->customs_duty_rate`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `vat_code_it_id`: `$this->vat_code_it_id`
  - `vat_code_ch_id`: `$this->vat_code_ch_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->products->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/products/{id}`

- **Route Name**: `catalog.products.show`
- **Action**: `Modules\ProductCatalog\Http\Controllers\ProductController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(ProductResource::detail($this->product($id), request()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/catalog/products/{id}`

- **Route Name**: `catalog.products.update`
- **Action**: `Modules\ProductCatalog\Http\Controllers\ProductController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\SaveProductRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sku`: `[$required, 'string', 'max:50', 'regex:/^[A-Za-z0-9._\-\/]+$/', $sku]`
    - `name`: `[$required, 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `product_type`: `['sometimes', Rule::enum(ProductType::class)]`
    - `kit_type`: `['sometimes', 'nullable', Rule::enum(KitType::class)]`
    - `unit_of_measure_id`: `['sometimes', 'nullable', 'uuid', $this->sharedExists('units_of_measure')]`
    - `uom_rounding`: `['sometimes', Rule::enum(RoundingMode::class)]`
    - `uom_precision`: `['sometimes', 'integer', 'min:0', 'max:6']`
    - `barcode`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `cost_price`: `['sometimes', 'numeric', 'min:0', 'max:999999999']`
    - `sale_price`: `['sometimes', 'numeric', 'min:0', 'max:999999999']`
    - `tax_rate`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('product_categories')]`
    - `brand_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('product_brands')]`
    - `track_inventory`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `min_stock`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `price_delta`: `['sometimes', 'nullable', 'numeric', 'min:-999999999', 'max:999999999']`
    - `price_delta_type`: `['sometimes', 'nullable', Rule::enum(DeltaType::class)]`
    - `cost_delta`: `['sometimes', 'nullable', 'numeric', 'min:-999999999', 'max:999999999']`
    - `cost_delta_type`: `['sometimes', 'nullable', Rule::enum(DeltaType::class)]`
    - `price_overridden`: `['sometimes', 'boolean']`
    - `cost_overridden`: `['sometimes', 'boolean']`
    - `vat_code_it_id`: `['sometimes', 'nullable', 'uuid', $this->sharedExists('vat_codes')]`
    - `vat_code_ch_id`: `['sometimes', 'nullable', 'uuid', $this->sharedExists('vat_codes')]`
    - `tares_code`: `['sometimes', 'nullable', 'string', 'regex:/^\d{8}$/']`
    - `generate_barcode`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProductCatalog\Http\Resources\ProductResource`
  - `id`: `$this->id`
  - `sku`: `$this->sku`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `product_type`: `$this->product_type ?? 'storable'`
  - `kit_type`: `$this->kit_type`
  - `is_variant`: `(bool) $this->is_variant`
  - `parent_id`: `$this->parent_id`
  - `parent_sku`: `$this->whenLoaded('parent', fn(): ?string => $this->parent?->sku)`
  - `variants_count`: `$this->whenCounted('variants')`
  - `attributes`: `$this->is_variant ? $this->optionAttributes() : (object) []`
  - `unit_of_measure_id`: `$this->unit_of_measure_id`
  - `unit_measure`: `$this->unit_measure`
  - `purchase_uom_id`: `$this->purchase_uom_id`
  - `sales_uom_id`: `$this->sales_uom_id`
  - `uom_rounding`: `$this->uom_rounding ?? 'half_up'`
  - `uom_precision`: `(int) ($this->uom_precision ?? 4)`
  - `barcode`: `$this->barcode`
  - `cost_price`: `$this->cost_price`
  - `sale_price`: `$this->sale_price`
  - `tax_rate`: `$this->tax_rate`
  - `price_delta`: `$this->price_delta`
  - `price_delta_type`: `$this->price_delta_type`
  - `cost_delta`: `$this->cost_delta`
  - `cost_delta_type`: `$this->cost_delta_type`
  - `price_overridden`: `(bool) $this->price_overridden`
  - `cost_overridden`: `(bool) $this->cost_overridden`
  - `track_inventory`: `(bool) $this->track_inventory`
  - `is_active`: `(bool) $this->is_active`
  - `category_id`: `$this->category_id`
  - `brand_id`: `$this->brand_id`
  - `min_stock`: `$this->min_stock`
  - `tares_code`: `$this->swiss_hs_code`
  - `taric_code`: `$this->taric_code`
  - `customs_taric_code_id`: `$this->customs_taric_code_id`
  - `country_of_origin`: `$this->country_of_origin`
  - `customs_duty_rate`: `$this->customs_duty_rate`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `vat_code_it_id`: `$this->vat_code_it_id`
  - `vat_code_ch_id`: `$this->vat_code_ch_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->products->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/catalog/products/{id}`

- **Route Name**: `catalog.products.destroy`
- **Action**: `Modules\ProductCatalog\Http\Controllers\ProductController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->products->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/products/{id}/convert`

- **Route Name**: `catalog.packagings.convert`
- **Action**: `Modules\ProductCatalog\Http\Controllers\PackagingController@convert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\ConvertRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quantity`: `['required', 'numeric', 'min:0', 'max:999999999999']`
    - `unit`: `['required', 'string', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->packagings->describe($this->product($id), (string) $request->validated('quantity'), strtoupper((string) $request->validated('unit'))), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packagings->describe()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/products/{id}/explosion`

- **Route Name**: `catalog.kits.explosion`
- **Action**: `Modules\ProductCatalog\Http\Controllers\KitController@explosion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->kits->explode($this->product($id), $quantity, request()->boolean('include_optional')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->kits->explode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/catalog/products/{id}/kit-components`

- **Route Name**: `catalog.kits.components`
- **Action**: `Modules\ProductCatalog\Http\Controllers\KitController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\KitComponentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `components`: `['present', 'array', 'max:200']`
    - `components.*.component_id`: `['required', 'uuid', 'distinct', $this->tenantExists('products')]`
    - `components.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `components.*.is_optional`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(ProductResource::detail($kit->refresh(), $request), $this->message('saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->kits->setComponents()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/products/{id}/matrix/generate`

- **Route Name**: `catalog.matrix.generate`
- **Action**: `Modules\ProductCatalog\Http\Controllers\MatrixController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `generate_barcodes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\MatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `axes`: `['required', 'array', 'min:1', 'max:6']`
    - `axes.*.attribute_id`: `['required', 'uuid', 'distinct', $this->tenantExists('catalog_attributes')]`
    - `axes.*.value_ids`: `['required', 'array', 'min:1', 'max:100']`
    - `axes.*.value_ids.*`: `['uuid', 'distinct', $this->tenantExists('catalog_attribute_values')]`
    - `overrides`: `['sometimes', 'array']`
    - `overrides.*.sku`: `['sometimes', 'nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._\-\/]+$/']`
    - `overrides.*.barcode`: `['sometimes', 'nullable', 'string', 'max:14', 'regex:/^\d+$/']`
    - `overrides.*.sale_price`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:999999999']`
    - `overrides.*.cost_price`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:999999999']`
    - `generate_barcodes`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ProductCatalog\Http\Resources\ProductResource`
  - `id`: `$this->id`
  - `sku`: `$this->sku`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `product_type`: `$this->product_type ?? 'storable'`
  - `kit_type`: `$this->kit_type`
  - `is_variant`: `(bool) $this->is_variant`
  - `parent_id`: `$this->parent_id`
  - `parent_sku`: `$this->whenLoaded('parent', fn(): ?string => $this->parent?->sku)`
  - `variants_count`: `$this->whenCounted('variants')`
  - `attributes`: `$this->is_variant ? $this->optionAttributes() : (object) []`
  - `unit_of_measure_id`: `$this->unit_of_measure_id`
  - `unit_measure`: `$this->unit_measure`
  - `purchase_uom_id`: `$this->purchase_uom_id`
  - `sales_uom_id`: `$this->sales_uom_id`
  - `uom_rounding`: `$this->uom_rounding ?? 'half_up'`
  - `uom_precision`: `(int) ($this->uom_precision ?? 4)`
  - `barcode`: `$this->barcode`
  - `cost_price`: `$this->cost_price`
  - `sale_price`: `$this->sale_price`
  - `tax_rate`: `$this->tax_rate`
  - `price_delta`: `$this->price_delta`
  - `price_delta_type`: `$this->price_delta_type`
  - `cost_delta`: `$this->cost_delta`
  - `cost_delta_type`: `$this->cost_delta_type`
  - `price_overridden`: `(bool) $this->price_overridden`
  - `cost_overridden`: `(bool) $this->cost_overridden`
  - `track_inventory`: `(bool) $this->track_inventory`
  - `is_active`: `(bool) $this->is_active`
  - `category_id`: `$this->category_id`
  - `brand_id`: `$this->brand_id`
  - `min_stock`: `$this->min_stock`
  - `tares_code`: `$this->swiss_hs_code`
  - `taric_code`: `$this->taric_code`
  - `customs_taric_code_id`: `$this->customs_taric_code_id`
  - `country_of_origin`: `$this->country_of_origin`
  - `customs_duty_rate`: `$this->customs_duty_rate`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `vat_code_it_id`: `$this->vat_code_it_id`
  - `vat_code_ch_id`: `$this->vat_code_ch_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->matrix->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/products/{id}/matrix/preview`

- **Route Name**: `catalog.matrix.preview`
- **Action**: `Modules\ProductCatalog\Http\Controllers\MatrixController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\MatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `axes`: `['required', 'array', 'min:1', 'max:6']`
    - `axes.*.attribute_id`: `['required', 'uuid', 'distinct', $this->tenantExists('catalog_attributes')]`
    - `axes.*.value_ids`: `['required', 'array', 'min:1', 'max:100']`
    - `axes.*.value_ids.*`: `['uuid', 'distinct', $this->tenantExists('catalog_attribute_values')]`
    - `overrides`: `['sometimes', 'array']`
    - `overrides.*.sku`: `['sometimes', 'nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._\-\/]+$/']`
    - `overrides.*.barcode`: `['sometimes', 'nullable', 'string', 'max:14', 'regex:/^\d+$/']`
    - `overrides.*.sale_price`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:999999999']`
    - `overrides.*.cost_price`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:999999999']`
    - `generate_barcodes`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['total' => count($rows), 'new' => count(array_filter($rows, static fn(array $row): bool => !$row['exists'])), 'combinations' => $rows], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->matrix->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/products/{id}/matrix/reprice`

- **Route Name**: `catalog.matrix.reprice`
- **Action**: `Modules\ProductCatalog\Http\Controllers\MatrixController@reprice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['repriced' => $this->matrix->reprice($this->product($id))], $this->message('saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->matrix->reprice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/catalog/products/{id}/packagings`

- **Route Name**: `catalog.packagings.update`
- **Action**: `Modules\ProductCatalog\Http\Controllers\PackagingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:product_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ProductCatalog\Http\Requests\PackagingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `uom_rounding`: `['sometimes', Rule::enum(RoundingMode::class)]`
    - `uom_precision`: `['sometimes', 'integer', 'min:0', 'max:6']`
    - `levels`: `['present', 'array', 'max:12']`
    - `levels.*.code`: `['required', 'string', 'max:30', 'regex:/^[A-Za-z0-9_\-]+$/', 'distinct:ignore_case']`
    - `levels.*.uom_id`: `['required', 'uuid', $this->sharedExists('units_of_measure')]`
    - `levels.*.units_per_parent`: `['required', 'numeric', 'gt:0', 'max:99999999999']`
    - `levels.*.parent_code`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `levels.*.role`: `['sometimes', Rule::enum(PackagingRole::class)]`
    - `levels.*.gtin`: `['sometimes', 'nullable', 'string', 'regex:/^\d{8}$|^\d{12,14}$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(ProductResource::detail($product->refresh(), $request), $this->message('saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packagings->sync()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

