# Modulo: APP V1 INVENTORY

Totale endpoint: **9**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/inventory/labels/presets` | `inventory.labels.presets` | `App\Http\Controllers\Api\V1\Inventory\ProductLabelController@presets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/labels/print` | `inventory.labels.print` | `App\Http\Controllers\Api\V1\Inventory\ProductLabelController@print` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/products/variants/{variantId}` | `inventory.products.variants.show` | `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory/products/variants/{variantId}` | `inventory.products.variants.update` | `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `DELETE` | `/api/v1/inventory/products/variants/{variantId}` | `inventory.products.variants.destroy` | `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/products/{id}/barcode` | `inventory.products.barcode` | `App\Http\Controllers\Api\V1\Inventory\ProductBarcodeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/products/{parentId}/variants` | `inventory.products.variants.index` | `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/products/{parentId}/variants` | `inventory.products.variants.store` | `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/products/{parentId}/variants/generate` | `inventory.products.variants.generate` | `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/inventory/labels/presets`

- **Route Name**: `inventory.labels.presets`
- **Action**: `App\Http\Controllers\Api\V1\Inventory\ProductLabelController@presets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($registry->all(), __('labels.messages.presets'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/labels/print`

- **Route Name**: `inventory.labels.print`
- **Action**: `App\Http\Controllers\Api\V1\Inventory\ProductLabelController@print`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `inline`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Inventory\PrintLabelsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return array_merge(['layout_mode' => ['nullable', Rule::in(['preset', 'custom'])], 'preset' => ['nullable', 'string', 'max:50'], 'layout' => ['required_if:layout_mode,custom', 'nullable', 'array'], 'start_offset' => ['nullable', 'integer', 'min:0'], 'items' => ['required', 'array', 'min:1', 'max:200'], 'items.*.product_id' => ['required', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))->whereNull('deleted_at')], 'items.*.quantity' => ['required', 'integer', 'min:1', 'max:' . config('labels.max_quantity_per_item')]], LabelPresetRegistry::geometryRules('layout', 'required_if:layout_mode,custom'), LabelPresetRegistry::contentOptionRules('content_options'));`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (LabelPrintingException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/products/variants/{variantId}`

- **Route Name**: `inventory.products.variants.show`
- **Action**: `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `variantId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\ProductVariantResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `sku`: `$this->sku`
  - `barcode`: `$this->barcode`
  - `name`: `$this->name`
  - `price`: `(float) $this->sale_price`
  - `cost_price`: `(float) $this->cost_price`
  - `tax_rate`: `(float) $this->tax_rate`
  - `min_stock`: `$this->min_stock === null ? null : (float) $this->min_stock`
  - `attributes`: `$this->optionAttributes()`
  - `discontinue_on_zero_stock`: `$this->discontinuesOnZeroStock()`
  - `track_inventory`: `$this->track_inventory`
  - `is_active`: `$this->is_active`
  - `stock`: `$this->stock`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stock->quantityOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory/products/variants/{variantId}`

- **Route Name**: `inventory.products.variants.update`
- **Action**: `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `variantId`
- **Query/Input Estratti**:
  - `price`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Inventory\UpdateProductVariantRequest`
  - **Regole**:
    - `sku`: `['sometimes', 'string', 'max:50', Rule::unique('products', 'sku')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('variantId'))]`
    - `attributes`: `['sometimes', 'array', 'min:1']`
    - `discontinue_on_zero_stock`: `['sometimes', 'boolean']`
    - `price`: `['sometimes', 'numeric', 'min:0']`
    - `barcode`: `['nullable', 'string', 'max:50']`
    - `min_stock`: `['nullable', 'numeric', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ProductVariantResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `sku`: `$this->sku`
  - `barcode`: `$this->barcode`
  - `name`: `$this->name`
  - `price`: `(float) $this->sale_price`
  - `cost_price`: `(float) $this->cost_price`
  - `tax_rate`: `(float) $this->tax_rate`
  - `min_stock`: `$this->min_stock === null ? null : (float) $this->min_stock`
  - `attributes`: `$this->optionAttributes()`
  - `discontinue_on_zero_stock`: `$this->discontinuesOnZeroStock()`
  - `track_inventory`: `$this->track_inventory`
  - `is_active`: `$this->is_active`
  - `stock`: `$this->stock`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generator->nameFor()`, `$this->stock->quantityOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has($field))`
  - Branch: `if ($request->has('price'))`
  - Branch: `if ($request->has('attributes') || $flag !== null)`
  - Branch: `if ($request->has('attributes'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/inventory/products/variants/{variantId}`

- **Route Name**: `inventory.products.variants.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `variantId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('catalog.variants.deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($references->exist($variant->id))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/products/{id}/barcode`

- **Route Name**: `inventory.products.barcode`
- **Action**: `App\Http\Controllers\Api\V1\Inventory\ProductBarcodeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Inventory\ProductBarcodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `format`: `['nullable', Rule::in([BarcodeService::FORMAT_SVG, BarcodeService::FORMAT_PNG])]`
    - `type`: `['nullable', Rule::enum(BarcodeType::class)]`
    - `scale`: `['nullable', 'integer', 'between:1,10']`
    - `height`: `['nullable', 'integer', 'between:10,300']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (BarcodeGenerationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/products/{parentId}/variants`

- **Route Name**: `inventory.products.variants.index`
- **Action**: `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `parentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\ProductVariantResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `sku`: `$this->sku`
  - `barcode`: `$this->barcode`
  - `name`: `$this->name`
  - `price`: `(float) $this->sale_price`
  - `cost_price`: `(float) $this->cost_price`
  - `tax_rate`: `(float) $this->tax_rate`
  - `min_stock`: `$this->min_stock === null ? null : (float) $this->min_stock`
  - `attributes`: `$this->optionAttributes()`
  - `discontinue_on_zero_stock`: `$this->discontinuesOnZeroStock()`
  - `track_inventory`: `$this->track_inventory`
  - `is_active`: `$this->is_active`
  - `stock`: `$this->stock`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stock->levels()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/products/{parentId}/variants`

- **Route Name**: `inventory.products.variants.store`
- **Action**: `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `parentId`
- **Query/Input Estratti**:
  - `sku`
  - `price`
  - `barcode`
  - `min_stock`
  - `is_active`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Inventory\CreateProductVariantRequest`
  - **Regole**:
    - `sku`: `['nullable', 'string', 'max:50', Rule::unique('products', 'sku')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `attributes`: `['required', 'array', 'min:1']`
    - `discontinue_on_zero_stock`: `['sometimes', 'boolean']`
    - `price`: `['nullable', 'numeric', 'min:0']`
    - `barcode`: `['nullable', 'string', 'max:50']`
    - `min_stock`: `['nullable', 'numeric', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ProductVariantResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `sku`: `$this->sku`
  - `barcode`: `$this->barcode`
  - `name`: `$this->name`
  - `price`: `(float) $this->sale_price`
  - `cost_price`: `(float) $this->cost_price`
  - `tax_rate`: `(float) $this->tax_rate`
  - `min_stock`: `$this->min_stock === null ? null : (float) $this->min_stock`
  - `attributes`: `$this->optionAttributes()`
  - `discontinue_on_zero_stock`: `$this->discontinuesOnZeroStock()`
  - `track_inventory`: `$this->track_inventory`
  - `is_active`: `$this->is_active`
  - `stock`: `$this->stock`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generator->createVariant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/products/{parentId}/variants/generate`

- **Route Name**: `inventory.products.variants.generate`
- **Action**: `App\Http\Controllers\Api\V1\Inventory\ProductVariantController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `parentId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Inventory\GenerateVariantsMatrixRequest`
  - **Regole**:
    - `attributes`: `['required', 'array', 'min:1', 'max:' . self::MAX_ATTRIBUTES]`
    - `attributes.*`: `['array', 'min:1']`
    - `price_modifier`: `['nullable', 'array']`
    - `price_modifier.type`: `['required_with:price_modifier', Rule::in(['fixed', 'percent'])]`
    - `price_modifier.value`: `['required_with:price_modifier', 'numeric', 'between:-1000000,1000000']`
    - `auto_generate_sku`: `['sometimes', 'boolean']`
    - `generate_barcode`: `['sometimes', 'boolean']`
    - `barcode_type`: `['sometimes', Rule::in(['ean13', 'code128'])]`
    - `discontinue_on_zero_stock`: `['sometimes', 'boolean']`
    - `min_stock`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ProductVariantResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `sku`: `$this->sku`
  - `barcode`: `$this->barcode`
  - `name`: `$this->name`
  - `price`: `(float) $this->sale_price`
  - `cost_price`: `(float) $this->cost_price`
  - `tax_rate`: `(float) $this->tax_rate`
  - `min_stock`: `$this->min_stock === null ? null : (float) $this->min_stock`
  - `attributes`: `$this->optionAttributes()`
  - `discontinue_on_zero_stock`: `$this->discontinuesOnZeroStock()`
  - `track_inventory`: `$this->track_inventory`
  - `is_active`: `$this->is_active`
  - `stock`: `$this->stock`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generator->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

