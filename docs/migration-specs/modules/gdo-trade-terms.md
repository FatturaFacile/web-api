# Modulo: GDO TRADE TERMS

Totale endpoint: **39**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/gdo-trade-terms/accrual-runs` | `gdo-trade-terms.accrual-runs.index` | `Modules\GdoTradeTerms\Http\Controllers\AccrualController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/accrual-runs` | `gdo-trade-terms.accrual-runs.store` | `Modules\GdoTradeTerms\Http\Controllers\AccrualController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/accrual-runs/preview` | `gdo-trade-terms.accrual-runs.preview` | `Modules\GdoTradeTerms\Http\Controllers\AccrualController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/accrual-runs/{id}` | `gdo-trade-terms.accrual-runs.show` | `Modules\GdoTradeTerms\Http\Controllers\AccrualController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/accrual-runs/{id}/reverse` | `gdo-trade-terms.accrual-runs.reverse` | `Modules\GdoTradeTerms\Http\Controllers\AccrualController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/contracts` | `gdo-trade-terms.contracts.index` | `Modules\GdoTradeTerms\Http\Controllers\ContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/contracts` | `gdo-trade-terms.contracts.store` | `Modules\GdoTradeTerms\Http\Controllers\ContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/contracts/{id}` | `gdo-trade-terms.contracts.show` | `Modules\GdoTradeTerms\Http\Controllers\ContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `PUT` | `/api/v1/gdo-trade-terms/contracts/{id}` | `gdo-trade-terms.contracts.update` | `Modules\GdoTradeTerms\Http\Controllers\ContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `DELETE` | `/api/v1/gdo-trade-terms/contracts/{id}` | `gdo-trade-terms.contracts.destroy` | `Modules\GdoTradeTerms\Http\Controllers\ContractController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/contracts/{id}/progress` | `gdo-trade-terms.contracts.progress` | `Modules\GdoTradeTerms\Http\Controllers\ContractController@progress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/contracts/{id}/promotions` | `gdo-trade-terms.promotions.store` | `Modules\GdoTradeTerms\Http\Controllers\PromotionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `PUT` | `/api/v1/gdo-trade-terms/contracts/{id}/promotions/{promotionId}` | `gdo-trade-terms.promotions.update` | `Modules\GdoTradeTerms\Http\Controllers\PromotionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `DELETE` | `/api/v1/gdo-trade-terms/contracts/{id}/promotions/{promotionId}` | `gdo-trade-terms.promotions.destroy` | `Modules\GdoTradeTerms\Http\Controllers\PromotionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/contracts/{id}/promotions/{promotionId}/transition` | `gdo-trade-terms.promotions.transition` | `Modules\GdoTradeTerms\Http\Controllers\PromotionController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/contracts/{id}/scales` | `gdo-trade-terms.scales.store` | `Modules\GdoTradeTerms\Http\Controllers\ScaleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `PUT` | `/api/v1/gdo-trade-terms/contracts/{id}/scales/{scaleId}` | `gdo-trade-terms.scales.update` | `Modules\GdoTradeTerms\Http\Controllers\ScaleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `DELETE` | `/api/v1/gdo-trade-terms/contracts/{id}/scales/{scaleId}` | `gdo-trade-terms.scales.destroy` | `Modules\GdoTradeTerms\Http\Controllers\ScaleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/contracts/{id}/sell-out-reports` | `gdo-trade-terms.sell-out.import` | `Modules\GdoTradeTerms\Http\Controllers\SellOutController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/contracts/{id}/transition` | `gdo-trade-terms.contracts.transition` | `Modules\GdoTradeTerms\Http\Controllers\ContractController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/dashboard` | `gdo-trade-terms.dashboard` | `Modules\GdoTradeTerms\Http\Controllers\ReportController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/delivery-points` | `gdo-trade-terms.delivery-points.index` | `Modules\GdoTradeTerms\Http\Controllers\DeliveryPointController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/delivery-points` | `gdo-trade-terms.delivery-points.store` | `Modules\GdoTradeTerms\Http\Controllers\DeliveryPointController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `PUT` | `/api/v1/gdo-trade-terms/delivery-points/{id}` | `gdo-trade-terms.delivery-points.update` | `Modules\GdoTradeTerms\Http\Controllers\DeliveryPointController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `DELETE` | `/api/v1/gdo-trade-terms/delivery-points/{id}` | `gdo-trade-terms.delivery-points.destroy` | `Modules\GdoTradeTerms\Http\Controllers\DeliveryPointController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/invoice-delivery-points` | `gdo-trade-terms.invoice-delivery-points` | `Modules\GdoTradeTerms\Http\Controllers\DeliveryPointController@assignInvoices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/lookups` | `gdo-trade-terms.lookups` | `Modules\GdoTradeTerms\Http\Controllers\LookupController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/net-net-margin` | `gdo-trade-terms.net-net-margin` | `Modules\GdoTradeTerms\Http\Controllers\ReportController@margin` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/products` | `gdo-trade-terms.products` | `Modules\GdoTradeTerms\Http\Controllers\LookupController@products` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/promotions` | `gdo-trade-terms.promotions.index` | `Modules\GdoTradeTerms\Http\Controllers\PromotionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/scale-simulations` | `gdo-trade-terms.scales.simulate` | `Modules\GdoTradeTerms\Http\Controllers\ScaleController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/sell-out-reports` | `gdo-trade-terms.sell-out.index` | `Modules\GdoTradeTerms\Http\Controllers\SellOutController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/settlements` | `gdo-trade-terms.settlements.index` | `Modules\GdoTradeTerms\Http\Controllers\SettlementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/settlements` | `gdo-trade-terms.settlements.store` | `Modules\GdoTradeTerms\Http\Controllers\SettlementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `GET|HEAD` | `/api/v1/gdo-trade-terms/settlements/{id}` | `gdo-trade-terms.settlements.show` | `Modules\GdoTradeTerms\Http\Controllers\SettlementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/settlements/{id}/cancel` | `gdo-trade-terms.settlements.cancel` | `Modules\GdoTradeTerms\Http\Controllers\SettlementController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/settlements/{id}/credit-note` | `gdo-trade-terms.settlements.credit-note` | `Modules\GdoTradeTerms\Http\Controllers\SettlementController@creditNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/settlements/{id}/promo-invoice` | `gdo-trade-terms.settlements.promo-invoice` | `Modules\GdoTradeTerms\Http\Controllers\SettlementController@promoInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |
| `POST` | `/api/v1/gdo-trade-terms/settlements/{id}/resolve-dispute` | `gdo-trade-terms.settlements.resolve-dispute` | `Modules\GdoTradeTerms\Http\Controllers\SettlementController@resolveDispute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/gdo-trade-terms/accrual-runs`

- **Route Name**: `gdo-trade-terms.accrual-runs.index`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\AccrualController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', 'max:20']`
    - `contact_id`: `['nullable', 'uuid']`
    - `contract_id`: `['nullable', 'uuid']`
    - `delivery_point_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`
    - `q`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/accrual-runs`

- **Route Name**: `gdo-trade-terms.accrual-runs.store`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\AccrualController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\AccrualPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period`: `['required', 'date_format:Y-m']`
    - `recalculate`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\AccrualRunResource`
  - `id`: `$this->id`
  - `period_key`: `$this->period_key`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `total_accrued`: `$this->total_accrued`
  - `contracts_count`: `$this->contracts_count`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(GdoAccrualLine $line): array => ['id' => $line->id, 'contract_id' => $line->contract_id, 'contract_code' => $line->relationLoaded('contract') ? $line->contract?->code : null, 'source_type' => $line->source_type->value, 'source_id' => $line->source_id, 'source_label' => $line->source_label, 'currency' => $line->currency, 'base_value' => $line->base_value, 'earned_cumulative' => $line->earned_cumulative, 'previously_accrued' => $line->previously_accrued, 'delta_amount' => $line->delta_amount, 'applied_rate_percent' => $line->applied_rate_percent, 'status' => $line->status->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/accrual-runs/preview`

