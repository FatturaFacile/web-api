# Modulo: DISTRIBUTION

Totale endpoint: **49**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/distribution/atp` | `distribution.atp` | `Modules\Distribution\Http\Controllers\ChannelController@atp` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/atp/matrix` | `distribution.atp.matrix` | `Modules\Distribution\Http\Controllers\ChannelController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/availability` | `distribution.availability` | `Modules\Distribution\Http\Controllers\TransferController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `PUT` | `/api/v1/distribution/channel-warehouses/{id}` | `distribution.channel-warehouses.update` | `Modules\Distribution\Http\Controllers\ChannelController@updateRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `DELETE` | `/api/v1/distribution/channel-warehouses/{id}` | `distribution.channel-warehouses.destroy` | `Modules\Distribution\Http\Controllers\ChannelController@destroyRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/channels` | `distribution.channels.index` | `Modules\Distribution\Http\Controllers\ChannelController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/channels` | `distribution.channels.store` | `Modules\Distribution\Http\Controllers\ChannelController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `PUT` | `/api/v1/distribution/channels/{id}` | `distribution.channels.update` | `Modules\Distribution\Http\Controllers\ChannelController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `DELETE` | `/api/v1/distribution/channels/{id}` | `distribution.channels.destroy` | `Modules\Distribution\Http\Controllers\ChannelController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/channels/{id}/warehouses` | `distribution.channels.rules` | `Modules\Distribution\Http\Controllers\ChannelController@rules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/channels/{id}/warehouses` | `distribution.channels.rules.store` | `Modules\Distribution\Http\Controllers\ChannelController@storeRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/consignment/returns` | `distribution.consignment.returns` | `Modules\Distribution\Http\Controllers\ConsignmentController@returnStock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/consignment/settlements` | `distribution.consignment.settlements` | `Modules\Distribution\Http\Controllers\ConsignmentController@settlements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/consignment/settlements` | `distribution.consignment.settle` | `Modules\Distribution\Http\Controllers\ConsignmentController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/consignment/stock` | `distribution.consignment.stock` | `Modules\Distribution\Http\Controllers\ConsignmentController@stock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/dashboard` | `distribution.dashboard` | `Modules\Distribution\Http\Controllers\LookupController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/drp/alerts` | `distribution.drp.alerts` | `Modules\Distribution\Http\Controllers\DrpController@alerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/drp/runs` | `distribution.drp.run` | `Modules\Distribution\Http\Controllers\DrpController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/drp/runs` | `distribution.drp.runs` | `Modules\Distribution\Http\Controllers\DrpController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/drp/runs/{id}` | `distribution.drp.show` | `Modules\Distribution\Http\Controllers\DrpController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/drp/runs/{id}/grid` | `distribution.drp.grid` | `Modules\Distribution\Http\Controllers\DrpController@grid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/in-transit` | `distribution.in-transit` | `Modules\Distribution\Http\Controllers\TransferController@inTransit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/lanes` | `distribution.lanes.index` | `Modules\Distribution\Http\Controllers\NetworkController@lanes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/lanes` | `distribution.lanes.store` | `Modules\Distribution\Http\Controllers\NetworkController@storeLane` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `PUT` | `/api/v1/distribution/lanes/{id}` | `distribution.lanes.update` | `Modules\Distribution\Http\Controllers\NetworkController@updateLane` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `DELETE` | `/api/v1/distribution/lanes/{id}` | `distribution.lanes.destroy` | `Modules\Distribution\Http\Controllers\NetworkController@destroyLane` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/lookups` | `distribution.lookups` | `Modules\Distribution\Http\Controllers\LookupController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/network/warehouses` | `distribution.network.warehouses` | `Modules\Distribution\Http\Controllers\NetworkController@warehouses` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `PUT` | `/api/v1/distribution/network/warehouses/{id}/profile` | `distribution.network.profile` | `Modules\Distribution\Http\Controllers\NetworkController@saveProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/proposals` | `distribution.proposals.index` | `Modules\Distribution\Http\Controllers\ReplenishmentController@proposals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/proposals/approve` | `distribution.proposals.approve` | `Modules\Distribution\Http\Controllers\ReplenishmentController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/proposals/generate` | `distribution.proposals.generate` | `Modules\Distribution\Http\Controllers\ReplenishmentController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/proposals/{id}` | `distribution.proposals.show` | `Modules\Distribution\Http\Controllers\ReplenishmentController@showProposal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `PUT` | `/api/v1/distribution/proposals/{id}` | `distribution.proposals.adjust` | `Modules\Distribution\Http\Controllers\ReplenishmentController@adjust` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/proposals/{id}/reject` | `distribution.proposals.reject` | `Modules\Distribution\Http\Controllers\ReplenishmentController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/replenishment-rules` | `distribution.rules.index` | `Modules\Distribution\Http\Controllers\ReplenishmentController@rules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/replenishment-rules` | `distribution.rules.store` | `Modules\Distribution\Http\Controllers\ReplenishmentController@storeRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/replenishment-rules/{id}` | `distribution.rules.show` | `Modules\Distribution\Http\Controllers\ReplenishmentController@showRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `PUT` | `/api/v1/distribution/replenishment-rules/{id}` | `distribution.rules.update` | `Modules\Distribution\Http\Controllers\ReplenishmentController@updateRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `DELETE` | `/api/v1/distribution/replenishment-rules/{id}` | `distribution.rules.destroy` | `Modules\Distribution\Http\Controllers\ReplenishmentController@destroyRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/threepl/reconciliations` | `distribution.threepl.index` | `Modules\Distribution\Http\Controllers\ConsignmentController@reconciliations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/threepl/reconciliations` | `distribution.threepl.reconcile` | `Modules\Distribution\Http\Controllers\ConsignmentController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/transfers` | `distribution.transfers.index` | `Modules\Distribution\Http\Controllers\TransferController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/transfers` | `distribution.transfers.store` | `Modules\Distribution\Http\Controllers\TransferController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `GET|HEAD` | `/api/v1/distribution/transfers/{id}` | `distribution.transfers.show` | `Modules\Distribution\Http\Controllers\TransferController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/transfers/{id}/approve` | `distribution.transfers.approve` | `Modules\Distribution\Http\Controllers\TransferController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/transfers/{id}/cancel` | `distribution.transfers.cancel` | `Modules\Distribution\Http\Controllers\TransferController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/transfers/{id}/dispatch` | `distribution.transfers.dispatch` | `Modules\Distribution\Http\Controllers\TransferController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |
| `POST` | `/api/v1/distribution/transfers/{id}/receive` | `distribution.transfers.receive` | `Modules\Distribution\Http\Controllers\TransferController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution, Modules\Distribution\Http\Middleware\RenderRuleViolations` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/distribution/atp`

