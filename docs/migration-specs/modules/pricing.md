# Modulo: PRICING

Totale endpoint: **25**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/pricing/margin-overrides` | `api.v1.pricing.margin-overrides.index` | `Modules\Pricing\Http\Controllers\MarginApprovalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `POST` | `/api/v1/pricing/margin-overrides/approve` | `api.v1.pricing.margin-overrides.approve` | `Modules\Pricing\Http\Controllers\MarginApprovalController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `GET|HEAD` | `/api/v1/pricing/margin-overrides/check/{documentType}/{documentId}` | `api.v1.pricing.margin-overrides.check` | `Modules\Pricing\Http\Controllers\MarginApprovalController@check` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `GET|HEAD` | `/api/v1/pricing/margin-policies` | `api.v1.pricing.margin-policies.index` | `Modules\Pricing\Http\Controllers\MarginPolicyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `POST` | `/api/v1/pricing/margin-policies` | `api.v1.pricing.margin-policies.store` | `Modules\Pricing\Http\Controllers\MarginPolicyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `GET|HEAD` | `/api/v1/pricing/margin-policies/{id}` | `api.v1.pricing.margin-policies.show` | `Modules\Pricing\Http\Controllers\MarginPolicyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `PUT|PATCH` | `/api/v1/pricing/margin-policies/{id}` | `api.v1.pricing.margin-policies.update` | `Modules\Pricing\Http\Controllers\MarginPolicyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `DELETE` | `/api/v1/pricing/margin-policies/{id}` | `api.v1.pricing.margin-policies.destroy` | `Modules\Pricing\Http\Controllers\MarginPolicyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `GET|HEAD` | `/api/v1/pricing/price-history` | `api.v1.pricing.history.index` | `Modules\Pricing\Http\Controllers\PriceHistoryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `GET|HEAD` | `/api/v1/pricing/price-lists/{listId}/items` | `api.v1.pricing.items.index` | `Modules\Pricing\Http\Controllers\PriceListItemController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `POST` | `/api/v1/pricing/price-lists/{listId}/items` | `api.v1.pricing.items.store` | `Modules\Pricing\Http\Controllers\PriceListItemController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `POST` | `/api/v1/pricing/price-lists/{listId}/items/bulk` | `api.v1.pricing.items.bulk` | `Modules\Pricing\Http\Controllers\PriceListItemController@bulk` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `PUT` | `/api/v1/pricing/price-lists/{listId}/items/{id}` | `api.v1.pricing.items.update` | `Modules\Pricing\Http\Controllers\PriceListItemController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `DELETE` | `/api/v1/pricing/price-lists/{listId}/items/{id}` | `api.v1.pricing.items.destroy` | `Modules\Pricing\Http\Controllers\PriceListItemController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `GET|HEAD` | `/api/v1/pricing/promotions` | `api.v1.pricing.promotions.index` | `Modules\Pricing\Http\Controllers\PromotionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `POST` | `/api/v1/pricing/promotions` | `api.v1.pricing.promotions.store` | `Modules\Pricing\Http\Controllers\PromotionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `GET|HEAD` | `/api/v1/pricing/promotions/{id}` | `api.v1.pricing.promotions.show` | `Modules\Pricing\Http\Controllers\PromotionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `PUT|PATCH` | `/api/v1/pricing/promotions/{id}` | `api.v1.pricing.promotions.update` | `Modules\Pricing\Http\Controllers\PromotionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `DELETE` | `/api/v1/pricing/promotions/{id}` | `api.v1.pricing.promotions.destroy` | `Modules\Pricing\Http\Controllers\PromotionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `POST` | `/api/v1/pricing/resolve` | `api.v1.pricing.resolve` | `Modules\Pricing\Http\Controllers\PricingResolveController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `GET|HEAD` | `/api/v1/pricing/special-prices` | `api.v1.pricing.special-prices.index` | `Modules\Pricing\Http\Controllers\SpecialPriceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `POST` | `/api/v1/pricing/special-prices` | `api.v1.pricing.special-prices.store` | `Modules\Pricing\Http\Controllers\SpecialPriceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `GET|HEAD` | `/api/v1/pricing/special-prices/{id}` | `api.v1.pricing.special-prices.show` | `Modules\Pricing\Http\Controllers\SpecialPriceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `PUT|PATCH` | `/api/v1/pricing/special-prices/{id}` | `api.v1.pricing.special-prices.update` | `Modules\Pricing\Http\Controllers\SpecialPriceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |
| `DELETE` | `/api/v1/pricing/special-prices/{id}` | `api.v1.pricing.special-prices.destroy` | `Modules\Pricing\Http\Controllers\SpecialPriceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/pricing/margin-overrides`

- **Route Name**: `api.v1.pricing.margin-overrides.index`
- **Action**: `Modules\Pricing\Http\Controllers\MarginApprovalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `document_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Pricing\Http\Resources\PricingResource`
  - `__raw__`: `$attributes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', MarginOverrideApproval::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pricing/margin-overrides/approve`

