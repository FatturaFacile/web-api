# Modulo: MANUFACTURING COSTING

Totale endpoint: **24**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/manufacturing/costing/co-product-rules` | `manufacturing.costing.rules.index` | `Modules\ManufacturingCosting\Http\Controllers\CoProductRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `POST` | `/api/v1/manufacturing/costing/co-product-rules` | `manufacturing.costing.rules.store` | `Modules\ManufacturingCosting\Http\Controllers\CoProductRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `PUT` | `/api/v1/manufacturing/costing/co-product-rules/{id}` | `manufacturing.costing.rules.update` | `Modules\ManufacturingCosting\Http\Controllers\CoProductRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `DELETE` | `/api/v1/manufacturing/costing/co-product-rules/{id}` | `manufacturing.costing.rules.destroy` | `Modules\ManufacturingCosting\Http\Controllers\CoProductRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/orders` | `manufacturing.costing.orders.index` | `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/orders/{orderId}` | `manufacturing.costing.orders.show` | `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/orders/{orderId}/entries` | `manufacturing.costing.orders.entries` | `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@entries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `POST` | `/api/v1/manufacturing/costing/orders/{orderId}/entries` | `manufacturing.costing.orders.entries.store` | `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@postEntry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `PATCH` | `/api/v1/manufacturing/costing/orders/{orderId}/ledger` | `manufacturing.costing.orders.ledger` | `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@updateLedger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `POST` | `/api/v1/manufacturing/costing/orders/{orderId}/settle` | `manufacturing.costing.orders.settle` | `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `POST` | `/api/v1/manufacturing/costing/orders/{orderId}/settlement/preview` | `manufacturing.costing.orders.preview` | `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/orders/{orderId}/variances` | `manufacturing.costing.orders.variances` | `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@variances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/reports/export` | `manufacturing.costing.reports.export` | `Modules\ManufacturingCosting\Http\Controllers\CostingReportController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/reports/variance-analysis` | `manufacturing.costing.reports.variance` | `Modules\ManufacturingCosting\Http\Controllers\CostingReportController@varianceAnalysis` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/reports/wip-valuation` | `manufacturing.costing.reports.wip` | `Modules\ManufacturingCosting\Http\Controllers\CostingReportController@wipValuation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/rollup-versions` | `manufacturing.costing.versions.index` | `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `POST` | `/api/v1/manufacturing/costing/rollup-versions` | `manufacturing.costing.versions.store` | `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/rollup-versions/{id}` | `manufacturing.costing.versions.show` | `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `PUT` | `/api/v1/manufacturing/costing/rollup-versions/{id}` | `manufacturing.costing.versions.update` | `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `DELETE` | `/api/v1/manufacturing/costing/rollup-versions/{id}` | `manufacturing.costing.versions.destroy` | `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `POST` | `/api/v1/manufacturing/costing/rollup-versions/{id}/archive` | `manufacturing.costing.versions.archive` | `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `POST` | `/api/v1/manufacturing/costing/rollup-versions/{id}/freeze` | `manufacturing.costing.versions.freeze` | `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@freeze` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/rollup-versions/{id}/items` | `manufacturing.costing.versions.items` | `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@items` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |
| `GET|HEAD` | `/api/v1/manufacturing/costing/rollup-versions/{id}/tree` | `manufacturing.costing.versions.tree` | `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@tree` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/manufacturing/costing/co-product-rules`

- **Route Name**: `manufacturing.costing.rules.index`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\CoProductRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\CoProductRuleResource`
  - `id`: `$this->id`
  - `bom_id`: `$this->bom_id`
  - `product_item_id`: `$this->product_item_id`
  - `product_type`: `$this->product_type->value`
  - `allocation_method`: `$this->allocation_method->value`
  - `output_ratio_qty`: `(float) $this->output_ratio_qty`
  - `unit_sales_price`: `(float) $this->unit_sales_price`
  - `further_processing_cost_unit`: `(float) $this->further_processing_cost_unit`
  - `selling_cost_unit`: `(float) $this->selling_cost_unit`
  - `physical_basis_unit`: `(float) $this->physical_basis_unit`
  - `fixed_percentage`: `$this->fixed_percentage !== null ? (float) $this->fixed_percentage : null`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/costing/co-product-rules`

