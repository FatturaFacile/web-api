# Modulo: SUPPLIER CATALOG

Totale endpoint: **37**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/supplier-catalog/catalogs` | `supplier-catalog.catalogs` | `Modules\SupplierCatalog\Http\Controllers\ItemController@catalogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/discount-matrices` | `supplier-catalog.discounts.index` | `Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/discount-matrices` | `supplier-catalog.discounts.store` | `Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/discount-matrices/import-metel` | `supplier-catalog.discounts.import-metel` | `Modules\SupplierCatalog\Http\Controllers\ImportController@importMetelDiscounts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/discount-matrices/{id}` | `supplier-catalog.discounts.show` | `Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `PUT` | `/api/v1/supplier-catalog/discount-matrices/{id}` | `supplier-catalog.discounts.update` | `Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `DELETE` | `/api/v1/supplier-catalog/discount-matrices/{id}` | `supplier-catalog.discounts.destroy` | `Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/etim-mappings` | `supplier-catalog.etim-mappings.index` | `Modules\SupplierCatalog\Http\Controllers\EtimMappingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/etim-mappings` | `supplier-catalog.etim-mappings.store` | `Modules\SupplierCatalog\Http\Controllers\EtimMappingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/etim-mappings/apply` | `supplier-catalog.etim-mappings.apply` | `Modules\SupplierCatalog\Http\Controllers\EtimMappingController@apply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `PUT` | `/api/v1/supplier-catalog/etim-mappings/{id}` | `supplier-catalog.etim-mappings.update` | `Modules\SupplierCatalog\Http\Controllers\EtimMappingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `DELETE` | `/api/v1/supplier-catalog/etim-mappings/{id}` | `supplier-catalog.etim-mappings.destroy` | `Modules\SupplierCatalog\Http\Controllers\EtimMappingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/imports` | `supplier-catalog.imports.index` | `Modules\SupplierCatalog\Http\Controllers\ImportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/imports` | `supplier-catalog.imports.store` | `Modules\SupplierCatalog\Http\Controllers\ImportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/imports/{id}` | `supplier-catalog.imports.show` | `Modules\SupplierCatalog\Http\Controllers\ImportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `DELETE` | `/api/v1/supplier-catalog/imports/{id}` | `supplier-catalog.imports.destroy` | `Modules\SupplierCatalog\Http\Controllers\ImportController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/items` | `supplier-catalog.items.index` | `Modules\SupplierCatalog\Http\Controllers\ItemController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/items/facets` | `supplier-catalog.items.facets` | `Modules\SupplierCatalog\Http\Controllers\ItemController@facets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/items/{id}` | `supplier-catalog.items.show` | `Modules\SupplierCatalog\Http\Controllers\ItemController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/items/{id}/promote` | `supplier-catalog.items.promote` | `Modules\SupplierCatalog\Http\Controllers\ItemController@promote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/origin-documents` | `supplier-catalog.origin-documents.index` | `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/origin-documents` | `supplier-catalog.origin-documents.store` | `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/origin-documents/expiring` | `supplier-catalog.origin-documents.expiring` | `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@expiring` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/origin-documents/{id}` | `supplier-catalog.origin-documents.show` | `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/origin-documents/{id}` | `supplier-catalog.origin-documents.update` | `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `DELETE` | `/api/v1/supplier-catalog/origin-documents/{id}` | `supplier-catalog.origin-documents.destroy` | `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/origin-documents/{id}/file` | `supplier-catalog.origin-documents.file` | `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@file` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/origin-statuses` | `supplier-catalog.origin-statuses.index` | `Modules\SupplierCatalog\Http\Controllers\OriginStatusController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/origin-statuses` | `supplier-catalog.origin-statuses.store` | `Modules\SupplierCatalog\Http\Controllers\OriginStatusController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/origin-statuses/{id}` | `supplier-catalog.origin-statuses.show` | `Modules\SupplierCatalog\Http\Controllers\OriginStatusController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `PUT` | `/api/v1/supplier-catalog/origin-statuses/{id}` | `supplier-catalog.origin-statuses.update` | `Modules\SupplierCatalog\Http\Controllers\OriginStatusController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `DELETE` | `/api/v1/supplier-catalog/origin-statuses/{id}` | `supplier-catalog.origin-statuses.destroy` | `Modules\SupplierCatalog\Http\Controllers\OriginStatusController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/price-comparison/create-purchase-orders` | `supplier-catalog.comparison.purchase-orders` | `Modules\SupplierCatalog\Http\Controllers\PriceComparisonController@createPurchaseOrders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/price-comparison/evaluate` | `supplier-catalog.comparison.evaluate` | `Modules\SupplierCatalog\Http\Controllers\PriceComparisonController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/price-diffs` | `supplier-catalog.diffs.index` | `Modules\SupplierCatalog\Http\Controllers\PriceDiffController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `GET|HEAD` | `/api/v1/supplier-catalog/price-diffs/{reportId}` | `supplier-catalog.diffs.show` | `Modules\SupplierCatalog\Http\Controllers\PriceDiffController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |
| `POST` | `/api/v1/supplier-catalog/price-diffs/{reportId}/recalculate-margins` | `supplier-catalog.diffs.recalculate` | `Modules\SupplierCatalog\Http\Controllers\PriceDiffController@recalculateMargins` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/supplier-catalog/catalogs`