- **Route Name**: `gdo-trade-terms.accrual-runs.preview`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\AccrualController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\AccrualPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period`: `['required', 'date_format:Y-m']`
    - `recalculate`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new PreviewMonthlyAccrualQuery($this->tenantId(), (string) $request->validated('period') . '-01')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/accrual-runs/{id}`

- **Route Name**: `gdo-trade-terms.accrual-runs.show`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\AccrualController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\AccrualRunResource`
  - `id`: `$this->id`
  - `period_key`: `$this->period_key`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `total_accrued`: `$this->total_accrued`
  - `contracts_count`: `$this->contracts_count`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(GdoAccrualLine $line): array => ['id' => $line->id, 'contract_id' => $line->contract_id, 'contract_code' => $line->relationLoaded('contract') ? $line->contract?->code : null, 'source_type' => $line->source_type->value, 'source_id' => $line->source_id, 'source_label' => $line->source_label, 'currency' => $line->currency, 'base_value' => $line->base_value, 'earned_cumulative' => $line->earned_cumulative, 'previously_accrued' => $line->previously_accrued, 'delta_amount' => $line->delta_amount, 'applied_rate_percent' => $line->applied_rate_percent, 'status' => $line->status->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/accrual-runs/{id}/reverse`

- **Route Name**: `gdo-trade-terms.accrual-runs.reverse`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\AccrualController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\ReverseRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\AccrualRunResource`
  - `id`: `$this->id`
  - `period_key`: `$this->period_key`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `total_accrued`: `$this->total_accrued`
  - `contracts_count`: `$this->contracts_count`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(GdoAccrualLine $line): array => ['id' => $line->id, 'contract_id' => $line->contract_id, 'contract_code' => $line->relationLoaded('contract') ? $line->contract?->code : null, 'source_type' => $line->source_type->value, 'source_id' => $line->source_id, 'source_label' => $line->source_label, 'currency' => $line->currency, 'base_value' => $line->base_value, 'earned_cumulative' => $line->earned_cumulative, 'previously_accrued' => $line->previously_accrued, 'delta_amount' => $line->delta_amount, 'applied_rate_percent' => $line->applied_rate_percent, 'status' => $line->status->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/contracts`

- **Route Name**: `gdo-trade-terms.contracts.index`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `contact_id`
  - `jurisdiction`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', 'max:20']`
    - `contact_id`: `['nullable', 'uuid']`
    - `contract_id`: `['nullable', 'uuid']`
    - `delivery_point_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`
    - `q`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/contracts`

- **Route Name**: `gdo-trade-terms.contracts.store`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\SaveContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', Rule::unique('gdt_contracts', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `contact_id`: `[$required, 'uuid']`
    - `include_child_contacts`: `['sometimes', 'boolean']`
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `starts_on`: `[$required, 'date']`
    - `ends_on`: `[$required, 'date', 'after_or_equal:starts_on']`
    - `discount_1_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `discount_2_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `discount_3_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cedi_discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `pallet_discount_amount`: `['nullable', 'numeric', 'min:0']`
    - `tolerance_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `expense_account_id`: `['nullable', 'uuid']`
    - `provision_account_id`: `['nullable', 'uuid']`
    - `payable_account_id`: `['nullable', 'uuid']`
    - `vat_account_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$contact === null ? null : ['id' => $contact->id, 'name' => $contact->company_name ?: trim(($contact->first_name ?? '') . ' ' . ($contact->last_name ?? '')), 'country' => $contact->country]`
  - `include_child_contacts`: `$this->include_child_contacts`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status->value`
  - `discount_1_percent`: `$this->discount_1_percent`
  - `discount_2_percent`: `$this->discount_2_percent`
  - `discount_3_percent`: `$this->discount_3_percent`
  - `cedi_discount_percent`: `$this->cedi_discount_percent`
  - `pallet_discount_amount`: `$this->pallet_discount_amount`
  - `effective_on_invoice_discount_percent`: `$this->effectiveOnInvoiceDiscountPercent()`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `expense_account_id`: `$this->expense_account_id`
  - `provision_account_id`: `$this->provision_account_id`
  - `payable_account_id`: `$this->payable_account_id`
  - `vat_account_id`: `$this->vat_account_id`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `scales`: `ScaleResource::collection($this->whenLoaded('scales'))`
  - `promotions`: `PromotionResource::collection($this->whenLoaded('promotions'))`
  - **Nested Resource `Modules\GdoTradeTerms\Http\Resources\ScaleResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `tier_mode`: `$this->tier_mode->value`
    - `basis`: `$this->basis->value`
    - `volume_mode`: `$this->volume_mode->value`
    - `baseline_source`: `$this->baseline_source->value`
    - `baseline_value`: `$this->baseline_value`
    - `starts_on`: `$this->starts_on?->toDateString()`
    - `ends_on`: `$this->ends_on?->toDateString()`
    - `category_ids`: `$this->category_ids ?? []`
    - `brand_ids`: `$this->brand_ids ?? []`
    - `product_ids`: `$this->product_ids ?? []`
    - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
    - `is_active`: `$this->is_active`
    - `notes`: `$this->notes`
    - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn(GdoScaleTier $tier): array => ['id' => $tier->id, 'position' => $tier->position, 'threshold' => $tier->threshold, 'rate_percent' => $tier->rate_percent, 'flat_amount' => $tier->flat_amount, 'label' => $tier->label])->values()->all())`
  - **Nested Resource `Modules\GdoTradeTerms\Http\Resources\PromotionResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `promotion_type`: `$this->promotion_type->value`
    - `treatment`: `$this->promotion_type->treatment()->value`
    - `date_basis`: `$this->date_basis->value`
    - `starts_on`: `$this->starts_on->toDateString()`
    - `ends_on`: `$this->ends_on->toDateString()`
    - `contribution_mode`: `$this->contribution_mode->value`
    - `rate_percent`: `$this->rate_percent`
    - `unit_amount`: `$this->unit_amount`
    - `fixed_amount`: `$this->fixed_amount`
    - `fixed_accrual`: `$this->fixed_accrual->value`
    - `cap_amount`: `$this->cap_amount`
    - `category_ids`: `$this->category_ids ?? []`
    - `brand_ids`: `$this->brand_ids ?? []`
    - `product_ids`: `$this->product_ids ?? []`
    - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
    - `status`: `$this->status->value`
    - `notes`: `$this->notes`
    - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contact'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/contracts/{id}`

