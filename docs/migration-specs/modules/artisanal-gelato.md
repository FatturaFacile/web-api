# Modulo: ARTISANAL GELATO

Totale endpoint: **26**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/gelato/ganache/calculate` | `gelato.ganache.calculate` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@ganache` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `GET|HEAD` | `/api/v1/gelato/ingredients` | `gelato.ingredients.index` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoCatalogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/ingredients` | `gelato.ingredients.store` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoCatalogController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `PUT` | `/api/v1/gelato/ingredients/{id}` | `gelato.ingredients.update` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoCatalogController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `GET|HEAD` | `/api/v1/gelato/lots` | `gelato.lots.index` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/lots` | `gelato.lots.store` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/lots/{id}/complete` | `gelato.lots.complete` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `GET|HEAD` | `/api/v1/gelato/lots/{id}/genealogy` | `gelato.lots.genealogy` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@genealogy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/lots/{id}/haccp-readings` | `gelato.lots.haccp` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@haccp` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `GET|HEAD` | `/api/v1/gelato/orders` | `gelato.orders.index` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/orders` | `gelato.orders.store` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `PATCH` | `/api/v1/gelato/orders/{id}/status` | `gelato.orders.status` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoOrderController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `GET|HEAD` | `/api/v1/gelato/recipes` | `gelato.recipes.index` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/recipes` | `gelato.recipes.store` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/recipes/balance` | `gelato.recipes.balance` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@balance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `GET|HEAD` | `/api/v1/gelato/recipes/{id}` | `gelato.recipes.show` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `PUT` | `/api/v1/gelato/recipes/{id}` | `gelato.recipes.update` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/recipes/{id}/clone` | `gelato.recipes.clone` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@clone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `PUT` | `/api/v1/gelato/recipes/{id}/ganache-spec` | `gelato.ganache.spec` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@saveGanacheSpec` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/recipes/{id}/scale` | `gelato.recipes.scale` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@scale` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `GET|HEAD` | `/api/v1/gelato/reference` | `gelato.reference` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoCatalogController@reference` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/scale-readings` | `gelato.scale.store` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@scale` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `GET|HEAD` | `/api/v1/gelato/showcase/{locationKey}` | `gelato.showcase.current` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoShowcaseController@current` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `GET|HEAD` | `/api/v1/gelato/showcase/{locationKey}/book` | `gelato.showcase.book` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoShowcaseController@book` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `POST` | `/api/v1/gelato/showcase/{locationKey}/publish` | `gelato.showcase.publish` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoShowcaseController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato` |
| `GET|HEAD` | `/api/v1/public/gelato/{tenantId}/showcase/{locationKey}/book` | `gelato.public.book` | `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoShowcaseController@publicBook` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Routing\Middleware\ValidateSignature, Modules\ArtisanalGelato\Presentation\Http\Middleware\ResolveGelatoPublicTenant` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/gelato/ganache/calculate`

- **Route Name**: `gelato.ganache.calculate`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@ganache`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\GelatoRecipeActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:48']`
    - `batch_weight_grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `lines`: `['nullable', 'array', 'max:200']`
    - `lines.*.ingredient_id`: `['nullable', 'uuid']`
    - `lines.*.sub_recipe_id`: `['nullable', 'uuid']`
    - `lines.*.grams`: `['required_with:lines', 'numeric', 'min:0', 'max:1000000']`
    - `chocolate_type`: `['nullable', Rule::in(['dark', 'milk', 'white'])]`
    - `cocoa_butter_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cocoa_mass_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `tempering`: `['nullable', 'array']`
    - `tempering.melt`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`
    - `tempering.cool`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`
    - `tempering.work`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->calculate($request->validated('lines') ?? [])))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gelato/ingredients`

- **Route Name**: `gelato.ingredients.index`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoCatalogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `category`
  - `q`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoIngredientResource`
  - `__raw__`: `$this->resource->only(['id', 'tenant_id', 'code', 'name', 'category', 'pod', 'pac', 'milk_fat_percent', 'other_fat_percent', 'slng_percent', 'total_solids_percent', 'water_percent', 'sugar_percent', 'solute_class', 'fiber_percent', 'protein_percent', 'kcal_per_100g', 'cost_per_kg', 'brix', 'cocoa_butter_percent', 'cocoa_mass_percent', 'allergens', 'is_vegan', 'is_defrosted', 'is_active', 'stock_item_id', 'stock_unit_grams'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('category'))`
  - Branch: `if ($request->filled('q'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/ingredients`