- **Route Name**: `supplier-catalog.catalogs`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\ItemController@catalogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['import_formats' => ImportFormat::values(), 'import_statuses' => ImportStatus::values(), 'discount_rule_types' => DiscountRuleType::values(), 'comparison_strategies' => ComparisonStrategy::values(), 'price_units' => [1, 10, 100, 1000], 'default_diff_threshold' => (float) config('supplier_catalog.default_diff_threshold', 5.0)], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/discount-matrices`

- **Route Name**: `supplier-catalog.discounts.index`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->filled('supplier_id'))`
  - Branch: `if (request()->filled('rule_type'))`
  - Branch: `if (request()->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/discount-matrices`

- **Route Name**: `supplier-catalog.discounts.store`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\SaveDiscountMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$create ? 'required' : 'prohibited', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `rule_type`: `[$required, Rule::enum(DiscountRuleType::class)]`
    - `code`: `[$required, 'string', 'max:60']`
    - `description`: `['nullable', 'string', 'max:255']`
    - `discount_1`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `discount_2`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `discount_3`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `net_override_price`: `['nullable', 'numeric', 'min:0']`
    - `multiplier_override`: `['nullable', 'integer', Rule::in([1, 10, 100, 1000])]`
    - `valid_from`: `['nullable', 'date']`
    - `valid_until`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\DiscountMatrixResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `rule_type`: `$this->rule_type->value`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `discount_1`: `$this->discount_1`
  - `discount_2`: `$this->discount_2`
  - `discount_3`: `$this->discount_3`
  - `net_override_price`: `$this->net_override_price`
  - `multiplier_override`: `$this->multiplier_override`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `source`: `$this->source`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `RepriceSupplierCatalogJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/discount-matrices/import-metel`

- **Route Name**: `supplier-catalog.discounts.import-metel`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\ImportController@importMetelDiscounts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\ImportDiscountFileRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$value = $this->input('options');
if (is_string($value) && $value !== '') {
    $decoded = json_decode($value, true);
    $this->merge(['options' => is_array($decoded) ? $decoded : null]);
}`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('supplier_catalog.max_upload_mb', 1024) * 1024]`
    - `supplier_id`: `['required', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `options`: `['nullable', 'array']`
    - `options.charset`: `['nullable', 'string', 'max:20']`
    - `options.layout`: `['nullable', 'array', 'max:40']`
    - `options.layout.*`: `['array', 'size:2']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\ImportResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier?->company_name)`
  - `format`: `$this->format->value`
  - `detected_format`: `$this->detected_format?->value`
  - `status`: `$this->status->value`
  - `file_name`: `$this->file_name`
  - `file_size`: `$this->file_size`
  - `charset`: `$this->charset`
  - `currency`: `$this->currency`
  - `diff_threshold`: `$this->diff_threshold`
  - `total_rows`: `$this->total_rows`
  - `processed_rows`: `$this->processed_rows`
  - `progress_percent`: `$this->progressPercent()`
  - `inserted_rows`: `$this->inserted_rows`
  - `updated_rows`: `$this->updated_rows`
  - `skipped_rows`: `$this->skipped_rows`
  - `error_rows`: `$this->error_rows`
  - `error_log`: `$this->error_log ?? []`
  - `error_summary`: `$this->error_summary`
  - `diff_report_id`: `$this->diff_report_id`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'supplier:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/discount-matrices/{id}`