- **Route Name**: `gdo-trade-terms.contracts.show`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$contact === null ? null : ['id' => $contact->id, 'name' => $contact->company_name ?: trim(($contact->first_name ?? '') . ' ' . ($contact->last_name ?? '')), 'country' => $contact->country]`
  - `include_child_contacts`: `$this->include_child_contacts`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status->value`
  - `discount_1_percent`: `$this->discount_1_percent`
  - `discount_2_percent`: `$this->discount_2_percent`
  - `discount_3_percent`: `$this->discount_3_percent`
  - `cedi_discount_percent`: `$this->cedi_discount_percent`
  - `pallet_discount_amount`: `$this->pallet_discount_amount`
  - `effective_on_invoice_discount_percent`: `$this->effectiveOnInvoiceDiscountPercent()`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `expense_account_id`: `$this->expense_account_id`
  - `provision_account_id`: `$this->provision_account_id`
  - `payable_account_id`: `$this->payable_account_id`
  - `vat_account_id`: `$this->vat_account_id`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `scales`: `ScaleResource::collection($this->whenLoaded('scales'))`
  - `promotions`: `PromotionResource::collection($this->whenLoaded('promotions'))`
  - **Nested Resource `Modules\GdoTradeTerms\Http\Resources\ScaleResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `tier_mode`: `$this->tier_mode->value`
    - `basis`: `$this->basis->value`
    - `volume_mode`: `$this->volume_mode->value`
    - `baseline_source`: `$this->baseline_source->value`
    - `baseline_value`: `$this->baseline_value`
    - `starts_on`: `$this->starts_on?->toDateString()`
    - `ends_on`: `$this->ends_on?->toDateString()`
    - `category_ids`: `$this->category_ids ?? []`
    - `brand_ids`: `$this->brand_ids ?? []`
    - `product_ids`: `$this->product_ids ?? []`
    - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
    - `is_active`: `$this->is_active`
    - `notes`: `$this->notes`
    - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn(GdoScaleTier $tier): array => ['id' => $tier->id, 'position' => $tier->position, 'threshold' => $tier->threshold, 'rate_percent' => $tier->rate_percent, 'flat_amount' => $tier->flat_amount, 'label' => $tier->label])->values()->all())`
  - **Nested Resource `Modules\GdoTradeTerms\Http\Resources\PromotionResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `promotion_type`: `$this->promotion_type->value`
    - `treatment`: `$this->promotion_type->treatment()->value`
    - `date_basis`: `$this->date_basis->value`
    - `starts_on`: `$this->starts_on->toDateString()`
    - `ends_on`: `$this->ends_on->toDateString()`
    - `contribution_mode`: `$this->contribution_mode->value`
    - `rate_percent`: `$this->rate_percent`
    - `unit_amount`: `$this->unit_amount`
    - `fixed_amount`: `$this->fixed_amount`
    - `fixed_accrual`: `$this->fixed_accrual->value`
    - `cap_amount`: `$this->cap_amount`
    - `category_ids`: `$this->category_ids ?? []`
    - `brand_ids`: `$this->brand_ids ?? []`
    - `product_ids`: `$this->product_ids ?? []`
    - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
    - `status`: `$this->status->value`
    - `notes`: `$this->notes`
    - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/gdo-trade-terms/contracts/{id}`

