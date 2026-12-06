# Modulo: FX HEDGING TREASURY

Totale endpoint: **52**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/fx-hedging/account-mappings` | `fx-hedging.account-mappings.index` | `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@mappings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/fx-hedging/account-mappings` | `fx-hedging.account-mappings.save` | `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@saveMappings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `DELETE` | `/api/v1/fx-hedging/allocations/{id}` | `fx-hedging.allocations.cancel` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@cancelAllocation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/cash-pools` | `fx-hedging.cash-pools.index` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/cash-pools` | `fx-hedging.cash-pools.store` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/cash-pools/{id}` | `fx-hedging.cash-pools.show` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/fx-hedging/cash-pools/{id}` | `fx-hedging.cash-pools.update` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/cash-pools/{id}/activate` | `fx-hedging.cash-pools.activate` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/cash-pools/{id}/close` | `fx-hedging.cash-pools.close` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/cash-pools/{id}/liquidations` | `fx-hedging.cash-pools.liquidations` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@liquidations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/cash-pools/{id}/liquidations` | `fx-hedging.cash-pools.liquidate` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@liquidate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/cash-pools/{id}/participants` | `fx-hedging.cash-pools.participants.store` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@addParticipant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/fx-hedging/cash-pools/{id}/participants/{participantId}` | `fx-hedging.cash-pools.participants.update` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@updateParticipant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `DELETE` | `/api/v1/fx-hedging/cash-pools/{id}/participants/{participantId}` | `fx-hedging.cash-pools.participants.destroy` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@removeParticipant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/cash-pools/{id}/scalar-statement` | `fx-hedging.cash-pools.scalar-statement` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@scalarStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/cash-pools/{id}/suspend` | `fx-hedging.cash-pools.suspend` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/cash-pools/{id}/sweeps` | `fx-hedging.cash-pools.sweeps` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@sweeps` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/cash-pools/{id}/sweeps` | `fx-hedging.cash-pools.sweep` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@sweep` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/cash-pools/{id}/tree` | `fx-hedging.cash-pools.tree` | `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@tree` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/compliance/findings` | `fx-hedging.compliance.findings` | `Modules\FxHedgingTreasury\Http\Controllers\ComplianceController@findings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/compliance/report` | `fx-hedging.compliance.report` | `Modules\FxHedgingTreasury\Http\Controllers\ComplianceController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/contracts` | `fx-hedging.contracts.index` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/contracts` | `fx-hedging.contracts.store` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/contracts/{id}` | `fx-hedging.contracts.show` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/fx-hedging/contracts/{id}` | `fx-hedging.contracts.update` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/contracts/{id}/accounting-entries` | `fx-hedging.contracts.entries` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@entries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/contracts/{id}/accounting-entries/{entryId}/post` | `fx-hedging.contracts.entries.post` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@postEntry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/contracts/{id}/activate` | `fx-hedging.contracts.activate` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/contracts/{id}/allocations` | `fx-hedging.contracts.allocations` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@allocations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/contracts/{id}/allocations` | `fx-hedging.contracts.allocate` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@allocate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/contracts/{id}/cancel` | `fx-hedging.contracts.cancel` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/contracts/{id}/expire` | `fx-hedging.contracts.expire` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@expire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/contracts/{id}/mtm` | `fx-hedging.contracts.mtm` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@mtm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/contracts/{id}/settle` | `fx-hedging.contracts.settle` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/contracts/{id}/valuations` | `fx-hedging.contracts.valuations` | `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@valuations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/exposure` | `fx-hedging.exposure` | `Modules\FxHedgingTreasury\Http\Controllers\FxExposureController@exposure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/market-rates` | `fx-hedging.market-rates.index` | `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/market-rates` | `fx-hedging.market-rates.store` | `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/market-rates/import` | `fx-hedging.market-rates.import` | `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `DELETE` | `/api/v1/fx-hedging/market-rates/{id}` | `fx-hedging.market-rates.destroy` | `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/options` | `fx-hedging.options` | `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@options` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/safe-harbour-rates` | `fx-hedging.safe-harbour-rates.index` | `Modules\FxHedgingTreasury\Http\Controllers\ComplianceController@rates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/safe-harbour-rates` | `fx-hedging.safe-harbour-rates.store` | `Modules\FxHedgingTreasury\Http\Controllers\ComplianceController@storeRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/securities/holdings` | `fx-hedging.securities.index` | `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/securities/holdings` | `fx-hedging.securities.store` | `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/securities/holdings/{id}` | `fx-hedging.securities.show` | `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/fx-hedging/securities/holdings/{id}` | `fx-hedging.securities.update` | `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/securities/holdings/{id}/transactions` | `fx-hedging.securities.transactions` | `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@transactions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/securities/holdings/{id}/transactions` | `fx-hedging.securities.record` | `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@record` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/securities/overview` | `fx-hedging.securities.overview` | `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/fx-hedging/securities/revalue` | `fx-hedging.securities.revalue` | `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@revalue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/fx-hedging/sensitivity` | `fx-hedging.sensitivity` | `Modules\FxHedgingTreasury\Http\Controllers\FxExposureController@sensitivity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/fx-hedging/account-mappings`