- **Route Name**: `api.v1.pricing.margin-overrides.approve`
- **Action**: `Modules\Pricing\Http\Controllers\MarginApprovalController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Pricing\Http\Requests\MarginApprovalRequest`
  - **Regole**:
    - `document_type`: `['required', Rule::in(['sales_quote', 'sales_order'])]`
    - `document_id`: `['required', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Pricing\Http\Resources\PricingResource`
  - `__raw__`: `$attributes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->guardrail->summarize()`, `$this->guardrail->evaluateDocument()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!(new PricingPolicy())->approveMargin($request->user(), $role))`
  - Branch: `if ($summary['status'] !== MarginGuardrail::Blocked)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pricing/margin-overrides/check/{documentType}/{documentId}`

- **Route Name**: `api.v1.pricing.margin-overrides.check`
- **Action**: `Modules\Pricing\Http\Controllers\MarginApprovalController@check`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`

#### Parametri di Route e Query String
- **Route Params**: `documentType`, `documentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => [...$summary, 'lines' => $evaluations->values(), 'has_approval' => $approved]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->guardrail->evaluateDocument()`, `$this->guardrail->summarize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pricing/margin-policies`

- **Route Name**: `api.v1.pricing.margin-policies.index`
- **Action**: `Modules\Pricing\Http\Controllers\MarginPolicyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: nessuno
- **Nota**: Metodo `index` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\MarginPolicyController`).

### `POST /api/v1/pricing/margin-policies`

- **Route Name**: `api.v1.pricing.margin-policies.store`
- **Action**: `Modules\Pricing\Http\Controllers\MarginPolicyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: nessuno
- **Nota**: Metodo `store` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\MarginPolicyController`).

### `GET|HEAD /api/v1/pricing/margin-policies/{id}`

- **Route Name**: `api.v1.pricing.margin-policies.show`
- **Action**: `Modules\Pricing\Http\Controllers\MarginPolicyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: `id`
- **Nota**: Metodo `show` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\MarginPolicyController`).

### `PUT|PATCH /api/v1/pricing/margin-policies/{id}`

- **Route Name**: `api.v1.pricing.margin-policies.update`
- **Action**: `Modules\Pricing\Http\Controllers\MarginPolicyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: `id`
- **Nota**: Metodo `update` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\MarginPolicyController`).

### `DELETE /api/v1/pricing/margin-policies/{id}`

- **Route Name**: `api.v1.pricing.margin-policies.destroy`
- **Action**: `Modules\Pricing\Http\Controllers\MarginPolicyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: `id`
- **Nota**: Metodo `destroy` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\MarginPolicyController`).

### `GET|HEAD /api/v1/pricing/price-history`

- **Route Name**: `api.v1.pricing.history.index`
- **Action**: `Modules\Pricing\Http\Controllers\PriceHistoryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `price_list_id`
  - `price_list_item_id`
  - `product_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Pricing\Http\Resources\PricingResource`
  - `__raw__`: `$attributes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PriceListHistory::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pricing/price-lists/{listId}/items`

- **Route Name**: `api.v1.pricing.items.index`
- **Action**: `Modules\Pricing\Http\Controllers\PriceListItemController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`

#### Parametri di Route e Query String
- **Route Params**: `listId`
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `product_id`
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Pricing\Http\Resources\PricingResource`
  - `__raw__`: `$attributes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pricing/price-lists/{listId}/items`

- **Route Name**: `api.v1.pricing.items.store`
- **Action**: `Modules\Pricing\Http\Controllers\PriceListItemController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`

#### Parametri di Route e Query String
- **Route Params**: `listId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Pricing\Http\Requests\PriceListItemRequest`
  - **Regole**:
    - `min_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `max_quantity`: `['nullable', 'numeric', 'gt:0', 'gte:min_quantity']`
    - `discount_cascade`: `['nullable', 'string', 'max:120', 'regex:' . self::CascadePattern]`
    - `discount_mode`: `['nullable', Rule::in(['MULTIPLICATIVE', 'ADDITIVE'])]`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Pricing\Http\Resources\PricingResource`
  - `__raw__`: `$attributes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pricing/price-lists/{listId}/items/bulk`

- **Route Name**: `api.v1.pricing.items.bulk`
- **Action**: `Modules\Pricing\Http\Controllers\PriceListItemController@bulk`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`

#### Parametri di Route e Query String
- **Route Params**: `listId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Pricing\Http\Requests\BulkPriceListItemsRequest`
  - **Regole**:
    - `items`: `['required', 'array', 'min:1', 'max:1000']`
    - `items.*.product_id`: `['required', 'uuid', $this->ownRow('products')]`
    - `items.*.price`: `['required', 'numeric', 'min:0', 'max:99999999999']`
    - `items.*.min_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `items.*.max_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `items.*.discount_cascade`: `['nullable', 'string', 'max:120', 'regex:' . self::CascadePattern]`
    - `items.*.discount_mode`: `['nullable', Rule::in(['MULTIPLICATIVE', 'ADDITIVE'])]`
    - `items.*.valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `items.*.valid_to`: `['nullable', 'date_format:Y-m-d']`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['created' => $created, 'updated' => $updated]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($existing === null)`
  - Branch: `else (ramo negativo di `$existing === null`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/pricing/price-lists/{listId}/items/{id}`