- **Route Name**: `gdo-trade-terms.contracts.update`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\SaveContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', Rule::unique('gdt_contracts', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `contact_id`: `[$required, 'uuid']`
    - `include_child_contacts`: `['sometimes', 'boolean']`
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `starts_on`: `[$required, 'date']`
    - `ends_on`: `[$required, 'date', 'after_or_equal:starts_on']`
    - `discount_1_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `discount_2_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `discount_3_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cedi_discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `pallet_discount_amount`: `['nullable', 'numeric', 'min:0']`
    - `tolerance_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `expense_account_id`: `['nullable', 'uuid']`
    - `provision_account_id`: `['nullable', 'uuid']`
    - `payable_account_id`: `['nullable', 'uuid']`
    - `vat_account_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$contact === null ? null : ['id' => $contact->id, 'name' => $contact->company_name ?: trim(($contact->first_name ?? '') . ' ' . ($contact->last_name ?? '')), 'country' => $contact->country]`
  - `include_child_contacts`: `$this->include_child_contacts`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status->value`
  - `discount_1_percent`: `$this->discount_1_percent`
  - `discount_2_percent`: `$this->discount_2_percent`
  - `discount_3_percent`: `$this->discount_3_percent`
  - `cedi_discount_percent`: `$this->cedi_discount_percent`
  - `pallet_discount_amount`: `$this->pallet_discount_amount`
  - `effective_on_invoice_discount_percent`: `$this->effectiveOnInvoiceDiscountPercent()`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `expense_account_id`: `$this->expense_account_id`
  - `provision_account_id`: `$this->provision_account_id`
  - `payable_account_id`: `$this->payable_account_id`
  - `vat_account_id`: `$this->vat_account_id`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `scales`: `ScaleResource::collection($this->whenLoaded('scales'))`
  - `promotions`: `PromotionResource::collection($this->whenLoaded('promotions'))`
  - **Nested Resource `Modules\GdoTradeTerms\Http\Resources\ScaleResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `tier_mode`: `$this->tier_mode->value`
    - `basis`: `$this->basis->value`
    - `volume_mode`: `$this->volume_mode->value`
    - `baseline_source`: `$this->baseline_source->value`
    - `baseline_value`: `$this->baseline_value`
    - `starts_on`: `$this->starts_on?->toDateString()`
    - `ends_on`: `$this->ends_on?->toDateString()`
    - `category_ids`: `$this->category_ids ?? []`
    - `brand_ids`: `$this->brand_ids ?? []`
    - `product_ids`: `$this->product_ids ?? []`
    - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
    - `is_active`: `$this->is_active`
    - `notes`: `$this->notes`
    - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn(GdoScaleTier $tier): array => ['id' => $tier->id, 'position' => $tier->position, 'threshold' => $tier->threshold, 'rate_percent' => $tier->rate_percent, 'flat_amount' => $tier->flat_amount, 'label' => $tier->label])->values()->all())`
  - **Nested Resource `Modules\GdoTradeTerms\Http\Resources\PromotionResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `promotion_type`: `$this->promotion_type->value`
    - `treatment`: `$this->promotion_type->treatment()->value`
    - `date_basis`: `$this->date_basis->value`
    - `starts_on`: `$this->starts_on->toDateString()`
    - `ends_on`: `$this->ends_on->toDateString()`
    - `contribution_mode`: `$this->contribution_mode->value`
    - `rate_percent`: `$this->rate_percent`
    - `unit_amount`: `$this->unit_amount`
    - `fixed_amount`: `$this->fixed_amount`
    - `fixed_accrual`: `$this->fixed_accrual->value`
    - `cap_amount`: `$this->cap_amount`
    - `category_ids`: `$this->category_ids ?? []`
    - `brand_ids`: `$this->brand_ids ?? []`
    - `product_ids`: `$this->product_ids ?? []`
    - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
    - `status`: `$this->status->value`
    - `notes`: `$this->notes`
    - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['contact', 'scales.tiers', 'promotions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/gdo-trade-terms/contracts/{id}`

- **Route Name**: `gdo-trade-terms.contracts.destroy`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ContractController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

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

### `GET|HEAD /api/v1/gdo-trade-terms/contracts/{id}/progress`

- **Route Name**: `gdo-trade-terms.contracts.progress`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ContractController@progress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `as_of`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\AsOfRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new GetContractProgressQuery($id, $request->input('as_of'))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/contracts/{id}/promotions`

- **Route Name**: `gdo-trade-terms.promotions.store`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\PromotionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\SavePromotionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `promotion_type`: `[$required, Rule::in(PromotionType::values())]`
    - `date_basis`: `[$required, Rule::in(DateBasis::values())]`
    - `starts_on`: `[$required, 'date']`
    - `ends_on`: `[$required, 'date', 'after_or_equal:starts_on']`
    - `contribution_mode`: `[$required, Rule::in(ContributionMode::values())]`
    - `rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `unit_amount`: `['nullable', 'numeric', 'min:0']`
    - `fixed_amount`: `['nullable', 'numeric', 'min:0']`
    - `fixed_accrual`: `['nullable', Rule::in(FixedAccrual::values())]`
    - `cap_amount`: `['nullable', 'numeric', 'min:0']`
    - `category_ids`: `['nullable', 'array']`
    - `category_ids.*`: `['uuid']`
    - `brand_ids`: `['nullable', 'array']`
    - `brand_ids.*`: `['uuid']`
    - `product_ids`: `['nullable', 'array']`
    - `product_ids.*`: `['uuid']`
    - `delivery_point_ids`: `['nullable', 'array']`
    - `delivery_point_ids.*`: `['uuid']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\PromotionResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `promotion_type`: `$this->promotion_type->value`
  - `treatment`: `$this->promotion_type->treatment()->value`
  - `date_basis`: `$this->date_basis->value`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `contribution_mode`: `$this->contribution_mode->value`
  - `rate_percent`: `$this->rate_percent`
  - `unit_amount`: `$this->unit_amount`
  - `fixed_amount`: `$this->fixed_amount`
  - `fixed_accrual`: `$this->fixed_accrual->value`
  - `cap_amount`: `$this->cap_amount`
  - `category_ids`: `$this->category_ids ?? []`
  - `brand_ids`: `$this->brand_ids ?? []`
  - `product_ids`: `$this->product_ids ?? []`
  - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/gdo-trade-terms/contracts/{id}/promotions/{promotionId}`

- **Route Name**: `gdo-trade-terms.promotions.update`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\PromotionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`, `promotionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\SavePromotionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `promotion_type`: `[$required, Rule::in(PromotionType::values())]`
    - `date_basis`: `[$required, Rule::in(DateBasis::values())]`
    - `starts_on`: `[$required, 'date']`
    - `ends_on`: `[$required, 'date', 'after_or_equal:starts_on']`
    - `contribution_mode`: `[$required, Rule::in(ContributionMode::values())]`
    - `rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `unit_amount`: `['nullable', 'numeric', 'min:0']`
    - `fixed_amount`: `['nullable', 'numeric', 'min:0']`
    - `fixed_accrual`: `['nullable', Rule::in(FixedAccrual::values())]`
    - `cap_amount`: `['nullable', 'numeric', 'min:0']`
    - `category_ids`: `['nullable', 'array']`
    - `category_ids.*`: `['uuid']`
    - `brand_ids`: `['nullable', 'array']`
    - `brand_ids.*`: `['uuid']`
    - `product_ids`: `['nullable', 'array']`
    - `product_ids.*`: `['uuid']`
    - `delivery_point_ids`: `['nullable', 'array']`
    - `delivery_point_ids.*`: `['uuid']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\PromotionResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `promotion_type`: `$this->promotion_type->value`
  - `treatment`: `$this->promotion_type->treatment()->value`
  - `date_basis`: `$this->date_basis->value`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `contribution_mode`: `$this->contribution_mode->value`
  - `rate_percent`: `$this->rate_percent`
  - `unit_amount`: `$this->unit_amount`
  - `fixed_amount`: `$this->fixed_amount`
  - `fixed_accrual`: `$this->fixed_accrual->value`
  - `cap_amount`: `$this->cap_amount`
  - `category_ids`: `$this->category_ids ?? []`
  - `brand_ids`: `$this->brand_ids ?? []`
  - `product_ids`: `$this->product_ids ?? []`
  - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/gdo-trade-terms/contracts/{id}/promotions/{promotionId}`

- **Route Name**: `gdo-trade-terms.promotions.destroy`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\PromotionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`, `promotionId`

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

### `POST /api/v1/gdo-trade-terms/contracts/{id}/promotions/{promotionId}/transition`

- **Route Name**: `gdo-trade-terms.promotions.transition`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\PromotionController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`, `promotionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', 'string', Rule::in(['activate', 'resume', 'suspend', 'close', 'cancel', 'end'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\PromotionResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `promotion_type`: `$this->promotion_type->value`
  - `treatment`: `$this->promotion_type->treatment()->value`
  - `date_basis`: `$this->date_basis->value`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `contribution_mode`: `$this->contribution_mode->value`
  - `rate_percent`: `$this->rate_percent`
  - `unit_amount`: `$this->unit_amount`
  - `fixed_amount`: `$this->fixed_amount`
  - `fixed_accrual`: `$this->fixed_accrual->value`
  - `cap_amount`: `$this->cap_amount`
  - `category_ids`: `$this->category_ids ?? []`
  - `brand_ids`: `$this->brand_ids ?? []`
  - `product_ids`: `$this->product_ids ?? []`
  - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/contracts/{id}/scales`

- **Route Name**: `gdo-trade-terms.scales.store`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ScaleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\SaveScaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `tier_mode`: `[$required, Rule::in(TierMode::values())]`
    - `basis`: `[$required, Rule::in(RebateBasis::values())]`
    - `volume_mode`: `[$required, Rule::in(VolumeMode::values())]`
    - `baseline_source`: `['nullable', Rule::in(BaselineSource::values())]`
    - `baseline_value`: `['nullable', 'numeric', 'min:0']`
    - `starts_on`: `['nullable', 'date']`
    - `ends_on`: `['nullable', 'date', 'after_or_equal:starts_on']`
    - `category_ids`: `['nullable', 'array']`
    - `category_ids.*`: `['uuid']`
    - `brand_ids`: `['nullable', 'array']`
    - `brand_ids.*`: `['uuid']`
    - `product_ids`: `['nullable', 'array']`
    - `product_ids.*`: `['uuid']`
    - `delivery_point_ids`: `['nullable', 'array']`
    - `delivery_point_ids.*`: `['uuid']`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `tiers`: `['sometimes', 'array', 'max:30']`
    - `tiers.*.threshold`: `['required', 'numeric', 'min:0']`
    - `tiers.*.rate_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `tiers.*.flat_amount`: `['nullable', 'numeric', 'min:0']`
    - `tiers.*.label`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\ScaleResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `tier_mode`: `$this->tier_mode->value`
  - `basis`: `$this->basis->value`
  - `volume_mode`: `$this->volume_mode->value`
  - `baseline_source`: `$this->baseline_source->value`
  - `baseline_value`: `$this->baseline_value`
  - `starts_on`: `$this->starts_on?->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `category_ids`: `$this->category_ids ?? []`
  - `brand_ids`: `$this->brand_ids ?? []`
  - `product_ids`: `$this->product_ids ?? []`
  - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn(GdoScaleTier $tier): array => ['id' => $tier->id, 'position' => $tier->position, 'threshold' => $tier->threshold, 'rate_percent' => $tier->rate_percent, 'flat_amount' => $tier->flat_amount, 'label' => $tier->label])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'tiers'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/gdo-trade-terms/contracts/{id}/scales/{scaleId}`

- **Route Name**: `gdo-trade-terms.scales.update`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ScaleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`, `scaleId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\SaveScaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `tier_mode`: `[$required, Rule::in(TierMode::values())]`
    - `basis`: `[$required, Rule::in(RebateBasis::values())]`
    - `volume_mode`: `[$required, Rule::in(VolumeMode::values())]`
    - `baseline_source`: `['nullable', Rule::in(BaselineSource::values())]`
    - `baseline_value`: `['nullable', 'numeric', 'min:0']`
    - `starts_on`: `['nullable', 'date']`
    - `ends_on`: `['nullable', 'date', 'after_or_equal:starts_on']`
    - `category_ids`: `['nullable', 'array']`
    - `category_ids.*`: `['uuid']`
    - `brand_ids`: `['nullable', 'array']`
    - `brand_ids.*`: `['uuid']`
    - `product_ids`: `['nullable', 'array']`
    - `product_ids.*`: `['uuid']`
    - `delivery_point_ids`: `['nullable', 'array']`
    - `delivery_point_ids.*`: `['uuid']`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `tiers`: `['sometimes', 'array', 'max:30']`
    - `tiers.*.threshold`: `['required', 'numeric', 'min:0']`
    - `tiers.*.rate_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `tiers.*.flat_amount`: `['nullable', 'numeric', 'min:0']`
    - `tiers.*.label`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\ScaleResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `tier_mode`: `$this->tier_mode->value`
  - `basis`: `$this->basis->value`
  - `volume_mode`: `$this->volume_mode->value`
  - `baseline_source`: `$this->baseline_source->value`
  - `baseline_value`: `$this->baseline_value`
  - `starts_on`: `$this->starts_on?->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `category_ids`: `$this->category_ids ?? []`
  - `brand_ids`: `$this->brand_ids ?? []`
  - `product_ids`: `$this->product_ids ?? []`
  - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn(GdoScaleTier $tier): array => ['id' => $tier->id, 'position' => $tier->position, 'threshold' => $tier->threshold, 'rate_percent' => $tier->rate_percent, 'flat_amount' => $tier->flat_amount, 'label' => $tier->label])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'tiers'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/gdo-trade-terms/contracts/{id}/scales/{scaleId}`

- **Route Name**: `gdo-trade-terms.scales.destroy`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ScaleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`, `scaleId`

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