- **Route Name**: `supplier-catalog.discounts.show`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\DiscountMatrixResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `rule_type`: `$this->rule_type->value`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `discount_1`: `$this->discount_1`
  - `discount_2`: `$this->discount_2`
  - `discount_3`: `$this->discount_3`
  - `net_override_price`: `$this->net_override_price`
  - `multiplier_override`: `$this->multiplier_override`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `source`: `$this->source`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/supplier-catalog/discount-matrices/{id}`

- **Route Name**: `supplier-catalog.discounts.update`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\SaveDiscountMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$create ? 'required' : 'prohibited', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `rule_type`: `[$required, Rule::enum(DiscountRuleType::class)]`
    - `code`: `[$required, 'string', 'max:60']`
    - `description`: `['nullable', 'string', 'max:255']`
    - `discount_1`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `discount_2`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `discount_3`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `net_override_price`: `['nullable', 'numeric', 'min:0']`
    - `multiplier_override`: `['nullable', 'integer', Rule::in([1, 10, 100, 1000])]`
    - `valid_from`: `['nullable', 'date']`
    - `valid_until`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\DiscountMatrixResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `rule_type`: `$this->rule_type->value`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `discount_1`: `$this->discount_1`
  - `discount_2`: `$this->discount_2`
  - `discount_3`: `$this->discount_3`
  - `net_override_price`: `$this->net_override_price`
  - `multiplier_override`: `$this->multiplier_override`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `source`: `$this->source`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `RepriceSupplierCatalogJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/supplier-catalog/discount-matrices/{id}`

- **Route Name**: `supplier-catalog.discounts.destroy`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('rule_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `RepriceSupplierCatalogJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/etim-mappings`

- **Route Name**: `supplier-catalog.etim-mappings.index`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\EtimMappingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/etim-mappings`

