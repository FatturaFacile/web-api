# Modulo: DYNAMIC MULTI CURRENCY PRICING

Totale endpoint: **33**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/fx-pricing/corridor-proposals` | `fx-pricing.proposals.index` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@proposals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `POST` | `/api/v1/fx-pricing/corridor-proposals/{id}/dismiss` | `fx-pricing.proposals.dismiss` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@dismiss` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `GET|HEAD` | `/api/v1/fx-pricing/dictionary` | `fx-pricing.dictionary` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `GET|HEAD` | `/api/v1/fx-pricing/margin-guard/alerts` | `fx-pricing.margin-guard.alerts` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@alerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard` |
| `POST` | `/api/v1/fx-pricing/margin-guard/alerts/{id}/reject` | `fx-pricing.margin-guard.reject` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard` |
| `POST` | `/api/v1/fx-pricing/margin-guard/alerts/{id}/unlock` | `fx-pricing.margin-guard.unlock` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@unlock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard` |
| `POST` | `/api/v1/fx-pricing/margin-guard/documents/{documentType}/{documentId}/unlock` | `fx-pricing.margin-guard.unlock-document` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@unlockDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard` |
| `POST` | `/api/v1/fx-pricing/margin-guard/evaluate` | `fx-pricing.margin-guard.evaluate` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard` |
| `POST` | `/api/v1/fx-pricing/margin-guard/preview-line` | `fx-pricing.margin-guard.preview-line` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@previewLine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard` |
| `GET|HEAD` | `/api/v1/fx-pricing/price-lists` | `fx-pricing.price-lists.index` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `POST` | `/api/v1/fx-pricing/price-lists` | `fx-pricing.price-lists.store` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `GET|HEAD` | `/api/v1/fx-pricing/price-lists/{id}` | `fx-pricing.price-lists.show` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `PUT` | `/api/v1/fx-pricing/price-lists/{id}` | `fx-pricing.price-lists.update` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `DELETE` | `/api/v1/fx-pricing/price-lists/{id}` | `fx-pricing.price-lists.destroy` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `GET|HEAD` | `/api/v1/fx-pricing/price-lists/{id}/clause-preview` | `fx-pricing.price-lists.clause-preview` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@clausePreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `GET|HEAD` | `/api/v1/fx-pricing/price-lists/{id}/corridor` | `fx-pricing.corridor.show` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `PUT` | `/api/v1/fx-pricing/price-lists/{id}/corridor` | `fx-pricing.corridor.update` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `POST` | `/api/v1/fx-pricing/price-lists/{id}/corridor/evaluate` | `fx-pricing.corridor.evaluate` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `GET|HEAD` | `/api/v1/fx-pricing/price-lists/{id}/items` | `fx-pricing.items.index` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `POST` | `/api/v1/fx-pricing/price-lists/{id}/items` | `fx-pricing.items.store` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `POST` | `/api/v1/fx-pricing/price-lists/{id}/items/generate` | `fx-pricing.items.generate` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `PUT` | `/api/v1/fx-pricing/price-lists/{id}/items/{itemId}` | `fx-pricing.items.update` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `DELETE` | `/api/v1/fx-pricing/price-lists/{id}/items/{itemId}` | `fx-pricing.items.destroy` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `POST` | `/api/v1/fx-pricing/price-lists/{id}/items/{itemId}/reset-override` | `fx-pricing.items.reset-override` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@resetOverride` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `POST` | `/api/v1/fx-pricing/price-lists/{id}/reprice` | `fx-pricing.reprice.apply` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@reprice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `POST` | `/api/v1/fx-pricing/price-lists/{id}/reprice/preview` | `fx-pricing.reprice.preview` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@previewReprice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `GET|HEAD` | `/api/v1/fx-pricing/rounding-profiles` | `fx-pricing.rounding-profiles.index` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `POST` | `/api/v1/fx-pricing/rounding-profiles` | `fx-pricing.rounding-profiles.store` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `POST` | `/api/v1/fx-pricing/rounding-profiles/preview` | `fx-pricing.rounding-profiles.preview` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `GET|HEAD` | `/api/v1/fx-pricing/rounding-profiles/{id}` | `fx-pricing.rounding-profiles.show` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `PUT` | `/api/v1/fx-pricing/rounding-profiles/{id}` | `fx-pricing.rounding-profiles.update` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `DELETE` | `/api/v1/fx-pricing/rounding-profiles/{id}` | `fx-pricing.rounding-profiles.destroy` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |
| `GET|HEAD` | `/api/v1/fx-pricing/spot-rate` | `fx-pricing.spot-rate` | `Modules\DynamicMultiCurrencyPricing\Http\Controllers\DictionaryController@spotRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/fx-pricing/corridor-proposals`

- **Route Name**: `fx-pricing.proposals.index`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@proposals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'priceList'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->filled('status'))`
  - Branch: `if (request()->filled('price_list_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/corridor-proposals/{id}/dismiss`