### `POST /api/v1/gdo-trade-terms/contracts/{id}/sell-out-reports`

- **Route Name**: `gdo-trade-terms.sell-out.import`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\SellOutController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\ImportSellOutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source`: `['nullable', Rule::in(['manual', 'import'])]`
    - `rows`: `['required', 'array', 'min:1', 'max:2000']`
    - `rows.*.delivery_point_id`: `['nullable', 'uuid']`
    - `rows.*.product_id`: `['required', 'uuid']`
    - `rows.*.period_start`: `['required', 'date']`
    - `rows.*.period_end`: `['required', 'date', 'after_or_equal:rows.*.period_start']`
    - `rows.*.quantity`: `['required', 'numeric']`
    - `rows.*.amount`: `['required', 'numeric']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, $this->message('imported'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/contracts/{id}/transition`

- **Route Name**: `gdo-trade-terms.contracts.transition`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ContractController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', 'string', Rule::in(['activate', 'resume', 'suspend', 'close', 'cancel', 'end'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$contact === null ? null : ['id' => $contact->id, 'name' => $contact->company_name ?: trim(($contact->first_name ?? '') . ' ' . ($contact->last_name ?? '')), 'country' => $contact->country]`
  - `include_child_contacts`: `$this->include_child_contacts`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status->value`
  - `discount_1_percent`: `$this->discount_1_percent`
  - `discount_2_percent`: `$this->discount_2_percent`
  - `discount_3_percent`: `$this->discount_3_percent`
  - `cedi_discount_percent`: `$this->cedi_discount_percent`
  - `pallet_discount_amount`: `$this->pallet_discount_amount`
  - `effective_on_invoice_discount_percent`: `$this->effectiveOnInvoiceDiscountPercent()`
  - `tolerance_percent`: `$this->tolerance_percent`
  - `expense_account_id`: `$this->expense_account_id`
  - `provision_account_id`: `$this->provision_account_id`
  - `payable_account_id`: `$this->payable_account_id`
  - `vat_account_id`: `$this->vat_account_id`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `scales`: `ScaleResource::collection($this->whenLoaded('scales'))`
  - `promotions`: `PromotionResource::collection($this->whenLoaded('promotions'))`
  - **Nested Resource `Modules\GdoTradeTerms\Http\Resources\ScaleResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `tier_mode`: `$this->tier_mode->value`
    - `basis`: `$this->basis->value`
    - `volume_mode`: `$this->volume_mode->value`
    - `baseline_source`: `$this->baseline_source->value`
    - `baseline_value`: `$this->baseline_value`
    - `starts_on`: `$this->starts_on?->toDateString()`
    - `ends_on`: `$this->ends_on?->toDateString()`
    - `category_ids`: `$this->category_ids ?? []`
    - `brand_ids`: `$this->brand_ids ?? []`
    - `product_ids`: `$this->product_ids ?? []`
    - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
    - `is_active`: `$this->is_active`
    - `notes`: `$this->notes`
    - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn(GdoScaleTier $tier): array => ['id' => $tier->id, 'position' => $tier->position, 'threshold' => $tier->threshold, 'rate_percent' => $tier->rate_percent, 'flat_amount' => $tier->flat_amount, 'label' => $tier->label])->values()->all())`
  - **Nested Resource `Modules\GdoTradeTerms\Http\Resources\PromotionResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `promotion_type`: `$this->promotion_type->value`
    - `treatment`: `$this->promotion_type->treatment()->value`
    - `date_basis`: `$this->date_basis->value`
    - `starts_on`: `$this->starts_on->toDateString()`
    - `ends_on`: `$this->ends_on->toDateString()`
    - `contribution_mode`: `$this->contribution_mode->value`
    - `rate_percent`: `$this->rate_percent`
    - `unit_amount`: `$this->unit_amount`
    - `fixed_amount`: `$this->fixed_amount`
    - `fixed_accrual`: `$this->fixed_accrual->value`
    - `cap_amount`: `$this->cap_amount`
    - `category_ids`: `$this->category_ids ?? []`
    - `brand_ids`: `$this->brand_ids ?? []`
    - `product_ids`: `$this->product_ids ?? []`
    - `delivery_point_ids`: `$this->delivery_point_ids ?? []`
    - `status`: `$this->status->value`
    - `notes`: `$this->notes`
    - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['contact', 'scales.tiers', 'promotions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/dashboard`

- **Route Name**: `gdo-trade-terms.dashboard`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ReportController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `as_of`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\AsOfRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetDashboardQuery($this->tenantId(), $request->input('as_of'))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/delivery-points`

- **Route Name**: `gdo-trade-terms.delivery-points.index`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\DeliveryPointController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contact_id`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', 'max:20']`
    - `contact_id`: `['nullable', 'uuid']`
    - `contract_id`: `['nullable', 'uuid']`
    - `delivery_point_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`
    - `q`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/delivery-points`

- **Route Name**: `gdo-trade-terms.delivery-points.store`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\DeliveryPointController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\SaveDeliveryPointRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[$required, 'uuid']`
    - `code`: `[$required, 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `point_type`: `['nullable', Rule::in(DeliveryPointType::values())]`
    - `city`: `['nullable', 'string', 'max:120']`
    - `postal_code`: `['nullable', 'string', 'max:20']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\DeliveryPointResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `point_type`: `$this->point_type->value`
  - `city`: `$this->city`
  - `postal_code`: `$this->postal_code`
  - `country`: `$this->country`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/gdo-trade-terms/delivery-points/{id}`

- **Route Name**: `gdo-trade-terms.delivery-points.update`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\DeliveryPointController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\SaveDeliveryPointRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[$required, 'uuid']`
    - `code`: `[$required, 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `point_type`: `['nullable', Rule::in(DeliveryPointType::values())]`
    - `city`: `['nullable', 'string', 'max:120']`
    - `postal_code`: `['nullable', 'string', 'max:20']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\DeliveryPointResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `point_type`: `$this->point_type->value`
  - `city`: `$this->city`
  - `postal_code`: `$this->postal_code`
  - `country`: `$this->country`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/gdo-trade-terms/delivery-points/{id}`

- **Route Name**: `gdo-trade-terms.delivery-points.destroy`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\DeliveryPointController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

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

### `POST /api/v1/gdo-trade-terms/invoice-delivery-points`

- **Route Name**: `gdo-trade-terms.invoice-delivery-points`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\DeliveryPointController@assignInvoices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\AssignInvoicesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assignments`: `['required', 'array', 'min:1', 'max:500']`
    - `assignments.*.invoice_id`: `['required', 'uuid']`
    - `assignments.*.delivery_point_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['assigned' => $count], $this->message('saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/lookups`

- **Route Name**: `gdo-trade-terms.lookups`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\LookupController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($lookups->reference($this->tenantId()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/net-net-margin`

- **Route Name**: `gdo-trade-terms.net-net-margin`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ReportController@margin`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\MarginRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `contract_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `group_by`: `['nullable', Rule::in(['product', 'contract'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetNetNetMarginQuery(tenantId: $this->tenantId(), from: (string) $request->validated('from'), to: (string) $request->validated('to'), contractId: $request->validated('contract_id'), contactId: $request->validated('contact_id'), groupBy: (string) ($request->validated('group_by') ?? 'product'))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/products`

- **Route Name**: `gdo-trade-terms.products`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\LookupController@products`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `q` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($lookups->products($this->tenantId(), (string) $request->query('q', '')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/promotions`

- **Route Name**: `gdo-trade-terms.promotions.index`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\PromotionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `contract_id`
  - `status`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', 'max:20']`
    - `contact_id`: `['nullable', 'uuid']`
    - `contract_id`: `['nullable', 'uuid']`
    - `delivery_point_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`
    - `q`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contract:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/scale-simulations`

- **Route Name**: `gdo-trade-terms.scales.simulate`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\ScaleController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\SimulateScaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tier_mode`: `['required', Rule::in(TierMode::values())]`
    - `volume_mode`: `['nullable', Rule::in(VolumeMode::values())]`
    - `baseline_value`: `['nullable', 'numeric', 'min:0']`
    - `tiers`: `['required', 'array', 'min:1', 'max:30']`
    - `tiers.*.threshold`: `['required', 'numeric', 'min:0']`
    - `tiers.*.rate_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `tiers.*.flat_amount`: `['nullable', 'numeric', 'min:0']`
    - `volumes`: `['required', 'array', 'min:1', 'max:50']`
    - `volumes.*`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new SimulateScaleQuery(tierMode: (string) $data['tier_mode'], volumeMode: (string) ($data['volume_mode'] ?? 'total'), baseline: (string) ($data['baseline_value'] ?? '0'), tiers: array_map(static fn(array $tier): array => ['threshold' => (string) $tier['threshold'], 'rate_percent' => (string) $tier['rate_percent'], 'flat_amount' => isset($tier['flat_amount']) ? (string) $tier['flat_amount'] : null], $data['tiers']), volumes: array_map(static fn(mixed $volume): string => (string) $volume, $data['volumes']))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/sell-out-reports`

- **Route Name**: `gdo-trade-terms.sell-out.index`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\SellOutController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contract_id`
  - `delivery_point_id`
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', 'max:20']`
    - `contact_id`: `['nullable', 'uuid']`
    - `contract_id`: `['nullable', 'uuid']`
    - `delivery_point_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`
    - `q`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/settlements`

- **Route Name**: `gdo-trade-terms.settlements.index`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\SettlementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `contract_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', 'max:20']`
    - `contact_id`: `['nullable', 'uuid']`
    - `contract_id`: `['nullable', 'uuid']`
    - `delivery_point_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`
    - `q`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/settlements`

- **Route Name**: `gdo-trade-terms.settlements.store`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\SettlementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\ProposeSettlementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contract_id`: `['required', 'uuid']`
    - `kind`: `['required', Rule::in(SettlementKind::values())]`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name, 'currency' => $this->contract->currency, 'jurisdiction' => $this->contract->jurisdiction->value, 'tolerance_percent' => $this->contract->tolerance_percent])`
  - `code`: `$this->code`
  - `kind`: `$this->kind->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `tax_treatment`: `$this->tax_treatment->value`
  - `currency`: `$this->currency`
  - `accrued_total`: `$this->accrued_total`
  - `earned_total`: `$this->earned_total`
  - `variance_total`: `$this->variance_total`
  - `credit_note_amount`: `$this->credit_note_amount`
  - `promo_amount`: `$this->promo_amount`
  - `tax_rate`: `$this->tax_rate`
  - `credit_note_id`: `$this->credit_note_id`
  - `claim_invoice_number`: `$this->claim_invoice_number`
  - `claim_invoice_date`: `$this->claim_invoice_date?->toDateString()`
  - `claim_net`: `$this->claim_net`
  - `claim_tax`: `$this->claim_tax`
  - `claim_variance`: `$this->claim_variance`
  - `dispute_reason`: `$this->dispute_reason`
  - `release_journal_entry_id`: `$this->release_journal_entry_id`
  - `set_off_journal_entry_id`: `$this->set_off_journal_entry_id`
  - `settled_on`: `$this->settled_on?->toDateString()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(GdoSettlementLine $line): array => ['id' => $line->id, 'source_type' => $line->source_type->value, 'source_id' => $line->source_id, 'source_label' => $line->source_label, 'treatment' => $line->treatment->value, 'base_value' => $line->base_value, 'accrued_amount' => $line->accrued_amount, 'earned_amount' => $line->earned_amount, 'variance_amount' => $line->variance_amount, 'cumulative_earned' => $line->cumulative_earned, 'status' => $line->status->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contract'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/gdo-trade-terms/settlements/{id}`

- **Route Name**: `gdo-trade-terms.settlements.show`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\SettlementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name, 'currency' => $this->contract->currency, 'jurisdiction' => $this->contract->jurisdiction->value, 'tolerance_percent' => $this->contract->tolerance_percent])`
  - `code`: `$this->code`
  - `kind`: `$this->kind->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `tax_treatment`: `$this->tax_treatment->value`
  - `currency`: `$this->currency`
  - `accrued_total`: `$this->accrued_total`
  - `earned_total`: `$this->earned_total`
  - `variance_total`: `$this->variance_total`
  - `credit_note_amount`: `$this->credit_note_amount`
  - `promo_amount`: `$this->promo_amount`
  - `tax_rate`: `$this->tax_rate`
  - `credit_note_id`: `$this->credit_note_id`
  - `claim_invoice_number`: `$this->claim_invoice_number`
  - `claim_invoice_date`: `$this->claim_invoice_date?->toDateString()`
  - `claim_net`: `$this->claim_net`
  - `claim_tax`: `$this->claim_tax`
  - `claim_variance`: `$this->claim_variance`
  - `dispute_reason`: `$this->dispute_reason`
  - `release_journal_entry_id`: `$this->release_journal_entry_id`
  - `set_off_journal_entry_id`: `$this->set_off_journal_entry_id`
  - `settled_on`: `$this->settled_on?->toDateString()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(GdoSettlementLine $line): array => ['id' => $line->id, 'source_type' => $line->source_type->value, 'source_id' => $line->source_id, 'source_label' => $line->source_label, 'treatment' => $line->treatment->value, 'base_value' => $line->base_value, 'accrued_amount' => $line->accrued_amount, 'earned_amount' => $line->earned_amount, 'variance_amount' => $line->variance_amount, 'cumulative_earned' => $line->cumulative_earned, 'status' => $line->status->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/settlements/{id}/cancel`

- **Route Name**: `gdo-trade-terms.settlements.cancel`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\SettlementController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name, 'currency' => $this->contract->currency, 'jurisdiction' => $this->contract->jurisdiction->value, 'tolerance_percent' => $this->contract->tolerance_percent])`
  - `code`: `$this->code`
  - `kind`: `$this->kind->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `tax_treatment`: `$this->tax_treatment->value`
  - `currency`: `$this->currency`
  - `accrued_total`: `$this->accrued_total`
  - `earned_total`: `$this->earned_total`
  - `variance_total`: `$this->variance_total`
  - `credit_note_amount`: `$this->credit_note_amount`
  - `promo_amount`: `$this->promo_amount`
  - `tax_rate`: `$this->tax_rate`
  - `credit_note_id`: `$this->credit_note_id`
  - `claim_invoice_number`: `$this->claim_invoice_number`
  - `claim_invoice_date`: `$this->claim_invoice_date?->toDateString()`
  - `claim_net`: `$this->claim_net`
  - `claim_tax`: `$this->claim_tax`
  - `claim_variance`: `$this->claim_variance`
  - `dispute_reason`: `$this->dispute_reason`
  - `release_journal_entry_id`: `$this->release_journal_entry_id`
  - `set_off_journal_entry_id`: `$this->set_off_journal_entry_id`
  - `settled_on`: `$this->settled_on?->toDateString()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(GdoSettlementLine $line): array => ['id' => $line->id, 'source_type' => $line->source_type->value, 'source_id' => $line->source_id, 'source_label' => $line->source_label, 'treatment' => $line->treatment->value, 'base_value' => $line->base_value, 'accrued_amount' => $line->accrued_amount, 'earned_amount' => $line->earned_amount, 'variance_amount' => $line->variance_amount, 'cumulative_earned' => $line->cumulative_earned, 'status' => $line->status->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contract'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/settlements/{id}/credit-note`

- **Route Name**: `gdo-trade-terms.settlements.credit-note`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\SettlementController@creditNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\SettleCreditNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `settled_on`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name, 'currency' => $this->contract->currency, 'jurisdiction' => $this->contract->jurisdiction->value, 'tolerance_percent' => $this->contract->tolerance_percent])`
  - `code`: `$this->code`
  - `kind`: `$this->kind->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `tax_treatment`: `$this->tax_treatment->value`
  - `currency`: `$this->currency`
  - `accrued_total`: `$this->accrued_total`
  - `earned_total`: `$this->earned_total`
  - `variance_total`: `$this->variance_total`
  - `credit_note_amount`: `$this->credit_note_amount`
  - `promo_amount`: `$this->promo_amount`
  - `tax_rate`: `$this->tax_rate`
  - `credit_note_id`: `$this->credit_note_id`
  - `claim_invoice_number`: `$this->claim_invoice_number`
  - `claim_invoice_date`: `$this->claim_invoice_date?->toDateString()`
  - `claim_net`: `$this->claim_net`
  - `claim_tax`: `$this->claim_tax`
  - `claim_variance`: `$this->claim_variance`
  - `dispute_reason`: `$this->dispute_reason`
  - `release_journal_entry_id`: `$this->release_journal_entry_id`
  - `set_off_journal_entry_id`: `$this->set_off_journal_entry_id`
  - `settled_on`: `$this->settled_on?->toDateString()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(GdoSettlementLine $line): array => ['id' => $line->id, 'source_type' => $line->source_type->value, 'source_id' => $line->source_id, 'source_label' => $line->source_label, 'treatment' => $line->treatment->value, 'base_value' => $line->base_value, 'accrued_amount' => $line->accrued_amount, 'earned_amount' => $line->earned_amount, 'variance_amount' => $line->variance_amount, 'cumulative_earned' => $line->cumulative_earned, 'status' => $line->status->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contract'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/settlements/{id}/promo-invoice`