- **Route Name**: `distribution.atp`
- **Action**: `Modules\Distribution\Http\Controllers\ChannelController@atp`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `stock_item_id`
  - `sales_channel_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ArrayResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/atp/matrix`

- **Route Name**: `distribution.atp.matrix`
- **Action**: `Modules\Distribution\Http\Controllers\ChannelController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `page` (default: `1`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ArrayResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/availability`

- **Route Name**: `distribution.availability`
- **Action**: `Modules\Distribution\Http\Controllers\TransferController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `stock_item_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($positions->snapshot((string) $request->input('warehouse_id'), (string) $request->input('stock_item_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/distribution/channel-warehouses/{id}`

- **Route Name**: `distribution.channel-warehouses.update`
- **Action**: `Modules\Distribution\Http\Controllers\ChannelController@updateRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\SaveChannelWarehouseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `allocation_mode`: `['required', 'string', Rule::in(AllocationMode::values())]`
    - `allocation_percentage`: `['nullable', 'numeric', 'min:0', 'max:100', 'required_if:allocation_mode,percentage']`
    - `fixed_reserve_qty`: `['nullable', 'numeric', 'min:0', 'required_if:allocation_mode,fixed_reserve']`
    - `priority_rank`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `include_in_transit`: `['sometimes', 'boolean']`
    - `exclude_consignment`: `['sometimes', 'boolean']`
    - `exclude_3pl`: `['sometimes', 'boolean']`
    - `safety_buffer_qty`: `['nullable', 'numeric', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\SalesChannelWarehouseResource`
  - `id`: `$this->id`
  - `sales_channel_id`: `$this->sales_channel_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `allocation_mode`: `$this->allocation_mode->value`
  - `allocation_percentage`: `$this->allocation_percentage`
  - `fixed_reserve_qty`: `$this->fixed_reserve_qty`
  - `priority_rank`: `$this->priority_rank`
  - `include_in_transit`: `$this->include_in_transit`
  - `exclude_consignment`: `$this->exclude_consignment`
  - `exclude_3pl`: `$this->exclude_3pl`
  - `safety_buffer_qty`: `$this->safety_buffer_qty`
  - `is_active`: `$this->is_active`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): array => ['id' => (string) $this->warehouse->id, 'code' => (string) $this->warehouse->code, 'name' => (string) $this->warehouse->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/distribution/channel-warehouses/{id}`

- **Route Name**: `distribution.channel-warehouses.destroy`
- **Action**: `Modules\Distribution\Http\Controllers\ChannelController@destroyRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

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

### `GET|HEAD /api/v1/distribution/channels`

- **Route Name**: `distribution.channels.index`
- **Action**: `Modules\Distribution\Http\Controllers\ChannelController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rules.warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/channels`

- **Route Name**: `distribution.channels.store`
- **Action**: `Modules\Distribution\Http\Controllers\ChannelController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\SaveSalesChannelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_\-]+$/', $this->tenantUnique('distribution_sales_channels', 'code', is_string($ignore) ? $ignore : null)]`
    - `name`: `['required', 'string', 'max:160']`
    - `channel_type`: `['required', 'string', Rule::in(ChannelType::values())]`
    - `priority`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `description`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\SalesChannelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `channel_type`: `$this->channel_type->value`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `description`: `$this->description`
  - `rules`: `$this->whenLoaded('rules', fn() => SalesChannelWarehouseResource::collection($this->rules))`
  - **Nested Resource `Modules\Distribution\Http\Resources\SalesChannelWarehouseResource`**:
    - `id`: `$this->id`
    - `sales_channel_id`: `$this->sales_channel_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `allocation_mode`: `$this->allocation_mode->value`
    - `allocation_percentage`: `$this->allocation_percentage`
    - `fixed_reserve_qty`: `$this->fixed_reserve_qty`
    - `priority_rank`: `$this->priority_rank`
    - `include_in_transit`: `$this->include_in_transit`
    - `exclude_consignment`: `$this->exclude_consignment`
    - `exclude_3pl`: `$this->exclude_3pl`
    - `safety_buffer_qty`: `$this->safety_buffer_qty`
    - `is_active`: `$this->is_active`
    - `warehouse`: `$this->whenLoaded('warehouse', fn(): array => ['id' => (string) $this->warehouse->id, 'code' => (string) $this->warehouse->code, 'name' => (string) $this->warehouse->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rules.warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/distribution/channels/{id}`

- **Route Name**: `distribution.channels.update`
- **Action**: `Modules\Distribution\Http\Controllers\ChannelController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\SaveSalesChannelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_\-]+$/', $this->tenantUnique('distribution_sales_channels', 'code', is_string($ignore) ? $ignore : null)]`
    - `name`: `['required', 'string', 'max:160']`
    - `channel_type`: `['required', 'string', Rule::in(ChannelType::values())]`
    - `priority`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `description`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\SalesChannelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `channel_type`: `$this->channel_type->value`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `description`: `$this->description`
  - `rules`: `$this->whenLoaded('rules', fn() => SalesChannelWarehouseResource::collection($this->rules))`
  - **Nested Resource `Modules\Distribution\Http\Resources\SalesChannelWarehouseResource`**:
    - `id`: `$this->id`
    - `sales_channel_id`: `$this->sales_channel_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `allocation_mode`: `$this->allocation_mode->value`
    - `allocation_percentage`: `$this->allocation_percentage`
    - `fixed_reserve_qty`: `$this->fixed_reserve_qty`
    - `priority_rank`: `$this->priority_rank`
    - `include_in_transit`: `$this->include_in_transit`
    - `exclude_consignment`: `$this->exclude_consignment`
    - `exclude_3pl`: `$this->exclude_3pl`
    - `safety_buffer_qty`: `$this->safety_buffer_qty`
    - `is_active`: `$this->is_active`
    - `warehouse`: `$this->whenLoaded('warehouse', fn(): array => ['id' => (string) $this->warehouse->id, 'code' => (string) $this->warehouse->code, 'name' => (string) $this->warehouse->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rules.warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/distribution/channels/{id}`

- **Route Name**: `distribution.channels.destroy`
- **Action**: `Modules\Distribution\Http\Controllers\ChannelController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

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

### `GET|HEAD /api/v1/distribution/channels/{id}/warehouses`

- **Route Name**: `distribution.channels.rules`
- **Action**: `Modules\Distribution\Http\Controllers\ChannelController@rules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Distribution\Http\Resources\SalesChannelWarehouseResource`
  - `id`: `$this->id`
  - `sales_channel_id`: `$this->sales_channel_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `allocation_mode`: `$this->allocation_mode->value`
  - `allocation_percentage`: `$this->allocation_percentage`
  - `fixed_reserve_qty`: `$this->fixed_reserve_qty`
  - `priority_rank`: `$this->priority_rank`
  - `include_in_transit`: `$this->include_in_transit`
  - `exclude_consignment`: `$this->exclude_consignment`
  - `exclude_3pl`: `$this->exclude_3pl`
  - `safety_buffer_qty`: `$this->safety_buffer_qty`
  - `is_active`: `$this->is_active`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): array => ['id' => (string) $this->warehouse->id, 'code' => (string) $this->warehouse->code, 'name' => (string) $this->warehouse->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/channels/{id}/warehouses`

- **Route Name**: `distribution.channels.rules.store`
- **Action**: `Modules\Distribution\Http\Controllers\ChannelController@storeRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\SaveChannelWarehouseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `allocation_mode`: `['required', 'string', Rule::in(AllocationMode::values())]`
    - `allocation_percentage`: `['nullable', 'numeric', 'min:0', 'max:100', 'required_if:allocation_mode,percentage']`
    - `fixed_reserve_qty`: `['nullable', 'numeric', 'min:0', 'required_if:allocation_mode,fixed_reserve']`
    - `priority_rank`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `include_in_transit`: `['sometimes', 'boolean']`
    - `exclude_consignment`: `['sometimes', 'boolean']`
    - `exclude_3pl`: `['sometimes', 'boolean']`
    - `safety_buffer_qty`: `['nullable', 'numeric', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\SalesChannelWarehouseResource`
  - `id`: `$this->id`
  - `sales_channel_id`: `$this->sales_channel_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `allocation_mode`: `$this->allocation_mode->value`
  - `allocation_percentage`: `$this->allocation_percentage`
  - `fixed_reserve_qty`: `$this->fixed_reserve_qty`
  - `priority_rank`: `$this->priority_rank`
  - `include_in_transit`: `$this->include_in_transit`
  - `exclude_consignment`: `$this->exclude_consignment`
  - `exclude_3pl`: `$this->exclude_3pl`
  - `safety_buffer_qty`: `$this->safety_buffer_qty`
  - `is_active`: `$this->is_active`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): array => ['id' => (string) $this->warehouse->id, 'code' => (string) $this->warehouse->code, 'name' => (string) $this->warehouse->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($channel->rules()->where('warehouse_id', $request->input('warehouse_id'))->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/consignment/returns`

- **Route Name**: `distribution.consignment.returns`
- **Action**: `Modules\Distribution\Http\Controllers\ConsignmentController@returnStock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `destination_warehouse_id`
  - `lines`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\ReturnConsignmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `destination_warehouse_id`: `['required', 'uuid', 'different:warehouse_id', $this->tenantExists('warehouses')]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ArrayResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/consignment/settlements`

- **Route Name**: `distribution.consignment.settlements`
- **Action**: `Modules\Distribution\Http\Controllers\ConsignmentController@settlements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `warehouse_id`
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'lines.item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/consignment/settlements`

- **Route Name**: `distribution.consignment.settle`
- **Action**: `Modules\Distribution\Http\Controllers\ConsignmentController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `lines`
  - `reference`
  - `settled_at`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\SettleConsignmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `reference`: `['nullable', 'string', 'max:120']`
    - `settled_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ConsignmentSettlementResource`
  - `id`: `$this->id`
  - `settlement_number`: `$this->settlement_number`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): array => ['id' => (string) $this->warehouse->id, 'code' => (string) $this->warehouse->code, 'name' => (string) $this->warehouse->name])`
  - `direction`: `$this->direction`
  - `status`: `$this->status->value`
  - `total_quantity`: `$this->total_quantity`
  - `total_value`: `$this->total_value`
  - `settled_at`: `$this->settled_at->toDateString()`
  - `reference`: `$this->reference`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['stock_item_id' => $line->stock_item_id, 'sku' => (string) $line->item?->sku, 'name' => (string) $line->item?->name, 'quantity' => $line->quantity, 'unit_price' => $line->unit_price, 'line_total' => $line->line_total])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/consignment/stock`

- **Route Name**: `distribution.consignment.stock`
- **Action**: `Modules\Distribution\Http\Controllers\ConsignmentController@stock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `direction`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ArrayResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/dashboard`

- **Route Name**: `distribution.dashboard`
- **Action**: `Modules\Distribution\Http\Controllers\LookupController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Distribution\Http\Resources\DrpRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `bucket_type`: `$this->bucket_type->value`
  - `horizon`: `$this->horizon`
  - `status`: `$this->status->value`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `summary`: `$this->summary ?? []`
  - `alerts`: `$this->whenLoaded('alerts', fn(): array => $this->alerts->map(static fn($alert): array => ['id' => $alert->id, 'type' => $alert->alert_type->value, 'severity' => $alert->severity, 'warehouse_id' => $alert->warehouse_id, 'stock_item_id' => $alert->stock_item_id, 'bucket_index' => $alert->bucket_index, 'transfer_order_id' => $alert->transfer_order_id, 'warehouse' => $summary($alert->warehouse), 'item' => $alert->item === null ? null : ['id' => $alert->item->id, 'sku' => $alert->item->sku, 'name' => $alert->item->name, 'uom' => $alert->item->uom], 'params' => $alert->params ?? []])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/drp/alerts`

- **Route Name**: `distribution.drp.alerts`
- **Action**: `Modules\Distribution\Http\Controllers\DrpController@alerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `run_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($alerts->map(static fn(DrpAlert $alert): array => ['id' => (string) $alert->id, 'type' => $alert->alert_type->value, 'severity' => $alert->severity, 'warehouse_id' => $alert->warehouse_id, 'stock_item_id' => $alert->stock_item_id, 'bucket_index' => $alert->bucket_index, 'transfer_order_id' => $alert->transfer_order_id, 'warehouse' => $alert->warehouse === null ? null : ['id' => (string) $alert->warehouse->id, 'code' => (string) $alert->warehouse->code, 'name' => (string) $alert->warehouse->name], 'item' => $alert->item === null ? null : ['id' => (string) $alert->item->id, 'sku' => (string)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/drp/runs`

- **Route Name**: `distribution.drp.run`
- **Action**: `Modules\Distribution\Http\Controllers\DrpController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `bucket_type`
  - `horizon`
  - `warehouse_ids` (default: `[]`)
  - `stock_item_ids` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\RunDrpRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bucket_type`: `['required', 'string', Rule::in(BucketType::values())]`
    - `horizon`: `['required', 'integer', 'min:1', 'max:60']`
    - `warehouse_ids`: `['sometimes', 'array', 'max:200']`
    - `warehouse_ids.*`: `['uuid', $this->tenantExists('warehouses')]`
    - `stock_item_ids`: `['sometimes', 'array', 'max:500']`
    - `stock_item_ids.*`: `['uuid', $this->tenantExists('stock_items')]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\DrpRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `bucket_type`: `$this->bucket_type->value`
  - `horizon`: `$this->horizon`
  - `status`: `$this->status->value`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `summary`: `$this->summary ?? []`
  - `alerts`: `$this->whenLoaded('alerts', fn(): array => $this->alerts->map(static fn($alert): array => ['id' => $alert->id, 'type' => $alert->alert_type->value, 'severity' => $alert->severity, 'warehouse_id' => $alert->warehouse_id, 'stock_item_id' => $alert->stock_item_id, 'bucket_index' => $alert->bucket_index, 'transfer_order_id' => $alert->transfer_order_id, 'warehouse' => $summary($alert->warehouse), 'item' => $alert->item === null ? null : ['id' => $alert->item->id, 'sku' => $alert->item->sku, 'name' => $alert->item->name, 'uom' => $alert->item->uom], 'params' => $alert->params ?? []])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['alerts.warehouse', 'alerts.item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/drp/runs`

- **Route Name**: `distribution.drp.runs`
- **Action**: `Modules\Distribution\Http\Controllers\DrpController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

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

### `GET|HEAD /api/v1/distribution/drp/runs/{id}`

- **Route Name**: `distribution.drp.show`
- **Action**: `Modules\Distribution\Http\Controllers\DrpController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Distribution\Http\Resources\DrpRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `bucket_type`: `$this->bucket_type->value`
  - `horizon`: `$this->horizon`
  - `status`: `$this->status->value`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `summary`: `$this->summary ?? []`
  - `alerts`: `$this->whenLoaded('alerts', fn(): array => $this->alerts->map(static fn($alert): array => ['id' => $alert->id, 'type' => $alert->alert_type->value, 'severity' => $alert->severity, 'warehouse_id' => $alert->warehouse_id, 'stock_item_id' => $alert->stock_item_id, 'bucket_index' => $alert->bucket_index, 'transfer_order_id' => $alert->transfer_order_id, 'warehouse' => $summary($alert->warehouse), 'item' => $alert->item === null ? null : ['id' => $alert->item->id, 'sku' => $alert->item->sku, 'name' => $alert->item->name, 'uom' => $alert->item->uom], 'params' => $alert->params ?? []])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['alerts.warehouse', 'alerts.item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/drp/runs/{id}/grid`

- **Route Name**: `distribution.drp.grid`
- **Action**: `Modules\Distribution\Http\Controllers\DrpController@grid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `warehouse_id`
  - `stock_item_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ArrayResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/in-transit`

- **Route Name**: `distribution.in-transit`
- **Action**: `Modules\Distribution\Http\Controllers\TransferController@inTransit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `stock_item_id`
  - `source_warehouse_id`
  - `destination_warehouse_id`
  - `lot_id`
  - `overdue`
  - `expected_to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ArrayResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/lanes`

- **Route Name**: `distribution.lanes.index`
- **Action**: `Modules\Distribution\Http\Controllers\NetworkController@lanes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `source_warehouse_id`
  - `destination_warehouse_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['sourceWarehouse', 'destinationWarehouse']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/lanes`

- **Route Name**: `distribution.lanes.store`
- **Action**: `Modules\Distribution\Http\Controllers\NetworkController@storeLane`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\SaveLaneRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `destination_warehouse_id`: `['required', 'uuid', 'different:source_warehouse_id', $this->tenantExists('warehouses'), Rule::unique('distribution_lanes', 'destination_warehouse_id')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('source_warehouse_id', $this->input('source_warehouse_id'))->where('transport_mode', $this->input('transport_mode', 'road'))->whereNull('deleted_at')->ignore(is_string($ignore) ? $ignore : null)]`
    - `lead_time_days`: `['required', 'integer', 'min:0', 'max:365']`
    - `lead_time_hours`: `['nullable', 'integer', 'min:0', 'max:23']`
    - `transport_mode`: `['nullable', 'string', Rule::in(TransportMode::values())]`
    - `cost_per_unit`: `['nullable', 'numeric', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\LaneResource`
  - `id`: `$this->id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `destination_warehouse_id`: `$this->destination_warehouse_id`
  - `lead_time_days`: `$this->lead_time_days`
  - `lead_time_hours`: `$this->lead_time_hours`
  - `transport_mode`: `$this->transport_mode->value`
  - `cost_per_unit`: `$this->cost_per_unit`
  - `is_active`: `$this->is_active`
  - `source_warehouse`: `$this->relationLoaded('sourceWarehouse') ? $summary($this->sourceWarehouse) : null`
  - `destination_warehouse`: `$this->relationLoaded('destinationWarehouse') ? $summary($this->destinationWarehouse) : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['sourceWarehouse', 'destinationWarehouse']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/distribution/lanes/{id}`

- **Route Name**: `distribution.lanes.update`
- **Action**: `Modules\Distribution\Http\Controllers\NetworkController@updateLane`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\SaveLaneRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `destination_warehouse_id`: `['required', 'uuid', 'different:source_warehouse_id', $this->tenantExists('warehouses'), Rule::unique('distribution_lanes', 'destination_warehouse_id')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('source_warehouse_id', $this->input('source_warehouse_id'))->where('transport_mode', $this->input('transport_mode', 'road'))->whereNull('deleted_at')->ignore(is_string($ignore) ? $ignore : null)]`
    - `lead_time_days`: `['required', 'integer', 'min:0', 'max:365']`
    - `lead_time_hours`: `['nullable', 'integer', 'min:0', 'max:23']`
    - `transport_mode`: `['nullable', 'string', Rule::in(TransportMode::values())]`
    - `cost_per_unit`: `['nullable', 'numeric', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\LaneResource`
  - `id`: `$this->id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `destination_warehouse_id`: `$this->destination_warehouse_id`
  - `lead_time_days`: `$this->lead_time_days`
  - `lead_time_hours`: `$this->lead_time_hours`
  - `transport_mode`: `$this->transport_mode->value`
  - `cost_per_unit`: `$this->cost_per_unit`
  - `is_active`: `$this->is_active`
  - `source_warehouse`: `$this->relationLoaded('sourceWarehouse') ? $summary($this->sourceWarehouse) : null`
  - `destination_warehouse`: `$this->relationLoaded('destinationWarehouse') ? $summary($this->destinationWarehouse) : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['sourceWarehouse', 'destinationWarehouse']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/distribution/lanes/{id}`

- **Route Name**: `distribution.lanes.destroy`
- **Action**: `Modules\Distribution\Http\Controllers\NetworkController@destroyLane`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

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

### `GET|HEAD /api/v1/distribution/lookups`

- **Route Name**: `distribution.lookups`
- **Action**: `Modules\Distribution\Http\Controllers\LookupController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['warehouse_roles' => WarehouseRole::values(), 'replenishment_policies' => ReplenishmentPolicy::values(), 'allocation_modes' => AllocationMode::values(), 'proposal_types' => ProposalType::values(), 'proposal_statuses' => ProposalStatus::values(), 'transport_modes' => TransportMode::values(), 'bucket_types' => BucketType::values(), 'channel_types' => ChannelType::values(), 'settlement_triggers' => SettlementTrigger::values(), 'billing_frequencies' => BillingFrequency::values(), 'warehouses' => $warehouses->map(static fn(Warehouse $warehouse): array => ['id' => (string)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/network/warehouses`

- **Route Name**: `distribution.network.warehouses`
- **Action**: `Modules\Distribution\Http\Controllers\NetworkController@warehouses`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\WarehouseProfileResource`
  - `warehouse_id`: `$this->warehouse_id`
  - `role`: `$this->role->value`
  - `parent_warehouse_id`: `$this->parent_warehouse_id`
  - `default_transit_warehouse_id`: `$this->default_transit_warehouse_id`
  - `third_party_partner_id`: `$this->third_party_partner_id`
  - `external_reference`: `$this->external_reference`
  - `settlement_trigger`: `$this->settlement_trigger?->value`
  - `billing_frequency`: `$this->billing_frequency?->value`
  - `max_consignment_days`: `$this->max_consignment_days`
  - `is_insured`: `$this->is_insured`
  - `counts_in_valuation`: `$this->counts_in_valuation`
  - `include_in_free_stock`: `$this->include_in_free_stock`
  - `is_blocked`: `$this->is_blocked`
  - `is_counting`: `$this->is_counting`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/distribution/network/warehouses/{id}/profile`

- **Route Name**: `distribution.network.profile`
- **Action**: `Modules\Distribution\Http\Controllers\NetworkController@saveProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\SaveWarehouseProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `role`: `['required', 'string', Rule::in(WarehouseRole::values())]`
    - `parent_warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `default_transit_warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `third_party_partner_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `external_reference`: `['nullable', 'string', 'max:120']`
    - `settlement_trigger`: `['nullable', 'string', Rule::in(SettlementTrigger::values())]`
    - `billing_frequency`: `['nullable', 'string', Rule::in(BillingFrequency::values())]`
    - `max_consignment_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `is_insured`: `['sometimes', 'boolean']`
    - `counts_in_valuation`: `['sometimes', 'boolean']`
    - `include_in_free_stock`: `['sometimes', 'boolean']`
    - `is_blocked`: `['sometimes', 'boolean']`
    - `is_counting`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\WarehouseProfileResource`
  - `warehouse_id`: `$this->warehouse_id`
  - `role`: `$this->role->value`
  - `parent_warehouse_id`: `$this->parent_warehouse_id`
  - `default_transit_warehouse_id`: `$this->default_transit_warehouse_id`
  - `third_party_partner_id`: `$this->third_party_partner_id`
  - `external_reference`: `$this->external_reference`
  - `settlement_trigger`: `$this->settlement_trigger?->value`
  - `billing_frequency`: `$this->billing_frequency?->value`
  - `max_consignment_days`: `$this->max_consignment_days`
  - `is_insured`: `$this->is_insured`
  - `counts_in_valuation`: `$this->counts_in_valuation`
  - `include_in_free_stock`: `$this->include_in_free_stock`
  - `is_blocked`: `$this->is_blocked`
  - `is_counting`: `$this->is_counting`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/proposals`

- **Route Name**: `distribution.proposals.index`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@proposals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `proposal_type`
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'sourceWarehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/proposals/approve`

- **Route Name**: `distribution.proposals.approve`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `transfer_status`
  - `ids`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\ApproveProposalsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ids`: `['required', 'array', 'min:1', 'max:500']`
    - `ids.*`: `['uuid', 'distinct', $this->tenantExists('distribution_replenishment_proposals')]`
    - `transfer_status`: `['required', 'string', Rule::in(['draft', 'approved'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ArrayResource`
  - `__raw__`: `(array) $this->resource`
- **JsonResource**: `Modules\Distribution\Http\Resources\ReplenishmentProposalResource`
  - `id`: `$this->id`
  - `proposal_type`: `$this->proposal_type->value`
  - `status`: `$this->status->value`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `suggested_quantity`: `$this->suggested_quantity`
  - `original_quantity`: `$this->original_quantity`
  - `uom`: `$this->whenLoaded('item', fn(): string => (string) $this->item->uom)`
  - `projected_stockout_date`: `$this->projected_stockout_date?->toDateString()`
  - `source_available_quantity`: `$this->source_available_quantity`
  - `shortfall_quantity`: `$this->shortfall_quantity`
  - `rule_id`: `$this->rule_id`
  - `transfer_order_id`: `$this->transfer_order_id`
  - `calculation`: `$this->calculation ?? []`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `warehouse`: `$this->relationLoaded('warehouse') ? $summary($this->warehouse) : null`
  - `source_warehouse`: `$this->relationLoaded('sourceWarehouse') ? $summary($this->sourceWarehouse) : null`
  - `item`: `$this->whenLoaded('item', fn(): array => ['id' => $this->item->id, 'sku' => $this->item->sku, 'name' => $this->item->name, 'uom' => $this->item->uom])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'sourceWarehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/proposals/generate`

- **Route Name**: `distribution.proposals.generate`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_ids` (default: `[]`)
  - `stock_item_ids` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\GenerateProposalsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_ids`: `['sometimes', 'array', 'max:200']`
    - `warehouse_ids.*`: `['uuid', $this->tenantExists('warehouses')]`
    - `stock_item_ids`: `['sometimes', 'array', 'max:500']`
    - `stock_item_ids.*`: `['uuid', $this->tenantExists('stock_items')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['created' => $result['created'], 'balancing' => $result['balancing'], 'shortfalls' => $result['shortfalls']], $this->message('proposals_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/proposals/{id}`

- **Route Name**: `distribution.proposals.show`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@showProposal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Distribution\Http\Resources\ReplenishmentProposalResource`
  - `id`: `$this->id`
  - `proposal_type`: `$this->proposal_type->value`
  - `status`: `$this->status->value`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `suggested_quantity`: `$this->suggested_quantity`
  - `original_quantity`: `$this->original_quantity`
  - `uom`: `$this->whenLoaded('item', fn(): string => (string) $this->item->uom)`
  - `projected_stockout_date`: `$this->projected_stockout_date?->toDateString()`
  - `source_available_quantity`: `$this->source_available_quantity`
  - `shortfall_quantity`: `$this->shortfall_quantity`
  - `rule_id`: `$this->rule_id`
  - `transfer_order_id`: `$this->transfer_order_id`
  - `calculation`: `$this->calculation ?? []`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `warehouse`: `$this->relationLoaded('warehouse') ? $summary($this->warehouse) : null`
  - `source_warehouse`: `$this->relationLoaded('sourceWarehouse') ? $summary($this->sourceWarehouse) : null`
  - `item`: `$this->whenLoaded('item', fn(): array => ['id' => $this->item->id, 'sku' => $this->item->sku, 'name' => $this->item->name, 'uom' => $this->item->uom])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'sourceWarehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/distribution/proposals/{id}`

- **Route Name**: `distribution.proposals.adjust`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@adjust`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `suggested_quantity`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\AdjustProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `suggested_quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ReplenishmentProposalResource`
  - `id`: `$this->id`
  - `proposal_type`: `$this->proposal_type->value`
  - `status`: `$this->status->value`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `suggested_quantity`: `$this->suggested_quantity`
  - `original_quantity`: `$this->original_quantity`
  - `uom`: `$this->whenLoaded('item', fn(): string => (string) $this->item->uom)`
  - `projected_stockout_date`: `$this->projected_stockout_date?->toDateString()`
  - `source_available_quantity`: `$this->source_available_quantity`
  - `shortfall_quantity`: `$this->shortfall_quantity`
  - `rule_id`: `$this->rule_id`
  - `transfer_order_id`: `$this->transfer_order_id`
  - `calculation`: `$this->calculation ?? []`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `warehouse`: `$this->relationLoaded('warehouse') ? $summary($this->warehouse) : null`
  - `source_warehouse`: `$this->relationLoaded('sourceWarehouse') ? $summary($this->sourceWarehouse) : null`
  - `item`: `$this->whenLoaded('item', fn(): array => ['id' => $this->item->id, 'sku' => $this->item->sku, 'name' => $this->item->name, 'uom' => $this->item->uom])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'sourceWarehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/proposals/{id}/reject`

- **Route Name**: `distribution.proposals.reject`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Distribution\Http\Resources\ReplenishmentProposalResource`
  - `id`: `$this->id`
  - `proposal_type`: `$this->proposal_type->value`
  - `status`: `$this->status->value`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `suggested_quantity`: `$this->suggested_quantity`
  - `original_quantity`: `$this->original_quantity`
  - `uom`: `$this->whenLoaded('item', fn(): string => (string) $this->item->uom)`
  - `projected_stockout_date`: `$this->projected_stockout_date?->toDateString()`
  - `source_available_quantity`: `$this->source_available_quantity`
  - `shortfall_quantity`: `$this->shortfall_quantity`
  - `rule_id`: `$this->rule_id`
  - `transfer_order_id`: `$this->transfer_order_id`
  - `calculation`: `$this->calculation ?? []`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `warehouse`: `$this->relationLoaded('warehouse') ? $summary($this->warehouse) : null`
  - `source_warehouse`: `$this->relationLoaded('sourceWarehouse') ? $summary($this->sourceWarehouse) : null`
  - `item`: `$this->whenLoaded('item', fn(): array => ['id' => $this->item->id, 'sku' => $this->item->sku, 'name' => $this->item->name, 'uom' => $this->item->uom])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'sourceWarehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/replenishment-rules`

- **Route Name**: `distribution.rules.index`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@rules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `warehouse_id`
  - `stock_item_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'sourceWarehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/replenishment-rules`

- **Route Name**: `distribution.rules.store`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@storeRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\SaveReplenishmentRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items'), Rule::unique('distribution_replenishment_rules', 'stock_item_id')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('warehouse_id', $this->input('warehouse_id'))->whereNull('deleted_at')->ignore(is_string($ignore) ? $ignore : null)]`
    - `policy`: `['required', 'string', Rule::in(ReplenishmentPolicy::values())]`
    - `source_warehouse_id`: `['nullable', 'uuid', 'different:warehouse_id', $this->tenantExists('warehouses')]`
    - `safety_stock`: `['nullable', 'numeric', 'min:0']`
    - `reorder_point`: `['nullable', 'numeric', 'min:0']`
    - `max_stock`: `['nullable', 'numeric', 'min:0', 'gte:reorder_point']`
    - `fixed_quantity`: `['nullable', 'numeric', 'min:0', 'required_if:policy,reorder_point_fixed_qty']`
    - `min_transfer_qty`: `['nullable', 'numeric', 'min:0']`
    - `transfer_multiple`: `['nullable', 'numeric', 'min:0']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `review_cycle_days`: `['nullable', 'integer', 'min:1', 'max:365', 'required_if:policy,periodic_review']`
    - `target_days_of_supply`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `priority`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ReplenishmentRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `policy`: `$this->policy->value`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `safety_stock`: `$this->safety_stock`
  - `reorder_point`: `$this->reorder_point`
  - `max_stock`: `$this->max_stock`
  - `fixed_quantity`: `$this->fixed_quantity`
  - `min_transfer_qty`: `$this->min_transfer_qty`
  - `transfer_multiple`: `$this->transfer_multiple`
  - `lead_time_days`: `$this->lead_time_days`
  - `review_cycle_days`: `$this->review_cycle_days`
  - `target_days_of_supply`: `$this->target_days_of_supply`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `warehouse`: `$this->relationLoaded('warehouse') ? $summary($this->warehouse) : null`
  - `source_warehouse`: `$this->relationLoaded('sourceWarehouse') ? $summary($this->sourceWarehouse) : null`
  - `item`: `$this->whenLoaded('item', fn(): array => ['id' => $this->item->id, 'sku' => $this->item->sku, 'name' => $this->item->name, 'uom' => $this->item->uom])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'sourceWarehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/replenishment-rules/{id}`

- **Route Name**: `distribution.rules.show`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@showRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Distribution\Http\Resources\ReplenishmentRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `policy`: `$this->policy->value`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `safety_stock`: `$this->safety_stock`
  - `reorder_point`: `$this->reorder_point`
  - `max_stock`: `$this->max_stock`
  - `fixed_quantity`: `$this->fixed_quantity`
  - `min_transfer_qty`: `$this->min_transfer_qty`
  - `transfer_multiple`: `$this->transfer_multiple`
  - `lead_time_days`: `$this->lead_time_days`
  - `review_cycle_days`: `$this->review_cycle_days`
  - `target_days_of_supply`: `$this->target_days_of_supply`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `warehouse`: `$this->relationLoaded('warehouse') ? $summary($this->warehouse) : null`
  - `source_warehouse`: `$this->relationLoaded('sourceWarehouse') ? $summary($this->sourceWarehouse) : null`
  - `item`: `$this->whenLoaded('item', fn(): array => ['id' => $this->item->id, 'sku' => $this->item->sku, 'name' => $this->item->name, 'uom' => $this->item->uom])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'sourceWarehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/distribution/replenishment-rules/{id}`

- **Route Name**: `distribution.rules.update`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@updateRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\SaveReplenishmentRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items'), Rule::unique('distribution_replenishment_rules', 'stock_item_id')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('warehouse_id', $this->input('warehouse_id'))->whereNull('deleted_at')->ignore(is_string($ignore) ? $ignore : null)]`
    - `policy`: `['required', 'string', Rule::in(ReplenishmentPolicy::values())]`
    - `source_warehouse_id`: `['nullable', 'uuid', 'different:warehouse_id', $this->tenantExists('warehouses')]`
    - `safety_stock`: `['nullable', 'numeric', 'min:0']`
    - `reorder_point`: `['nullable', 'numeric', 'min:0']`
    - `max_stock`: `['nullable', 'numeric', 'min:0', 'gte:reorder_point']`
    - `fixed_quantity`: `['nullable', 'numeric', 'min:0', 'required_if:policy,reorder_point_fixed_qty']`
    - `min_transfer_qty`: `['nullable', 'numeric', 'min:0']`
    - `transfer_multiple`: `['nullable', 'numeric', 'min:0']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `review_cycle_days`: `['nullable', 'integer', 'min:1', 'max:365', 'required_if:policy,periodic_review']`
    - `target_days_of_supply`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `priority`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ReplenishmentRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `policy`: `$this->policy->value`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `safety_stock`: `$this->safety_stock`
  - `reorder_point`: `$this->reorder_point`
  - `max_stock`: `$this->max_stock`
  - `fixed_quantity`: `$this->fixed_quantity`
  - `min_transfer_qty`: `$this->min_transfer_qty`
  - `transfer_multiple`: `$this->transfer_multiple`
  - `lead_time_days`: `$this->lead_time_days`
  - `review_cycle_days`: `$this->review_cycle_days`
  - `target_days_of_supply`: `$this->target_days_of_supply`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `warehouse`: `$this->relationLoaded('warehouse') ? $summary($this->warehouse) : null`
  - `source_warehouse`: `$this->relationLoaded('sourceWarehouse') ? $summary($this->sourceWarehouse) : null`
  - `item`: `$this->whenLoaded('item', fn(): array => ['id' => $this->item->id, 'sku' => $this->item->sku, 'name' => $this->item->name, 'uom' => $this->item->uom])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'sourceWarehouse', 'item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/distribution/replenishment-rules/{id}`

- **Route Name**: `distribution.rules.destroy`
- **Action**: `Modules\Distribution\Http\Controllers\ReplenishmentController@destroyRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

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

### `GET|HEAD /api/v1/distribution/threepl/reconciliations`

- **Route Name**: `distribution.threepl.index`
- **Action**: `Modules\Distribution\Http\Controllers\ConsignmentController@reconciliations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/threepl/reconciliations`

- **Route Name**: `distribution.threepl.reconcile`
- **Action**: `Modules\Distribution\Http\Controllers\ConsignmentController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `lines`
  - `external_reference`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\ReconcileThreePlRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `external_reference`: `['nullable', 'string', 'max:120']`
    - `lines`: `['required', 'array', 'min:1', 'max:1000']`
    - `lines.*.stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `lines.*.external_quantity`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ThreePlReconciliationResource`
  - `id`: `$this->id`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): array => ['id' => (string) $this->warehouse->id, 'code' => (string) $this->warehouse->code, 'name' => (string) $this->warehouse->name])`
  - `external_reference`: `$this->external_reference`
  - `status`: `$this->status`
  - `lines`: `$this->lines`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/transfers`

- **Route Name**: `distribution.transfers.index`
- **Action**: `Modules\Distribution\Http\Controllers\TransferController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `warehouse_id`
  - `q`
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DistributionFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `proposal_type`: `['sometimes', 'nullable', 'string', Rule::in(['replenishment', 'balancing'])]`
    - `direction`: `['sometimes', 'nullable', 'string', Rule::in(['out', 'in'])]`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `source_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `destination_warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid']`
    - `lot_id`: `['sometimes', 'nullable', 'uuid']`
    - `sales_channel_id`: `['sometimes', 'nullable', 'uuid']`
    - `run_id`: `['sometimes', 'nullable', 'uuid']`
    - `overdue`: `['sometimes', 'boolean']`
    - `expected_to`: `['sometimes', 'nullable', 'date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Distribution\Http\Resources\ArrayResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->presenter->orders()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/transfers`

- **Route Name**: `distribution.transfers.store`
- **Action**: `Modules\Distribution\Http\Controllers\TransferController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `source_warehouse_id`
  - `destination_warehouse_id`
  - `lines`
  - `requested_date`
  - `notes`
  - `auto_approve`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\StoreTransferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `destination_warehouse_id`: `['required', 'uuid', 'different:source_warehouse_id', $this->tenantExists('warehouses')]`
    - `requested_date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `auto_approve`: `['sometimes', 'boolean']`
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `lines.*.lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/distribution/transfers/{id}`

- **Route Name**: `distribution.transfers.show`
- **Action**: `Modules\Distribution\Http\Controllers\TransferController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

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

### `POST /api/v1/distribution/transfers/{id}/approve`

- **Route Name**: `distribution.transfers.approve`
- **Action**: `Modules\Distribution\Http\Controllers\TransferController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/transfers/{id}/cancel`

- **Route Name**: `distribution.transfers.cancel`
- **Action**: `Modules\Distribution\Http\Controllers\TransferController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/transfers/{id}/dispatch`

- **Route Name**: `distribution.transfers.dispatch`
- **Action**: `Modules\Distribution\Http\Controllers\TransferController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\DispatchTransferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `carrier`: `['nullable', 'string', 'max:120']`
    - `tracking_number`: `['nullable', 'string', 'max:120']`
    - `ddt_reference`: `['nullable', 'string', 'max:120']`
    - `expected_arrival_date`: `['nullable', 'date', 'after_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->dispatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/distribution/transfers/{id}/receive`

- **Route Name**: `distribution.transfers.receive`
- **Action**: `Modules\Distribution\Http\Controllers\TransferController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:distribution`, `Modules\Distribution\Http\Middleware\RenderRuleViolations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `lines` (default: `[]`)
  - `final`
  - `resolution`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Distribution\Http\Requests\ReceiveTransferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['sometimes', 'array', 'max:500']`
    - `lines.*.line_id`: `['required', 'uuid', 'distinct', $this->tenantExists('transfer_order_lines')]`
    - `lines.*.quantity`: `['required', 'numeric', 'min:0']`
    - `lines.*.damaged_quantity`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.destination_bin_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `final`: `['sometimes', 'boolean']`
    - `resolution`: `['nullable', 'string', Rule::in(TransferWorkflowService::RESOLUTIONS)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