- **Route Name**: `fx-pricing.proposals.dismiss`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@dismiss`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\BreachProposalResource`
  - `id`: `$this->id`
  - `currency_price_list_id`: `$this->currency_price_list_id`
  - `fx_corridor_rule_id`: `$this->fx_corridor_rule_id`
  - `detected_spot_rate`: `$this->detected_spot_rate`
  - `reference_rate`: `$this->reference_rate`
  - `deviation_pct`: `$this->deviation_pct`
  - `breach_days`: `$this->breach_days`
  - `status`: `$this->status->value`
  - `proposed_new_fx_rate`: `$this->proposed_new_fx_rate`
  - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `price_list`: `$this->whenLoaded('priceList', fn() => ['id' => (string) $this->priceList->id, 'code' => $this->priceList->code, 'name' => $this->priceList->name, 'base_currency' => $this->priceList->base_currency->value, 'target_currency' => $this->priceList->target_currency->value])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-pricing/dictionary`

- **Route Name**: `fx-pricing.dictionary`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['enums' => ['currencies' => PricingCurrency::values(), 'peg_sources' => PegSourceType::values(), 'fx_sources' => FxSource::values(), 'rounding_strategies' => RoundingStrategy::values(), 'rounding_directions' => RoundingDirection::values(), 'corridor_statuses' => CorridorStatus::values(), 'breach_directions' => BreachDirection::values(), 'proposal_statuses' => ProposalStatus::values(), 'margin_document_types' => MarginDocumentType::values(), 'margin_alert_statuses' => MarginAlertStatus::values(), 'margin_line_statuses' => MarginLineStatus::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-pricing/margin-guard/alerts`

- **Route Name**: `fx-pricing.margin-guard.alerts`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@alerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard`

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

### `POST /api/v1/fx-pricing/margin-guard/alerts/{id}/reject`

- **Route Name**: `fx-pricing.margin-guard.reject`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\MarginOverrideReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `override_reason`: `['required', 'string', 'min:' . (int) config('fx_pricing.override_reason_min_length', 10), 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\MarginGuardAlertResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type->value`
  - `document_id`: `$this->document_id`
  - `document_line_id`: `$this->document_line_id`
  - `product_id`: `$this->product_id`
  - `currency_code`: `$this->currency_code`
  - `selling_unit_price`: `$this->selling_unit_price`
  - `purchase_cost_original`: `$this->purchase_cost_original`
  - `purchase_currency_code`: `$this->purchase_currency_code`
  - `spot_fx_rate_used`: `$this->spot_fx_rate_used`
  - `converted_purchase_cost`: `$this->converted_purchase_cost`
  - `calculated_margin_pct`: `$this->calculated_margin_pct`
  - `required_min_margin_pct`: `$this->required_min_margin_pct`
  - `status`: `$this->status->value`
  - `resolved_by_user_id`: `$this->resolved_by_user_id`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `override_reason`: `$this->override_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/margin-guard/alerts/{id}/unlock`

- **Route Name**: `fx-pricing.margin-guard.unlock`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@unlock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\MarginOverrideReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `override_reason`: `['required', 'string', 'min:' . (int) config('fx_pricing.override_reason_min_length', 10), 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\MarginGuardAlertResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type->value`
  - `document_id`: `$this->document_id`
  - `document_line_id`: `$this->document_line_id`
  - `product_id`: `$this->product_id`
  - `currency_code`: `$this->currency_code`
  - `selling_unit_price`: `$this->selling_unit_price`
  - `purchase_cost_original`: `$this->purchase_cost_original`
  - `purchase_currency_code`: `$this->purchase_currency_code`
  - `spot_fx_rate_used`: `$this->spot_fx_rate_used`
  - `converted_purchase_cost`: `$this->converted_purchase_cost`
  - `calculated_margin_pct`: `$this->calculated_margin_pct`
  - `required_min_margin_pct`: `$this->required_min_margin_pct`
  - `status`: `$this->status->value`
  - `resolved_by_user_id`: `$this->resolved_by_user_id`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `override_reason`: `$this->override_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/margin-guard/documents/{documentType}/{documentId}/unlock`

- **Route Name**: `fx-pricing.margin-guard.unlock-document`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@unlockDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard`

#### Parametri di Route e Query String
- **Route Params**: `documentType`, `documentId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\MarginOverrideReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `override_reason`: `['required', 'string', 'min:' . (int) config('fx_pricing.override_reason_min_length', 10), 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\MarginGuardAlertResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type->value`
  - `document_id`: `$this->document_id`
  - `document_line_id`: `$this->document_line_id`
  - `product_id`: `$this->product_id`
  - `currency_code`: `$this->currency_code`
  - `selling_unit_price`: `$this->selling_unit_price`
  - `purchase_cost_original`: `$this->purchase_cost_original`
  - `purchase_currency_code`: `$this->purchase_currency_code`
  - `spot_fx_rate_used`: `$this->spot_fx_rate_used`
  - `converted_purchase_cost`: `$this->converted_purchase_cost`
  - `calculated_margin_pct`: `$this->calculated_margin_pct`
  - `required_min_margin_pct`: `$this->required_min_margin_pct`
  - `status`: `$this->status->value`
  - `resolved_by_user_id`: `$this->resolved_by_user_id`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `override_reason`: `$this->override_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/margin-guard/evaluate`

- **Route Name**: `fx-pricing.margin-guard.evaluate`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\EvaluateMarginDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['required', Rule::enum(MarginDocumentType::class)]`
    - `document_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($guard->evaluateDocument($type, $guard->documentFor($type, (string) $request->validated('document_id'))), $this->message('margin_evaluated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/margin-guard/preview-line`

- **Route Name**: `fx-pricing.margin-guard.preview-line`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController@previewLine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing_guard`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\PreviewMarginLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['required', 'uuid', $this->inTenant('products')]`
    - `currency`: `['required', 'string', Rule::in($this->currencies())]`
    - `unit_price`: `['required', 'numeric', 'min:0', 'max:999999999']`
    - `discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `price_list_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($evaluation->toArray(), $this->message('margin_evaluated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-pricing/price-lists`

- **Route Name**: `fx-pricing.price-lists.index`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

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
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/price-lists`

- **Route Name**: `fx-pricing.price-lists.store`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\SaveCurrencyPriceListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/']`
    - `name`: `['required', 'string', 'max:160']`
    - `peg_source_type`: `['required', Rule::enum(PegSourceType::class)]`
    - `base_price_list_id`: `['nullable', 'required_if:peg_source_type,BASE_PRICE_LIST', 'uuid', $this->inTenant('price_lists')]`
    - `base_currency`: `['required', 'string', Rule::in($this->currencies())]`
    - `target_currency`: `['required', 'string', Rule::in($this->currencies()), 'different:base_currency']`
    - `pegged_fx_rate`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `fx_source`: `['required', Rule::enum(FxSource::class)]`
    - `markup_percentage`: `['nullable', 'numeric', 'min:-99.9999', 'max:1000']`
    - `rounding_profile_id`: `['nullable', 'uuid', $this->roundingProfile()]`
    - `min_margin_percentage`: `['nullable', 'numeric', 'min:0', 'max:99.9999']`
    - `fx_clause_enabled`: `['nullable', 'boolean']`
    - `fx_clause_threshold_pct`: `['nullable', 'numeric', 'gt:0', 'max:100']`
    - `fx_clause_template_key`: `['nullable', 'string', 'max:120', 'regex:/^PDF\.QUOTE\.FX_CLAUSE\.[A-Z0-9_]+$/']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\CurrencyPriceListResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `name_key`: `$this->name_key`
  - `base_price_list_id`: `$this->base_price_list_id`
  - `base_price_list_name`: `$this->whenLoaded('basePriceList', fn() => $this->basePriceList?->name)`
  - `peg_source_type`: `$this->peg_source_type->value`
  - `base_currency`: `$this->base_currency->value`
  - `target_currency`: `$this->target_currency->value`
  - `pegged_fx_rate`: `$this->pegged_fx_rate`
  - `fx_source`: `$this->fx_source->value`
  - `markup_percentage`: `$this->markup_percentage`
  - `rounding_profile_id`: `$this->rounding_profile_id`
  - `rounding_profile`: `$this->whenLoaded('roundingProfile', fn() => $this->roundingProfile === null ? null : new RoundingProfileResource($this->roundingProfile))`
  - `min_margin_percentage`: `$this->min_margin_percentage`
  - `fx_clause_enabled`: `$this->fx_clause_enabled`
  - `fx_clause_threshold_pct`: `$this->fx_clause_threshold_pct`
  - `fx_clause_template_key`: `$this->fx_clause_template_key`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `last_repriced_at`: `$this->last_repriced_at?->toIso8601String()`
  - `items_count`: `$this->whenCounted('items')`
  - `corridor`: `$this->whenLoaded('corridorRule', fn() => $this->corridorRule === null ? null : new CorridorRuleResource($this->corridorRule))`
  - `corridor_status`: `$this->when($this->relationLoaded('corridorRule') && $this->relationLoaded('proposals'), fn() => app(CurrencyPriceListService::class)->corridorStatus($this->resource)?->value)`
  - `pending_proposal`: `$pending === null ? null : new BreachProposalResource($pending)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\RoundingProfileResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `name_key`: `$this->name_key`
    - `currency_code`: `$this->currency_code`
    - `strategy`: `$this->strategy->value`
    - `direction`: `$this->direction->value`
    - `step_value`: `$this->step_value`
    - `decimal_places`: `$this->decimal_places`
    - `price_tiers`: `$this->price_tiers ?? []`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `is_global`: `$this->isGlobal()`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\CorridorRuleResource`**:
    - `id`: `$this->id`
    - `currency_price_list_id`: `$this->currency_price_list_id`
    - `reference_fx_rate`: `$this->reference_fx_rate`
    - `lower_tolerance_pct`: `$this->lower_tolerance_pct`
    - `upper_tolerance_pct`: `$this->upper_tolerance_pct`
    - `lower_bound`: `$bounds['lower']`
    - `upper_bound`: `$bounds['upper']`
    - `consecutive_breach_days_threshold`: `$this->consecutive_breach_days_threshold`
    - `current_breach_streak_days`: `$this->current_breach_streak_days`
    - `last_breach_direction`: `$this->last_breach_direction?->value`
    - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
    - `last_evaluated_rate_date`: `$this->last_evaluated_rate_date?->toDateString()`
    - `last_spot_rate`: `$this->last_spot_rate`
    - `auto_propose_recalculation`: `$this->auto_propose_recalculation`
    - `is_active`: `$this->is_active`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\BreachProposalResource`**:
    - `id`: `$this->id`
    - `currency_price_list_id`: `$this->currency_price_list_id`
    - `fx_corridor_rule_id`: `$this->fx_corridor_rule_id`
    - `detected_spot_rate`: `$this->detected_spot_rate`
    - `reference_rate`: `$this->reference_rate`
    - `deviation_pct`: `$this->deviation_pct`
    - `breach_days`: `$this->breach_days`
    - `status`: `$this->status->value`
    - `proposed_new_fx_rate`: `$this->proposed_new_fx_rate`
    - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
    - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `price_list`: `$this->whenLoaded('priceList', fn() => ['id' => (string) $this->priceList->id, 'code' => $this->priceList->code, 'name' => $this->priceList->name, 'base_currency' => $this->priceList->base_currency->value, 'target_currency' => $this->priceList->target_currency->value])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-pricing/price-lists/{id}`

- **Route Name**: `fx-pricing.price-lists.show`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\CurrencyPriceListResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `name_key`: `$this->name_key`
  - `base_price_list_id`: `$this->base_price_list_id`
  - `base_price_list_name`: `$this->whenLoaded('basePriceList', fn() => $this->basePriceList?->name)`
  - `peg_source_type`: `$this->peg_source_type->value`
  - `base_currency`: `$this->base_currency->value`
  - `target_currency`: `$this->target_currency->value`
  - `pegged_fx_rate`: `$this->pegged_fx_rate`
  - `fx_source`: `$this->fx_source->value`
  - `markup_percentage`: `$this->markup_percentage`
  - `rounding_profile_id`: `$this->rounding_profile_id`
  - `rounding_profile`: `$this->whenLoaded('roundingProfile', fn() => $this->roundingProfile === null ? null : new RoundingProfileResource($this->roundingProfile))`
  - `min_margin_percentage`: `$this->min_margin_percentage`
  - `fx_clause_enabled`: `$this->fx_clause_enabled`
  - `fx_clause_threshold_pct`: `$this->fx_clause_threshold_pct`
  - `fx_clause_template_key`: `$this->fx_clause_template_key`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `last_repriced_at`: `$this->last_repriced_at?->toIso8601String()`
  - `items_count`: `$this->whenCounted('items')`
  - `corridor`: `$this->whenLoaded('corridorRule', fn() => $this->corridorRule === null ? null : new CorridorRuleResource($this->corridorRule))`
  - `corridor_status`: `$this->when($this->relationLoaded('corridorRule') && $this->relationLoaded('proposals'), fn() => app(CurrencyPriceListService::class)->corridorStatus($this->resource)?->value)`
  - `pending_proposal`: `$pending === null ? null : new BreachProposalResource($pending)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\RoundingProfileResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `name_key`: `$this->name_key`
    - `currency_code`: `$this->currency_code`
    - `strategy`: `$this->strategy->value`
    - `direction`: `$this->direction->value`
    - `step_value`: `$this->step_value`
    - `decimal_places`: `$this->decimal_places`
    - `price_tiers`: `$this->price_tiers ?? []`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `is_global`: `$this->isGlobal()`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\CorridorRuleResource`**:
    - `id`: `$this->id`
    - `currency_price_list_id`: `$this->currency_price_list_id`
    - `reference_fx_rate`: `$this->reference_fx_rate`
    - `lower_tolerance_pct`: `$this->lower_tolerance_pct`
    - `upper_tolerance_pct`: `$this->upper_tolerance_pct`
    - `lower_bound`: `$bounds['lower']`
    - `upper_bound`: `$bounds['upper']`
    - `consecutive_breach_days_threshold`: `$this->consecutive_breach_days_threshold`
    - `current_breach_streak_days`: `$this->current_breach_streak_days`
    - `last_breach_direction`: `$this->last_breach_direction?->value`
    - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
    - `last_evaluated_rate_date`: `$this->last_evaluated_rate_date?->toDateString()`
    - `last_spot_rate`: `$this->last_spot_rate`
    - `auto_propose_recalculation`: `$this->auto_propose_recalculation`
    - `is_active`: `$this->is_active`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\BreachProposalResource`**:
    - `id`: `$this->id`
    - `currency_price_list_id`: `$this->currency_price_list_id`
    - `fx_corridor_rule_id`: `$this->fx_corridor_rule_id`
    - `detected_spot_rate`: `$this->detected_spot_rate`
    - `reference_rate`: `$this->reference_rate`
    - `deviation_pct`: `$this->deviation_pct`
    - `breach_days`: `$this->breach_days`
    - `status`: `$this->status->value`
    - `proposed_new_fx_rate`: `$this->proposed_new_fx_rate`
    - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
    - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `price_list`: `$this->whenLoaded('priceList', fn() => ['id' => (string) $this->priceList->id, 'code' => $this->priceList->code, 'name' => $this->priceList->name, 'base_currency' => $this->priceList->base_currency->value, 'target_currency' => $this->priceList->target_currency->value])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fx-pricing/price-lists/{id}`

- **Route Name**: `fx-pricing.price-lists.update`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\SaveCurrencyPriceListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/']`
    - `name`: `['required', 'string', 'max:160']`
    - `peg_source_type`: `['required', Rule::enum(PegSourceType::class)]`
    - `base_price_list_id`: `['nullable', 'required_if:peg_source_type,BASE_PRICE_LIST', 'uuid', $this->inTenant('price_lists')]`
    - `base_currency`: `['required', 'string', Rule::in($this->currencies())]`
    - `target_currency`: `['required', 'string', Rule::in($this->currencies()), 'different:base_currency']`
    - `pegged_fx_rate`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `fx_source`: `['required', Rule::enum(FxSource::class)]`
    - `markup_percentage`: `['nullable', 'numeric', 'min:-99.9999', 'max:1000']`
    - `rounding_profile_id`: `['nullable', 'uuid', $this->roundingProfile()]`
    - `min_margin_percentage`: `['nullable', 'numeric', 'min:0', 'max:99.9999']`
    - `fx_clause_enabled`: `['nullable', 'boolean']`
    - `fx_clause_threshold_pct`: `['nullable', 'numeric', 'gt:0', 'max:100']`
    - `fx_clause_template_key`: `['nullable', 'string', 'max:120', 'regex:/^PDF\.QUOTE\.FX_CLAUSE\.[A-Z0-9_]+$/']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\CurrencyPriceListResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `name_key`: `$this->name_key`
  - `base_price_list_id`: `$this->base_price_list_id`
  - `base_price_list_name`: `$this->whenLoaded('basePriceList', fn() => $this->basePriceList?->name)`
  - `peg_source_type`: `$this->peg_source_type->value`
  - `base_currency`: `$this->base_currency->value`
  - `target_currency`: `$this->target_currency->value`
  - `pegged_fx_rate`: `$this->pegged_fx_rate`
  - `fx_source`: `$this->fx_source->value`
  - `markup_percentage`: `$this->markup_percentage`
  - `rounding_profile_id`: `$this->rounding_profile_id`
  - `rounding_profile`: `$this->whenLoaded('roundingProfile', fn() => $this->roundingProfile === null ? null : new RoundingProfileResource($this->roundingProfile))`
  - `min_margin_percentage`: `$this->min_margin_percentage`
  - `fx_clause_enabled`: `$this->fx_clause_enabled`
  - `fx_clause_threshold_pct`: `$this->fx_clause_threshold_pct`
  - `fx_clause_template_key`: `$this->fx_clause_template_key`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `last_repriced_at`: `$this->last_repriced_at?->toIso8601String()`
  - `items_count`: `$this->whenCounted('items')`
  - `corridor`: `$this->whenLoaded('corridorRule', fn() => $this->corridorRule === null ? null : new CorridorRuleResource($this->corridorRule))`
  - `corridor_status`: `$this->when($this->relationLoaded('corridorRule') && $this->relationLoaded('proposals'), fn() => app(CurrencyPriceListService::class)->corridorStatus($this->resource)?->value)`
  - `pending_proposal`: `$pending === null ? null : new BreachProposalResource($pending)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\RoundingProfileResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `name_key`: `$this->name_key`
    - `currency_code`: `$this->currency_code`
    - `strategy`: `$this->strategy->value`
    - `direction`: `$this->direction->value`
    - `step_value`: `$this->step_value`
    - `decimal_places`: `$this->decimal_places`
    - `price_tiers`: `$this->price_tiers ?? []`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `is_global`: `$this->isGlobal()`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\CorridorRuleResource`**:
    - `id`: `$this->id`
    - `currency_price_list_id`: `$this->currency_price_list_id`
    - `reference_fx_rate`: `$this->reference_fx_rate`
    - `lower_tolerance_pct`: `$this->lower_tolerance_pct`
    - `upper_tolerance_pct`: `$this->upper_tolerance_pct`
    - `lower_bound`: `$bounds['lower']`
    - `upper_bound`: `$bounds['upper']`
    - `consecutive_breach_days_threshold`: `$this->consecutive_breach_days_threshold`
    - `current_breach_streak_days`: `$this->current_breach_streak_days`
    - `last_breach_direction`: `$this->last_breach_direction?->value`
    - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
    - `last_evaluated_rate_date`: `$this->last_evaluated_rate_date?->toDateString()`
    - `last_spot_rate`: `$this->last_spot_rate`
    - `auto_propose_recalculation`: `$this->auto_propose_recalculation`
    - `is_active`: `$this->is_active`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\BreachProposalResource`**:
    - `id`: `$this->id`
    - `currency_price_list_id`: `$this->currency_price_list_id`
    - `fx_corridor_rule_id`: `$this->fx_corridor_rule_id`
    - `detected_spot_rate`: `$this->detected_spot_rate`
    - `reference_rate`: `$this->reference_rate`
    - `deviation_pct`: `$this->deviation_pct`
    - `breach_days`: `$this->breach_days`
    - `status`: `$this->status->value`
    - `proposed_new_fx_rate`: `$this->proposed_new_fx_rate`
    - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
    - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `price_list`: `$this->whenLoaded('priceList', fn() => ['id' => (string) $this->priceList->id, 'code' => $this->priceList->code, 'name' => $this->priceList->name, 'base_currency' => $this->priceList->base_currency->value, 'target_currency' => $this->priceList->target_currency->value])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fx-pricing/price-lists/{id}`

- **Route Name**: `fx-pricing.price-lists.destroy`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('price_list_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-pricing/price-lists/{id}/clause-preview`

- **Route Name**: `fx-pricing.price-lists.clause-preview`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController@clausePreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\ClausePreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in(['it', 'de', 'fr', 'en'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($clauses->previewFor($list, (string) ($request->validated('locale') ?? app()->getLocale())), $this->message('shown'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-pricing/price-lists/{id}/corridor`

- **Route Name**: `fx-pricing.corridor.show`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\CorridorRuleResource`
  - `id`: `$this->id`
  - `currency_price_list_id`: `$this->currency_price_list_id`
  - `reference_fx_rate`: `$this->reference_fx_rate`
  - `lower_tolerance_pct`: `$this->lower_tolerance_pct`
  - `upper_tolerance_pct`: `$this->upper_tolerance_pct`
  - `lower_bound`: `$bounds['lower']`
  - `upper_bound`: `$bounds['upper']`
  - `consecutive_breach_days_threshold`: `$this->consecutive_breach_days_threshold`
  - `current_breach_streak_days`: `$this->current_breach_streak_days`
  - `last_breach_direction`: `$this->last_breach_direction?->value`
  - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
  - `last_evaluated_rate_date`: `$this->last_evaluated_rate_date?->toDateString()`
  - `last_spot_rate`: `$this->last_spot_rate`
  - `auto_propose_recalculation`: `$this->auto_propose_recalculation`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fx-pricing/price-lists/{id}/corridor`

- **Route Name**: `fx-pricing.corridor.update`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\SaveCorridorRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reference_fx_rate`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `lower_tolerance_pct`: `['required', 'numeric', 'gt:0', 'lt:100']`
    - `upper_tolerance_pct`: `['required', 'numeric', 'gt:0', 'max:1000']`
    - `consecutive_breach_days_threshold`: `['required', 'integer', 'min:1', 'max:60']`
    - `auto_propose_recalculation`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\CorridorRuleResource`
  - `id`: `$this->id`
  - `currency_price_list_id`: `$this->currency_price_list_id`
  - `reference_fx_rate`: `$this->reference_fx_rate`
  - `lower_tolerance_pct`: `$this->lower_tolerance_pct`
  - `upper_tolerance_pct`: `$this->upper_tolerance_pct`
  - `lower_bound`: `$bounds['lower']`
  - `upper_bound`: `$bounds['upper']`
  - `consecutive_breach_days_threshold`: `$this->consecutive_breach_days_threshold`
  - `current_breach_streak_days`: `$this->current_breach_streak_days`
  - `last_breach_direction`: `$this->last_breach_direction?->value`
  - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
  - `last_evaluated_rate_date`: `$this->last_evaluated_rate_date?->toDateString()`
  - `last_spot_rate`: `$this->last_spot_rate`
  - `auto_propose_recalculation`: `$this->auto_propose_recalculation`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/price-lists/{id}/corridor/evaluate`

- **Route Name**: `fx-pricing.corridor.evaluate`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, $this->message('no_corridor'))`
- **Inline Response**: `successResponse($monitor->evaluate($list->corridorRule), $this->message('corridor_evaluated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($list->corridorRule === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-pricing/price-lists/{id}/items`

- **Route Name**: `fx-pricing.items.index`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/fx-pricing/price-lists/{id}/items`

- **Route Name**: `fx-pricing.items.store`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\StoreCurrencyPriceListItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['required', 'uuid', $this->inTenant('products')]`
    - `unit_price`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `min_margin_override_pct`: `['nullable', 'numeric', 'min:0', 'max:99.9999']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\CurrencyPriceListItemResource`
  - `id`: `$this->id`
  - `currency_price_list_id`: `$this->currency_price_list_id`
  - `product_id`: `$this->product_id`
  - `sku`: `$this->whenLoaded('product', fn() => $this->product?->sku)`
  - `product_name`: `$this->whenLoaded('product', fn() => $this->product?->name)`
  - `unit_price`: `$this->unit_price`
  - `calculated_raw_price`: `$this->calculated_raw_price`
  - `is_manual_override`: `$this->is_manual_override`
  - `min_margin_override_pct`: `$this->min_margin_override_pct`
  - `last_synced_fx_rate`: `$this->last_synced_fx_rate`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `margin`: `$this->when($this->getAttribute('margin_preview') !== null, fn() => $this->getAttribute('margin_preview'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/price-lists/{id}/items/generate`

- **Route Name**: `fx-pricing.items.generate`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\GenerateItemsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_ids`: `['nullable', 'array', 'max:5000']`
    - `product_ids.*`: `['uuid', $this->inTenant('products')]`
    - `overwrite_overrides`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($summary, $this->message('items_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fx-pricing/price-lists/{id}/items/{itemId}`

- **Route Name**: `fx-pricing.items.update`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\UpdateCurrencyPriceListItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `unit_price`: `['sometimes', 'numeric', 'gt:0', 'max:999999999']`
    - `min_margin_override_pct`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:99.9999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\CurrencyPriceListItemResource`
  - `id`: `$this->id`
  - `currency_price_list_id`: `$this->currency_price_list_id`
  - `product_id`: `$this->product_id`
  - `sku`: `$this->whenLoaded('product', fn() => $this->product?->sku)`
  - `product_name`: `$this->whenLoaded('product', fn() => $this->product?->name)`
  - `unit_price`: `$this->unit_price`
  - `calculated_raw_price`: `$this->calculated_raw_price`
  - `is_manual_override`: `$this->is_manual_override`
  - `min_margin_override_pct`: `$this->min_margin_override_pct`
  - `last_synced_fx_rate`: `$this->last_synced_fx_rate`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `margin`: `$this->when($this->getAttribute('margin_preview') !== null, fn() => $this->getAttribute('margin_preview'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fx-pricing/price-lists/{id}/items/{itemId}`

- **Route Name**: `fx-pricing.items.destroy`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('item_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/price-lists/{id}/items/{itemId}/reset-override`

- **Route Name**: `fx-pricing.items.reset-override`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController@resetOverride`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\CurrencyPriceListItemResource`
  - `id`: `$this->id`
  - `currency_price_list_id`: `$this->currency_price_list_id`
  - `product_id`: `$this->product_id`
  - `sku`: `$this->whenLoaded('product', fn() => $this->product?->sku)`
  - `product_name`: `$this->whenLoaded('product', fn() => $this->product?->name)`
  - `unit_price`: `$this->unit_price`
  - `calculated_raw_price`: `$this->calculated_raw_price`
  - `is_manual_override`: `$this->is_manual_override`
  - `min_margin_override_pct`: `$this->min_margin_override_pct`
  - `last_synced_fx_rate`: `$this->last_synced_fx_rate`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `margin`: `$this->when($this->getAttribute('margin_preview') !== null, fn() => $this->getAttribute('margin_preview'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/price-lists/{id}/reprice`

- **Route Name**: `fx-pricing.reprice.apply`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@reprice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\RepriceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_fx_rate`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `preserve_manual_overrides`: `['nullable', 'boolean']`
    - `proposal_id`: `['nullable', 'uuid', $this->inTenant('fx_corridor_breach_proposals')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\CurrencyPriceListResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `name_key`: `$this->name_key`
  - `base_price_list_id`: `$this->base_price_list_id`
  - `base_price_list_name`: `$this->whenLoaded('basePriceList', fn() => $this->basePriceList?->name)`
  - `peg_source_type`: `$this->peg_source_type->value`
  - `base_currency`: `$this->base_currency->value`
  - `target_currency`: `$this->target_currency->value`
  - `pegged_fx_rate`: `$this->pegged_fx_rate`
  - `fx_source`: `$this->fx_source->value`
  - `markup_percentage`: `$this->markup_percentage`
  - `rounding_profile_id`: `$this->rounding_profile_id`
  - `rounding_profile`: `$this->whenLoaded('roundingProfile', fn() => $this->roundingProfile === null ? null : new RoundingProfileResource($this->roundingProfile))`
  - `min_margin_percentage`: `$this->min_margin_percentage`
  - `fx_clause_enabled`: `$this->fx_clause_enabled`
  - `fx_clause_threshold_pct`: `$this->fx_clause_threshold_pct`
  - `fx_clause_template_key`: `$this->fx_clause_template_key`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `last_repriced_at`: `$this->last_repriced_at?->toIso8601String()`
  - `items_count`: `$this->whenCounted('items')`
  - `corridor`: `$this->whenLoaded('corridorRule', fn() => $this->corridorRule === null ? null : new CorridorRuleResource($this->corridorRule))`
  - `corridor_status`: `$this->when($this->relationLoaded('corridorRule') && $this->relationLoaded('proposals'), fn() => app(CurrencyPriceListService::class)->corridorStatus($this->resource)?->value)`
  - `pending_proposal`: `$pending === null ? null : new BreachProposalResource($pending)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\RoundingProfileResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `name_key`: `$this->name_key`
    - `currency_code`: `$this->currency_code`
    - `strategy`: `$this->strategy->value`
    - `direction`: `$this->direction->value`
    - `step_value`: `$this->step_value`
    - `decimal_places`: `$this->decimal_places`
    - `price_tiers`: `$this->price_tiers ?? []`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `is_global`: `$this->isGlobal()`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\CorridorRuleResource`**:
    - `id`: `$this->id`
    - `currency_price_list_id`: `$this->currency_price_list_id`
    - `reference_fx_rate`: `$this->reference_fx_rate`
    - `lower_tolerance_pct`: `$this->lower_tolerance_pct`
    - `upper_tolerance_pct`: `$this->upper_tolerance_pct`
    - `lower_bound`: `$bounds['lower']`
    - `upper_bound`: `$bounds['upper']`
    - `consecutive_breach_days_threshold`: `$this->consecutive_breach_days_threshold`
    - `current_breach_streak_days`: `$this->current_breach_streak_days`
    - `last_breach_direction`: `$this->last_breach_direction?->value`
    - `last_evaluated_at`: `$this->last_evaluated_at?->toIso8601String()`
    - `last_evaluated_rate_date`: `$this->last_evaluated_rate_date?->toDateString()`
    - `last_spot_rate`: `$this->last_spot_rate`
    - `auto_propose_recalculation`: `$this->auto_propose_recalculation`
    - `is_active`: `$this->is_active`
  - **Nested Resource `Modules\DynamicMultiCurrencyPricing\Http\Resources\BreachProposalResource`**:
    - `id`: `$this->id`
    - `currency_price_list_id`: `$this->currency_price_list_id`
    - `fx_corridor_rule_id`: `$this->fx_corridor_rule_id`
    - `detected_spot_rate`: `$this->detected_spot_rate`
    - `reference_rate`: `$this->reference_rate`
    - `deviation_pct`: `$this->deviation_pct`
    - `breach_days`: `$this->breach_days`
    - `status`: `$this->status->value`
    - `proposed_new_fx_rate`: `$this->proposed_new_fx_rate`
    - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
    - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `price_list`: `$this->whenLoaded('priceList', fn() => ['id' => (string) $this->priceList->id, 'code' => $this->priceList->code, 'name' => $this->priceList->name, 'base_currency' => $this->priceList->base_currency->value, 'target_currency' => $this->priceList->target_currency->value])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/price-lists/{id}/reprice/preview`

- **Route Name**: `fx-pricing.reprice.preview`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController@previewReprice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\RepriceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_fx_rate`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `preserve_manual_overrides`: `['nullable', 'boolean']`
    - `proposal_id`: `['nullable', 'uuid', $this->inTenant('fx_corridor_breach_proposals')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($preview, $this->message('reprice_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-pricing/rounding-profiles`

- **Route Name**: `fx-pricing.rounding-profiles.index`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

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
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/rounding-profiles`

- **Route Name**: `fx-pricing.rounding-profiles.store`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\SaveRoundingProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('rounding_profiles', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->ignore($this->route('id'))], 'name' => ['required', 'string', 'max:160'], 'currency_code' => ['required', 'string', Rule::in([...$this->currencies(), '*'])], 'is_default' => ['nullable', 'boolean'], 'is_active' => ['nullable', 'boolean']] + $this->roundingDefinitionRules();`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\RoundingProfileResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `name_key`: `$this->name_key`
  - `currency_code`: `$this->currency_code`
  - `strategy`: `$this->strategy->value`
  - `direction`: `$this->direction->value`
  - `step_value`: `$this->step_value`
  - `decimal_places`: `$this->decimal_places`
  - `price_tiers`: `$this->price_tiers ?? []`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->isGlobal()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/fx-pricing/rounding-profiles/preview`

- **Route Name**: `fx-pricing.rounding-profiles.preview`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\PreviewRoundingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$definition = $this->roundingDefinitionRules();
$definition['strategy'] = ['required_without:rounding_profile_id', 'nullable', $definition['strategy'][1]];
return ['amount' => ['required', 'numeric', 'min:0', 'max:999999999'], 'rounding_profile_id' => ['nullable', 'uuid', $this->roundingProfile()]] + $definition;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->preview($request->validated())->toArray(), $this->message('rounding_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-pricing/rounding-profiles/{id}`

- **Route Name**: `fx-pricing.rounding-profiles.show`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\RoundingProfileResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `name_key`: `$this->name_key`
  - `currency_code`: `$this->currency_code`
  - `strategy`: `$this->strategy->value`
  - `direction`: `$this->direction->value`
  - `step_value`: `$this->step_value`
  - `decimal_places`: `$this->decimal_places`
  - `price_tiers`: `$this->price_tiers ?? []`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->isGlobal()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fx-pricing/rounding-profiles/{id}`

- **Route Name**: `fx-pricing.rounding-profiles.update`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DynamicMultiCurrencyPricing\Http\Requests\SaveRoundingProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('rounding_profiles', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->ignore($this->route('id'))], 'name' => ['required', 'string', 'max:160'], 'currency_code' => ['required', 'string', Rule::in([...$this->currencies(), '*'])], 'is_default' => ['nullable', 'boolean'], 'is_active' => ['nullable', 'boolean']] + $this->roundingDefinitionRules();`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DynamicMultiCurrencyPricing\Http\Resources\RoundingProfileResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `name_key`: `$this->name_key`
  - `currency_code`: `$this->currency_code`
  - `strategy`: `$this->strategy->value`
  - `direction`: `$this->direction->value`
  - `step_value`: `$this->step_value`
  - `decimal_places`: `$this->decimal_places`
  - `price_tiers`: `$this->price_tiers ?? []`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->isGlobal()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fx-pricing/rounding-profiles/{id}`

- **Route Name**: `fx-pricing.rounding-profiles.destroy`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('profile_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-pricing/spot-rate`

- **Route Name**: `fx-pricing.spot-rate`
- **Action**: `Modules\DynamicMultiCurrencyPricing\Http\Controllers\DictionaryController@spotRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fx_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($spot->toArray(), $this->message('shown'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($from, PricingCurrency::values(), true) || !in_array($to, PricingCurrency::values(), true))`
  - Branch: `if ($spot === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