- **Route Name**: `manufacturing.costing.rules.store`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\CoProductRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\StoreCoProductRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bom_id`: `['required', 'uuid', Rule::exists('mfg_boms', 'id')->where('tenant_id', $tenantId)]`
    - `product_item_id`: `['required', 'uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)]`
    - `product_type`: `['required', Rule::enum(ProductType::class)]`
    - `allocation_method`: `['required', Rule::enum(AllocationMethod::class)]`
    - `output_ratio_qty`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `unit_sales_price`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `further_processing_cost_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `selling_cost_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `physical_basis_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `fixed_percentage`: `['nullable', 'numeric', 'min:0', 'max:100', 'required_if:allocation_method,fixed_percentage']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\CoProductRuleResource`
  - `id`: `$this->id`
  - `bom_id`: `$this->bom_id`
  - `product_item_id`: `$this->product_item_id`
  - `product_type`: `$this->product_type->value`
  - `allocation_method`: `$this->allocation_method->value`
  - `output_ratio_qty`: `(float) $this->output_ratio_qty`
  - `unit_sales_price`: `(float) $this->unit_sales_price`
  - `further_processing_cost_unit`: `(float) $this->further_processing_cost_unit`
  - `selling_cost_unit`: `(float) $this->selling_cost_unit`
  - `physical_basis_unit`: `(float) $this->physical_basis_unit`
  - `fixed_percentage`: `$this->fixed_percentage !== null ? (float) $this->fixed_percentage : null`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/costing/co-product-rules/{id}`

- **Route Name**: `manufacturing.costing.rules.update`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\CoProductRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\UpdateCoProductRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_type`: `['required', Rule::enum(ProductType::class)]`
    - `allocation_method`: `['required', Rule::enum(AllocationMethod::class)]`
    - `output_ratio_qty`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `unit_sales_price`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `further_processing_cost_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `selling_cost_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `physical_basis_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `fixed_percentage`: `['nullable', 'numeric', 'min:0', 'max:100', 'required_if:allocation_method,fixed_percentage']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\CoProductRuleResource`
  - `id`: `$this->id`
  - `bom_id`: `$this->bom_id`
  - `product_item_id`: `$this->product_item_id`
  - `product_type`: `$this->product_type->value`
  - `allocation_method`: `$this->allocation_method->value`
  - `output_ratio_qty`: `(float) $this->output_ratio_qty`
  - `unit_sales_price`: `(float) $this->unit_sales_price`
  - `further_processing_cost_unit`: `(float) $this->further_processing_cost_unit`
  - `selling_cost_unit`: `(float) $this->selling_cost_unit`
  - `physical_basis_unit`: `(float) $this->physical_basis_unit`
  - `fixed_percentage`: `$this->fixed_percentage !== null ? (float) $this->fixed_percentage : null`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/manufacturing/costing/co-product-rules/{id}`

- **Route Name**: `manufacturing.costing.rules.destroy`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\CoProductRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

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

### `GET|HEAD /api/v1/manufacturing/costing/orders`

- **Route Name**: `manufacturing.costing.orders.index`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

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

### `GET|HEAD /api/v1/manufacturing/costing/orders/{orderId}`

- **Route Name**: `manufacturing.costing.orders.show`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->costSheet($orderId), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/costing/orders/{orderId}/entries`

- **Route Name**: `manufacturing.costing.orders.entries`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@entries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\LedgerEntryResource`
  - `id`: `$this->id`
  - `entry_type`: `$this->entry_type->value`
  - `posting_date`: `$this->posting_date->toDateString()`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `work_center_id`: `$this->work_center_id`
  - `quantity`: `(float) $this->quantity`
  - `standard_rate`: `(float) $this->standard_rate`
  - `actual_rate`: `(float) $this->actual_rate`
  - `standard_amount`: `(float) $this->standard_amount`
  - `actual_amount`: `(float) $this->actual_amount`
  - `wip_delta`: `(float) $this->wip_delta`
  - `wip_balance_after`: `(float) $this->wip_balance_after`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `description`: `$this->description`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/costing/orders/{orderId}/entries`

- **Route Name**: `manufacturing.costing.orders.entries.store`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@postEntry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\PostLedgerEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entry_type`: `['required', Rule::in(array_map(static fn(LedgerEntryType $type): string => $type->value, self::ManualTypes))]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:1000000000']`
    - `quantity`: `['nullable', 'numeric', 'min:0', 'max:1000000000', 'required_if:entry_type,by_product_recovery']`
    - `minutes`: `['nullable', 'numeric', 'min:0', 'max:10000000']`
    - `standard_rate`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `posting_date`: `['nullable', 'date']`
    - `mfg_item_id`: `['nullable', 'uuid', 'required_if:entry_type,by_product_recovery', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)]`
    - `work_center_id`: `['nullable', 'uuid', Rule::exists('mfg_work_centers', 'id')->where('tenant_id', $tenantId)]`
    - `description`: `['nullable', 'string', 'max:240']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\LedgerEntryResource`
  - `id`: `$this->id`
  - `entry_type`: `$this->entry_type->value`
  - `posting_date`: `$this->posting_date->toDateString()`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `work_center_id`: `$this->work_center_id`
  - `quantity`: `(float) $this->quantity`
  - `standard_rate`: `(float) $this->standard_rate`
  - `actual_rate`: `(float) $this->actual_rate`
  - `standard_amount`: `(float) $this->standard_amount`
  - `actual_amount`: `(float) $this->actual_amount`
  - `wip_delta`: `(float) $this->wip_delta`
  - `wip_balance_after`: `(float) $this->wip_balance_after`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `description`: `$this->description`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PATCH /api/v1/manufacturing/costing/orders/{orderId}/ledger`

- **Route Name**: `manufacturing.costing.orders.ledger`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@updateLedger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\UpdateLedgerSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valuation_method`: `['required', Rule::enum(CostValuationMethod::class)]`
    - `post_to_gl`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\OrderCostLedgerResource`
  - `__raw__`: `['id' => $this->id, 'production_order_id' => $this->production_order_id, 'order_number' => $order?->order_number, 'order_status' => $order?->status, 'item_code' => $order?->relationLoaded('mfgItem') ? $order->mfgItem?->item_code : null, 'item_name' => $order?->relationLoaded('mfgItem') ? $order->mfgItem?->name : null, 'standard_cost_rollup_version_id' => $this->standard_cost_rollup_version_id, 'valuation_method' => $this->valuation_method->value, 'status' => $this->status->value, 'currency_code' => $this->currency_code, 'post_to_gl' => (bool) $this->post_to_gl, 'settled_at' => $this->settled_at?->toIso8601String(), 'settled_by' => $this->settled_by, 'settlement_journal_entry_id' => $this->settlement_journal_entry_id] + $amounts`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'productionOrder.mfgItem'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/costing/orders/{orderId}/settle`

- **Route Name**: `manufacturing.costing.orders.settle`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\SettleProductionOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valuation_method`: `['nullable', Rule::enum(CostValuationMethod::class)]`
    - `posting_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new SettleAndCloseProductionOrderCostingCommand(productionOrderId: $orderId, valuationMethod: isset($data['valuation_method']) ? CostValuationMethod::from($data['valuation_method']) : null, postingDate: $data['posting_date'] ?? null, actorUserId: $this->userId())), $this->message('settled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/costing/orders/{orderId}/settlement/preview`

- **Route Name**: `manufacturing.costing.orders.preview`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\SettleProductionOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valuation_method`: `['nullable', Rule::enum(CostValuationMethod::class)]`
    - `posting_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new SettleAndCloseProductionOrderCostingCommand(productionOrderId: $orderId, valuationMethod: isset($data['valuation_method']) ? CostValuationMethod::from($data['valuation_method']) : null, postingDate: $data['posting_date'] ?? null, preview: true)), $this->message('previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/costing/orders/{orderId}/variances`

- **Route Name**: `manufacturing.costing.orders.variances`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController@variances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\VarianceBreakdownResource`
  - `id`: `$this->id`
  - `production_order_id`: `$this->production_order_id`
  - `scope`: `$this->scope`
  - `line_reference`: `$this->line_reference`
  - `label`: `$this->label`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `work_center_id`: `$this->work_center_id`
  - `department_code`: `$this->department_code`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `standard_cost_for_output`: `(float) $this->standard_cost_for_output`
  - `actual_cost`: `(float) $this->actual_cost`
  - `material_usage_variance`: `(float) $this->material_usage_variance`
  - `material_price_variance`: `(float) $this->material_price_variance`
  - `scrap_yield_variance`: `(float) $this->scrap_yield_variance`
  - `labor_efficiency_variance`: `(float) $this->labor_efficiency_variance`
  - `labor_rate_variance`: `(float) $this->labor_rate_variance`
  - `machine_efficiency_variance`: `(float) $this->machine_efficiency_variance`
  - `machine_rate_variance`: `(float) $this->machine_rate_variance`
  - `subcontracting_variance`: `(float) $this->subcontracting_variance`
  - `overhead_absorption_variance`: `(float) $this->overhead_absorption_variance`
  - `total_variance`: `(float) $this->total_variance`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/costing/reports/export`

- **Route Name**: `manufacturing.costing.reports.export`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\CostingReportController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\CostingReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `department_code`: `['nullable', 'string', 'max:40']`
    - `work_center_id`: `['nullable', 'uuid', Rule::exists('mfg_work_centers', 'id')->where('tenant_id', $tenantId)]`
    - `item_id`: `['nullable', 'uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)]`
    - `category`: `['nullable', Rule::in(array_keys(GetProductionVarianceAnalysisReportHandler::Categories))]`
    - `standard`: `['nullable', Rule::enum(ValuationStandard::class)]`
    - `fiscal_year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `dataset`: `['nullable', Rule::in(['variance', 'wip'])]`
    - `format`: `['nullable', Rule::in(['csv', 'xlsx', 'pdf', 'json'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/costing/reports/variance-analysis`

- **Route Name**: `manufacturing.costing.reports.variance`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\CostingReportController@varianceAnalysis`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\CostingReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `department_code`: `['nullable', 'string', 'max:40']`
    - `work_center_id`: `['nullable', 'uuid', Rule::exists('mfg_work_centers', 'id')->where('tenant_id', $tenantId)]`
    - `item_id`: `['nullable', 'uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)]`
    - `category`: `['nullable', Rule::in(array_keys(GetProductionVarianceAnalysisReportHandler::Categories))]`
    - `standard`: `['nullable', Rule::enum(ValuationStandard::class)]`
    - `fiscal_year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `dataset`: `['nullable', Rule::in(['variance', 'wip'])]`
    - `format`: `['nullable', Rule::in(['csv', 'xlsx', 'pdf', 'json'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($this->query($request)), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/costing/reports/wip-valuation`

- **Route Name**: `manufacturing.costing.reports.wip`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\CostingReportController@wipValuation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\CostingReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `department_code`: `['nullable', 'string', 'max:40']`
    - `work_center_id`: `['nullable', 'uuid', Rule::exists('mfg_work_centers', 'id')->where('tenant_id', $tenantId)]`
    - `item_id`: `['nullable', 'uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)]`
    - `category`: `['nullable', Rule::in(array_keys(GetProductionVarianceAnalysisReportHandler::Categories))]`
    - `standard`: `['nullable', Rule::enum(ValuationStandard::class)]`
    - `fiscal_year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `dataset`: `['nullable', Rule::in(['variance', 'wip'])]`
    - `format`: `['nullable', Rule::in(['csv', 'xlsx', 'pdf', 'json'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->wipSchedule($this->query($request)), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/costing/rollup-versions`

- **Route Name**: `manufacturing.costing.versions.index`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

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

### `POST /api/v1/manufacturing/costing/rollup-versions`

- **Route Name**: `manufacturing.costing.versions.store`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\RunStandardCostRollupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('standard_cost_rollup_versions', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `name`: `['required', 'string', 'max:160']`
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `effective_from`: `['required', 'date']`
    - `effective_to`: `['nullable', 'date', 'after_or_equal:effective_from']`
    - `valuation_standard`: `['required', Rule::enum(ValuationStandard::class)]`
    - `currency_code`: `['nullable', 'string', 'size:3']`
    - `item_ids`: `['nullable', 'array', 'max:500']`
    - `item_ids.*`: `['uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\StandardCostVersionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `valuation_standard`: `$this->valuation_standard->value`
  - `currency_code`: `$this->currency_code`
  - `notes`: `$this->notes`
  - `root_item_ids`: `$this->root_item_ids ?? []`
  - `items_count`: `(int) $this->items_count`
  - `nodes_count`: `(int) $this->nodes_count`
  - `total_standard_value`: `(float) $this->total_standard_value`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `frozen_by`: `$this->frozen_by`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/costing/rollup-versions/{id}`

- **Route Name**: `manufacturing.costing.versions.show`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\StandardCostVersionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `valuation_standard`: `$this->valuation_standard->value`
  - `currency_code`: `$this->currency_code`
  - `notes`: `$this->notes`
  - `root_item_ids`: `$this->root_item_ids ?? []`
  - `items_count`: `(int) $this->items_count`
  - `nodes_count`: `(int) $this->nodes_count`
  - `total_standard_value`: `(float) $this->total_standard_value`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `frozen_by`: `$this->frozen_by`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/costing/rollup-versions/{id}`

- **Route Name**: `manufacturing.costing.versions.update`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\RecalculateStandardCostRollupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `effective_from`: `['required', 'date']`
    - `effective_to`: `['nullable', 'date', 'after_or_equal:effective_from']`
    - `valuation_standard`: `['required', Rule::enum(ValuationStandard::class)]`
    - `item_ids`: `['nullable', 'array', 'max:500']`
    - `item_ids.*`: `['uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\StandardCostVersionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `valuation_standard`: `$this->valuation_standard->value`
  - `currency_code`: `$this->currency_code`
  - `notes`: `$this->notes`
  - `root_item_ids`: `$this->root_item_ids ?? []`
  - `items_count`: `(int) $this->items_count`
  - `nodes_count`: `(int) $this->nodes_count`
  - `total_standard_value`: `(float) $this->total_standard_value`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `frozen_by`: `$this->frozen_by`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/manufacturing/costing/rollup-versions/{id}`

- **Route Name**: `manufacturing.costing.versions.destroy`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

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

### `POST /api/v1/manufacturing/costing/rollup-versions/{id}/archive`

- **Route Name**: `manufacturing.costing.versions.archive`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\ArchiveStandardCostRollupVersionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\StandardCostVersionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `valuation_standard`: `$this->valuation_standard->value`
  - `currency_code`: `$this->currency_code`
  - `notes`: `$this->notes`
  - `root_item_ids`: `$this->root_item_ids ?? []`
  - `items_count`: `(int) $this->items_count`
  - `nodes_count`: `(int) $this->nodes_count`
  - `total_standard_value`: `(float) $this->total_standard_value`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `frozen_by`: `$this->frozen_by`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/costing/rollup-versions/{id}/freeze`

- **Route Name**: `manufacturing.costing.versions.freeze`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@freeze`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ManufacturingCosting\Http\Requests\FreezeStandardCostRollupVersionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\StandardCostVersionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `valuation_standard`: `$this->valuation_standard->value`
  - `currency_code`: `$this->currency_code`
  - `notes`: `$this->notes`
  - `root_item_ids`: `$this->root_item_ids ?? []`
  - `items_count`: `(int) $this->items_count`
  - `nodes_count`: `(int) $this->nodes_count`
  - `total_standard_value`: `(float) $this->total_standard_value`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `frozen_by`: `$this->frozen_by`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/costing/rollup-versions/{id}/items`

- **Route Name**: `manufacturing.costing.versions.items`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@items`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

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

### `GET|HEAD /api/v1/manufacturing/costing/rollup-versions/{id}/tree`

- **Route Name**: `manufacturing.costing.versions.tree`
- **Action**: `Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController@tree`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ManufacturingCosting\Http\Resources\StandardCostNodeResource`
  - `id`: `$this->id`
  - `root_item_id`: `$this->root_item_id`
  - `parent_node_id`: `$this->parent_node_id`
  - `node_type`: `$this->node_type`
  - `level`: `(int) $this->level`
  - `sequence`: `(int) $this->sequence`
  - `item_id`: `$this->item_id`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `subcontracting_phase_id`: `$this->subcontracting_phase_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `label`: `$this->label`
  - `quantity_per_parent`: `(float) $this->quantity_per_parent`
  - `scrap_factor`: `(float) $this->scrap_factor`
  - `component_material_cost`: `(float) $this->component_material_cost`
  - `direct_labor_cost`: `(float) $this->direct_labor_cost`
  - `machine_run_and_setup_cost`: `(float) $this->machine_run_and_setup_cost`
  - `subcontracting_cost`: `(float) $this->subcontracting_cost`
  - `manufacturing_overhead_surcharge`: `(float) $this->manufacturing_overhead_surcharge`
  - `co_product_by_product_credit`: `(float) $this->co_product_by_product_credit`
  - `total_standard_unit_cost`: `(float) $this->total_standard_unit_cost`
  - `extended_cost`: `(float) $this->extended_cost`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