- **Route Name**: `fx-hedging.account-mappings.index`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@mappings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->overview(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fx-hedging/account-mappings`

- **Route Name**: `fx-hedging.account-mappings.save`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@saveMappings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SaveAccountMappingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mappings`: `['required', 'array', 'min:1', 'max:30']`
    - `mappings.*.role`: `['required', Rule::enum(HedgingAccountRole::class)]`
    - `mappings.*.account_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->overview(), $this->message('mappings_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fx-hedging/allocations/{id}`

- **Route Name**: `fx-hedging.allocations.cancel`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@cancelAllocation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\AllocationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `item_type`: `$this->item_type->value`
  - `item_id`: `$this->item_id`
  - `item_reference`: `$this->item_reference`
  - `item_currency`: `$this->item_currency`
  - `item_due_date`: `$this->item_due_date?->toDateString()`
  - `allocated_amount`: `$this->allocated_amount`
  - `allocated_notional`: `$this->allocated_notional`
  - `locked_rate`: `$this->locked_rate`
  - `status`: `$this->status->value`
  - `settled_amount`: `$this->settled_amount`
  - `settlement_date`: `$this->settlement_date?->toDateString()`
  - `settlement_spot_rate`: `$this->settlement_spot_rate === null ? null : (string) $this->settlement_spot_rate`
  - `hedged_value_reporting`: `$this->hedged_value_reporting === null ? null : (string) $this->hedged_value_reporting`
  - `unhedged_value_reporting`: `$this->unhedged_value_reporting === null ? null : (string) $this->unhedged_value_reporting`
  - `realized_result`: `$this->realized_result === null ? null : (string) $this->realized_result`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/cash-pools`

- **Route Name**: `fx-hedging.cash-pools.index`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `POST /api/v1/fx-hedging/cash-pools`

- **Route Name**: `fx-hedging.cash-pools.store`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SaveCashPoolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pool_code`: `['nullable', 'string', 'max:40']`
    - `pool_name`: `[$required, 'string', 'max:160']`
    - `group_holding_company_id`: `[$required, 'uuid']`
    - `currency`: `[$required, 'string', 'size:3', 'alpha']`
    - `header_master_account_id`: `[$required, 'uuid']`
    - `pooling_type`: `[$required, Rule::enum(PoolingType::class)]`
    - `target_balance_amount`: `['nullable', 'numeric', 'min:0', 'required_if:pooling_type,target_balancing']`
    - `day_count_convention`: `['nullable', Rule::enum(DayCountConvention::class)]`
    - `quarter_liquidation_schedule`: `['nullable', 'array']`
    - `safe_harbour_enforcement`: `['nullable', Rule::enum(SafeHarbourEnforcement::class)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\CashPoolResource`
  - `id`: `$this->id`
  - `group_holding_company_id`: `$this->group_holding_company_id`
  - `pool_code`: `$this->pool_code`
  - `pool_name`: `$this->pool_name`
  - `currency`: `$this->currency`
  - `header_master_account_id`: `$this->header_master_account_id`
  - `pooling_type`: `$this->pooling_type->value`
  - `target_balance_amount`: `$this->target_balance_amount`
  - `intercompany_lending_rate_rule`: `$this->intercompany_lending_rate_rule`
  - `intercompany_borrowing_rate_rule`: `$this->intercompany_borrowing_rate_rule`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `quarter_liquidation_schedule`: `$this->quarter_liquidation_schedule`
  - `safe_harbour_enforcement`: `$this->safe_harbour_enforcement->value`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lending_rate`: `RateRuleCalculator::effective($this->intercompany_lending_rate_rule)`
  - `borrowing_rate`: `RateRuleCalculator::effective($this->intercompany_borrowing_rate_rule)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/cash-pools/{id}`

- **Route Name**: `fx-hedging.cash-pools.show`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\CashPoolParticipantResource`
  - `id`: `$this->id`
  - `pool_id`: `$this->pool_id`
  - `subsidiary_company_id`: `$this->subsidiary_company_id`
  - `subsidiary_bank_account_id`: `$this->subsidiary_bank_account_id`
  - `intercompany_current_account_id`: `$this->intercompany_current_account_id`
  - `jurisdiction`: `$this->jurisdiction`
  - `target_floor`: `$this->target_floor === null ? null : (string) $this->target_floor`
  - `target_ceiling`: `$this->target_ceiling === null ? null : (string) $this->target_ceiling`
  - `is_active`: `$this->is_active`
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\CashPoolResource`
  - `id`: `$this->id`
  - `group_holding_company_id`: `$this->group_holding_company_id`
  - `pool_code`: `$this->pool_code`
  - `pool_name`: `$this->pool_name`
  - `currency`: `$this->currency`
  - `header_master_account_id`: `$this->header_master_account_id`
  - `pooling_type`: `$this->pooling_type->value`
  - `target_balance_amount`: `$this->target_balance_amount`
  - `intercompany_lending_rate_rule`: `$this->intercompany_lending_rate_rule`
  - `intercompany_borrowing_rate_rule`: `$this->intercompany_borrowing_rate_rule`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `quarter_liquidation_schedule`: `$this->quarter_liquidation_schedule`
  - `safe_harbour_enforcement`: `$this->safe_harbour_enforcement->value`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lending_rate`: `RateRuleCalculator::effective($this->intercompany_lending_rate_rule)`
  - `borrowing_rate`: `RateRuleCalculator::effective($this->intercompany_borrowing_rate_rule)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fx-hedging/cash-pools/{id}`

- **Route Name**: `fx-hedging.cash-pools.update`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SaveCashPoolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pool_code`: `['nullable', 'string', 'max:40']`
    - `pool_name`: `[$required, 'string', 'max:160']`
    - `group_holding_company_id`: `[$required, 'uuid']`
    - `currency`: `[$required, 'string', 'size:3', 'alpha']`
    - `header_master_account_id`: `[$required, 'uuid']`
    - `pooling_type`: `[$required, Rule::enum(PoolingType::class)]`
    - `target_balance_amount`: `['nullable', 'numeric', 'min:0', 'required_if:pooling_type,target_balancing']`
    - `day_count_convention`: `['nullable', Rule::enum(DayCountConvention::class)]`
    - `quarter_liquidation_schedule`: `['nullable', 'array']`
    - `safe_harbour_enforcement`: `['nullable', Rule::enum(SafeHarbourEnforcement::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\CashPoolResource`
  - `id`: `$this->id`
  - `group_holding_company_id`: `$this->group_holding_company_id`
  - `pool_code`: `$this->pool_code`
  - `pool_name`: `$this->pool_name`
  - `currency`: `$this->currency`
  - `header_master_account_id`: `$this->header_master_account_id`
  - `pooling_type`: `$this->pooling_type->value`
  - `target_balance_amount`: `$this->target_balance_amount`
  - `intercompany_lending_rate_rule`: `$this->intercompany_lending_rate_rule`
  - `intercompany_borrowing_rate_rule`: `$this->intercompany_borrowing_rate_rule`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `quarter_liquidation_schedule`: `$this->quarter_liquidation_schedule`
  - `safe_harbour_enforcement`: `$this->safe_harbour_enforcement->value`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lending_rate`: `RateRuleCalculator::effective($this->intercompany_lending_rate_rule)`
  - `borrowing_rate`: `RateRuleCalculator::effective($this->intercompany_borrowing_rate_rule)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/cash-pools/{id}/activate`

- **Route Name**: `fx-hedging.cash-pools.activate`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\CashPoolResource`
  - `id`: `$this->id`
  - `group_holding_company_id`: `$this->group_holding_company_id`
  - `pool_code`: `$this->pool_code`
  - `pool_name`: `$this->pool_name`
  - `currency`: `$this->currency`
  - `header_master_account_id`: `$this->header_master_account_id`
  - `pooling_type`: `$this->pooling_type->value`
  - `target_balance_amount`: `$this->target_balance_amount`
  - `intercompany_lending_rate_rule`: `$this->intercompany_lending_rate_rule`
  - `intercompany_borrowing_rate_rule`: `$this->intercompany_borrowing_rate_rule`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `quarter_liquidation_schedule`: `$this->quarter_liquidation_schedule`
  - `safe_harbour_enforcement`: `$this->safe_harbour_enforcement->value`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lending_rate`: `RateRuleCalculator::effective($this->intercompany_lending_rate_rule)`
  - `borrowing_rate`: `RateRuleCalculator::effective($this->intercompany_borrowing_rate_rule)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/cash-pools/{id}/close`

- **Route Name**: `fx-hedging.cash-pools.close`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\CashPoolResource`
  - `id`: `$this->id`
  - `group_holding_company_id`: `$this->group_holding_company_id`
  - `pool_code`: `$this->pool_code`
  - `pool_name`: `$this->pool_name`
  - `currency`: `$this->currency`
  - `header_master_account_id`: `$this->header_master_account_id`
  - `pooling_type`: `$this->pooling_type->value`
  - `target_balance_amount`: `$this->target_balance_amount`
  - `intercompany_lending_rate_rule`: `$this->intercompany_lending_rate_rule`
  - `intercompany_borrowing_rate_rule`: `$this->intercompany_borrowing_rate_rule`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `quarter_liquidation_schedule`: `$this->quarter_liquidation_schedule`
  - `safe_harbour_enforcement`: `$this->safe_harbour_enforcement->value`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lending_rate`: `RateRuleCalculator::effective($this->intercompany_lending_rate_rule)`
  - `borrowing_rate`: `RateRuleCalculator::effective($this->intercompany_borrowing_rate_rule)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/cash-pools/{id}/liquidations`

- **Route Name**: `fx-hedging.cash-pools.liquidations`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@liquidations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\LiquidationResource`
  - `id`: `$this->id`
  - `pool_id`: `$this->pool_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `quarter`: `$this->quarter`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `total_credit_interest`: `$this->total_credit_interest`
  - `total_debit_interest`: `$this->total_debit_interest`
  - `safe_harbour_breaches`: `$this->safe_harbour_breaches`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(CashPoolLiquidationLine $line): array => ['id' => (string) $line->getKey(), 'participant_id' => $line->participant_id, 'note_type' => $line->note_type, 'note_number' => $line->note_number, 'creditor_numbers' => (string) $line->creditor_numbers, 'debtor_numbers' => (string) $line->debtor_numbers, 'credit_rate' => (string) $line->credit_rate, 'debit_rate' => (string) $line->debit_rate, 'credit_interest' => (string) $line->credit_interest, 'debit_interest' => (string) $line->debit_interest, 'net_interest' => (string) $line->net_interest, 'withholding_tax_amount' => (string) $line->withholding_tax_amount, 'safe_harbour_status' => $line->safe_harbour_status, 'safe_harbour_detail' => $line->safe_harbour_detail])->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/cash-pools/{id}/liquidations`

- **Route Name**: `fx-hedging.cash-pools.liquidate`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@liquidate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\LiquidationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `quarter`: `['required', 'integer', 'min:1', 'max:4']`
    - `simulate`: `['nullable', 'boolean']`
    - `block_on_breach`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, $this->message($simulate ? 'liquidation_simulated' : 'liquidation_posted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/cash-pools/{id}/participants`

- **Route Name**: `fx-hedging.cash-pools.participants.store`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@addParticipant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SaveParticipantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subsidiary_company_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid']`
    - `subsidiary_bank_account_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid']`
    - `intercompany_current_account_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', 'string', 'size:2', 'alpha']`
    - `target_floor`: `['nullable', 'numeric']`
    - `target_ceiling`: `['nullable', 'numeric']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\CashPoolParticipantResource`
  - `id`: `$this->id`
  - `pool_id`: `$this->pool_id`
  - `subsidiary_company_id`: `$this->subsidiary_company_id`
  - `subsidiary_bank_account_id`: `$this->subsidiary_bank_account_id`
  - `intercompany_current_account_id`: `$this->intercompany_current_account_id`
  - `jurisdiction`: `$this->jurisdiction`
  - `target_floor`: `$this->target_floor === null ? null : (string) $this->target_floor`
  - `target_ceiling`: `$this->target_ceiling === null ? null : (string) $this->target_ceiling`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/fx-hedging/cash-pools/{id}/participants/{participantId}`

- **Route Name**: `fx-hedging.cash-pools.participants.update`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@updateParticipant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`, `participantId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SaveParticipantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subsidiary_company_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid']`
    - `subsidiary_bank_account_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid']`
    - `intercompany_current_account_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', 'string', 'size:2', 'alpha']`
    - `target_floor`: `['nullable', 'numeric']`
    - `target_ceiling`: `['nullable', 'numeric']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\CashPoolParticipantResource`
  - `id`: `$this->id`
  - `pool_id`: `$this->pool_id`
  - `subsidiary_company_id`: `$this->subsidiary_company_id`
  - `subsidiary_bank_account_id`: `$this->subsidiary_bank_account_id`
  - `intercompany_current_account_id`: `$this->intercompany_current_account_id`
  - `jurisdiction`: `$this->jurisdiction`
  - `target_floor`: `$this->target_floor === null ? null : (string) $this->target_floor`
  - `target_ceiling`: `$this->target_ceiling === null ? null : (string) $this->target_ceiling`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fx-hedging/cash-pools/{id}/participants/{participantId}`

- **Route Name**: `fx-hedging.cash-pools.participants.destroy`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@removeParticipant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`, `participantId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('participant_removed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/cash-pools/{id}/scalar-statement`

- **Route Name**: `fx-hedging.cash-pools.scalar-statement`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@scalarStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\ScalarStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `participant_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($participants->map(static fn($participant): array => $statements->statement($pool, $participant, $from, $to))->values()->all(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/cash-pools/{id}/suspend`

- **Route Name**: `fx-hedging.cash-pools.suspend`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\CashPoolResource`
  - `id`: `$this->id`
  - `group_holding_company_id`: `$this->group_holding_company_id`
  - `pool_code`: `$this->pool_code`
  - `pool_name`: `$this->pool_name`
  - `currency`: `$this->currency`
  - `header_master_account_id`: `$this->header_master_account_id`
  - `pooling_type`: `$this->pooling_type->value`
  - `target_balance_amount`: `$this->target_balance_amount`
  - `intercompany_lending_rate_rule`: `$this->intercompany_lending_rate_rule`
  - `intercompany_borrowing_rate_rule`: `$this->intercompany_borrowing_rate_rule`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `quarter_liquidation_schedule`: `$this->quarter_liquidation_schedule`
  - `safe_harbour_enforcement`: `$this->safe_harbour_enforcement->value`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lending_rate`: `RateRuleCalculator::effective($this->intercompany_lending_rate_rule)`
  - `borrowing_rate`: `RateRuleCalculator::effective($this->intercompany_borrowing_rate_rule)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/cash-pools/{id}/sweeps`

- **Route Name**: `fx-hedging.cash-pools.sweeps`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@sweeps`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `date`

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

### `POST /api/v1/fx-hedging/cash-pools/{id}/sweeps`

- **Route Name**: `fx-hedging.cash-pools.sweep`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@sweep`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SweepRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sweep_date`: `['nullable', 'date']`
    - `simulate`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, $this->message($simulate ? 'sweep_simulated' : 'sweep_executed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/cash-pools/{id}/tree`

- **Route Name**: `fx-hedging.cash-pools.tree`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\CashPoolController@tree`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `as_of`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->tree($id, $this->day($request->query('as_of'))), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/compliance/findings`

- **Route Name**: `fx-hedging.compliance.findings`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\ComplianceController@findings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `GET|HEAD /api/v1/fx-hedging/compliance/report`

- **Route Name**: `fx-hedging.compliance.report`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\ComplianceController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year` (default: `(string`)
  - `jurisdiction`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->report($year, is_string($jurisdiction) && $jurisdiction !== '' ? $jurisdiction : null), $this->message('report_ready'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/contracts`

- **Route Name**: `fx-hedging.contracts.index`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `POST /api/v1/fx-hedging/contracts`

- **Route Name**: `fx-hedging.contracts.store`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SaveFxContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contract_code`: `['nullable', 'string', 'max:40']`
    - `company_id`: `['nullable', 'uuid']`
    - `bank_counterparty_id`: `['nullable', 'uuid']`
    - `bank_counterparty_name`: `['nullable', 'string', 'max:160']`
    - `instrument_type`: `[$required, Rule::enum(InstrumentType::class)]`
    - `hedge_purpose`: `[$required, Rule::enum(HedgePurpose::class)]`
    - `buy_currency`: `[$required, 'string', 'size:3', 'alpha']`
    - `sell_currency`: `[$required, 'string', 'size:3', 'alpha', 'different:buy_currency']`
    - `notional_amount`: `[$required, 'numeric', 'gt:0']`
    - `forward_strike_rate`: `['nullable', 'numeric', 'gt:0']`
    - `spot_rate_at_inception`: `['nullable', 'numeric', 'gt:0']`
    - `swap_points`: `['nullable', 'numeric']`
    - `option_cap_rate`: `['nullable', 'numeric', 'gt:0']`
    - `option_floor_rate`: `['nullable', 'numeric', 'gt:0']`
    - `trade_date`: `[$required, 'date']`
    - `value_date`: `[$required, 'date', 'after_or_equal:trade_date']`
    - `maturity_date`: `[$required, 'date', 'after_or_equal:value_date']`
    - `hedged_item_description`: `['nullable', 'string', 'max:255']`
    - `hedge_documentation`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\FxContractResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `contract_code`: `$this->contract_code`
  - `bank_counterparty_id`: `$this->bank_counterparty_id`
  - `bank_counterparty_name`: `$this->bank_counterparty_name`
  - `instrument_type`: `$this->instrument_type->value`
  - `hedge_purpose`: `$this->hedge_purpose->value`
  - `buy_currency`: `$this->buy_currency`
  - `sell_currency`: `$this->sell_currency`
  - `notional_amount`: `$this->notional_amount`
  - `forward_strike_rate`: `$this->forward_strike_rate`
  - `spot_rate_at_inception`: `$this->spot_rate_at_inception === null ? null : (string) $this->spot_rate_at_inception`
  - `swap_points`: `$this->swap_points`
  - `option_cap_rate`: `$this->option_cap_rate === null ? null : (string) $this->option_cap_rate`
  - `option_floor_rate`: `$this->option_floor_rate === null ? null : (string) $this->option_floor_rate`
  - `trade_date`: `$this->trade_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `reporting_currency`: `$this->reporting_currency`
  - `hedged_item_description`: `$this->hedged_item_description`
  - `hedge_documentation`: `$this->hedge_documentation`
  - `allocated_notional`: `$this->allocated_notional`
  - `settled_notional`: `$this->settled_notional`
  - `mark_to_market_fair_value`: `$this->mark_to_market_fair_value`
  - `carrying_amount`: `$this->carrying_amount`
  - `last_mtm_valuation_date`: `$this->last_mtm_valuation_date?->toDateString()`
  - `effective_portion_mtm`: `$this->effective_portion_mtm`
  - `ineffective_portion_mtm`: `$this->ineffective_portion_mtm`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `allocated_percentage`: `(float) $this->notional_amount > 0 ? round((float) $this->allocated_notional / (float) $this->notional_amount * 100, 2) : 0.0`
  - `remaining_notional`: `number_format((float) $this->notional_amount - (float) $this->settled_notional, 2, '.', '')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/contracts/{id}`

- **Route Name**: `fx-hedging.contracts.show`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\FxContractResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `contract_code`: `$this->contract_code`
  - `bank_counterparty_id`: `$this->bank_counterparty_id`
  - `bank_counterparty_name`: `$this->bank_counterparty_name`
  - `instrument_type`: `$this->instrument_type->value`
  - `hedge_purpose`: `$this->hedge_purpose->value`
  - `buy_currency`: `$this->buy_currency`
  - `sell_currency`: `$this->sell_currency`
  - `notional_amount`: `$this->notional_amount`
  - `forward_strike_rate`: `$this->forward_strike_rate`
  - `spot_rate_at_inception`: `$this->spot_rate_at_inception === null ? null : (string) $this->spot_rate_at_inception`
  - `swap_points`: `$this->swap_points`
  - `option_cap_rate`: `$this->option_cap_rate === null ? null : (string) $this->option_cap_rate`
  - `option_floor_rate`: `$this->option_floor_rate === null ? null : (string) $this->option_floor_rate`
  - `trade_date`: `$this->trade_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `reporting_currency`: `$this->reporting_currency`
  - `hedged_item_description`: `$this->hedged_item_description`
  - `hedge_documentation`: `$this->hedge_documentation`
  - `allocated_notional`: `$this->allocated_notional`
  - `settled_notional`: `$this->settled_notional`
  - `mark_to_market_fair_value`: `$this->mark_to_market_fair_value`
  - `carrying_amount`: `$this->carrying_amount`
  - `last_mtm_valuation_date`: `$this->last_mtm_valuation_date?->toDateString()`
  - `effective_portion_mtm`: `$this->effective_portion_mtm`
  - `ineffective_portion_mtm`: `$this->ineffective_portion_mtm`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `allocated_percentage`: `(float) $this->notional_amount > 0 ? round((float) $this->allocated_notional / (float) $this->notional_amount * 100, 2) : 0.0`
  - `remaining_notional`: `number_format((float) $this->notional_amount - (float) $this->settled_notional, 2, '.', '')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fx-hedging/contracts/{id}`

- **Route Name**: `fx-hedging.contracts.update`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SaveFxContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contract_code`: `['nullable', 'string', 'max:40']`
    - `company_id`: `['nullable', 'uuid']`
    - `bank_counterparty_id`: `['nullable', 'uuid']`
    - `bank_counterparty_name`: `['nullable', 'string', 'max:160']`
    - `instrument_type`: `[$required, Rule::enum(InstrumentType::class)]`
    - `hedge_purpose`: `[$required, Rule::enum(HedgePurpose::class)]`
    - `buy_currency`: `[$required, 'string', 'size:3', 'alpha']`
    - `sell_currency`: `[$required, 'string', 'size:3', 'alpha', 'different:buy_currency']`
    - `notional_amount`: `[$required, 'numeric', 'gt:0']`
    - `forward_strike_rate`: `['nullable', 'numeric', 'gt:0']`
    - `spot_rate_at_inception`: `['nullable', 'numeric', 'gt:0']`
    - `swap_points`: `['nullable', 'numeric']`
    - `option_cap_rate`: `['nullable', 'numeric', 'gt:0']`
    - `option_floor_rate`: `['nullable', 'numeric', 'gt:0']`
    - `trade_date`: `[$required, 'date']`
    - `value_date`: `[$required, 'date', 'after_or_equal:trade_date']`
    - `maturity_date`: `[$required, 'date', 'after_or_equal:value_date']`
    - `hedged_item_description`: `['nullable', 'string', 'max:255']`
    - `hedge_documentation`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\FxContractResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `contract_code`: `$this->contract_code`
  - `bank_counterparty_id`: `$this->bank_counterparty_id`
  - `bank_counterparty_name`: `$this->bank_counterparty_name`
  - `instrument_type`: `$this->instrument_type->value`
  - `hedge_purpose`: `$this->hedge_purpose->value`
  - `buy_currency`: `$this->buy_currency`
  - `sell_currency`: `$this->sell_currency`
  - `notional_amount`: `$this->notional_amount`
  - `forward_strike_rate`: `$this->forward_strike_rate`
  - `spot_rate_at_inception`: `$this->spot_rate_at_inception === null ? null : (string) $this->spot_rate_at_inception`
  - `swap_points`: `$this->swap_points`
  - `option_cap_rate`: `$this->option_cap_rate === null ? null : (string) $this->option_cap_rate`
  - `option_floor_rate`: `$this->option_floor_rate === null ? null : (string) $this->option_floor_rate`
  - `trade_date`: `$this->trade_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `reporting_currency`: `$this->reporting_currency`
  - `hedged_item_description`: `$this->hedged_item_description`
  - `hedge_documentation`: `$this->hedge_documentation`
  - `allocated_notional`: `$this->allocated_notional`
  - `settled_notional`: `$this->settled_notional`
  - `mark_to_market_fair_value`: `$this->mark_to_market_fair_value`
  - `carrying_amount`: `$this->carrying_amount`
  - `last_mtm_valuation_date`: `$this->last_mtm_valuation_date?->toDateString()`
  - `effective_portion_mtm`: `$this->effective_portion_mtm`
  - `ineffective_portion_mtm`: `$this->ineffective_portion_mtm`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `allocated_percentage`: `(float) $this->notional_amount > 0 ? round((float) $this->allocated_notional / (float) $this->notional_amount * 100, 2) : 0.0`
  - `remaining_notional`: `number_format((float) $this->notional_amount - (float) $this->settled_notional, 2, '.', '')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/contracts/{id}/accounting-entries`

- **Route Name**: `fx-hedging.contracts.entries`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@entries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\AccountingEntryResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `allocation_id`: `$this->allocation_id`
  - `valuation_id`: `$this->valuation_id`
  - `event_type`: `$this->event_type->value`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `standard`: `$this->standard`
  - `jurisdiction`: `$this->jurisdiction`
  - `description`: `$this->description`
  - `lines`: `$this->lines`
  - `total_amount`: `$this->total_amount`
  - `status`: `$this->status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/contracts/{id}/accounting-entries/{entryId}/post`

- **Route Name**: `fx-hedging.contracts.entries.post`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@postEntry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`, `entryId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\AccountingEntryResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `allocation_id`: `$this->allocation_id`
  - `valuation_id`: `$this->valuation_id`
  - `event_type`: `$this->event_type->value`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `standard`: `$this->standard`
  - `jurisdiction`: `$this->jurisdiction`
  - `description`: `$this->description`
  - `lines`: `$this->lines`
  - `total_amount`: `$this->total_amount`
  - `status`: `$this->status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/contracts/{id}/activate`

- **Route Name**: `fx-hedging.contracts.activate`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\FxContractResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `contract_code`: `$this->contract_code`
  - `bank_counterparty_id`: `$this->bank_counterparty_id`
  - `bank_counterparty_name`: `$this->bank_counterparty_name`
  - `instrument_type`: `$this->instrument_type->value`
  - `hedge_purpose`: `$this->hedge_purpose->value`
  - `buy_currency`: `$this->buy_currency`
  - `sell_currency`: `$this->sell_currency`
  - `notional_amount`: `$this->notional_amount`
  - `forward_strike_rate`: `$this->forward_strike_rate`
  - `spot_rate_at_inception`: `$this->spot_rate_at_inception === null ? null : (string) $this->spot_rate_at_inception`
  - `swap_points`: `$this->swap_points`
  - `option_cap_rate`: `$this->option_cap_rate === null ? null : (string) $this->option_cap_rate`
  - `option_floor_rate`: `$this->option_floor_rate === null ? null : (string) $this->option_floor_rate`
  - `trade_date`: `$this->trade_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `reporting_currency`: `$this->reporting_currency`
  - `hedged_item_description`: `$this->hedged_item_description`
  - `hedge_documentation`: `$this->hedge_documentation`
  - `allocated_notional`: `$this->allocated_notional`
  - `settled_notional`: `$this->settled_notional`
  - `mark_to_market_fair_value`: `$this->mark_to_market_fair_value`
  - `carrying_amount`: `$this->carrying_amount`
  - `last_mtm_valuation_date`: `$this->last_mtm_valuation_date?->toDateString()`
  - `effective_portion_mtm`: `$this->effective_portion_mtm`
  - `ineffective_portion_mtm`: `$this->ineffective_portion_mtm`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `allocated_percentage`: `(float) $this->notional_amount > 0 ? round((float) $this->allocated_notional / (float) $this->notional_amount * 100, 2) : 0.0`
  - `remaining_notional`: `number_format((float) $this->notional_amount - (float) $this->settled_notional, 2, '.', '')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/contracts/{id}/allocations`

- **Route Name**: `fx-hedging.contracts.allocations`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@allocations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\AllocationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `item_type`: `$this->item_type->value`
  - `item_id`: `$this->item_id`
  - `item_reference`: `$this->item_reference`
  - `item_currency`: `$this->item_currency`
  - `item_due_date`: `$this->item_due_date?->toDateString()`
  - `allocated_amount`: `$this->allocated_amount`
  - `allocated_notional`: `$this->allocated_notional`
  - `locked_rate`: `$this->locked_rate`
  - `status`: `$this->status->value`
  - `settled_amount`: `$this->settled_amount`
  - `settlement_date`: `$this->settlement_date?->toDateString()`
  - `settlement_spot_rate`: `$this->settlement_spot_rate === null ? null : (string) $this->settlement_spot_rate`
  - `hedged_value_reporting`: `$this->hedged_value_reporting === null ? null : (string) $this->hedged_value_reporting`
  - `unhedged_value_reporting`: `$this->unhedged_value_reporting === null ? null : (string) $this->unhedged_value_reporting`
  - `realized_result`: `$this->realized_result === null ? null : (string) $this->realized_result`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/contracts/{id}/allocations`

- **Route Name**: `fx-hedging.contracts.allocate`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@allocate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\AllocateContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `item_type`: `['required', Rule::enum(CommercialItemType::class)]`
    - `item_id`: `['required', 'uuid']`
    - `allocated_amount`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\AllocationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `item_type`: `$this->item_type->value`
  - `item_id`: `$this->item_id`
  - `item_reference`: `$this->item_reference`
  - `item_currency`: `$this->item_currency`
  - `item_due_date`: `$this->item_due_date?->toDateString()`
  - `allocated_amount`: `$this->allocated_amount`
  - `allocated_notional`: `$this->allocated_notional`
  - `locked_rate`: `$this->locked_rate`
  - `status`: `$this->status->value`
  - `settled_amount`: `$this->settled_amount`
  - `settlement_date`: `$this->settlement_date?->toDateString()`
  - `settlement_spot_rate`: `$this->settlement_spot_rate === null ? null : (string) $this->settlement_spot_rate`
  - `hedged_value_reporting`: `$this->hedged_value_reporting === null ? null : (string) $this->hedged_value_reporting`
  - `unhedged_value_reporting`: `$this->unhedged_value_reporting === null ? null : (string) $this->unhedged_value_reporting`
  - `realized_result`: `$this->realized_result === null ? null : (string) $this->realized_result`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/contracts/{id}/cancel`

- **Route Name**: `fx-hedging.contracts.cancel`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\FxContractResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `contract_code`: `$this->contract_code`
  - `bank_counterparty_id`: `$this->bank_counterparty_id`
  - `bank_counterparty_name`: `$this->bank_counterparty_name`
  - `instrument_type`: `$this->instrument_type->value`
  - `hedge_purpose`: `$this->hedge_purpose->value`
  - `buy_currency`: `$this->buy_currency`
  - `sell_currency`: `$this->sell_currency`
  - `notional_amount`: `$this->notional_amount`
  - `forward_strike_rate`: `$this->forward_strike_rate`
  - `spot_rate_at_inception`: `$this->spot_rate_at_inception === null ? null : (string) $this->spot_rate_at_inception`
  - `swap_points`: `$this->swap_points`
  - `option_cap_rate`: `$this->option_cap_rate === null ? null : (string) $this->option_cap_rate`
  - `option_floor_rate`: `$this->option_floor_rate === null ? null : (string) $this->option_floor_rate`
  - `trade_date`: `$this->trade_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `reporting_currency`: `$this->reporting_currency`
  - `hedged_item_description`: `$this->hedged_item_description`
  - `hedge_documentation`: `$this->hedge_documentation`
  - `allocated_notional`: `$this->allocated_notional`
  - `settled_notional`: `$this->settled_notional`
  - `mark_to_market_fair_value`: `$this->mark_to_market_fair_value`
  - `carrying_amount`: `$this->carrying_amount`
  - `last_mtm_valuation_date`: `$this->last_mtm_valuation_date?->toDateString()`
  - `effective_portion_mtm`: `$this->effective_portion_mtm`
  - `ineffective_portion_mtm`: `$this->ineffective_portion_mtm`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `allocated_percentage`: `(float) $this->notional_amount > 0 ? round((float) $this->allocated_notional / (float) $this->notional_amount * 100, 2) : 0.0`
  - `remaining_notional`: `number_format((float) $this->notional_amount - (float) $this->settled_notional, 2, '.', '')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/contracts/{id}/expire`

- **Route Name**: `fx-hedging.contracts.expire`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@expire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\FxContractResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `contract_code`: `$this->contract_code`
  - `bank_counterparty_id`: `$this->bank_counterparty_id`
  - `bank_counterparty_name`: `$this->bank_counterparty_name`
  - `instrument_type`: `$this->instrument_type->value`
  - `hedge_purpose`: `$this->hedge_purpose->value`
  - `buy_currency`: `$this->buy_currency`
  - `sell_currency`: `$this->sell_currency`
  - `notional_amount`: `$this->notional_amount`
  - `forward_strike_rate`: `$this->forward_strike_rate`
  - `spot_rate_at_inception`: `$this->spot_rate_at_inception === null ? null : (string) $this->spot_rate_at_inception`
  - `swap_points`: `$this->swap_points`
  - `option_cap_rate`: `$this->option_cap_rate === null ? null : (string) $this->option_cap_rate`
  - `option_floor_rate`: `$this->option_floor_rate === null ? null : (string) $this->option_floor_rate`
  - `trade_date`: `$this->trade_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `reporting_currency`: `$this->reporting_currency`
  - `hedged_item_description`: `$this->hedged_item_description`
  - `hedge_documentation`: `$this->hedge_documentation`
  - `allocated_notional`: `$this->allocated_notional`
  - `settled_notional`: `$this->settled_notional`
  - `mark_to_market_fair_value`: `$this->mark_to_market_fair_value`
  - `carrying_amount`: `$this->carrying_amount`
  - `last_mtm_valuation_date`: `$this->last_mtm_valuation_date?->toDateString()`
  - `effective_portion_mtm`: `$this->effective_portion_mtm`
  - `ineffective_portion_mtm`: `$this->ineffective_portion_mtm`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `allocated_percentage`: `(float) $this->notional_amount > 0 ? round((float) $this->allocated_notional / (float) $this->notional_amount * 100, 2) : 0.0`
  - `remaining_notional`: `number_format((float) $this->notional_amount - (float) $this->settled_notional, 2, '.', '')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/contracts/{id}/mtm`

- **Route Name**: `fx-hedging.contracts.mtm`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@mtm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\ComputeMtmRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valuation_date`: `['nullable', 'date']`
    - `post_to_ledger`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\FxContractResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `contract_code`: `$this->contract_code`
  - `bank_counterparty_id`: `$this->bank_counterparty_id`
  - `bank_counterparty_name`: `$this->bank_counterparty_name`
  - `instrument_type`: `$this->instrument_type->value`
  - `hedge_purpose`: `$this->hedge_purpose->value`
  - `buy_currency`: `$this->buy_currency`
  - `sell_currency`: `$this->sell_currency`
  - `notional_amount`: `$this->notional_amount`
  - `forward_strike_rate`: `$this->forward_strike_rate`
  - `spot_rate_at_inception`: `$this->spot_rate_at_inception === null ? null : (string) $this->spot_rate_at_inception`
  - `swap_points`: `$this->swap_points`
  - `option_cap_rate`: `$this->option_cap_rate === null ? null : (string) $this->option_cap_rate`
  - `option_floor_rate`: `$this->option_floor_rate === null ? null : (string) $this->option_floor_rate`
  - `trade_date`: `$this->trade_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `reporting_currency`: `$this->reporting_currency`
  - `hedged_item_description`: `$this->hedged_item_description`
  - `hedge_documentation`: `$this->hedge_documentation`
  - `allocated_notional`: `$this->allocated_notional`
  - `settled_notional`: `$this->settled_notional`
  - `mark_to_market_fair_value`: `$this->mark_to_market_fair_value`
  - `carrying_amount`: `$this->carrying_amount`
  - `last_mtm_valuation_date`: `$this->last_mtm_valuation_date?->toDateString()`
  - `effective_portion_mtm`: `$this->effective_portion_mtm`
  - `ineffective_portion_mtm`: `$this->ineffective_portion_mtm`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `allocated_percentage`: `(float) $this->notional_amount > 0 ? round((float) $this->allocated_notional / (float) $this->notional_amount * 100, 2) : 0.0`
  - `remaining_notional`: `number_format((float) $this->notional_amount - (float) $this->settled_notional, 2, '.', '')`
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\ValuationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `valuation_date`: `$this->valuation_date->toDateString()`
  - `spot_rate`: `$this->spot_rate`
  - `forward_rate`: `$this->forward_rate`
  - `discount_factor`: `$this->discount_factor`
  - `fair_value_sell_currency`: `$this->fair_value_sell_currency`
  - `fair_value`: `$this->fair_value`
  - `carrying_amount`: `$this->carrying_amount`
  - `hypothetical_fair_value`: `$this->hypothetical_fair_value`
  - `effective_portion`: `$this->effective_portion`
  - `ineffective_portion`: `$this->ineffective_portion`
  - `offset_ratio`: `$this->offset_ratio === null ? null : (string) $this->offset_ratio`
  - `within_corridor`: `$this->within_corridor === null ? null : (bool) $this->within_corridor`
  - `market_observable`: `$this->market_observable`
  - `hierarchy_level`: `$this->hierarchy_level`
  - `reporting_currency`: `$this->reporting_currency`
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\AccountingEntryResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `allocation_id`: `$this->allocation_id`
  - `valuation_id`: `$this->valuation_id`
  - `event_type`: `$this->event_type->value`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `standard`: `$this->standard`
  - `jurisdiction`: `$this->jurisdiction`
  - `description`: `$this->description`
  - `lines`: `$this->lines`
  - `total_amount`: `$this->total_amount`
  - `status`: `$this->status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/contracts/{id}/settle`

- **Route Name**: `fx-hedging.contracts.settle`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SettleContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `settlement_date`: `['required', 'date']`
    - `allocation_id`: `['nullable', 'uuid']`
    - `amount`: `['nullable', 'numeric', 'gt:0']`
    - `spot_rate`: `['nullable', 'numeric', 'gt:0']`
    - `post_to_ledger`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\AccountingEntryResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `allocation_id`: `$this->allocation_id`
  - `valuation_id`: `$this->valuation_id`
  - `event_type`: `$this->event_type->value`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `standard`: `$this->standard`
  - `jurisdiction`: `$this->jurisdiction`
  - `description`: `$this->description`
  - `lines`: `$this->lines`
  - `total_amount`: `$this->total_amount`
  - `status`: `$this->status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\FxContractResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `contract_code`: `$this->contract_code`
  - `bank_counterparty_id`: `$this->bank_counterparty_id`
  - `bank_counterparty_name`: `$this->bank_counterparty_name`
  - `instrument_type`: `$this->instrument_type->value`
  - `hedge_purpose`: `$this->hedge_purpose->value`
  - `buy_currency`: `$this->buy_currency`
  - `sell_currency`: `$this->sell_currency`
  - `notional_amount`: `$this->notional_amount`
  - `forward_strike_rate`: `$this->forward_strike_rate`
  - `spot_rate_at_inception`: `$this->spot_rate_at_inception === null ? null : (string) $this->spot_rate_at_inception`
  - `swap_points`: `$this->swap_points`
  - `option_cap_rate`: `$this->option_cap_rate === null ? null : (string) $this->option_cap_rate`
  - `option_floor_rate`: `$this->option_floor_rate === null ? null : (string) $this->option_floor_rate`
  - `trade_date`: `$this->trade_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `reporting_currency`: `$this->reporting_currency`
  - `hedged_item_description`: `$this->hedged_item_description`
  - `hedge_documentation`: `$this->hedge_documentation`
  - `allocated_notional`: `$this->allocated_notional`
  - `settled_notional`: `$this->settled_notional`
  - `mark_to_market_fair_value`: `$this->mark_to_market_fair_value`
  - `carrying_amount`: `$this->carrying_amount`
  - `last_mtm_valuation_date`: `$this->last_mtm_valuation_date?->toDateString()`
  - `effective_portion_mtm`: `$this->effective_portion_mtm`
  - `ineffective_portion_mtm`: `$this->ineffective_portion_mtm`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `allocated_percentage`: `(float) $this->notional_amount > 0 ? round((float) $this->allocated_notional / (float) $this->notional_amount * 100, 2) : 0.0`
  - `remaining_notional`: `number_format((float) $this->notional_amount - (float) $this->settled_notional, 2, '.', '')`
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\AllocationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `item_type`: `$this->item_type->value`
  - `item_id`: `$this->item_id`
  - `item_reference`: `$this->item_reference`
  - `item_currency`: `$this->item_currency`
  - `item_due_date`: `$this->item_due_date?->toDateString()`
  - `allocated_amount`: `$this->allocated_amount`
  - `allocated_notional`: `$this->allocated_notional`
  - `locked_rate`: `$this->locked_rate`
  - `status`: `$this->status->value`
  - `settled_amount`: `$this->settled_amount`
  - `settlement_date`: `$this->settlement_date?->toDateString()`
  - `settlement_spot_rate`: `$this->settlement_spot_rate === null ? null : (string) $this->settlement_spot_rate`
  - `hedged_value_reporting`: `$this->hedged_value_reporting === null ? null : (string) $this->hedged_value_reporting`
  - `unhedged_value_reporting`: `$this->unhedged_value_reporting === null ? null : (string) $this->unhedged_value_reporting`
  - `realized_result`: `$this->realized_result === null ? null : (string) $this->realized_result`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/contracts/{id}/valuations`

- **Route Name**: `fx-hedging.contracts.valuations`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxContractController@valuations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\ValuationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `valuation_date`: `$this->valuation_date->toDateString()`
  - `spot_rate`: `$this->spot_rate`
  - `forward_rate`: `$this->forward_rate`
  - `discount_factor`: `$this->discount_factor`
  - `fair_value_sell_currency`: `$this->fair_value_sell_currency`
  - `fair_value`: `$this->fair_value`
  - `carrying_amount`: `$this->carrying_amount`
  - `hypothetical_fair_value`: `$this->hypothetical_fair_value`
  - `effective_portion`: `$this->effective_portion`
  - `ineffective_portion`: `$this->ineffective_portion`
  - `offset_ratio`: `$this->offset_ratio === null ? null : (string) $this->offset_ratio`
  - `within_corridor`: `$this->within_corridor === null ? null : (bool) $this->within_corridor`
  - `market_observable`: `$this->market_observable`
  - `hierarchy_level`: `$this->hierarchy_level`
  - `reporting_currency`: `$this->reporting_currency`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/exposure`

- **Route Name**: `fx-hedging.exposure`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxExposureController@exposure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\ExposureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `horizon_months`: `['nullable', 'integer', 'min:1', 'max:36']`
    - `currencies`: `['nullable', 'array', 'max:12']`
    - `currencies.*`: `['string', 'size:3', 'alpha']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($query), $this->message('exposure_computed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/market-rates`

- **Route Name**: `fx-hedging.market-rates.index`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `POST /api/v1/fx-hedging/market-rates`

- **Route Name**: `fx-hedging.market-rates.store`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\StoreMarketRateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rate_date`: `['required', 'date']`
    - `base_currency`: `['required', 'string', 'size:3', 'alpha']`
    - `quote_currency`: `['required', 'string', 'size:3', 'alpha', 'different:base_currency']`
    - `rate`: `['required', 'numeric', 'gt:0']`
    - `tenor_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `swap_points`: `['nullable', 'numeric']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\MarketRateResource`
  - `id`: `$this->id`
  - `rate_date`: `$this->rate_date->toDateString()`
  - `base_currency`: `$this->base_currency`
  - `quote_currency`: `$this->quote_currency`
  - `tenor_days`: `$this->tenor_days`
  - `rate`: `$this->rate`
  - `swap_points`: `$this->swap_points`
  - `source`: `$this->source->value`
  - `is_manual`: `$this->is_manual`
  - `tenant_id`: `$this->tenant_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/market-rates/import`

- **Route Name**: `fx-hedging.market-rates.import`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\ImportMarketRatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source`: `['required', Rule::in([RateSource::Ecb->value, RateSource::Snb->value])]`
    - `rate_date`: `['required', 'date']`
    - `quotes`: `['required', 'array', 'min:1', 'max:60']`
    - `quotes.*`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\MarketRateResource`
  - `id`: `$this->id`
  - `rate_date`: `$this->rate_date->toDateString()`
  - `base_currency`: `$this->base_currency`
  - `quote_currency`: `$this->quote_currency`
  - `tenor_days`: `$this->tenor_days`
  - `rate`: `$this->rate`
  - `swap_points`: `$this->swap_points`
  - `source`: `$this->source->value`
  - `is_manual`: `$this->is_manual`
  - `tenant_id`: `$this->tenant_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/fx-hedging/market-rates/{id}`

- **Route Name**: `fx-hedging.market-rates.destroy`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `GET|HEAD /api/v1/fx-hedging/options`

- **Route Name**: `fx-hedging.options`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\MarketDataController@options`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['instrument_types' => $values(InstrumentType::class), 'hedge_purposes' => $values(HedgePurpose::class), 'contract_statuses' => $values(ContractStatus::class), 'commercial_item_types' => $values(CommercialItemType::class), 'allocation_statuses' => $values(AllocationStatus::class), 'asset_classes' => $values(AssetClass::class), 'security_transaction_types' => $values(SecurityTransactionType::class), 'coupon_frequencies' => array_keys(SecuritiesMath::FREQUENCIES), 'pooling_types' => $values(PoolingType::class), 'day_count_conventions' => $values(DayCountConvention::class)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/safe-harbour-rates`

- **Route Name**: `fx-hedging.safe-harbour-rates.index`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\ComplianceController@rates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `POST /api/v1/fx-hedging/safe-harbour-rates`

- **Route Name**: `fx-hedging.safe-harbour-rates.store`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\ComplianceController@storeRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\StoreSafeHarbourRateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `currency`: `['required', 'string', 'size:3', 'alpha']`
    - `direction`: `['required', Rule::enum(SafeHarbourDirection::class)]`
    - `category`: `['nullable', Rule::enum(FinancingCategory::class)]`
    - `min_lending_rate`: `['nullable', 'numeric', 'min:0', 'max:100', 'required_if:direction,advance_to_related']`
    - `max_borrowing_rate`: `['nullable', 'numeric', 'min:0', 'max:100', 'required_if:direction,loan_from_related']`
    - `circular_reference`: `['nullable', 'string', 'max:160']`
    - `notes`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\SafeHarbourRateResource`
  - `id`: `$this->id`
  - `fiscal_year`: `$this->fiscal_year`
  - `currency`: `$this->currency`
  - `direction`: `$this->direction->value`
  - `category`: `$this->category->value`
  - `min_lending_rate`: `$this->min_lending_rate === null ? null : (string) $this->min_lending_rate`
  - `max_borrowing_rate`: `$this->max_borrowing_rate === null ? null : (string) $this->max_borrowing_rate`
  - `circular_reference`: `$this->circular_reference`
  - `notes`: `$this->notes`
  - `tenant_id`: `$this->tenant_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/securities/holdings`

- **Route Name**: `fx-hedging.securities.index`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `POST /api/v1/fx-hedging/securities/holdings`

- **Route Name**: `fx-hedging.securities.store`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SaveHoldingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `company_id`: `['nullable', 'uuid']`
    - `custody_bank_account_id`: `['nullable', 'uuid']`
    - `isin_code`: `[$required, 'string', 'size:12']`
    - `security_name`: `[$required, 'string', 'max:160']`
    - `issuer_name`: `['nullable', 'string', 'max:160']`
    - `currency`: `[$required, 'string', 'size:3', 'alpha']`
    - `asset_class`: `[$required, Rule::enum(AssetClass::class)]`
    - `coupon_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `coupon_frequency`: `['nullable', Rule::in(array_keys(SecuritiesMath::FREQUENCIES))]`
    - `purchase_date`: `['nullable', 'date']`
    - `maturity_date`: `['nullable', 'date', 'after_or_equal:purchase_date']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\SecuritiesHoldingResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `custody_bank_account_id`: `$this->custody_bank_account_id`
  - `isin_code`: `$this->isin_code`
  - `security_name`: `$this->security_name`
  - `issuer_name`: `$this->issuer_name`
  - `currency`: `$this->currency`
  - `asset_class`: `$this->asset_class->value`
  - `quantity_nominal`: `$this->quantity_nominal`
  - `average_purchase_price`: `$this->average_purchase_price`
  - `current_market_price`: `$this->current_market_price`
  - `price_date`: `$this->price_date?->toDateString()`
  - `accrued_coupon_rateo`: `$this->accrued_coupon_rateo`
  - `coupon_rate`: `$this->coupon_rate === null ? null : (string) $this->coupon_rate`
  - `coupon_frequency`: `$this->coupon_frequency`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `maturity_date`: `$this->maturity_date?->toDateString()`
  - `unrealized_pnl`: `$this->unrealized_pnl`
  - `realized_pnl`: `$this->realized_pnl`
  - `income_received`: `$this->income_received`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `market_value`: `SecuritiesMath::amount($this->asset_class, (string) $this->quantity_nominal, (string) $this->current_market_price)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/securities/holdings/{id}`

- **Route Name**: `fx-hedging.securities.show`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\SecuritiesHoldingResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `custody_bank_account_id`: `$this->custody_bank_account_id`
  - `isin_code`: `$this->isin_code`
  - `security_name`: `$this->security_name`
  - `issuer_name`: `$this->issuer_name`
  - `currency`: `$this->currency`
  - `asset_class`: `$this->asset_class->value`
  - `quantity_nominal`: `$this->quantity_nominal`
  - `average_purchase_price`: `$this->average_purchase_price`
  - `current_market_price`: `$this->current_market_price`
  - `price_date`: `$this->price_date?->toDateString()`
  - `accrued_coupon_rateo`: `$this->accrued_coupon_rateo`
  - `coupon_rate`: `$this->coupon_rate === null ? null : (string) $this->coupon_rate`
  - `coupon_frequency`: `$this->coupon_frequency`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `maturity_date`: `$this->maturity_date?->toDateString()`
  - `unrealized_pnl`: `$this->unrealized_pnl`
  - `realized_pnl`: `$this->realized_pnl`
  - `income_received`: `$this->income_received`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `market_value`: `SecuritiesMath::amount($this->asset_class, (string) $this->quantity_nominal, (string) $this->current_market_price)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fx-hedging/securities/holdings/{id}`

- **Route Name**: `fx-hedging.securities.update`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SaveHoldingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `company_id`: `['nullable', 'uuid']`
    - `custody_bank_account_id`: `['nullable', 'uuid']`
    - `isin_code`: `[$required, 'string', 'size:12']`
    - `security_name`: `[$required, 'string', 'max:160']`
    - `issuer_name`: `['nullable', 'string', 'max:160']`
    - `currency`: `[$required, 'string', 'size:3', 'alpha']`
    - `asset_class`: `[$required, Rule::enum(AssetClass::class)]`
    - `coupon_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `coupon_frequency`: `['nullable', Rule::in(array_keys(SecuritiesMath::FREQUENCIES))]`
    - `purchase_date`: `['nullable', 'date']`
    - `maturity_date`: `['nullable', 'date', 'after_or_equal:purchase_date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\SecuritiesHoldingResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `custody_bank_account_id`: `$this->custody_bank_account_id`
  - `isin_code`: `$this->isin_code`
  - `security_name`: `$this->security_name`
  - `issuer_name`: `$this->issuer_name`
  - `currency`: `$this->currency`
  - `asset_class`: `$this->asset_class->value`
  - `quantity_nominal`: `$this->quantity_nominal`
  - `average_purchase_price`: `$this->average_purchase_price`
  - `current_market_price`: `$this->current_market_price`
  - `price_date`: `$this->price_date?->toDateString()`
  - `accrued_coupon_rateo`: `$this->accrued_coupon_rateo`
  - `coupon_rate`: `$this->coupon_rate === null ? null : (string) $this->coupon_rate`
  - `coupon_frequency`: `$this->coupon_frequency`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `maturity_date`: `$this->maturity_date?->toDateString()`
  - `unrealized_pnl`: `$this->unrealized_pnl`
  - `realized_pnl`: `$this->realized_pnl`
  - `income_received`: `$this->income_received`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `market_value`: `SecuritiesMath::amount($this->asset_class, (string) $this->quantity_nominal, (string) $this->current_market_price)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/securities/holdings/{id}/transactions`

- **Route Name**: `fx-hedging.securities.transactions`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@transactions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\SecuritiesTransactionResource`
  - `id`: `$this->id`
  - `holding_id`: `$this->holding_id`
  - `transaction_type`: `$this->transaction_type->value`
  - `trade_date`: `$this->trade_date->toDateString()`
  - `quantity`: `$this->quantity`
  - `price`: `$this->price`
  - `gross_amount`: `$this->gross_amount`
  - `fees`: `$this->fees`
  - `accrued_interest`: `$this->accrued_interest`
  - `withholding_tax`: `$this->withholding_tax`
  - `net_amount`: `$this->net_amount`
  - `realized_pnl`: `$this->realized_pnl`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/securities/holdings/{id}/transactions`

- **Route Name**: `fx-hedging.securities.record`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@record`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\RecordTransactionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `transaction_type`: `['required', Rule::enum(SecurityTransactionType::class)]`
    - `trade_date`: `['required', 'date']`
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'required_if:transaction_type,buy,sell']`
    - `price`: `['nullable', 'numeric', 'min:0', 'required_if:transaction_type,buy,sell,year_end_valuation']`
    - `amount`: `['nullable', 'numeric', 'gt:0', 'required_if:transaction_type,coupon_receipt']`
    - `fees`: `['nullable', 'numeric', 'min:0']`
    - `accrued_interest`: `['nullable', 'numeric', 'min:0']`
    - `withholding_tax`: `['nullable', 'numeric', 'min:0']`
    - `notes`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\SecuritiesTransactionResource`
  - `id`: `$this->id`
  - `holding_id`: `$this->holding_id`
  - `transaction_type`: `$this->transaction_type->value`
  - `trade_date`: `$this->trade_date->toDateString()`
  - `quantity`: `$this->quantity`
  - `price`: `$this->price`
  - `gross_amount`: `$this->gross_amount`
  - `fees`: `$this->fees`
  - `accrued_interest`: `$this->accrued_interest`
  - `withholding_tax`: `$this->withholding_tax`
  - `net_amount`: `$this->net_amount`
  - `realized_pnl`: `$this->realized_pnl`
  - `notes`: `$this->notes`
- **JsonResource**: `Modules\FxHedgingTreasury\Http\Resources\SecuritiesHoldingResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `custody_bank_account_id`: `$this->custody_bank_account_id`
  - `isin_code`: `$this->isin_code`
  - `security_name`: `$this->security_name`
  - `issuer_name`: `$this->issuer_name`
  - `currency`: `$this->currency`
  - `asset_class`: `$this->asset_class->value`
  - `quantity_nominal`: `$this->quantity_nominal`
  - `average_purchase_price`: `$this->average_purchase_price`
  - `current_market_price`: `$this->current_market_price`
  - `price_date`: `$this->price_date?->toDateString()`
  - `accrued_coupon_rateo`: `$this->accrued_coupon_rateo`
  - `coupon_rate`: `$this->coupon_rate === null ? null : (string) $this->coupon_rate`
  - `coupon_frequency`: `$this->coupon_frequency`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `maturity_date`: `$this->maturity_date?->toDateString()`
  - `unrealized_pnl`: `$this->unrealized_pnl`
  - `realized_pnl`: `$this->realized_pnl`
  - `income_received`: `$this->income_received`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `market_value`: `SecuritiesMath::amount($this->asset_class, (string) $this->quantity_nominal, (string) $this->current_market_price)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/securities/overview`

- **Route Name**: `fx-hedging.securities.overview`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `as_of`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->overview($this->day($request->query('as_of'))), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fx-hedging/securities/revalue`

- **Route Name**: `fx-hedging.securities.revalue`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\SecuritiesController@revalue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\RevaluePortfolioRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `record_year_end`: `['nullable', 'boolean']`
    - `prices`: `['nullable', 'array', 'max:500']`
    - `prices.*`: `['numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message('portfolio_revalued'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fx-hedging/sensitivity`

- **Route Name**: `fx-hedging.sensitivity`
- **Action**: `Modules\FxHedgingTreasury\Http\Controllers\FxExposureController@sensitivity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FxHedgingTreasury\Http\Requests\SensitivityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `horizon_months`: `['nullable', 'integer', 'min:1', 'max:36']`
    - `shocks`: `['required', 'array', 'min:1', 'max:12']`
    - `shocks.*`: `['required', 'numeric', 'min:-90', 'max:300']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($query), $this->message('sensitivity_computed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