- **Route Name**: `api.v1.pricing.items.update`
- **Action**: `Modules\Pricing\Http\Controllers\PriceListItemController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`

#### Parametri di Route e Query String
- **Route Params**: `listId`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Pricing\Http\Requests\PriceListItemRequest`
  - **Regole**:
    - `min_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `max_quantity`: `['nullable', 'numeric', 'gt:0', 'gte:min_quantity']`
    - `discount_cascade`: `['nullable', 'string', 'max:120', 'regex:' . self::CascadePattern]`
    - `discount_mode`: `['nullable', Rule::in(['MULTIPLICATIVE', 'ADDITIVE'])]`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Pricing\Http\Resources\PricingResource`
  - `__raw__`: `$attributes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/pricing/price-lists/{listId}/items/{id}`

- **Route Name**: `api.v1.pricing.items.destroy`
- **Action**: `Modules\Pricing\Http\Controllers\PriceListItemController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`

#### Parametri di Route e Query String
- **Route Params**: `listId`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pricing/promotions`

- **Route Name**: `api.v1.pricing.promotions.index`
- **Action**: `Modules\Pricing\Http\Controllers\PromotionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: nessuno
- **Nota**: Metodo `index` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\PromotionController`).

### `POST /api/v1/pricing/promotions`

- **Route Name**: `api.v1.pricing.promotions.store`
- **Action**: `Modules\Pricing\Http\Controllers\PromotionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: nessuno
- **Nota**: Metodo `store` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\PromotionController`).

### `GET|HEAD /api/v1/pricing/promotions/{id}`

- **Route Name**: `api.v1.pricing.promotions.show`
- **Action**: `Modules\Pricing\Http\Controllers\PromotionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: `id`
- **Nota**: Metodo `show` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\PromotionController`).

### `PUT|PATCH /api/v1/pricing/promotions/{id}`

- **Route Name**: `api.v1.pricing.promotions.update`
- **Action**: `Modules\Pricing\Http\Controllers\PromotionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: `id`
- **Nota**: Metodo `update` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\PromotionController`).

### `DELETE /api/v1/pricing/promotions/{id}`

- **Route Name**: `api.v1.pricing.promotions.destroy`
- **Action**: `Modules\Pricing\Http\Controllers\PromotionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: `id`
- **Nota**: Metodo `destroy` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\PromotionController`).

### `POST /api/v1/pricing/resolve`

- **Route Name**: `api.v1.pricing.resolve`
- **Action**: `Modules\Pricing\Http\Controllers\PricingResolveController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Pricing\Http\Requests\ResolvePricingRequest`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->ownRow('contacts')]`
    - `currency`: `['required', 'string', 'size:3']`
    - `channel`: `['nullable', Rule::in(['DEFAULT', 'B2B', 'RETAIL', 'ECOMMERCE'])]`
    - `date`: `['nullable', 'date_format:Y-m-d']`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.product_id`: `['required', 'uuid', $this->ownRow('products')]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:99999999']`
    - `lines.*.manual_discount_cascade`: `['nullable', 'string', 'max:120', 'regex:' . self::CascadePattern]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engine->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pricing/special-prices`

- **Route Name**: `api.v1.pricing.special-prices.index`
- **Action**: `Modules\Pricing\Http\Controllers\SpecialPriceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: nessuno
- **Nota**: Metodo `index` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\SpecialPriceController`).

### `POST /api/v1/pricing/special-prices`

- **Route Name**: `api.v1.pricing.special-prices.store`
- **Action**: `Modules\Pricing\Http\Controllers\SpecialPriceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: nessuno
- **Nota**: Metodo `store` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\SpecialPriceController`).

### `GET|HEAD /api/v1/pricing/special-prices/{id}`

- **Route Name**: `api.v1.pricing.special-prices.show`
- **Action**: `Modules\Pricing\Http\Controllers\SpecialPriceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: `id`
- **Nota**: Metodo `show` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\SpecialPriceController`).

### `PUT|PATCH /api/v1/pricing/special-prices/{id}`

- **Route Name**: `api.v1.pricing.special-prices.update`
- **Action**: `Modules\Pricing\Http\Controllers\SpecialPriceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: `id`
- **Nota**: Metodo `update` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\SpecialPriceController`).

### `DELETE /api/v1/pricing/special-prices/{id}`

- **Route Name**: `api.v1.pricing.special-prices.destroy`
- **Action**: `Modules\Pricing\Http\Controllers\SpecialPriceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pricing`
- **Parametri Route**: `id`
- **Nota**: Metodo `destroy` non trovato nell'AST (possibile metodo ereditato o trait su `Modules\Pricing\Http\Controllers\SpecialPriceController`).