- **Route Name**: `gdo-trade-terms.settlements.promo-invoice`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\SettlementController@promoInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\PromoInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_number`: `['required', 'string', 'max:60']`
    - `invoice_date`: `['required', 'date']`
    - `net`: `['required', 'numeric', 'min:0']`
    - `tax`: `['nullable', 'numeric', 'min:0']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name, 'currency' => $this->contract->currency, 'jurisdiction' => $this->contract->jurisdiction->value, 'tolerance_percent' => $this->contract->tolerance_percent])`
  - `code`: `$this->code`
  - `kind`: `$this->kind->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `tax_treatment`: `$this->tax_treatment->value`
  - `currency`: `$this->currency`
  - `accrued_total`: `$this->accrued_total`
  - `earned_total`: `$this->earned_total`
  - `variance_total`: `$this->variance_total`
  - `credit_note_amount`: `$this->credit_note_amount`
  - `promo_amount`: `$this->promo_amount`
  - `tax_rate`: `$this->tax_rate`
  - `credit_note_id`: `$this->credit_note_id`
  - `claim_invoice_number`: `$this->claim_invoice_number`
  - `claim_invoice_date`: `$this->claim_invoice_date?->toDateString()`
  - `claim_net`: `$this->claim_net`
  - `claim_tax`: `$this->claim_tax`
  - `claim_variance`: `$this->claim_variance`
  - `dispute_reason`: `$this->dispute_reason`
  - `release_journal_entry_id`: `$this->release_journal_entry_id`
  - `set_off_journal_entry_id`: `$this->set_off_journal_entry_id`
  - `settled_on`: `$this->settled_on?->toDateString()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(GdoSettlementLine $line): array => ['id' => $line->id, 'source_type' => $line->source_type->value, 'source_id' => $line->source_id, 'source_label' => $line->source_label, 'treatment' => $line->treatment->value, 'base_value' => $line->base_value, 'accrued_amount' => $line->accrued_amount, 'earned_amount' => $line->earned_amount, 'variance_amount' => $line->variance_amount, 'cumulative_earned' => $line->cumulative_earned, 'status' => $line->status->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contract'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/gdo-trade-terms/settlements/{id}/resolve-dispute`

