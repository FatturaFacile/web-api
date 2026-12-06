# Modulo: RETURNABLE TRANSPORT ITEMS

Totale endpoint: **54**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/public/rti-portal/dictionary` | `rti.portal.dictionary` | `Modules\ReturnableTransportItems\Http\Controllers\PortalController@dictionary` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/public/rti-portal/{token}` | `rti.portal.statement` | `Modules\ReturnableTransportItems\Http\Controllers\PortalController@statement` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/public/rti-portal/{token}/pickup-requests` | `rti.portal.pickups` | `Modules\ReturnableTransportItems\Http\Controllers\PortalController@pickups` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/public/rti-portal/{token}/pickup-requests` | `rti.portal.pickups.store` | `Modules\ReturnableTransportItems\Http\Controllers\PortalController@requestPickup` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/rti/balances` | `rti.balances.index` | `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@balances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/billings` | `rti.billings.index` | `Modules\ReturnableTransportItems\Http\Controllers\BillingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/billings/generate` | `rti.billings.generate` | `Modules\ReturnableTransportItems\Http\Controllers\BillingController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/billings/preview` | `rti.billings.preview` | `Modules\ReturnableTransportItems\Http\Controllers\BillingController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/billings/{id}` | `rti.billings.show` | `Modules\ReturnableTransportItems\Http\Controllers\BillingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/billings/{id}/approve` | `rti.billings.approve` | `Modules\ReturnableTransportItems\Http\Controllers\BillingController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/billings/{id}/cancel` | `rti.billings.cancel` | `Modules\ReturnableTransportItems\Http\Controllers\BillingController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/billings/{id}/invoice` | `rti.billings.invoice` | `Modules\ReturnableTransportItems\Http\Controllers\BillingController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/container-types` | `rti.container-types.index` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@types` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/container-types` | `rti.container-types.store` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@storeType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/container-types/{id}` | `rti.container-types.show` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@showType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `PUT` | `/api/v1/rti/container-types/{id}` | `rti.container-types.update` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@updateType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `DELETE` | `/api/v1/rti/container-types/{id}` | `rti.container-types.destroy` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@destroyType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/dashboard` | `rti.dashboard` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/deposits` | `rti.deposits.index` | `Modules\ReturnableTransportItems\Http\Controllers\DepositController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/deposits/balances` | `rti.deposits.balances` | `Modules\ReturnableTransportItems\Http\Controllers\DepositController@balances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/movements` | `rti.movements.index` | `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/movements/adjust` | `rti.movements.adjust` | `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@adjust` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/movements/dispatch` | `rti.movements.dispatch` | `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/movements/lost` | `rti.movements.lost` | `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@lost` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/movements/return` | `rti.movements.return` | `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/movements/transfer` | `rti.movements.transfer` | `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@transfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/movements/{id}` | `rti.movements.show` | `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/pickup-requests` | `rti.pickup-requests.index` | `Modules\ReturnableTransportItems\Http\Controllers\PickupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/pickup-requests` | `rti.pickup-requests.store` | `Modules\ReturnableTransportItems\Http\Controllers\PickupController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/pickup-requests/{id}` | `rti.pickup-requests.show` | `Modules\ReturnableTransportItems\Http\Controllers\PickupController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/pickup-requests/{id}/cancel` | `rti.pickup-requests.cancel` | `Modules\ReturnableTransportItems\Http\Controllers\PickupController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/pickup-requests/{id}/complete` | `rti.pickup-requests.complete` | `Modules\ReturnableTransportItems\Http\Controllers\PickupController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/pickup-requests/{id}/schedule` | `rti.pickup-requests.schedule` | `Modules\ReturnableTransportItems\Http\Controllers\PickupController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/rules` | `rti.rules.index` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@rules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/rules` | `rti.rules.store` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@storeRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/rules/resolve` | `rti.rules.resolve` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/rules/{id}` | `rti.rules.show` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@showRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `PUT` | `/api/v1/rti/rules/{id}` | `rti.rules.update` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@updateRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `DELETE` | `/api/v1/rti/rules/{id}` | `rti.rules.destroy` | `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@destroyRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/sanitation/cycles` | `rti.sanitation.cycles.index` | `Modules\ReturnableTransportItems\Http\Controllers\SanitationController@cycles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/sanitation/cycles` | `rti.sanitation.cycles.open` | `Modules\ReturnableTransportItems\Http\Controllers\SanitationController@open` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/sanitation/cycles/{id}/complete` | `rti.sanitation.cycles.complete` | `Modules\ReturnableTransportItems\Http\Controllers\SanitationController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/sanitation/cycles/{id}/start` | `rti.sanitation.cycles.start` | `Modules\ReturnableTransportItems\Http\Controllers\SanitationController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/sanitation/queue` | `rti.sanitation.queue` | `Modules\ReturnableTransportItems\Http\Controllers\SanitationController@queue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/statements/{counterpartyType}/{counterpartyId}` | `rti.statements.show` | `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@statement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/statements/{counterpartyType}/{counterpartyId}/send` | `rti.statements.send` | `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@sendStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/units` | `rti.units.index` | `Modules\ReturnableTransportItems\Http\Controllers\UnitController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/units` | `rti.units.store` | `Modules\ReturnableTransportItems\Http\Controllers\UnitController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `POST` | `/api/v1/rti/units/generate` | `rti.units.generate` | `Modules\ReturnableTransportItems\Http\Controllers\UnitController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/units/scan/{code}` | `rti.units.scan` | `Modules\ReturnableTransportItems\Http\Controllers\UnitController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/units/{id}` | `rti.units.show` | `Modules\ReturnableTransportItems\Http\Controllers\UnitController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `PUT` | `/api/v1/rti/units/{id}` | `rti.units.update` | `Modules\ReturnableTransportItems\Http\Controllers\UnitController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `DELETE` | `/api/v1/rti/units/{id}` | `rti.units.destroy` | `Modules\ReturnableTransportItems\Http\Controllers\UnitController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |
| `GET|HEAD` | `/api/v1/rti/units/{id}/timeline` | `rti.units.timeline` | `Modules\ReturnableTransportItems\Http\Controllers\UnitController@timeline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/public/rti-portal/dictionary`