- **Route Name**: `gelato.ingredients.store`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoCatalogController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\StoreGelatoIngredientRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:48', Rule::unique('gelato_technical_ingredients', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `['required', 'array']`
    - `name.it`: `['required', 'string', 'max:160']`
    - `name.de`: `['required', 'string', 'max:160']`
    - `name.fr`: `['required', 'string', 'max:160']`
    - `name.en`: `['required', 'string', 'max:160']`
    - `category`: `['required', 'string', 'max:24']`
    - `pod`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `pac`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `milk_fat_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `other_fat_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `slng_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `total_solids_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `water_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `sugar_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `fiber_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `protein_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `brix`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cocoa_butter_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cocoa_mass_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `kcal_per_100g`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `cost_per_kg`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `solute_class`: `['nullable', Rule::in(['none', 'sucrose', 'glucose', 'invert', 'sorbitol'])]`
    - `allergens`: `['nullable', 'array']`
    - `allergens.*`: `['string', Rule::in(AllergenCatalog::codes())]`
    - `is_vegan`: `['nullable', 'boolean']`
    - `is_defrosted`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `stock_item_id`: `['nullable', 'uuid', Rule::exists('stock_items', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `stock_unit_grams`: `['nullable', 'numeric', 'gt:0', 'max:100000000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoIngredientResource`
  - `__raw__`: `$this->resource->only(['id', 'tenant_id', 'code', 'name', 'category', 'pod', 'pac', 'milk_fat_percent', 'other_fat_percent', 'slng_percent', 'total_solids_percent', 'water_percent', 'sugar_percent', 'solute_class', 'fiber_percent', 'protein_percent', 'kcal_per_100g', 'cost_per_kg', 'brix', 'cocoa_butter_percent', 'cocoa_mass_percent', 'allergens', 'is_vegan', 'is_defrosted', 'is_active', 'stock_item_id', 'stock_unit_grams'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/gelato/ingredients/{id}`

- **Route Name**: `gelato.ingredients.update`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoCatalogController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\StoreGelatoIngredientRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:48', Rule::unique('gelato_technical_ingredients', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `['required', 'array']`
    - `name.it`: `['required', 'string', 'max:160']`
    - `name.de`: `['required', 'string', 'max:160']`
    - `name.fr`: `['required', 'string', 'max:160']`
    - `name.en`: `['required', 'string', 'max:160']`
    - `category`: `['required', 'string', 'max:24']`
    - `pod`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `pac`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `milk_fat_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `other_fat_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `slng_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `total_solids_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `water_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `sugar_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `fiber_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `protein_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `brix`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cocoa_butter_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cocoa_mass_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `kcal_per_100g`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `cost_per_kg`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `solute_class`: `['nullable', Rule::in(['none', 'sucrose', 'glucose', 'invert', 'sorbitol'])]`
    - `allergens`: `['nullable', 'array']`
    - `allergens.*`: `['string', Rule::in(AllergenCatalog::codes())]`
    - `is_vegan`: `['nullable', 'boolean']`
    - `is_defrosted`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `stock_item_id`: `['nullable', 'uuid', Rule::exists('stock_items', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `stock_unit_grams`: `['nullable', 'numeric', 'gt:0', 'max:100000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoIngredientResource`
  - `__raw__`: `$this->resource->only(['id', 'tenant_id', 'code', 'name', 'category', 'pod', 'pac', 'milk_fat_percent', 'other_fat_percent', 'slng_percent', 'total_solids_percent', 'water_percent', 'sugar_percent', 'solute_class', 'fiber_percent', 'protein_percent', 'kcal_per_100g', 'cost_per_kg', 'brix', 'cocoa_butter_percent', 'cocoa_mass_percent', 'allergens', 'is_vegan', 'is_defrosted', 'is_active', 'stock_item_id', 'stock_unit_grams'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gelato/lots`

- **Route Name**: `gelato.lots.index`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoLotResource`
  - `__raw__`: `$this->resource->only(['id', 'lot_code', 'kind', 'method', 'recipe_id', 'parent_lot_id', 'status', 'operator_id', 'equipment', 'mix_weight_grams', 'mix_volume_liters', 'gelato_volume_liters', 'overrun_percent', 'yield_grams', 'yield_tubs', 'aged_since', 'aging_minutes', 'haccp_readings', 'haccp_passed', 'haccp_findings', 'started_at', 'completed_at'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/lots`

- **Route Name**: `gelato.lots.store`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\GelatoLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lot_code`: `['nullable', 'string', 'max:48']`
    - `kind`: `[$this->routeIs('gelato.lots.store') ? 'required' : 'nullable', Rule::in(['base', 'flavor'])]`
    - `method`: `['nullable', Rule::in(['direct', 'two_stage'])]`
    - `recipe_id`: `['nullable', 'uuid']`
    - `parent_lot_id`: `['nullable', 'uuid']`
    - `equipment`: `['nullable', 'string', 'max:64']`
    - `mix_weight_grams`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `mix_volume_liters`: `['nullable', 'numeric', 'min:0', 'max:5000']`
    - `consumptions`: `['nullable', 'array', 'max:100']`
    - `consumptions.*.ingredient_id`: `['nullable', 'uuid']`
    - `consumptions.*.source_lot_id`: `['nullable', 'uuid']`
    - `consumptions.*.raw_lot_code`: `['nullable', 'string', 'max:64']`
    - `consumptions.*.grams`: `['required_with:consumptions', 'numeric', 'gt:0', 'max:1000000']`
    - `readings`: `[$this->routeIs('gelato.lots.haccp') ? 'required' : 'nullable', 'array', 'min:1', 'max:500']`
    - `readings.*.at`: `['required_with:readings', 'date']`
    - `readings.*.temperature_celsius`: `['required_with:readings', 'numeric', 'min:-60', 'max:150']`
    - `readings.*.phase`: `['nullable', Rule::in(['heat', 'cool', 'age', 'harden'])]`
    - `gelato_volume_liters`: `['nullable', 'numeric', 'gt:0', 'max:10000']`
    - `yield_grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `yield_tubs`: `['nullable', 'integer', 'min:0', 'max:10000']`
    - `aging_minutes`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `lot_id`: `['nullable', 'uuid']`
    - `ingredient_id`: `['nullable', 'uuid']`
    - `device`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoLotResource`
  - `__raw__`: `$this->resource->only(['id', 'lot_code', 'kind', 'method', 'recipe_id', 'parent_lot_id', 'status', 'operator_id', 'equipment', 'mix_weight_grams', 'mix_volume_liters', 'gelato_volume_liters', 'overrun_percent', 'yield_grams', 'yield_tubs', 'aged_since', 'aging_minutes', 'haccp_readings', 'haccp_passed', 'haccp_findings', 'started_at', 'completed_at'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/lots/{id}/complete`

- **Route Name**: `gelato.lots.complete`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\GelatoLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lot_code`: `['nullable', 'string', 'max:48']`
    - `kind`: `[$this->routeIs('gelato.lots.store') ? 'required' : 'nullable', Rule::in(['base', 'flavor'])]`
    - `method`: `['nullable', Rule::in(['direct', 'two_stage'])]`
    - `recipe_id`: `['nullable', 'uuid']`
    - `parent_lot_id`: `['nullable', 'uuid']`
    - `equipment`: `['nullable', 'string', 'max:64']`
    - `mix_weight_grams`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `mix_volume_liters`: `['nullable', 'numeric', 'min:0', 'max:5000']`
    - `consumptions`: `['nullable', 'array', 'max:100']`
    - `consumptions.*.ingredient_id`: `['nullable', 'uuid']`
    - `consumptions.*.source_lot_id`: `['nullable', 'uuid']`
    - `consumptions.*.raw_lot_code`: `['nullable', 'string', 'max:64']`
    - `consumptions.*.grams`: `['required_with:consumptions', 'numeric', 'gt:0', 'max:1000000']`
    - `readings`: `[$this->routeIs('gelato.lots.haccp') ? 'required' : 'nullable', 'array', 'min:1', 'max:500']`
    - `readings.*.at`: `['required_with:readings', 'date']`
    - `readings.*.temperature_celsius`: `['required_with:readings', 'numeric', 'min:-60', 'max:150']`
    - `readings.*.phase`: `['nullable', Rule::in(['heat', 'cool', 'age', 'harden'])]`
    - `gelato_volume_liters`: `['nullable', 'numeric', 'gt:0', 'max:10000']`
    - `yield_grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `yield_tubs`: `['nullable', 'integer', 'min:0', 'max:10000']`
    - `aging_minutes`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `lot_id`: `['nullable', 'uuid']`
    - `ingredient_id`: `['nullable', 'uuid']`
    - `device`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoLotResource`
  - `__raw__`: `$this->resource->only(['id', 'lot_code', 'kind', 'method', 'recipe_id', 'parent_lot_id', 'status', 'operator_id', 'equipment', 'mix_weight_grams', 'mix_volume_liters', 'gelato_volume_liters', 'overrun_percent', 'yield_grams', 'yield_tubs', 'aged_since', 'aging_minutes', 'haccp_readings', 'haccp_passed', 'haccp_findings', 'started_at', 'completed_at'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gelato/lots/{id}/genealogy`

- **Route Name**: `gelato.lots.genealogy`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@genealogy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->genealogy($id))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/lots/{id}/haccp-readings`

- **Route Name**: `gelato.lots.haccp`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@haccp`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\GelatoLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lot_code`: `['nullable', 'string', 'max:48']`
    - `kind`: `[$this->routeIs('gelato.lots.store') ? 'required' : 'nullable', Rule::in(['base', 'flavor'])]`
    - `method`: `['nullable', Rule::in(['direct', 'two_stage'])]`
    - `recipe_id`: `['nullable', 'uuid']`
    - `parent_lot_id`: `['nullable', 'uuid']`
    - `equipment`: `['nullable', 'string', 'max:64']`
    - `mix_weight_grams`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `mix_volume_liters`: `['nullable', 'numeric', 'min:0', 'max:5000']`
    - `consumptions`: `['nullable', 'array', 'max:100']`
    - `consumptions.*.ingredient_id`: `['nullable', 'uuid']`
    - `consumptions.*.source_lot_id`: `['nullable', 'uuid']`
    - `consumptions.*.raw_lot_code`: `['nullable', 'string', 'max:64']`
    - `consumptions.*.grams`: `['required_with:consumptions', 'numeric', 'gt:0', 'max:1000000']`
    - `readings`: `[$this->routeIs('gelato.lots.haccp') ? 'required' : 'nullable', 'array', 'min:1', 'max:500']`
    - `readings.*.at`: `['required_with:readings', 'date']`
    - `readings.*.temperature_celsius`: `['required_with:readings', 'numeric', 'min:-60', 'max:150']`
    - `readings.*.phase`: `['nullable', Rule::in(['heat', 'cool', 'age', 'harden'])]`
    - `gelato_volume_liters`: `['nullable', 'numeric', 'gt:0', 'max:10000']`
    - `yield_grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `yield_tubs`: `['nullable', 'integer', 'min:0', 'max:10000']`
    - `aging_minutes`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `lot_id`: `['nullable', 'uuid']`
    - `ingredient_id`: `['nullable', 'uuid']`
    - `device`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoLotResource`
  - `__raw__`: `$this->resource->only(['id', 'lot_code', 'kind', 'method', 'recipe_id', 'parent_lot_id', 'status', 'operator_id', 'equipment', 'mix_weight_grams', 'mix_volume_liters', 'gelato_volume_liters', 'overrun_percent', 'yield_grams', 'yield_tubs', 'aged_since', 'aging_minutes', 'haccp_readings', 'haccp_passed', 'haccp_findings', 'started_at', 'completed_at'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gelato/orders`

- **Route Name**: `gelato.orders.index`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoOrderResource`
  - `__raw__`: `$this->resource->only(['id', 'order_number', 'kind', 'customer_name', 'customer_phone', 'components', 'total_price', 'component_cost', 'status', 'pickup_at', 'notes'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/orders`

- **Route Name**: `gelato.orders.store`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\GelatoOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `[$isStatus ? 'required' : 'nullable', Rule::in(['confirmed', 'ready', 'collected', 'cancelled'])]`
    - `kind`: `[$isStatus ? 'nullable' : 'required', Rule::in(['praline_box', 'gelato_cake', 'takeaway_tub'])]`
    - `customer_name`: `[$isStatus ? 'nullable' : 'required', 'string', 'max:160']`
    - `customer_phone`: `['nullable', 'string', 'max:40']`
    - `components`: `[$isStatus ? 'nullable' : 'required', 'array', 'min:1', 'max:100']`
    - `components.*.recipe_id`: `['nullable', 'uuid']`
    - `components.*.label`: `['nullable', 'string', 'max:160']`
    - `components.*.grams`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `components.*.quantity`: `['nullable', 'numeric', 'min:0', 'max:10000']`
    - `components.*.unit_cost`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `total_price`: `[$isStatus ? 'nullable' : 'required', 'numeric', 'min:0', 'max:1000000']`
    - `pickup_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoOrderResource`
  - `__raw__`: `$this->resource->only(['id', 'order_number', 'kind', 'customer_name', 'customer_phone', 'components', 'total_price', 'component_cost', 'status', 'pickup_at', 'notes'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/gelato/orders/{id}/status`

- **Route Name**: `gelato.orders.status`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoOrderController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\GelatoOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `[$isStatus ? 'required' : 'nullable', Rule::in(['confirmed', 'ready', 'collected', 'cancelled'])]`
    - `kind`: `[$isStatus ? 'nullable' : 'required', Rule::in(['praline_box', 'gelato_cake', 'takeaway_tub'])]`
    - `customer_name`: `[$isStatus ? 'nullable' : 'required', 'string', 'max:160']`
    - `customer_phone`: `['nullable', 'string', 'max:40']`
    - `components`: `[$isStatus ? 'nullable' : 'required', 'array', 'min:1', 'max:100']`
    - `components.*.recipe_id`: `['nullable', 'uuid']`
    - `components.*.label`: `['nullable', 'string', 'max:160']`
    - `components.*.grams`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `components.*.quantity`: `['nullable', 'numeric', 'min:0', 'max:10000']`
    - `components.*.unit_cost`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `total_price`: `[$isStatus ? 'nullable' : 'required', 'numeric', 'min:0', 'max:1000000']`
    - `pickup_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoOrderResource`
  - `__raw__`: `$this->resource->only(['id', 'order_number', 'kind', 'customer_name', 'customer_phone', 'components', 'total_price', 'component_cost', 'status', 'pickup_at', 'notes'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gelato/recipes`

- **Route Name**: `gelato.recipes.index`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `kind`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoRecipeResource`
  - `__raw__`: `$this->resource->only(['id', 'code', 'name', 'category', 'kind', 'batch_weight_grams', 'serving_portion_grams', 'tub_weight_grams', 'is_defrosted', 'calculated_pod_percent', 'calculated_pac_index', 'milk_fat_percent', 'other_fat_percent', 'slng_percent', 'slng_max_safe_threshold', 'total_solids_percent', 'ideal_serving_temp_celsius', 'overrun_percent', 'food_cost_per_kg', 'metrics', 'allergens', 'dietary']) + ($lines === null ? [] : ['lines' => $lines])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('kind'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/recipes`

- **Route Name**: `gelato.recipes.store`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\SaveGelatoRecipeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:48', Rule::unique('gelato_balanced_recipes', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `['required', 'array']`
    - `name.it`: `['required', 'string', 'max:160']`
    - `name.de`: `['required', 'string', 'max:160']`
    - `name.fr`: `['required', 'string', 'max:160']`
    - `name.en`: `['required', 'string', 'max:160']`
    - `category`: `['required', Rule::enum(RecipeCategory::class)]`
    - `kind`: `['required', Rule::in(['base_mix', 'flavor', 'sorbet', 'semifreddo', 'ganache', 'paste', 'variegato'])]`
    - `batch_weight_grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `serving_portion_grams`: `['nullable', 'numeric', 'gt:0', 'max:2000']`
    - `tub_weight_grams`: `['nullable', 'numeric', 'gt:0', 'max:20000']`
    - `overrun_percent`: `['nullable', 'numeric', 'min:0', 'max:200']`
    - `is_defrosted`: `['nullable', 'boolean']`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.ingredient_id`: `['nullable', 'uuid', 'required_without:lines.*.sub_recipe_id', 'prohibits:lines.*.sub_recipe_id']`
    - `lines.*.sub_recipe_id`: `['nullable', 'uuid', 'required_without:lines.*.ingredient_id']`
    - `lines.*.grams`: `['required', 'numeric', 'gt:0', 'max:1000000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoRecipeResource`
  - `__raw__`: `$this->resource->only(['id', 'code', 'name', 'category', 'kind', 'batch_weight_grams', 'serving_portion_grams', 'tub_weight_grams', 'is_defrosted', 'calculated_pod_percent', 'calculated_pac_index', 'milk_fat_percent', 'other_fat_percent', 'slng_percent', 'slng_max_safe_threshold', 'total_solids_percent', 'ideal_serving_temp_celsius', 'overrun_percent', 'food_cost_per_kg', 'metrics', 'allergens', 'dietary']) + ($lines === null ? [] : ['lines' => $lines])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/recipes/balance`

- **Route Name**: `gelato.recipes.balance`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@balance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\BalanceGelatoRecipeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `category`: `['required', Rule::enum(RecipeCategory::class)]`
    - `recipe_id`: `['nullable', 'uuid']`
    - `lines`: `['required_without:targets', 'array', 'max:200']`
    - `lines.*.ingredient_id`: `['nullable', 'uuid', 'required_without:lines.*.sub_recipe_id']`
    - `lines.*.sub_recipe_id`: `['nullable', 'uuid']`
    - `lines.*.grams`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `overrun_percent`: `['nullable', 'numeric', 'min:0', 'max:200']`
    - `mix_density`: `['nullable', 'numeric', 'gt:0', 'max:3']`
    - `serving_portion_grams`: `['nullable', 'numeric', 'gt:0', 'max:2000']`
    - `tub_weight_grams`: `['nullable', 'numeric', 'gt:0', 'max:20000']`
    - `targets`: `['required_without:lines', 'array']`
    - `targets.weight`: `['required_with:targets', 'numeric', 'gt:0', 'max:1000000']`
    - `targets.pod`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `targets.pac`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `targets.total_fat`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `targets.slng`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `targets.total_solids`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `pool`: `['required_with:targets', 'array', 'min:1', 'max:60']`
    - `pool.*.ingredient_id`: `['required', 'uuid']`
    - `pool.*.min_grams`: `['nullable', 'numeric', 'min:0']`
    - `pool.*.max_grams`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new BalanceGelatoRecipeParametersCommand(RecipeCategory::from($data['category']), $data['lines'] ?? [], $data['pool'] ?? [], $data['targets'] ?? null, array_intersect_key($data, array_flip(['overrun_percent', 'mix_density', 'serving_portion_grams', 'tub_weight_grams'])), $data['recipe_id'] ?? null))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gelato/recipes/{id}`

- **Route Name**: `gelato.recipes.show`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoRecipeResource`
  - `__raw__`: `$this->resource->only(['id', 'code', 'name', 'category', 'kind', 'batch_weight_grams', 'serving_portion_grams', 'tub_weight_grams', 'is_defrosted', 'calculated_pod_percent', 'calculated_pac_index', 'milk_fat_percent', 'other_fat_percent', 'slng_percent', 'slng_max_safe_threshold', 'total_solids_percent', 'ideal_serving_temp_celsius', 'overrun_percent', 'food_cost_per_kg', 'metrics', 'allergens', 'dietary']) + ($lines === null ? [] : ['lines' => $lines])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/gelato/recipes/{id}`

- **Route Name**: `gelato.recipes.update`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\SaveGelatoRecipeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:48', Rule::unique('gelato_balanced_recipes', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `['required', 'array']`
    - `name.it`: `['required', 'string', 'max:160']`
    - `name.de`: `['required', 'string', 'max:160']`
    - `name.fr`: `['required', 'string', 'max:160']`
    - `name.en`: `['required', 'string', 'max:160']`
    - `category`: `['required', Rule::enum(RecipeCategory::class)]`
    - `kind`: `['required', Rule::in(['base_mix', 'flavor', 'sorbet', 'semifreddo', 'ganache', 'paste', 'variegato'])]`
    - `batch_weight_grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `serving_portion_grams`: `['nullable', 'numeric', 'gt:0', 'max:2000']`
    - `tub_weight_grams`: `['nullable', 'numeric', 'gt:0', 'max:20000']`
    - `overrun_percent`: `['nullable', 'numeric', 'min:0', 'max:200']`
    - `is_defrosted`: `['nullable', 'boolean']`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.ingredient_id`: `['nullable', 'uuid', 'required_without:lines.*.sub_recipe_id', 'prohibits:lines.*.sub_recipe_id']`
    - `lines.*.sub_recipe_id`: `['nullable', 'uuid', 'required_without:lines.*.ingredient_id']`
    - `lines.*.grams`: `['required', 'numeric', 'gt:0', 'max:1000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoRecipeResource`
  - `__raw__`: `$this->resource->only(['id', 'code', 'name', 'category', 'kind', 'batch_weight_grams', 'serving_portion_grams', 'tub_weight_grams', 'is_defrosted', 'calculated_pod_percent', 'calculated_pac_index', 'milk_fat_percent', 'other_fat_percent', 'slng_percent', 'slng_max_safe_threshold', 'total_solids_percent', 'ideal_serving_temp_celsius', 'overrun_percent', 'food_cost_per_kg', 'metrics', 'allergens', 'dietary']) + ($lines === null ? [] : ['lines' => $lines])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/recipes/{id}/clone`

- **Route Name**: `gelato.recipes.clone`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@clone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\GelatoRecipeActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:48']`
    - `batch_weight_grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `lines`: `['nullable', 'array', 'max:200']`
    - `lines.*.ingredient_id`: `['nullable', 'uuid']`
    - `lines.*.sub_recipe_id`: `['nullable', 'uuid']`
    - `lines.*.grams`: `['required_with:lines', 'numeric', 'min:0', 'max:1000000']`
    - `chocolate_type`: `['nullable', Rule::in(['dark', 'milk', 'white'])]`
    - `cocoa_butter_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cocoa_mass_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `tempering`: `['nullable', 'array']`
    - `tempering.melt`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`
    - `tempering.cool`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`
    - `tempering.work`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoRecipeResource`
  - `__raw__`: `$this->resource->only(['id', 'code', 'name', 'category', 'kind', 'batch_weight_grams', 'serving_portion_grams', 'tub_weight_grams', 'is_defrosted', 'calculated_pod_percent', 'calculated_pac_index', 'milk_fat_percent', 'other_fat_percent', 'slng_percent', 'slng_max_safe_threshold', 'total_solids_percent', 'ideal_serving_temp_celsius', 'overrun_percent', 'food_cost_per_kg', 'metrics', 'allergens', 'dietary']) + ($lines === null ? [] : ['lines' => $lines])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/gelato/recipes/{id}/ganache-spec`

- **Route Name**: `gelato.ganache.spec`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@saveGanacheSpec`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\GelatoRecipeActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:48']`
    - `batch_weight_grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `lines`: `['nullable', 'array', 'max:200']`
    - `lines.*.ingredient_id`: `['nullable', 'uuid']`
    - `lines.*.sub_recipe_id`: `['nullable', 'uuid']`
    - `lines.*.grams`: `['required_with:lines', 'numeric', 'min:0', 'max:1000000']`
    - `chocolate_type`: `['nullable', Rule::in(['dark', 'milk', 'white'])]`
    - `cocoa_butter_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cocoa_mass_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `tempering`: `['nullable', 'array']`
    - `tempering.melt`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`
    - `tempering.cool`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`
    - `tempering.work`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->saveSpec($id, $data), 'Ganache spec saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/recipes/{id}/scale`

- **Route Name**: `gelato.recipes.scale`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoRecipeController@scale`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\GelatoRecipeActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:48']`
    - `batch_weight_grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `lines`: `['nullable', 'array', 'max:200']`
    - `lines.*.ingredient_id`: `['nullable', 'uuid']`
    - `lines.*.sub_recipe_id`: `['nullable', 'uuid']`
    - `lines.*.grams`: `['required_with:lines', 'numeric', 'min:0', 'max:1000000']`
    - `chocolate_type`: `['nullable', Rule::in(['dark', 'milk', 'white'])]`
    - `cocoa_butter_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cocoa_mass_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `tempering`: `['nullable', 'array']`
    - `tempering.melt`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`
    - `tempering.cool`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`
    - `tempering.work`: `['required_with:tempering', 'numeric', 'min:0', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->scale($id, (float) $request->validated('batch_weight_grams'))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gelato/reference`

- **Route Name**: `gelato.reference`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoCatalogController@reference`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['categories' => $categories, 'allergens' => $allergens, 'tempering_curves' => array_combine($tempering->types(), array_map($tempering->curve(...), $tempering->types())), 'curve_temperatures' => [-10, -11, -12, -13, -14, -15, -16, -17, -18]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/scale-readings`

- **Route Name**: `gelato.scale.store`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoLotController@scale`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\GelatoLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lot_code`: `['nullable', 'string', 'max:48']`
    - `kind`: `[$this->routeIs('gelato.lots.store') ? 'required' : 'nullable', Rule::in(['base', 'flavor'])]`
    - `method`: `['nullable', Rule::in(['direct', 'two_stage'])]`
    - `recipe_id`: `['nullable', 'uuid']`
    - `parent_lot_id`: `['nullable', 'uuid']`
    - `equipment`: `['nullable', 'string', 'max:64']`
    - `mix_weight_grams`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `mix_volume_liters`: `['nullable', 'numeric', 'min:0', 'max:5000']`
    - `consumptions`: `['nullable', 'array', 'max:100']`
    - `consumptions.*.ingredient_id`: `['nullable', 'uuid']`
    - `consumptions.*.source_lot_id`: `['nullable', 'uuid']`
    - `consumptions.*.raw_lot_code`: `['nullable', 'string', 'max:64']`
    - `consumptions.*.grams`: `['required_with:consumptions', 'numeric', 'gt:0', 'max:1000000']`
    - `readings`: `[$this->routeIs('gelato.lots.haccp') ? 'required' : 'nullable', 'array', 'min:1', 'max:500']`
    - `readings.*.at`: `['required_with:readings', 'date']`
    - `readings.*.temperature_celsius`: `['required_with:readings', 'numeric', 'min:-60', 'max:150']`
    - `readings.*.phase`: `['nullable', Rule::in(['heat', 'cool', 'age', 'harden'])]`
    - `gelato_volume_liters`: `['nullable', 'numeric', 'gt:0', 'max:10000']`
    - `yield_grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `yield_tubs`: `['nullable', 'integer', 'min:0', 'max:10000']`
    - `aging_minutes`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `grams`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `lot_id`: `['nullable', 'uuid']`
    - `ingredient_id`: `['nullable', 'uuid']`
    - `device`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($reading->only(['id', 'lot_id', 'ingredient_id', 'grams', 'source', 'device', 'read_at']), 'Reading recorded', 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gelato/showcase/{locationKey}`

- **Route Name**: `gelato.showcase.current`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoShowcaseController@current`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `locationKey`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['location_key' => $locationKey, 'slots' => $slots])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gelato/showcase/{locationKey}/book`

- **Route Name**: `gelato.showcase.book`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoShowcaseController@book`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `locationKey`
- **Query/Input Estratti**:
  - `locale` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($response->getStatusCode() !== 200)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gelato/showcase/{locationKey}/publish`

- **Route Name**: `gelato.showcase.publish`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoShowcaseController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:artisanal_gelato`

#### Parametri di Route e Query String
- **Route Params**: `locationKey`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArtisanalGelato\Presentation\Http\Requests\PublishGelatoShowcaseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`
    - `slots`: `['required', 'array', 'min:1', 'max:24']`
    - `slots.*.slot_number`: `['required', 'integer', 'min:1', 'max:24']`
    - `slots.*.recipe_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ArtisanalGelato\Presentation\Http\Resources\GelatoShowcaseBookResource`
  - `__raw__`: `$this->resource->only(['id', 'location_key', 'jurisdiction', 'version', 'payload', 'published_at'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/gelato/{tenantId}/showcase/{locationKey}/book`

- **Route Name**: `gelato.public.book`
- **Action**: `Modules\ArtisanalGelato\Presentation\Http\Controllers\GelatoShowcaseController@publicBook`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Routing\Middleware\ValidateSignature`, `Modules\ArtisanalGelato\Presentation\Http\Middleware\ResolveGelatoPublicTenant`

#### Parametri di Route e Query String
- **Route Params**: `tenantId`, `locationKey`
- **Query/Input Estratti**:
  - `locale` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