- **Route Name**: `supplier-catalog.etim-mappings.store`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\EtimMappingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\SaveEtimMappingRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('etim_class_code'))) {
    $this->merge(['etim_class_code' => mb_strtoupper(trim($this->input('etim_class_code')))]);
}`
  - **Regole**:
    - `etim_class_code`: `[$required, 'string', 'max:20', Rule::unique('supplier_etim_category_mappings', 'etim_class_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($current)]`
    - `etim_version`: `['nullable', 'string', 'max:10']`
    - `product_category_id`: `[$required, 'uuid', Rule::exists('product_categories', 'id')->where('tenant_id', $tenantId)]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\EtimMappingResource`
  - `id`: `$this->id`
  - `etim_class_code`: `$this->etim_class_code`
  - `etim_version`: `$this->etim_version`
  - `product_category_id`: `$this->product_category_id`
  - `product_category_name`: `$this->resource->getAttribute('category_name')`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/etim-mappings/apply`

- **Route Name**: `supplier-catalog.etim-mappings.apply`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\EtimMappingController@apply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['updated' => $updated], $this->message('etim_mappings_applied'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/supplier-catalog/etim-mappings/{id}`

- **Route Name**: `supplier-catalog.etim-mappings.update`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\EtimMappingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\SaveEtimMappingRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('etim_class_code'))) {
    $this->merge(['etim_class_code' => mb_strtoupper(trim($this->input('etim_class_code')))]);
}`
  - **Regole**:
    - `etim_class_code`: `[$required, 'string', 'max:20', Rule::unique('supplier_etim_category_mappings', 'etim_class_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($current)]`
    - `etim_version`: `['nullable', 'string', 'max:10']`
    - `product_category_id`: `[$required, 'uuid', Rule::exists('product_categories', 'id')->where('tenant_id', $tenantId)]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\EtimMappingResource`
  - `id`: `$this->id`
  - `etim_class_code`: `$this->etim_class_code`
  - `etim_version`: `$this->etim_version`
  - `product_category_id`: `$this->product_category_id`
  - `product_category_name`: `$this->resource->getAttribute('category_name')`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['etim_class_code']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/supplier-catalog/etim-mappings/{id}`

- **Route Name**: `supplier-catalog.etim-mappings.destroy`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\EtimMappingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('etim_mapping_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/imports`

- **Route Name**: `supplier-catalog.imports.index`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\ImportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'supplier:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->filled('status'))`
  - Branch: `if (request()->filled('supplier_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/imports`

- **Route Name**: `supplier-catalog.imports.store`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\ImportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\StoreImportRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `foreach (['mapping', 'options'] as $field) {
    $value = $this->input($field);
    if (is_string($value) && $value !== '') {
        $decoded = json_decode($value, true);
        $this->merge([$field => is_array($decoded) ? $decoded : null]);
    }
}`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('supplier_catalog.max_upload_mb', 1024) * 1024]`
    - `supplier_id`: `['required', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `format`: `['nullable', Rule::enum(ImportFormat::class)]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `diff_threshold`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `mapping`: `['nullable', 'array']`
    - `mapping.columns`: `['nullable', 'array']`
    - `options`: `['nullable', 'array']`
    - `options.charset`: `['nullable', 'string', 'max:20']`
    - `options.delimiter`: `['nullable', 'string', 'max:1']`
    - `options.sheet`: `['nullable', 'integer', 'min:1', 'max:50']`
    - `options.has_header`: `['nullable', 'boolean']`
    - `options.price_decimals`: `['nullable', 'integer', 'min:0', 'max:6']`
    - `options.net_indicator`: `['nullable', 'string', 'max:2']`
    - `options.layout`: `['nullable', 'array', 'max:40']`
    - `options.layout.*`: `['array', 'size:2']`
    - `options.datanorm_columns`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\ImportResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier?->company_name)`
  - `format`: `$this->format->value`
  - `detected_format`: `$this->detected_format?->value`
  - `status`: `$this->status->value`
  - `file_name`: `$this->file_name`
  - `file_size`: `$this->file_size`
  - `charset`: `$this->charset`
  - `currency`: `$this->currency`
  - `diff_threshold`: `$this->diff_threshold`
  - `total_rows`: `$this->total_rows`
  - `processed_rows`: `$this->processed_rows`
  - `progress_percent`: `$this->progressPercent()`
  - `inserted_rows`: `$this->inserted_rows`
  - `updated_rows`: `$this->updated_rows`
  - `skipped_rows`: `$this->skipped_rows`
  - `error_rows`: `$this->error_rows`
  - `error_log`: `$this->error_log ?? []`
  - `error_summary`: `$this->error_summary`
  - `diff_report_id`: `$this->diff_report_id`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'supplier:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/imports/{id}`

- **Route Name**: `supplier-catalog.imports.show`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\ImportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\ImportResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier?->company_name)`
  - `format`: `$this->format->value`
  - `detected_format`: `$this->detected_format?->value`
  - `status`: `$this->status->value`
  - `file_name`: `$this->file_name`
  - `file_size`: `$this->file_size`
  - `charset`: `$this->charset`
  - `currency`: `$this->currency`
  - `diff_threshold`: `$this->diff_threshold`
  - `total_rows`: `$this->total_rows`
  - `processed_rows`: `$this->processed_rows`
  - `progress_percent`: `$this->progressPercent()`
  - `inserted_rows`: `$this->inserted_rows`
  - `updated_rows`: `$this->updated_rows`
  - `skipped_rows`: `$this->skipped_rows`
  - `error_rows`: `$this->error_rows`
  - `error_log`: `$this->error_log ?? []`
  - `error_summary`: `$this->error_summary`
  - `diff_report_id`: `$this->diff_report_id`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'supplier:id,company_name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/supplier-catalog/imports/{id}`

- **Route Name**: `supplier-catalog.imports.destroy`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\ImportController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('import_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/items`

- **Route Name**: `supplier-catalog.items.index`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\ItemController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\ItemResource`
  - `id`: `(string) $row->id`
  - `supplier_id`: `(string) $row->supplier_id`
  - `supplier_name`: `$row->supplier_name`
  - `supplier_sku`: `$row->supplier_sku`
  - `manufacturer_code`: `$row->manufacturer_code`
  - `manufacturer_name`: `$row->manufacturer_name`
  - `ean_gtin`: `$row->ean_gtin`
  - `etim_class_code`: `$row->etim_class_code`
  - `merchandise_group_code`: `$row->merchandise_group_code`
  - `short_description`: `$row->short_description`
  - `unit_of_measure`: `$row->unit_of_measure`
  - `price_unit_multiplier`: `$multiplier`
  - `list_price`: `(float) $row->list_price`
  - `unit_list_price`: `round((float) $row->list_price / $multiplier, 4)`
  - `net_price`: `(float) $row->net_price_cached`
  - `currency`: `$row->currency`
  - `discounts`: `[(float) $row->applied_discount_1, (float) $row->applied_discount_2, (float) $row->applied_discount_3]`
  - `discount_family_code`: `$row->discount_family_code`
  - `moq`: `(float) $row->moq`
  - `order_multiple`: `(float) $row->order_multiple`
  - `lead_time_days`: `$row->lead_time_days === null ? null : (int) $row->lead_time_days`
  - `availability_status`: `$row->availability_status`
  - `promoted_product_id`: `$row->promoted_product_id`
  - `is_promoted`: `$row->promoted_product_id !== null`
  - `valid_until`: `$row->valid_until === null ? null : substr((string) $row->valid_until, 0, 10)`
  - `last_imported_at`: `$row->last_imported_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/items/facets`

- **Route Name**: `supplier-catalog.items.facets`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\ItemController@facets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($search->facets($this->tenantId(), $this->filters()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/items/{id}`

- **Route Name**: `supplier-catalog.items.show`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\ItemController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\ItemDetailResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplierName`
  - `import_id`: `$this->import_id`
  - `supplier_sku`: `$this->supplier_sku`
  - `manufacturer_code`: `$this->manufacturer_code`
  - `manufacturer_name`: `$this->manufacturer_name`
  - `ean_gtin`: `$this->ean_gtin`
  - `etim_class_code`: `$this->etim_class_code`
  - `etim_version`: `$this->etim_version`
  - `etim_features`: `$this->etim_features ?? []`
  - `merchandise_group_code`: `$this->merchandise_group_code`
  - `short_description`: `$this->short_description`
  - `long_description`: `$this->long_description`
  - `unit_of_measure`: `$this->unit_of_measure`
  - `price_unit_multiplier`: `$this->price_unit_multiplier`
  - `list_price`: `$this->list_price`
  - `unit_list_price`: `round($this->unitListPrice(), 4)`
  - `net_price`: `$this->net_price_cached`
  - `is_net_price`: `$this->is_net_price`
  - `currency`: `$this->currency`
  - `vat_rate`: `$this->vat_rate`
  - `discounts`: `[$this->applied_discount_1, $this->applied_discount_2, $this->applied_discount_3]`
  - `discount_family_code`: `$this->discount_family_code`
  - `moq`: `$this->moq`
  - `order_multiple`: `$this->order_multiple`
  - `lead_time_days`: `$this->lead_time_days`
  - `availability_status`: `$this->availability_status`
  - `stock_quantity_supplier`: `$this->stock_quantity_supplier`
  - `image_urls`: `$this->image_urls ?? []`
  - `datasheet_urls`: `$this->datasheet_urls ?? []`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `last_imported_at`: `$this->last_imported_at?->toIso8601String()`
  - `promoted_product_id`: `$this->promoted_product_id`
  - `is_promoted`: `$this->promoted_product_id !== null`
  - `competing_offers`: `$this->offers`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/items/{id}/promote`

- **Route Name**: `supplier-catalog.items.promote`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\ItemController@promote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\PromoteItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `markup_percent`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `sale_price`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['product_id' => (string) $result['product']->id, 'sku' => $result['product']->sku, 'name' => $result['product']->name, 'barcode' => $result['product']->barcode, 'unit_measure' => $result['product']->unit_measure, 'tax_rate' => (float) $result['product']->tax_rate, 'cost_price' => (float) $result['product']->cost_price, 'sale_price' => (float) $result['product']->sale_price, 'created' => $result['created']], $this->message($result['created'] ? 'item_promoted' : 'item_linked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/origin-documents`

- **Route Name**: `supplier-catalog.origin-documents.index`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->filled($filter))`
  - Branch: `if (request()->filled('expiring_within_days'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/origin-documents`

- **Route Name**: `supplier-catalog.origin-documents.store`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\SaveOriginDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$create ? 'required' : 'prohibited', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `document_type`: `[$required, Rule::enum(OriginDocumentType::class)]`
    - `number`: `[$required, 'string', 'max:80']`
    - `issue_date`: `[$required, 'date']`
    - `valid_until`: `['nullable', 'date', 'after_or_equal:issue_date']`
    - `issuing_authority`: `['nullable', 'string', 'max:160']`
    - `agreement_code`: `['nullable', 'string', 'max:60']`
    - `status`: `['sometimes', Rule::in([SupplierOriginDocument::Active, SupplierOriginDocument::Revoked])]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `item_ids`: `['sometimes', 'array', 'max:500']`
    - `item_ids.*`: `['uuid', 'distinct', Rule::exists('external_catalog_items', 'id')->where('tenant_id', $tenantId)]`
    - `file`: `['sometimes', 'file', 'mimes:pdf,png,jpg,jpeg', 'max:' . (int) config('supplier_catalog.origin_max_attachment_kb', 10240)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\OriginDocumentResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `document_type`: `$this->document_type->value`
  - `number`: `$this->number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `issuing_authority`: `$this->issuing_authority`
  - `agreement_code`: `$this->agreement_code`
  - `status`: `$this->status`
  - `validity`: `$this->validity()`
  - `days_left`: `$this->valid_until === null ? null : (int) now()->startOfDay()->diffInDays($this->valid_until->copy()->startOfDay(), false)`
  - `has_file`: `$this->file_path !== null`
  - `file_name`: `$this->file_name`
  - `notes`: `$this->notes`
  - `item_ids`: `app(OriginDocumentService::class)->itemIds($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/origin-documents/expiring`

- **Route Name**: `supplier-catalog.origin-documents.expiring`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@expiring`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\OriginDocumentResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `document_type`: `$this->document_type->value`
  - `number`: `$this->number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `issuing_authority`: `$this->issuing_authority`
  - `agreement_code`: `$this->agreement_code`
  - `status`: `$this->status`
  - `validity`: `$this->validity()`
  - `days_left`: `$this->valid_until === null ? null : (int) now()->startOfDay()->diffInDays($this->valid_until->copy()->startOfDay(), false)`
  - `has_file`: `$this->file_path !== null`
  - `file_name`: `$this->file_name`
  - `notes`: `$this->notes`
  - `item_ids`: `app(OriginDocumentService::class)->itemIds($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->expiring()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/origin-documents/{id}`

- **Route Name**: `supplier-catalog.origin-documents.show`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\OriginDocumentResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `document_type`: `$this->document_type->value`
  - `number`: `$this->number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `issuing_authority`: `$this->issuing_authority`
  - `agreement_code`: `$this->agreement_code`
  - `status`: `$this->status`
  - `validity`: `$this->validity()`
  - `days_left`: `$this->valid_until === null ? null : (int) now()->startOfDay()->diffInDays($this->valid_until->copy()->startOfDay(), false)`
  - `has_file`: `$this->file_path !== null`
  - `file_name`: `$this->file_name`
  - `notes`: `$this->notes`
  - `item_ids`: `app(OriginDocumentService::class)->itemIds($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/origin-documents/{id}`

- **Route Name**: `supplier-catalog.origin-documents.update`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\SaveOriginDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$create ? 'required' : 'prohibited', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `document_type`: `[$required, Rule::enum(OriginDocumentType::class)]`
    - `number`: `[$required, 'string', 'max:80']`
    - `issue_date`: `[$required, 'date']`
    - `valid_until`: `['nullable', 'date', 'after_or_equal:issue_date']`
    - `issuing_authority`: `['nullable', 'string', 'max:160']`
    - `agreement_code`: `['nullable', 'string', 'max:60']`
    - `status`: `['sometimes', Rule::in([SupplierOriginDocument::Active, SupplierOriginDocument::Revoked])]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `item_ids`: `['sometimes', 'array', 'max:500']`
    - `item_ids.*`: `['uuid', 'distinct', Rule::exists('external_catalog_items', 'id')->where('tenant_id', $tenantId)]`
    - `file`: `['sometimes', 'file', 'mimes:pdf,png,jpg,jpeg', 'max:' . (int) config('supplier_catalog.origin_max_attachment_kb', 10240)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\OriginDocumentResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `document_type`: `$this->document_type->value`
  - `number`: `$this->number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `issuing_authority`: `$this->issuing_authority`
  - `agreement_code`: `$this->agreement_code`
  - `status`: `$this->status`
  - `validity`: `$this->validity()`
  - `days_left`: `$this->valid_until === null ? null : (int) now()->startOfDay()->diffInDays($this->valid_until->copy()->startOfDay(), false)`
  - `has_file`: `$this->file_path !== null`
  - `file_name`: `$this->file_name`
  - `notes`: `$this->notes`
  - `item_ids`: `app(OriginDocumentService::class)->itemIds($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/supplier-catalog/origin-documents/{id}`

- **Route Name**: `supplier-catalog.origin-documents.destroy`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('origin_document_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/origin-documents/{id}/file`

- **Route Name**: `supplier-catalog.origin-documents.file`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginDocumentController@file`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->disk()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/origin-statuses`

- **Route Name**: `supplier-catalog.origin-statuses.index`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginStatusController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/origin-statuses`

- **Route Name**: `supplier-catalog.origin-statuses.store`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginStatusController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\SaveOriginStatusRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('origin_country'))) {
    $this->merge(['origin_country' => strtoupper($this->input('origin_country'))]);
}`
  - **Regole**:
    - `supplier_id`: `[$create ? 'required' : 'prohibited', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `item_id`: `[$create ? 'nullable' : 'prohibited', 'uuid', Rule::exists('external_catalog_items', 'id')->where('tenant_id', $tenantId)]`
    - `origin_country`: `[$required, 'string', 'size:2', 'alpha']`
    - `preferential_status`: `[$required, Rule::enum(PreferentialStatus::class)]`
    - `agreement_code`: `['nullable', 'string', 'max:60']`
    - `hs_code`: `['nullable', 'string', 'max:12', 'regex:/^[0-9. ]+$/']`
    - `duty_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `preferential_duty_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_until`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\OriginStatusResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `item_id`: `$this->item_id`
  - `origin_country`: `$this->origin_country`
  - `preferential_status`: `$this->preferential_status->value`
  - `agreement_code`: `$this->agreement_code`
  - `hs_code`: `$this->hs_code`
  - `duty_rate_percent`: `$this->duty_rate_percent`
  - `preferential_duty_rate_percent`: `$this->preferential_duty_rate_percent`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/origin-statuses/{id}`

- **Route Name**: `supplier-catalog.origin-statuses.show`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginStatusController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\OriginStatusResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `item_id`: `$this->item_id`
  - `origin_country`: `$this->origin_country`
  - `preferential_status`: `$this->preferential_status->value`
  - `agreement_code`: `$this->agreement_code`
  - `hs_code`: `$this->hs_code`
  - `duty_rate_percent`: `$this->duty_rate_percent`
  - `preferential_duty_rate_percent`: `$this->preferential_duty_rate_percent`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/supplier-catalog/origin-statuses/{id}`

- **Route Name**: `supplier-catalog.origin-statuses.update`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginStatusController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\SaveOriginStatusRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('origin_country'))) {
    $this->merge(['origin_country' => strtoupper($this->input('origin_country'))]);
}`
  - **Regole**:
    - `supplier_id`: `[$create ? 'required' : 'prohibited', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `item_id`: `[$create ? 'nullable' : 'prohibited', 'uuid', Rule::exists('external_catalog_items', 'id')->where('tenant_id', $tenantId)]`
    - `origin_country`: `[$required, 'string', 'size:2', 'alpha']`
    - `preferential_status`: `[$required, Rule::enum(PreferentialStatus::class)]`
    - `agreement_code`: `['nullable', 'string', 'max:60']`
    - `hs_code`: `['nullable', 'string', 'max:12', 'regex:/^[0-9. ]+$/']`
    - `duty_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `preferential_duty_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_until`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\OriginStatusResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `item_id`: `$this->item_id`
  - `origin_country`: `$this->origin_country`
  - `preferential_status`: `$this->preferential_status->value`
  - `agreement_code`: `$this->agreement_code`
  - `hs_code`: `$this->hs_code`
  - `duty_rate_percent`: `$this->duty_rate_percent`
  - `preferential_duty_rate_percent`: `$this->preferential_duty_rate_percent`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/supplier-catalog/origin-statuses/{id}`

- **Route Name**: `supplier-catalog.origin-statuses.destroy`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\OriginStatusController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('origin_status_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/price-comparison/create-purchase-orders`

- **Route Name**: `supplier-catalog.comparison.purchase-orders`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\PriceComparisonController@createPurchaseOrders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\CreatePurchaseOrdersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `allocations`: `['required', 'array', 'min:1', 'max:500']`
    - `allocations.*.item_id`: `['required', 'uuid']`
    - `allocations.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `order_date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse(['purchase_orders' => $orders], $this->message('purchase_orders_created'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/price-comparison/evaluate`

- **Route Name**: `supplier-catalog.comparison.evaluate`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\PriceComparisonController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\EvaluateComparisonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['nullable', 'array', 'max:500']`
    - `lines.*.key`: `['nullable', 'string', 'max:40']`
    - `lines.*.item_id`: `['nullable', 'uuid']`
    - `lines.*.ean_gtin`: `['nullable', 'string', 'max:20']`
    - `lines.*.manufacturer_code`: `['nullable', 'string', 'max:80']`
    - `lines.*.manufacturer_name`: `['nullable', 'string', 'max:120']`
    - `lines.*.description`: `['nullable', 'string', 'max:500']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.max_lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `quote_id`: `['nullable', 'uuid']`
    - `bom_id`: `['nullable', 'uuid']`
    - `purchase_request_id`: `['nullable', 'uuid']`
    - `quantity`: `['nullable', 'numeric', 'gt:0']`
    - `overrides`: `['nullable', 'array']`
    - `overrides.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($comparison->evaluate($this->tenantId(), $request->validated()), $this->message('comparison_ready'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/price-diffs`

- **Route Name**: `supplier-catalog.diffs.index`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\PriceDiffController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['import:id,file_name', 'supplier:id,company_name']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->filled('supplier_id'))`
  - Branch: `if (filter_var(request()->query('only_alerts', false), FILTER_VALIDATE_BOOLEAN))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-catalog/price-diffs/{reportId}`

- **Route Name**: `supplier-catalog.diffs.show`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\PriceDiffController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `reportId`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\DiffItemResource`
  - `id`: `$this->id`
  - `report_id`: `$this->report_id`
  - `external_item_id`: `$this->external_item_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_sku`: `$this->supplier_sku`
  - `manufacturer_code`: `$this->manufacturer_code`
  - `ean_gtin`: `$this->ean_gtin`
  - `description`: `$this->description`
  - `currency`: `$this->currency`
  - `old_list_price`: `$this->old_list_price`
  - `new_list_price`: `$this->new_list_price`
  - `old_net_price`: `$this->old_net_price`
  - `new_net_price`: `$this->new_net_price`
  - `delta_percent`: `$this->delta_percent`
  - `exceeds_threshold`: `$this->exceeds_threshold`
  - `is_promoted_product`: `$this->is_promoted_product`
  - `promoted_product_id`: `$this->promoted_product_id`
  - `product_cost_price`: `$this->product_cost_price`
  - `product_sale_price`: `$this->product_sale_price`
  - `current_margin_percent`: `$this->is_promoted_product ? $this->currentMarginPercent() : null`
  - `projected_margin_percent`: `$this->is_promoted_product ? $this->projectedMarginPercent() : null`
  - `impacted_quotes_count`: `$this->impacted_quotes_count`
  - `impacted_boms_count`: `$this->impacted_boms_count`
  - `recalculated_at`: `$this->recalculated_at?->toIso8601String()`
- **JsonResource**: `Modules\SupplierCatalog\Http\Resources\DiffReportResource`
  - `id`: `$this->id`
  - `import_id`: `$this->import_id`
  - `import_file_name`: `$this->whenLoaded('import', fn(): ?string => $this->import?->file_name)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier?->company_name)`
  - `threshold_percent`: `$this->threshold_percent`
  - `items_compared`: `$this->items_compared`
  - `items_changed`: `$this->items_changed`
  - `items_above_threshold`: `$this->items_above_threshold`
  - `items_new`: `$this->items_new`
  - `promoted_impacted`: `$this->promoted_impacted`
  - `status`: `$this->status`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['import:id,file_name', 'supplier:id,company_name']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (filter_var(request()->query('only_alerts', false), FILTER_VALIDATE_BOOLEAN))`
  - Branch: `if (request()->filled('promoted'))`
  - Branch: `if (request()->filled('min_delta') && is_numeric(request()->query('min_delta')))`
  - Branch: `if (request()->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-catalog/price-diffs/{reportId}/recalculate-margins`

- **Route Name**: `supplier-catalog.diffs.recalculate`
- **Action**: `Modules\SupplierCatalog\Http\Controllers\PriceDiffController@recalculateMargins`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_catalog`

#### Parametri di Route e Query String
- **Route Params**: `reportId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierCatalog\Http\Requests\RecalculateMarginsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `item_ids`: `['nullable', 'array', 'max:5000']`
    - `item_ids.*`: `['uuid']`
    - `mode`: `['nullable', Rule::in([MarginRecalculationService::MODE_MARGIN, MarginRecalculationService::MODE_AMOUNT])]`
    - `update_draft_quotes`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($summary, $this->message('margins_recalculated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