- **Route Name**: `gdo-trade-terms.settlements.resolve-dispute`
- **Action**: `Modules\GdoTradeTerms\Http\Controllers\SettlementController@resolveDispute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:gdo_trade_terms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GdoTradeTerms\Http\Requests\ResolveDisputeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolution`: `['required', Rule::in(['accept_claim', 'reject'])]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GdoTradeTerms\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract`: `$this->whenLoaded('contract', fn(): array => ['id' => $this->contract->id, 'code' => $this->contract->code, 'name' => $this->contract->name, 'currency' => $this->contract->currency, 'jurisdiction' => $this->contract->jurisdiction->value, 'tolerance_percent' => $this->contract->tolerance_percent])`
  - `code`: `$this->code`
  - `kind`: `$this->kind->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `tax_treatment`: `$this->tax_treatment->value`
  - `currency`: `$this->currency`
  - `accrued_total`: `$this->accrued_total`
  - `earned_total`: `$this->earned_total`
  - `variance_total`: `$this->variance_total`
  - `credit_note_amount`: `$this->credit_note_amount`
  - `promo_amount`: `$this->promo_amount`
  - `tax_rate`: `$this->tax_rate`
  - `credit_note_id`: `$this->credit_note_id`
  - `claim_invoice_number`: `$this->claim_invoice_number`
  - `claim_invoice_date`: `$this->claim_invoice_date?->toDateString()`
  - `claim_net`: `$this->claim_net`
  - `claim_tax`: `$this->claim_tax`
  - `claim_variance`: `$this->claim_variance`
  - `dispute_reason`: `$this->dispute_reason`
  - `release_journal_entry_id`: `$this->release_journal_entry_id`
  - `set_off_journal_entry_id`: `$this->set_off_journal_entry_id`
  - `settled_on`: `$this->settled_on?->toDateString()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(GdoSettlementLine $line): array => ['id' => $line->id, 'source_type' => $line->source_type->value, 'source_id' => $line->source_id, 'source_label' => $line->source_label, 'treatment' => $line->treatment->value, 'base_value' => $line->base_value, 'accrued_amount' => $line->accrued_amount, 'earned_amount' => $line->earned_amount, 'variance_amount' => $line->variance_amount, 'cumulative_earned' => $line->cumulative_earned, 'status' => $line->status->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contract'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