- **Route Name**: `rti.portal.dictionary`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\PortalController@dictionary`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `successResponse($dictionary->phrases(app()->getLocale(), 'RTI.PORTAL.'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/rti-portal/{token}`

- **Route Name**: `rti.portal.statement`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\PortalController@statement`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($portal->withToken($token, fn(CounterpartyType $type, string $id): array => $statements->statement($type, $id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/rti-portal/{token}/pickup-requests`

- **Route Name**: `rti.portal.pickups`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\PortalController@pickups`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Application\Services\PickupRequestService`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\PickupResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `preferred_time_window`: `$this->preferred_time_window`
  - `items`: `$this->items`
  - `notes`: `$this->notes`
  - `public_token`: `$this->public_token`
  - `route_reference`: `$this->route_reference`
  - `requested_via`: `$this->requested_via`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `requested_pickup_date`: `$this->requested_pickup_date->toDateString()`
  - `scheduled_for`: `$this->scheduled_for?->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/rti-portal/{token}/pickup-requests`

- **Route Name**: `rti.portal.pickups.store`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\PortalController@requestPickup`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\PortalPickupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->pickupBodyRules();`
- **FormRequest**: `Modules\ReturnableTransportItems\Application\Services\PickupRequestService`

#### Response Schema (Status: 201, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\PickupResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `preferred_time_window`: `$this->preferred_time_window`
  - `items`: `$this->items`
  - `notes`: `$this->notes`
  - `public_token`: `$this->public_token`
  - `route_reference`: `$this->route_reference`
  - `requested_via`: `$this->requested_via`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `requested_pickup_date`: `$this->requested_pickup_date->toDateString()`
  - `scheduled_for`: `$this->scheduled_for?->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/balances`

- **Route Name**: `rti.balances.index`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@balances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\BalanceResource`
  - `id`: `$this->id`
  - `counterparty_id`: `$this->counterparty_id`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `quantity_in_custody`: `$this->quantity_in_custody`
  - `serialized_units_count`: `$this->serialized_units_count`
  - `overdue_quantity`: `$this->overdue_quantity`
  - `accrued_unbilled_demurrage`: `$this->accrued_unbilled_demurrage`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `last_movement_at`: `$this->last_movement_at?->toIso8601String()`
  - `last_statement_sent_at`: `$this->last_statement_sent_at?->toIso8601String()`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `container_type_code`: `$this->relationLoaded('type') ? $this->type?->code : null`
  - `container_type_name`: `$this->relationLoaded('type') ? $this->type?->name : null`
  - `currency`: `$this->relationLoaded('type') ? $this->type?->currency : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/billings`

- **Route Name**: `rti.billings.index`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\BillingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/billings/generate`

- **Route Name**: `rti.billings.generate`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\BillingController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\BillingRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `$this->contactRule(false)`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\BillingResource`
  - `id`: `$this->id`
  - `billing_number`: `$this->billing_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `tax_rate`: `$this->tax_rate`
  - `total_amount`: `$this->total_amount`
  - `currency`: `$this->currency`
  - `generated_invoice_id`: `$this->generated_invoice_id`
  - `generated_invoice_number`: `$this->generated_invoice_number`
  - `approved_by_user_id`: `$this->approved_by_user_id`
  - `notes`: `$this->notes`
  - `billing_type`: `$this->billing_type->value`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines_count`: `$this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : null)`
  - `lines`: `$this->relationLoaded('lines') ? BillingLineResource::collection($this->lines) : null`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\BillingLineResource`**:
    - `id`: `$this->id`
    - `billing_id`: `$this->billing_id`
    - `movement_id`: `$this->movement_id`
    - `allocation_id`: `$this->allocation_id`
    - `rti_serialized_unit_id`: `$this->rti_serialized_unit_id`
    - `rti_container_type_id`: `$this->rti_container_type_id`
    - `description`: `$this->description`
    - `days_held`: `$this->days_held`
    - `free_days_deducted`: `$this->free_days_deducted`
    - `billable_days`: `$this->billable_days`
    - `daily_rate`: `$this->daily_rate`
    - `quantity`: `$this->quantity`
    - `line_total`: `$this->line_total`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/rti/billings/preview`

- **Route Name**: `rti.billings.preview`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\BillingController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\BillingRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `$this->contactRule(false)`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['period_start' => $data['period_start'], 'period_end' => $data['period_end'], 'groups' => $groups, 'total_by_currency' => $this->totals($groups)], $this->message('billing_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/billings/{id}`

- **Route Name**: `rti.billings.show`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\BillingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\BillingResource`
  - `id`: `$this->id`
  - `billing_number`: `$this->billing_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `tax_rate`: `$this->tax_rate`
  - `total_amount`: `$this->total_amount`
  - `currency`: `$this->currency`
  - `generated_invoice_id`: `$this->generated_invoice_id`
  - `generated_invoice_number`: `$this->generated_invoice_number`
  - `approved_by_user_id`: `$this->approved_by_user_id`
  - `notes`: `$this->notes`
  - `billing_type`: `$this->billing_type->value`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines_count`: `$this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : null)`
  - `lines`: `$this->relationLoaded('lines') ? BillingLineResource::collection($this->lines) : null`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\BillingLineResource`**:
    - `id`: `$this->id`
    - `billing_id`: `$this->billing_id`
    - `movement_id`: `$this->movement_id`
    - `allocation_id`: `$this->allocation_id`
    - `rti_serialized_unit_id`: `$this->rti_serialized_unit_id`
    - `rti_container_type_id`: `$this->rti_container_type_id`
    - `description`: `$this->description`
    - `days_held`: `$this->days_held`
    - `free_days_deducted`: `$this->free_days_deducted`
    - `billable_days`: `$this->billable_days`
    - `daily_rate`: `$this->daily_rate`
    - `quantity`: `$this->quantity`
    - `line_total`: `$this->line_total`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/billings/{id}/approve`

- **Route Name**: `rti.billings.approve`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\BillingController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\BillingResource`
  - `id`: `$this->id`
  - `billing_number`: `$this->billing_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `tax_rate`: `$this->tax_rate`
  - `total_amount`: `$this->total_amount`
  - `currency`: `$this->currency`
  - `generated_invoice_id`: `$this->generated_invoice_id`
  - `generated_invoice_number`: `$this->generated_invoice_number`
  - `approved_by_user_id`: `$this->approved_by_user_id`
  - `notes`: `$this->notes`
  - `billing_type`: `$this->billing_type->value`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines_count`: `$this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : null)`
  - `lines`: `$this->relationLoaded('lines') ? BillingLineResource::collection($this->lines) : null`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\BillingLineResource`**:
    - `id`: `$this->id`
    - `billing_id`: `$this->billing_id`
    - `movement_id`: `$this->movement_id`
    - `allocation_id`: `$this->allocation_id`
    - `rti_serialized_unit_id`: `$this->rti_serialized_unit_id`
    - `rti_container_type_id`: `$this->rti_container_type_id`
    - `description`: `$this->description`
    - `days_held`: `$this->days_held`
    - `free_days_deducted`: `$this->free_days_deducted`
    - `billable_days`: `$this->billable_days`
    - `daily_rate`: `$this->daily_rate`
    - `quantity`: `$this->quantity`
    - `line_total`: `$this->line_total`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/billings/{id}/cancel`

- **Route Name**: `rti.billings.cancel`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\BillingController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\BillingResource`
  - `id`: `$this->id`
  - `billing_number`: `$this->billing_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `tax_rate`: `$this->tax_rate`
  - `total_amount`: `$this->total_amount`
  - `currency`: `$this->currency`
  - `generated_invoice_id`: `$this->generated_invoice_id`
  - `generated_invoice_number`: `$this->generated_invoice_number`
  - `approved_by_user_id`: `$this->approved_by_user_id`
  - `notes`: `$this->notes`
  - `billing_type`: `$this->billing_type->value`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines_count`: `$this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : null)`
  - `lines`: `$this->relationLoaded('lines') ? BillingLineResource::collection($this->lines) : null`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\BillingLineResource`**:
    - `id`: `$this->id`
    - `billing_id`: `$this->billing_id`
    - `movement_id`: `$this->movement_id`
    - `allocation_id`: `$this->allocation_id`
    - `rti_serialized_unit_id`: `$this->rti_serialized_unit_id`
    - `rti_container_type_id`: `$this->rti_container_type_id`
    - `description`: `$this->description`
    - `days_held`: `$this->days_held`
    - `free_days_deducted`: `$this->free_days_deducted`
    - `billable_days`: `$this->billable_days`
    - `daily_rate`: `$this->daily_rate`
    - `quantity`: `$this->quantity`
    - `line_total`: `$this->line_total`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/billings/{id}/invoice`

- **Route Name**: `rti.billings.invoice`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\BillingController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\BillingResource`
  - `id`: `$this->id`
  - `billing_number`: `$this->billing_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `tax_rate`: `$this->tax_rate`
  - `total_amount`: `$this->total_amount`
  - `currency`: `$this->currency`
  - `generated_invoice_id`: `$this->generated_invoice_id`
  - `generated_invoice_number`: `$this->generated_invoice_number`
  - `approved_by_user_id`: `$this->approved_by_user_id`
  - `notes`: `$this->notes`
  - `billing_type`: `$this->billing_type->value`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines_count`: `$this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : null)`
  - `lines`: `$this->relationLoaded('lines') ? BillingLineResource::collection($this->lines) : null`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\BillingLineResource`**:
    - `id`: `$this->id`
    - `billing_id`: `$this->billing_id`
    - `movement_id`: `$this->movement_id`
    - `allocation_id`: `$this->allocation_id`
    - `rti_serialized_unit_id`: `$this->rti_serialized_unit_id`
    - `rti_container_type_id`: `$this->rti_container_type_id`
    - `description`: `$this->description`
    - `days_held`: `$this->days_held`
    - `free_days_deducted`: `$this->free_days_deducted`
    - `billable_days`: `$this->billable_days`
    - `daily_rate`: `$this->daily_rate`
    - `quantity`: `$this->quantity`
    - `line_total`: `$this->line_total`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/container-types`

- **Route Name**: `rti.container-types.index`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@types`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/container-types`

- **Route Name**: `rti.container-types.store`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@storeType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\SaveContainerTypeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('rti_container_types', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `category`: `[$required, Rule::in(ContainerCategory::values())]`
    - `tracking_mode`: `[$required, Rule::in(TrackingMode::values())]`
    - `pool_provider`: `['nullable', 'string', 'max:40']`
    - `tare_weight_kg`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `capacity_liters`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `dimensions_cm`: `['nullable', 'string', 'max:60']`
    - `replacement_value`: `['sometimes', 'numeric', 'min:0', 'max:100000000']`
    - `deposit_amount`: `['sometimes', 'numeric', 'min:0', 'max:100000000']`
    - `currency`: `['sometimes', 'string', 'size:3', Rule::in(['EUR', 'CHF', 'USD', 'GBP', 'eur', 'chf', 'usd', 'gbp'])]`
    - `default_free_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `default_daily_demurrage_rate`: `['sometimes', 'numeric', 'min:0', 'max:100000']`
    - `billing_cycle`: `['sometimes', Rule::in(BillingCycle::values())]`
    - `requires_sanitation_on_return`: `['sometimes', 'boolean']`
    - `max_uses_before_sanitation`: `['sometimes', 'integer', 'min:0', 'max:10000']`
    - `requires_periodic_inspection`: `['sometimes', 'boolean']`
    - `inspection_interval_months`: `['nullable', 'integer', 'min:1', 'max:240']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\ContainerTypeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `pool_provider`: `$this->pool_provider`
  - `tare_weight_kg`: `$this->tare_weight_kg`
  - `capacity_liters`: `$this->capacity_liters`
  - `dimensions_cm`: `$this->dimensions_cm`
  - `replacement_value`: `$this->replacement_value`
  - `deposit_amount`: `$this->deposit_amount`
  - `currency`: `$this->currency`
  - `default_free_days`: `$this->default_free_days`
  - `default_daily_demurrage_rate`: `$this->default_daily_demurrage_rate`
  - `requires_sanitation_on_return`: `$this->requires_sanitation_on_return`
  - `max_uses_before_sanitation`: `$this->max_uses_before_sanitation`
  - `requires_periodic_inspection`: `$this->requires_periodic_inspection`
  - `inspection_interval_months`: `$this->inspection_interval_months`
  - `is_active`: `$this->is_active`
  - `category`: `$this->category->value`
  - `tracking_mode`: `$this->tracking_mode->value`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `units_count`: `$this->units_count ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/container-types/{id}`

- **Route Name**: `rti.container-types.show`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@showType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\ContainerTypeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `pool_provider`: `$this->pool_provider`
  - `tare_weight_kg`: `$this->tare_weight_kg`
  - `capacity_liters`: `$this->capacity_liters`
  - `dimensions_cm`: `$this->dimensions_cm`
  - `replacement_value`: `$this->replacement_value`
  - `deposit_amount`: `$this->deposit_amount`
  - `currency`: `$this->currency`
  - `default_free_days`: `$this->default_free_days`
  - `default_daily_demurrage_rate`: `$this->default_daily_demurrage_rate`
  - `requires_sanitation_on_return`: `$this->requires_sanitation_on_return`
  - `max_uses_before_sanitation`: `$this->max_uses_before_sanitation`
  - `requires_periodic_inspection`: `$this->requires_periodic_inspection`
  - `inspection_interval_months`: `$this->inspection_interval_months`
  - `is_active`: `$this->is_active`
  - `category`: `$this->category->value`
  - `tracking_mode`: `$this->tracking_mode->value`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `units_count`: `$this->units_count ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/rti/container-types/{id}`

- **Route Name**: `rti.container-types.update`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@updateType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\SaveContainerTypeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('rti_container_types', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `category`: `[$required, Rule::in(ContainerCategory::values())]`
    - `tracking_mode`: `[$required, Rule::in(TrackingMode::values())]`
    - `pool_provider`: `['nullable', 'string', 'max:40']`
    - `tare_weight_kg`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `capacity_liters`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `dimensions_cm`: `['nullable', 'string', 'max:60']`
    - `replacement_value`: `['sometimes', 'numeric', 'min:0', 'max:100000000']`
    - `deposit_amount`: `['sometimes', 'numeric', 'min:0', 'max:100000000']`
    - `currency`: `['sometimes', 'string', 'size:3', Rule::in(['EUR', 'CHF', 'USD', 'GBP', 'eur', 'chf', 'usd', 'gbp'])]`
    - `default_free_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `default_daily_demurrage_rate`: `['sometimes', 'numeric', 'min:0', 'max:100000']`
    - `billing_cycle`: `['sometimes', Rule::in(BillingCycle::values())]`
    - `requires_sanitation_on_return`: `['sometimes', 'boolean']`
    - `max_uses_before_sanitation`: `['sometimes', 'integer', 'min:0', 'max:10000']`
    - `requires_periodic_inspection`: `['sometimes', 'boolean']`
    - `inspection_interval_months`: `['nullable', 'integer', 'min:1', 'max:240']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\ContainerTypeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `pool_provider`: `$this->pool_provider`
  - `tare_weight_kg`: `$this->tare_weight_kg`
  - `capacity_liters`: `$this->capacity_liters`
  - `dimensions_cm`: `$this->dimensions_cm`
  - `replacement_value`: `$this->replacement_value`
  - `deposit_amount`: `$this->deposit_amount`
  - `currency`: `$this->currency`
  - `default_free_days`: `$this->default_free_days`
  - `default_daily_demurrage_rate`: `$this->default_daily_demurrage_rate`
  - `requires_sanitation_on_return`: `$this->requires_sanitation_on_return`
  - `max_uses_before_sanitation`: `$this->max_uses_before_sanitation`
  - `requires_periodic_inspection`: `$this->requires_periodic_inspection`
  - `inspection_interval_months`: `$this->inspection_interval_months`
  - `is_active`: `$this->is_active`
  - `category`: `$this->category->value`
  - `tracking_mode`: `$this->tracking_mode->value`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `units_count`: `$this->units_count ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/rti/container-types/{id}`

- **Route Name**: `rti.container-types.destroy`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@destroyType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('type_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/dashboard`

- **Route Name**: `rti.dashboard`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->run(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/deposits`

- **Route Name**: `rti.deposits.index`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\DepositController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\DepositFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `counterparty_type`: `['sometimes', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['sometimes', 'uuid']`
    - `entry_type`: `['sometimes', Rule::in(DepositEntryType::values())]`
    - `rti_container_type_id`: `['sometimes', 'uuid']`
    - `from`: `['sometimes', 'date']`
    - `to`: `['sometimes', 'date', 'after_or_equal:from']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/deposits/balances`

- **Route Name**: `rti.deposits.balances`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\DepositController@balances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\DepositFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `counterparty_type`: `['sometimes', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['sometimes', 'uuid']`
    - `entry_type`: `['sometimes', Rule::in(DepositEntryType::values())]`
    - `rti_container_type_id`: `['sometimes', 'uuid']`
    - `from`: `['sometimes', 'date']`
    - `to`: `['sometimes', 'date', 'after_or_equal:from']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($rows, $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/movements`

- **Route Name**: `rti.movements.index`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/movements/adjust`

- **Route Name**: `rti.movements.adjust`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@adjust`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\AdjustPoolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->counterpartyRules() + ['container_type_id' => $this->typeRule(), 'delta' => ['required', 'numeric', 'not_in:0', 'between:-1000000,1000000'], 'waive_demurrage' => ['nullable', 'boolean'], 'movement_date' => ['nullable', 'date'], 'linked_document_type' => ['nullable', 'string', 'max:40'], 'linked_document_id' => ['nullable', 'uuid'], 'notes' => ['required', 'string', 'max:2000']];`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->movements([$service->adjustPool($request->validated(), $this->userId())]), $this->message('adjusted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/rti/movements/dispatch`

- **Route Name**: `rti.movements.dispatch`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\DispatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->counterpartyRules() + $this->movementHeaderRules() + $this->loadRules() + $this->itemRules();`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->movements($service->dispatch($request->validated(), $this->userId())), $this->message('dispatched'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/rti/movements/lost`

- **Route Name**: `rti.movements.lost`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@lost`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\LostRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->counterpartyRules(false) + ['movement_date' => ['nullable', 'date'], 'notes' => ['nullable', 'string', 'max:2000']] + $this->itemRules();`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\BillingResource`
  - `id`: `$this->id`
  - `billing_number`: `$this->billing_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `tax_rate`: `$this->tax_rate`
  - `total_amount`: `$this->total_amount`
  - `currency`: `$this->currency`
  - `generated_invoice_id`: `$this->generated_invoice_id`
  - `generated_invoice_number`: `$this->generated_invoice_number`
  - `approved_by_user_id`: `$this->approved_by_user_id`
  - `notes`: `$this->notes`
  - `billing_type`: `$this->billing_type->value`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines_count`: `$this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : null)`
  - `lines`: `$this->relationLoaded('lines') ? BillingLineResource::collection($this->lines) : null`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\BillingLineResource`**:
    - `id`: `$this->id`
    - `billing_id`: `$this->billing_id`
    - `movement_id`: `$this->movement_id`
    - `allocation_id`: `$this->allocation_id`
    - `rti_serialized_unit_id`: `$this->rti_serialized_unit_id`
    - `rti_container_type_id`: `$this->rti_container_type_id`
    - `description`: `$this->description`
    - `days_held`: `$this->days_held`
    - `free_days_deducted`: `$this->free_days_deducted`
    - `billable_days`: `$this->billable_days`
    - `daily_rate`: `$this->daily_rate`
    - `quantity`: `$this->quantity`
    - `line_total`: `$this->line_total`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/rti/movements/return`

- **Route Name**: `rti.movements.return`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->counterpartyRules(false) + $this->movementHeaderRules() + $this->itemRules();`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->movements($service->receiveReturn($request->validated(), $this->userId())), $this->message('returned'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/rti/movements/transfer`

- **Route Name**: `rti.movements.transfer`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@transfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\TransferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['warehouse_id' => $this->warehouseRule(true), 'movement_date' => ['nullable', 'date'], 'notes' => ['nullable', 'string', 'max:2000']] + $this->itemRules();`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->movements($service->transfer($request->validated(), $this->userId())), $this->message('transferred'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/movements/{id}`

- **Route Name**: `rti.movements.show`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\MovementResource`
  - `id`: `$this->id`
  - `movement_number`: `$this->movement_number`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `rti_serialized_unit_id`: `$this->rti_serialized_unit_id`
  - `quantity`: `$this->quantity`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `warehouse_id`: `$this->warehouse_id`
  - `linked_document_type`: `$this->linked_document_type`
  - `linked_document_id`: `$this->linked_document_id`
  - `free_days_applied`: `$this->free_days_applied`
  - `grace_days_applied`: `$this->grace_days_applied`
  - `daily_demurrage_rate_applied`: `$this->daily_demurrage_rate_applied`
  - `buyout_threshold_days_applied`: `$this->buyout_threshold_days_applied`
  - `replacement_unit_price_applied`: `$this->replacement_unit_price_applied`
  - `currency`: `$this->currency`
  - `remaining_open_quantity`: `$this->remaining_open_quantity`
  - `demurrage_billed_days`: `$this->demurrage_billed_days`
  - `is_fully_closed`: `$this->is_fully_closed`
  - `contained_product_id`: `$this->contained_product_id`
  - `hazard_class`: `$this->hazard_class`
  - `allergen_flags`: `$this->allergen_flags`
  - `hazard_or_allergen_notes`: `$this->hazard_or_allergen_notes`
  - `performed_by_user_id`: `$this->performed_by_user_id`
  - `notes`: `$this->notes`
  - `movement_type`: `$this->movement_type->value`
  - `counterparty_type`: `$this->counterparty_type?->value`
  - `free_until_date`: `$this->free_until_date?->toDateString()`
  - `movement_date`: `$this->movement_date->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `container_type_code`: `$this->relationLoaded('type') ? $this->type?->code : null`
  - `container_type_name`: `$this->relationLoaded('type') ? $this->type?->name : null`
  - `serial_number`: `$this->relationLoaded('unit') ? $this->unit?->serial_number : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/pickup-requests`

- **Route Name**: `rti.pickup-requests.index`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\PickupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`
- **FormRequest**: `Modules\ReturnableTransportItems\Application\Services\PickupRequestService`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/pickup-requests`

- **Route Name**: `rti.pickup-requests.store`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\PickupController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\CreatePickupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->counterpartyRules() + $this->pickupBodyRules();`
- **FormRequest**: `Modules\ReturnableTransportItems\Application\Services\PickupRequestService`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\PickupResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `preferred_time_window`: `$this->preferred_time_window`
  - `items`: `$this->items`
  - `notes`: `$this->notes`
  - `public_token`: `$this->public_token`
  - `route_reference`: `$this->route_reference`
  - `requested_via`: `$this->requested_via`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `requested_pickup_date`: `$this->requested_pickup_date->toDateString()`
  - `scheduled_for`: `$this->scheduled_for?->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/pickup-requests/{id}`

- **Route Name**: `rti.pickup-requests.show`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\PickupController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Application\Services\PickupRequestService`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\PickupResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `preferred_time_window`: `$this->preferred_time_window`
  - `items`: `$this->items`
  - `notes`: `$this->notes`
  - `public_token`: `$this->public_token`
  - `route_reference`: `$this->route_reference`
  - `requested_via`: `$this->requested_via`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `requested_pickup_date`: `$this->requested_pickup_date->toDateString()`
  - `scheduled_for`: `$this->scheduled_for?->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/pickup-requests/{id}/cancel`

- **Route Name**: `rti.pickup-requests.cancel`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\PickupController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Application\Services\PickupRequestService`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\PickupResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `preferred_time_window`: `$this->preferred_time_window`
  - `items`: `$this->items`
  - `notes`: `$this->notes`
  - `public_token`: `$this->public_token`
  - `route_reference`: `$this->route_reference`
  - `requested_via`: `$this->requested_via`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `requested_pickup_date`: `$this->requested_pickup_date->toDateString()`
  - `scheduled_for`: `$this->scheduled_for?->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/pickup-requests/{id}/complete`

- **Route Name**: `rti.pickup-requests.complete`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\PickupController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Application\Services\PickupRequestService`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\PickupResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `preferred_time_window`: `$this->preferred_time_window`
  - `items`: `$this->items`
  - `notes`: `$this->notes`
  - `public_token`: `$this->public_token`
  - `route_reference`: `$this->route_reference`
  - `requested_via`: `$this->requested_via`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `requested_pickup_date`: `$this->requested_pickup_date->toDateString()`
  - `scheduled_for`: `$this->scheduled_for?->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/pickup-requests/{id}/schedule`

- **Route Name**: `rti.pickup-requests.schedule`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\PickupController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\SchedulePickupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scheduled_for`: `['required', 'date', 'after_or_equal:today']`
    - `route_reference`: `['nullable', 'string', 'max:80']`
- **FormRequest**: `Modules\ReturnableTransportItems\Application\Services\PickupRequestService`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\PickupResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->getAttribute('counterparty_name')`
  - `preferred_time_window`: `$this->preferred_time_window`
  - `items`: `$this->items`
  - `notes`: `$this->notes`
  - `public_token`: `$this->public_token`
  - `route_reference`: `$this->route_reference`
  - `requested_via`: `$this->requested_via`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `status`: `$this->status->value`
  - `requested_pickup_date`: `$this->requested_pickup_date->toDateString()`
  - `scheduled_for`: `$this->scheduled_for?->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/rules`

- **Route Name**: `rti.rules.index`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@rules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/rules`

- **Route Name**: `rti.rules.store`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@storeRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\SaveRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rti_container_type_id`: `$this->typeRule(false)`
    - `counterparty_type`: `[$required, Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `$this->contactRule(false)`
    - `free_days`: `[$required, 'integer', 'min:0', 'max:3650']`
    - `daily_demurrage_rate`: `[$required, 'numeric', 'min:0', 'max:100000']`
    - `grace_period_days`: `['sometimes', 'integer', 'min:0', 'max:365']`
    - `buyout_threshold_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `replacement_unit_price`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `counterparty_id`: `$this->counterparty_id`
  - `free_days`: `$this->free_days`
  - `daily_demurrage_rate`: `$this->daily_demurrage_rate`
  - `grace_period_days`: `$this->grace_period_days`
  - `buyout_threshold_days`: `$this->buyout_threshold_days`
  - `replacement_unit_price`: `$this->replacement_unit_price`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `container_type_code`: `$this->relationLoaded('type') ? $this->type?->code : null`
  - `container_type_name`: `$this->relationLoaded('type') ? $this->type?->name : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/rules/resolve`

- **Route Name**: `rti.rules.resolve`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['container_type_id' => (string) $resolved['type']->getKey(), 'free_days' => $resolved['terms']->freeDays, 'grace_period_days' => $resolved['terms']->graceDays, 'exempt_days' => $resolved['terms']->exemptDays(), 'daily_demurrage_rate' => $resolved['terms']->dailyRate, 'buyout_threshold_days' => $resolved['terms']->buyoutThresholdDays, 'replacement_unit_price' => $resolved['terms']->replacementPrice, 'currency' => $resolved['terms']->currency, 'source' => $resolved['terms']->source], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/rules/{id}`

- **Route Name**: `rti.rules.show`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@showRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `counterparty_id`: `$this->counterparty_id`
  - `free_days`: `$this->free_days`
  - `daily_demurrage_rate`: `$this->daily_demurrage_rate`
  - `grace_period_days`: `$this->grace_period_days`
  - `buyout_threshold_days`: `$this->buyout_threshold_days`
  - `replacement_unit_price`: `$this->replacement_unit_price`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `container_type_code`: `$this->relationLoaded('type') ? $this->type?->code : null`
  - `container_type_name`: `$this->relationLoaded('type') ? $this->type?->name : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/rti/rules/{id}`

- **Route Name**: `rti.rules.update`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@updateRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\SaveRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rti_container_type_id`: `$this->typeRule(false)`
    - `counterparty_type`: `[$required, Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `$this->contactRule(false)`
    - `free_days`: `[$required, 'integer', 'min:0', 'max:3650']`
    - `daily_demurrage_rate`: `[$required, 'numeric', 'min:0', 'max:100000']`
    - `grace_period_days`: `['sometimes', 'integer', 'min:0', 'max:365']`
    - `buyout_threshold_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `replacement_unit_price`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\RuleResource`
  - `id`: `$this->id`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `counterparty_id`: `$this->counterparty_id`
  - `free_days`: `$this->free_days`
  - `daily_demurrage_rate`: `$this->daily_demurrage_rate`
  - `grace_period_days`: `$this->grace_period_days`
  - `buyout_threshold_days`: `$this->buyout_threshold_days`
  - `replacement_unit_price`: `$this->replacement_unit_price`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `container_type_code`: `$this->relationLoaded('type') ? $this->type?->code : null`
  - `container_type_name`: `$this->relationLoaded('type') ? $this->type?->name : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/rti/rules/{id}`

- **Route Name**: `rti.rules.destroy`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CatalogController@destroyRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('rule_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/sanitation/cycles`

- **Route Name**: `rti.sanitation.cycles.index`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\SanitationController@cycles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'unit'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/sanitation/cycles`

- **Route Name**: `rti.sanitation.cycles.open`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\SanitationController@open`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\OpenCycleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rti_serialized_unit_id`: `['required', 'uuid', Rule::exists('rti_serialized_units', 'id')->where('tenant_id', $this->tenantId())]`
    - `cycle_type`: `['required', Rule::in(SanitationCycleType::values())]`
    - `start`: `['nullable', 'boolean']`
    - `previous_product_id`: `['nullable', 'uuid']`
    - `previous_hazard_or_allergen`: `['nullable', 'string', 'max:160']`
    - `performed_by`: `['nullable', 'string', 'max:160']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `rti_serialized_unit_id`: `$this->rti_serialized_unit_id`
  - `previous_product_id`: `$this->previous_product_id`
  - `previous_hazard_or_allergen`: `$this->previous_hazard_or_allergen`
  - `certificate_number`: `$this->certificate_number`
  - `performed_by`: `$this->performed_by`
  - `notes`: `$this->notes`
  - `cycle_type`: `$this->cycle_type->value`
  - `status`: `$this->status->value`
  - `next_inspection_valid_until`: `$this->next_inspection_valid_until?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `unit`: `$this->relationLoaded('unit') ? new UnitResource($this->unit) : null`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\UnitResource`**:
    - `id`: `$this->id`
    - `rti_container_type_id`: `$this->rti_container_type_id`
    - `serial_number`: `$this->serial_number`
    - `qr_code`: `$this->qr_code`
    - `rfid_epc`: `$this->rfid_epc`
    - `current_holder_id`: `$this->current_holder_id`
    - `current_warehouse_id`: `$this->current_warehouse_id`
    - `last_contained_product_id`: `$this->last_contained_product_id`
    - `last_contained_hazard_class`: `$this->last_contained_hazard_class`
    - `allergen_flags`: `$this->allergen_flags`
    - `total_cycles_count`: `$this->total_cycles_count`
    - `cycles_since_last_sanitation`: `$this->cycles_since_last_sanitation`
    - `notes`: `$this->notes`
    - `status`: `$this->status->value`
    - `current_holder_type`: `$this->current_holder_type->value`
    - `next_inspection_due_at`: `$this->next_inspection_due_at?->toDateString()`
    - `last_sanitized_at`: `$this->last_sanitized_at?->toIso8601String()`
    - `next_sanitation_due_at`: `$this->next_sanitation_due_at?->toIso8601String()`
    - `last_inspection_at`: `$this->last_inspection_at?->toIso8601String()`
    - `last_movement_at`: `$this->last_movement_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `type`: `$this->relationLoaded('type') ? new ContainerTypeResource($this->type) : null`
    - `inspection_expired`: `$this->next_inspection_due_at !== null && $this->next_inspection_due_at->toDateString() < now()->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'unit'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/rti/sanitation/cycles/{id}/complete`

- **Route Name**: `rti.sanitation.cycles.complete`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\SanitationController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\CompleteCycleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `outcome`: `['required', Rule::in(['passed', 'failed_quarantined'])]`
    - `certificate_number`: `['nullable', 'string', 'max:80']`
    - `performed_by`: `['nullable', 'string', 'max:160']`
    - `completed_at`: `['nullable', 'date']`
    - `next_inspection_valid_until`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `rti_serialized_unit_id`: `$this->rti_serialized_unit_id`
  - `previous_product_id`: `$this->previous_product_id`
  - `previous_hazard_or_allergen`: `$this->previous_hazard_or_allergen`
  - `certificate_number`: `$this->certificate_number`
  - `performed_by`: `$this->performed_by`
  - `notes`: `$this->notes`
  - `cycle_type`: `$this->cycle_type->value`
  - `status`: `$this->status->value`
  - `next_inspection_valid_until`: `$this->next_inspection_valid_until?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `unit`: `$this->relationLoaded('unit') ? new UnitResource($this->unit) : null`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\UnitResource`**:
    - `id`: `$this->id`
    - `rti_container_type_id`: `$this->rti_container_type_id`
    - `serial_number`: `$this->serial_number`
    - `qr_code`: `$this->qr_code`
    - `rfid_epc`: `$this->rfid_epc`
    - `current_holder_id`: `$this->current_holder_id`
    - `current_warehouse_id`: `$this->current_warehouse_id`
    - `last_contained_product_id`: `$this->last_contained_product_id`
    - `last_contained_hazard_class`: `$this->last_contained_hazard_class`
    - `allergen_flags`: `$this->allergen_flags`
    - `total_cycles_count`: `$this->total_cycles_count`
    - `cycles_since_last_sanitation`: `$this->cycles_since_last_sanitation`
    - `notes`: `$this->notes`
    - `status`: `$this->status->value`
    - `current_holder_type`: `$this->current_holder_type->value`
    - `next_inspection_due_at`: `$this->next_inspection_due_at?->toDateString()`
    - `last_sanitized_at`: `$this->last_sanitized_at?->toIso8601String()`
    - `next_sanitation_due_at`: `$this->next_sanitation_due_at?->toIso8601String()`
    - `last_inspection_at`: `$this->last_inspection_at?->toIso8601String()`
    - `last_movement_at`: `$this->last_movement_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `type`: `$this->relationLoaded('type') ? new ContainerTypeResource($this->type) : null`
    - `inspection_expired`: `$this->next_inspection_due_at !== null && $this->next_inspection_due_at->toDateString() < now()->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'unit.type'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/sanitation/cycles/{id}/start`

- **Route Name**: `rti.sanitation.cycles.start`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\SanitationController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\CycleResource`
  - `id`: `$this->id`
  - `rti_serialized_unit_id`: `$this->rti_serialized_unit_id`
  - `previous_product_id`: `$this->previous_product_id`
  - `previous_hazard_or_allergen`: `$this->previous_hazard_or_allergen`
  - `certificate_number`: `$this->certificate_number`
  - `performed_by`: `$this->performed_by`
  - `notes`: `$this->notes`
  - `cycle_type`: `$this->cycle_type->value`
  - `status`: `$this->status->value`
  - `next_inspection_valid_until`: `$this->next_inspection_valid_until?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `unit`: `$this->relationLoaded('unit') ? new UnitResource($this->unit) : null`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\UnitResource`**:
    - `id`: `$this->id`
    - `rti_container_type_id`: `$this->rti_container_type_id`
    - `serial_number`: `$this->serial_number`
    - `qr_code`: `$this->qr_code`
    - `rfid_epc`: `$this->rfid_epc`
    - `current_holder_id`: `$this->current_holder_id`
    - `current_warehouse_id`: `$this->current_warehouse_id`
    - `last_contained_product_id`: `$this->last_contained_product_id`
    - `last_contained_hazard_class`: `$this->last_contained_hazard_class`
    - `allergen_flags`: `$this->allergen_flags`
    - `total_cycles_count`: `$this->total_cycles_count`
    - `cycles_since_last_sanitation`: `$this->cycles_since_last_sanitation`
    - `notes`: `$this->notes`
    - `status`: `$this->status->value`
    - `current_holder_type`: `$this->current_holder_type->value`
    - `next_inspection_due_at`: `$this->next_inspection_due_at?->toDateString()`
    - `last_sanitized_at`: `$this->last_sanitized_at?->toIso8601String()`
    - `next_sanitation_due_at`: `$this->next_sanitation_due_at?->toIso8601String()`
    - `last_inspection_at`: `$this->last_inspection_at?->toIso8601String()`
    - `last_movement_at`: `$this->last_movement_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `type`: `$this->relationLoaded('type') ? new ContainerTypeResource($this->type) : null`
    - `inspection_expired`: `$this->next_inspection_due_at !== null && $this->next_inspection_due_at->toDateString() < now()->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'unit'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/sanitation/queue`

- **Route Name**: `rti.sanitation.queue`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\SanitationController@queue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/statements/{counterpartyType}/{counterpartyId}`

- **Route Name**: `rti.statements.show`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@statement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `counterpartyType`, `counterpartyId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->statement($type, $counterpartyId, $asOf), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($request->validated()['format'] ?? 'json') === 'pdf')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/statements/{counterpartyType}/{counterpartyId}/send`

- **Route Name**: `rti.statements.send`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\CustodyController@sendStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `counterpartyType`, `counterpartyId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->send(CounterpartyType::from($counterpartyType), $counterpartyId, request()->user()?->locale), $this->message('statement_sent'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/units`

- **Route Name**: `rti.units.index`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\UnitController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `category`: `['nullable', 'string', 'max:40']`
    - `tracking_mode`: `['nullable', 'string', 'max:40']`
    - `movement_type`: `['nullable', 'string', 'max:40']`
    - `billing_type`: `['nullable', 'string', 'max:40']`
    - `rti_container_type_id`: `['nullable', 'uuid']`
    - `rti_serialized_unit_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `holder_type`: `['nullable', 'string', 'max:20']`
    - `holder_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `overdue_only`: `['nullable', 'boolean']`
    - `include_empty`: `['nullable', 'boolean']`
    - `inspection_expired`: `['nullable', 'boolean']`
    - `inspection_due_before`: `['nullable', 'date']`
    - `sanitation_due`: `['nullable', 'boolean']`
    - `due_within_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `on`: `['nullable', 'date']`
    - `as_of`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:json,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rti/units`

- **Route Name**: `rti.units.store`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\UnitController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\SaveUnitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rti_container_type_id`: `$this->isMethod('POST') ? $this->typeRule() : ['prohibited']`
    - `serial_number`: `[$required, 'string', 'max:80']`
    - `qr_code`: `['nullable', 'string', 'max:120']`
    - `rfid_epc`: `['nullable', 'string', 'max:64', 'regex:/^[A-Fa-f0-9]+$/']`
    - `warehouse_id`: `$this->warehouseRule()`
    - `current_warehouse_id`: `$this->warehouseRule()`
    - `status`: `[$this->isMethod('POST') ? 'prohibited' : 'sometimes', Rule::in(UnitStatus::values())]`
    - `last_inspection_at`: `['nullable', 'date']`
    - `next_inspection_due_at`: `['nullable', 'date']`
    - `next_sanitation_due_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\UnitResource`
  - `id`: `$this->id`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `serial_number`: `$this->serial_number`
  - `qr_code`: `$this->qr_code`
  - `rfid_epc`: `$this->rfid_epc`
  - `current_holder_id`: `$this->current_holder_id`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `last_contained_product_id`: `$this->last_contained_product_id`
  - `last_contained_hazard_class`: `$this->last_contained_hazard_class`
  - `allergen_flags`: `$this->allergen_flags`
  - `total_cycles_count`: `$this->total_cycles_count`
  - `cycles_since_last_sanitation`: `$this->cycles_since_last_sanitation`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
  - `current_holder_type`: `$this->current_holder_type->value`
  - `next_inspection_due_at`: `$this->next_inspection_due_at?->toDateString()`
  - `last_sanitized_at`: `$this->last_sanitized_at?->toIso8601String()`
  - `next_sanitation_due_at`: `$this->next_sanitation_due_at?->toIso8601String()`
  - `last_inspection_at`: `$this->last_inspection_at?->toIso8601String()`
  - `last_movement_at`: `$this->last_movement_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `type`: `$this->relationLoaded('type') ? new ContainerTypeResource($this->type) : null`
  - `inspection_expired`: `$this->next_inspection_due_at !== null && $this->next_inspection_due_at->toDateString() < now()->toDateString()`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\ContainerTypeResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `pool_provider`: `$this->pool_provider`
    - `tare_weight_kg`: `$this->tare_weight_kg`
    - `capacity_liters`: `$this->capacity_liters`
    - `dimensions_cm`: `$this->dimensions_cm`
    - `replacement_value`: `$this->replacement_value`
    - `deposit_amount`: `$this->deposit_amount`
    - `currency`: `$this->currency`
    - `default_free_days`: `$this->default_free_days`
    - `default_daily_demurrage_rate`: `$this->default_daily_demurrage_rate`
    - `requires_sanitation_on_return`: `$this->requires_sanitation_on_return`
    - `max_uses_before_sanitation`: `$this->max_uses_before_sanitation`
    - `requires_periodic_inspection`: `$this->requires_periodic_inspection`
    - `inspection_interval_months`: `$this->inspection_interval_months`
    - `is_active`: `$this->is_active`
    - `category`: `$this->category->value`
    - `tracking_mode`: `$this->tracking_mode->value`
    - `billing_cycle`: `$this->billing_cycle->value`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `units_count`: `$this->units_count ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/rti/units/generate`

- **Route Name**: `rti.units.generate`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\UnitController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\GenerateUnitsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rti_container_type_id`: `$this->typeRule()`
    - `prefix`: `['nullable', 'string', 'max:30', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `start`: `['nullable', 'integer', 'min:0', 'max:99999999']`
    - `count`: `['required', 'integer', 'min:1', 'max:500']`
    - `padding`: `['nullable', 'integer', 'min:1', 'max:10']`
    - `warehouse_id`: `$this->warehouseRule()`
    - `last_inspection_at`: `['nullable', 'date']`
    - `next_inspection_due_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\UnitResource`
  - `id`: `$this->id`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `serial_number`: `$this->serial_number`
  - `qr_code`: `$this->qr_code`
  - `rfid_epc`: `$this->rfid_epc`
  - `current_holder_id`: `$this->current_holder_id`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `last_contained_product_id`: `$this->last_contained_product_id`
  - `last_contained_hazard_class`: `$this->last_contained_hazard_class`
  - `allergen_flags`: `$this->allergen_flags`
  - `total_cycles_count`: `$this->total_cycles_count`
  - `cycles_since_last_sanitation`: `$this->cycles_since_last_sanitation`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
  - `current_holder_type`: `$this->current_holder_type->value`
  - `next_inspection_due_at`: `$this->next_inspection_due_at?->toDateString()`
  - `last_sanitized_at`: `$this->last_sanitized_at?->toIso8601String()`
  - `next_sanitation_due_at`: `$this->next_sanitation_due_at?->toIso8601String()`
  - `last_inspection_at`: `$this->last_inspection_at?->toIso8601String()`
  - `last_movement_at`: `$this->last_movement_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `type`: `$this->relationLoaded('type') ? new ContainerTypeResource($this->type) : null`
  - `inspection_expired`: `$this->next_inspection_due_at !== null && $this->next_inspection_due_at->toDateString() < now()->toDateString()`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\ContainerTypeResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `pool_provider`: `$this->pool_provider`
    - `tare_weight_kg`: `$this->tare_weight_kg`
    - `capacity_liters`: `$this->capacity_liters`
    - `dimensions_cm`: `$this->dimensions_cm`
    - `replacement_value`: `$this->replacement_value`
    - `deposit_amount`: `$this->deposit_amount`
    - `currency`: `$this->currency`
    - `default_free_days`: `$this->default_free_days`
    - `default_daily_demurrage_rate`: `$this->default_daily_demurrage_rate`
    - `requires_sanitation_on_return`: `$this->requires_sanitation_on_return`
    - `max_uses_before_sanitation`: `$this->max_uses_before_sanitation`
    - `requires_periodic_inspection`: `$this->requires_periodic_inspection`
    - `inspection_interval_months`: `$this->inspection_interval_months`
    - `is_active`: `$this->is_active`
    - `category`: `$this->category->value`
    - `tracking_mode`: `$this->tracking_mode->value`
    - `billing_cycle`: `$this->billing_cycle->value`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `units_count`: `$this->units_count ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/units/scan/{code}`

- **Route Name**: `rti.units.scan`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\UnitController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `code`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\UnitResource`
  - `id`: `$this->id`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `serial_number`: `$this->serial_number`
  - `qr_code`: `$this->qr_code`
  - `rfid_epc`: `$this->rfid_epc`
  - `current_holder_id`: `$this->current_holder_id`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `last_contained_product_id`: `$this->last_contained_product_id`
  - `last_contained_hazard_class`: `$this->last_contained_hazard_class`
  - `allergen_flags`: `$this->allergen_flags`
  - `total_cycles_count`: `$this->total_cycles_count`
  - `cycles_since_last_sanitation`: `$this->cycles_since_last_sanitation`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
  - `current_holder_type`: `$this->current_holder_type->value`
  - `next_inspection_due_at`: `$this->next_inspection_due_at?->toDateString()`
  - `last_sanitized_at`: `$this->last_sanitized_at?->toIso8601String()`
  - `next_sanitation_due_at`: `$this->next_sanitation_due_at?->toIso8601String()`
  - `last_inspection_at`: `$this->last_inspection_at?->toIso8601String()`
  - `last_movement_at`: `$this->last_movement_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `type`: `$this->relationLoaded('type') ? new ContainerTypeResource($this->type) : null`
  - `inspection_expired`: `$this->next_inspection_due_at !== null && $this->next_inspection_due_at->toDateString() < now()->toDateString()`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\ContainerTypeResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `pool_provider`: `$this->pool_provider`
    - `tare_weight_kg`: `$this->tare_weight_kg`
    - `capacity_liters`: `$this->capacity_liters`
    - `dimensions_cm`: `$this->dimensions_cm`
    - `replacement_value`: `$this->replacement_value`
    - `deposit_amount`: `$this->deposit_amount`
    - `currency`: `$this->currency`
    - `default_free_days`: `$this->default_free_days`
    - `default_daily_demurrage_rate`: `$this->default_daily_demurrage_rate`
    - `requires_sanitation_on_return`: `$this->requires_sanitation_on_return`
    - `max_uses_before_sanitation`: `$this->max_uses_before_sanitation`
    - `requires_periodic_inspection`: `$this->requires_periodic_inspection`
    - `inspection_interval_months`: `$this->inspection_interval_months`
    - `is_active`: `$this->is_active`
    - `category`: `$this->category->value`
    - `tracking_mode`: `$this->tracking_mode->value`
    - `billing_cycle`: `$this->billing_cycle->value`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `units_count`: `$this->units_count ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/units/{id}`

- **Route Name**: `rti.units.show`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\UnitController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\UnitResource`
  - `id`: `$this->id`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `serial_number`: `$this->serial_number`
  - `qr_code`: `$this->qr_code`
  - `rfid_epc`: `$this->rfid_epc`
  - `current_holder_id`: `$this->current_holder_id`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `last_contained_product_id`: `$this->last_contained_product_id`
  - `last_contained_hazard_class`: `$this->last_contained_hazard_class`
  - `allergen_flags`: `$this->allergen_flags`
  - `total_cycles_count`: `$this->total_cycles_count`
  - `cycles_since_last_sanitation`: `$this->cycles_since_last_sanitation`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
  - `current_holder_type`: `$this->current_holder_type->value`
  - `next_inspection_due_at`: `$this->next_inspection_due_at?->toDateString()`
  - `last_sanitized_at`: `$this->last_sanitized_at?->toIso8601String()`
  - `next_sanitation_due_at`: `$this->next_sanitation_due_at?->toIso8601String()`
  - `last_inspection_at`: `$this->last_inspection_at?->toIso8601String()`
  - `last_movement_at`: `$this->last_movement_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `type`: `$this->relationLoaded('type') ? new ContainerTypeResource($this->type) : null`
  - `inspection_expired`: `$this->next_inspection_due_at !== null && $this->next_inspection_due_at->toDateString() < now()->toDateString()`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\ContainerTypeResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `pool_provider`: `$this->pool_provider`
    - `tare_weight_kg`: `$this->tare_weight_kg`
    - `capacity_liters`: `$this->capacity_liters`
    - `dimensions_cm`: `$this->dimensions_cm`
    - `replacement_value`: `$this->replacement_value`
    - `deposit_amount`: `$this->deposit_amount`
    - `currency`: `$this->currency`
    - `default_free_days`: `$this->default_free_days`
    - `default_daily_demurrage_rate`: `$this->default_daily_demurrage_rate`
    - `requires_sanitation_on_return`: `$this->requires_sanitation_on_return`
    - `max_uses_before_sanitation`: `$this->max_uses_before_sanitation`
    - `requires_periodic_inspection`: `$this->requires_periodic_inspection`
    - `inspection_interval_months`: `$this->inspection_interval_months`
    - `is_active`: `$this->is_active`
    - `category`: `$this->category->value`
    - `tracking_mode`: `$this->tracking_mode->value`
    - `billing_cycle`: `$this->billing_cycle->value`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `units_count`: `$this->units_count ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/rti/units/{id}`

- **Route Name**: `rti.units.update`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\UnitController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ReturnableTransportItems\Http\Requests\SaveUnitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rti_container_type_id`: `$this->isMethod('POST') ? $this->typeRule() : ['prohibited']`
    - `serial_number`: `[$required, 'string', 'max:80']`
    - `qr_code`: `['nullable', 'string', 'max:120']`
    - `rfid_epc`: `['nullable', 'string', 'max:64', 'regex:/^[A-Fa-f0-9]+$/']`
    - `warehouse_id`: `$this->warehouseRule()`
    - `current_warehouse_id`: `$this->warehouseRule()`
    - `status`: `[$this->isMethod('POST') ? 'prohibited' : 'sometimes', Rule::in(UnitStatus::values())]`
    - `last_inspection_at`: `['nullable', 'date']`
    - `next_inspection_due_at`: `['nullable', 'date']`
    - `next_sanitation_due_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\UnitResource`
  - `id`: `$this->id`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `serial_number`: `$this->serial_number`
  - `qr_code`: `$this->qr_code`
  - `rfid_epc`: `$this->rfid_epc`
  - `current_holder_id`: `$this->current_holder_id`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `last_contained_product_id`: `$this->last_contained_product_id`
  - `last_contained_hazard_class`: `$this->last_contained_hazard_class`
  - `allergen_flags`: `$this->allergen_flags`
  - `total_cycles_count`: `$this->total_cycles_count`
  - `cycles_since_last_sanitation`: `$this->cycles_since_last_sanitation`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
  - `current_holder_type`: `$this->current_holder_type->value`
  - `next_inspection_due_at`: `$this->next_inspection_due_at?->toDateString()`
  - `last_sanitized_at`: `$this->last_sanitized_at?->toIso8601String()`
  - `next_sanitation_due_at`: `$this->next_sanitation_due_at?->toIso8601String()`
  - `last_inspection_at`: `$this->last_inspection_at?->toIso8601String()`
  - `last_movement_at`: `$this->last_movement_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `type`: `$this->relationLoaded('type') ? new ContainerTypeResource($this->type) : null`
  - `inspection_expired`: `$this->next_inspection_due_at !== null && $this->next_inspection_due_at->toDateString() < now()->toDateString()`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\ContainerTypeResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `pool_provider`: `$this->pool_provider`
    - `tare_weight_kg`: `$this->tare_weight_kg`
    - `capacity_liters`: `$this->capacity_liters`
    - `dimensions_cm`: `$this->dimensions_cm`
    - `replacement_value`: `$this->replacement_value`
    - `deposit_amount`: `$this->deposit_amount`
    - `currency`: `$this->currency`
    - `default_free_days`: `$this->default_free_days`
    - `default_daily_demurrage_rate`: `$this->default_daily_demurrage_rate`
    - `requires_sanitation_on_return`: `$this->requires_sanitation_on_return`
    - `max_uses_before_sanitation`: `$this->max_uses_before_sanitation`
    - `requires_periodic_inspection`: `$this->requires_periodic_inspection`
    - `inspection_interval_months`: `$this->inspection_interval_months`
    - `is_active`: `$this->is_active`
    - `category`: `$this->category->value`
    - `tracking_mode`: `$this->tracking_mode->value`
    - `billing_cycle`: `$this->billing_cycle->value`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `units_count`: `$this->units_count ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/rti/units/{id}`

- **Route Name**: `rti.units.destroy`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\UnitController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('unit_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rti/units/{id}/timeline`

- **Route Name**: `rti.units.timeline`
- **Action**: `Modules\ReturnableTransportItems\Http\Controllers\UnitController@timeline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rti`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ReturnableTransportItems\Http\Resources\UnitResource`
  - `id`: `$this->id`
  - `rti_container_type_id`: `$this->rti_container_type_id`
  - `serial_number`: `$this->serial_number`
  - `qr_code`: `$this->qr_code`
  - `rfid_epc`: `$this->rfid_epc`
  - `current_holder_id`: `$this->current_holder_id`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `last_contained_product_id`: `$this->last_contained_product_id`
  - `last_contained_hazard_class`: `$this->last_contained_hazard_class`
  - `allergen_flags`: `$this->allergen_flags`
  - `total_cycles_count`: `$this->total_cycles_count`
  - `cycles_since_last_sanitation`: `$this->cycles_since_last_sanitation`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
  - `current_holder_type`: `$this->current_holder_type->value`
  - `next_inspection_due_at`: `$this->next_inspection_due_at?->toDateString()`
  - `last_sanitized_at`: `$this->last_sanitized_at?->toIso8601String()`
  - `next_sanitation_due_at`: `$this->next_sanitation_due_at?->toIso8601String()`
  - `last_inspection_at`: `$this->last_inspection_at?->toIso8601String()`
  - `last_movement_at`: `$this->last_movement_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `type`: `$this->relationLoaded('type') ? new ContainerTypeResource($this->type) : null`
  - `inspection_expired`: `$this->next_inspection_due_at !== null && $this->next_inspection_due_at->toDateString() < now()->toDateString()`
  - **Nested Resource `Modules\ReturnableTransportItems\Http\Resources\ContainerTypeResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `pool_provider`: `$this->pool_provider`
    - `tare_weight_kg`: `$this->tare_weight_kg`
    - `capacity_liters`: `$this->capacity_liters`
    - `dimensions_cm`: `$this->dimensions_cm`
    - `replacement_value`: `$this->replacement_value`
    - `deposit_amount`: `$this->deposit_amount`
    - `currency`: `$this->currency`
    - `default_free_days`: `$this->default_free_days`
    - `default_daily_demurrage_rate`: `$this->default_daily_demurrage_rate`
    - `requires_sanitation_on_return`: `$this->requires_sanitation_on_return`
    - `max_uses_before_sanitation`: `$this->max_uses_before_sanitation`
    - `requires_periodic_inspection`: `$this->requires_periodic_inspection`
    - `inspection_interval_months`: `$this->inspection_interval_months`
    - `is_active`: `$this->is_active`
    - `category`: `$this->category->value`
    - `tracking_mode`: `$this->tracking_mode->value`
    - `billing_cycle`: `$this->billing_cycle->value`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `units_count`: `$this->units_count ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

