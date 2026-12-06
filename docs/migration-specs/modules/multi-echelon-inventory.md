# Modulo: MULTI ECHELON INVENTORY

Totale endpoint: **35**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/inventory-optimization/analytics` | `inventory-optimization.analytics` | `Modules\MultiEchelonInventory\Http\Controllers\AnalyticsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/consortia` | `inventory-optimization.consortia.index` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/consortia` | `inventory-optimization.consortia.store` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/consortia/{id}` | `inventory-optimization.consortia.show` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory-optimization/consortia/{id}` | `inventory-optimization.consortia.update` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/consortia/{id}/members` | `inventory-optimization.consortia.members.invite` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController@invite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory-optimization/consortia/{id}/members/{memberId}` | `inventory-optimization.consortia.members.update` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `DELETE` | `/api/v1/inventory-optimization/consortia/{id}/members/{memberId}` | `inventory-optimization.consortia.members.destroy` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory-optimization/consortia/{id}/price-breaks` | `inventory-optimization.consortia.price-breaks` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController@syncPriceBreaks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/consortia/{id}/runs` | `inventory-optimization.consortia.runs.index` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/consortia/{id}/runs` | `inventory-optimization.consortia.runs.generate` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/consortium-invitations` | `inventory-optimization.consortium-invitations.index` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController@invitations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/consortium-invitations/{id}/respond` | `inventory-optimization.consortium-invitations.respond` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController@respond` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/consortium-runs/{id}` | `inventory-optimization.consortium-runs.show` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/consortium-runs/{id}/approve` | `inventory-optimization.consortium-runs.approve` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/consortium-runs/{id}/cancel` | `inventory-optimization.consortium-runs.cancel` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/consortium-runs/{id}/order` | `inventory-optimization.consortium-runs.order` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@order` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/consortium-runs/{id}/statements` | `inventory-optimization.consortium-runs.statements` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@statements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/consortium-statements` | `inventory-optimization.consortium-statements` | `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@ownStatements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/matrix` | `inventory-optimization.matrix` | `Modules\MultiEchelonInventory\Http\Controllers\MatrixController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/matrix/items` | `inventory-optimization.matrix.items` | `Modules\MultiEchelonInventory\Http\Controllers\MatrixController@items` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/parameters` | `inventory-optimization.parameters.index` | `Modules\MultiEchelonInventory\Http\Controllers\ParameterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/parameters/{id}` | `inventory-optimization.parameters.show` | `Modules\MultiEchelonInventory\Http\Controllers\ParameterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/policies` | `inventory-optimization.policies.show` | `Modules\MultiEchelonInventory\Http\Controllers\PolicyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory-optimization/policies` | `inventory-optimization.policies.update` | `Modules\MultiEchelonInventory\Http\Controllers\PolicyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/purchase-drafts` | `inventory-optimization.purchase-drafts.index` | `Modules\MultiEchelonInventory\Http\Controllers\PurchaseDraftController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/purchase-drafts` | `inventory-optimization.purchase-drafts.store` | `Modules\MultiEchelonInventory\Http\Controllers\PurchaseDraftController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/recalculate` | `inventory-optimization.recalculate` | `Modules\MultiEchelonInventory\Http\Controllers\RecalculationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/seasonal-indices` | `inventory-optimization.seasonal-indices` | `Modules\MultiEchelonInventory\Http\Controllers\MatrixController@seasonalIndices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/simulate` | `inventory-optimization.simulate` | `Modules\MultiEchelonInventory\Http\Controllers\AnalyticsController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/simulate/apply` | `inventory-optimization.simulate.apply` | `Modules\MultiEchelonInventory\Http\Controllers\AnalyticsController@apply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory-optimization/transfers` | `inventory-optimization.transfers.index` | `Modules\MultiEchelonInventory\Http\Controllers\TransferSuggestionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/transfers/bulk-approve` | `inventory-optimization.transfers.bulk-approve` | `Modules\MultiEchelonInventory\Http\Controllers\TransferSuggestionController@bulkApprove` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/transfers/{id}/approve` | `inventory-optimization.transfers.approve` | `Modules\MultiEchelonInventory\Http\Controllers\TransferSuggestionController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory-optimization/transfers/{id}/reject` | `inventory-optimization.transfers.reject` | `Modules\MultiEchelonInventory\Http\Controllers\TransferSuggestionController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/inventory-optimization/analytics`

- **Route Name**: `inventory-optimization.analytics`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\AnalyticsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\WarehouseScopeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `$this->warehouseRules()`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->analytics->analytics($request->validated('warehouse_id')), __('inventory_optimization.messages.ok'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->analytics()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/consortia`

- **Route Name**: `inventory-optimization.consortia.index`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'members.memberTenant:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/consortia`

- **Route Name**: `inventory-optimization.consortia.store`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\StoreConsortiumRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `name`: `['required', 'string', 'max:160']`
    - `supplier_id`: `['nullable', 'uuid', Rule::exists('suppliers', 'id')->where(static fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `allocation_method`: `['nullable', Rule::in(ConsortiumAllocationMethod::values())]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `supplier_id`: `$this->supplier_id`
  - `currency`: `$this->currency`
  - `allocation_method`: `$this->allocation_method`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `members`: `$this->whenLoaded('members', fn(): array => ConsortiumMemberResource::collection($this->members)->resolve($request))`
  - `price_breaks`: `$this->whenLoaded('priceBreaks', fn(): array => $this->priceBreaks->map(static fn(ConsortiumPriceBreak $break): array => ['id' => $break->id, 'item_sku' => $break->item_sku, 'min_quantity' => $break->min_quantity, 'unit_price' => $break->unit_price])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\MultiEchelonInventory\Http\Resources\ConsortiumMemberResource`**:
    - `id`: `$this->id`
    - `consortium_id`: `$this->consortium_id`
    - `consortium_code`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->code)`
    - `consortium_name`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->name)`
    - `member_tenant_id`: `$this->member_tenant_id`
    - `member_name`: `$this->whenLoaded('memberTenant', fn(): ?string => $this->memberTenant?->name)`
    - `status`: `$this->status`
    - `share_pct`: `$this->share_pct`
    - `is_coordinator`: `$this->is_coordinator`
    - `invited_at`: `$this->invited_at?->toIso8601String()`
    - `consented_at`: `$this->consented_at?->toIso8601String()`
    - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consortia->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/consortia/{id}`

- **Route Name**: `inventory-optimization.consortia.show`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `supplier_id`: `$this->supplier_id`
  - `currency`: `$this->currency`
  - `allocation_method`: `$this->allocation_method`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `members`: `$this->whenLoaded('members', fn(): array => ConsortiumMemberResource::collection($this->members)->resolve($request))`
  - `price_breaks`: `$this->whenLoaded('priceBreaks', fn(): array => $this->priceBreaks->map(static fn(ConsortiumPriceBreak $break): array => ['id' => $break->id, 'item_sku' => $break->item_sku, 'min_quantity' => $break->min_quantity, 'unit_price' => $break->unit_price])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\MultiEchelonInventory\Http\Resources\ConsortiumMemberResource`**:
    - `id`: `$this->id`
    - `consortium_id`: `$this->consortium_id`
    - `consortium_code`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->code)`
    - `consortium_name`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->name)`
    - `member_tenant_id`: `$this->member_tenant_id`
    - `member_name`: `$this->whenLoaded('memberTenant', fn(): ?string => $this->memberTenant?->name)`
    - `status`: `$this->status`
    - `share_pct`: `$this->share_pct`
    - `is_coordinator`: `$this->is_coordinator`
    - `invited_at`: `$this->invited_at?->toIso8601String()`
    - `consented_at`: `$this->consented_at?->toIso8601String()`
    - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['members.memberTenant:id,name', 'priceBreaks']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory-optimization/consortia/{id}`

- **Route Name**: `inventory-optimization.consortia.update`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\UpdateConsortiumRequest`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:160']`
    - `supplier_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('suppliers', 'id')->where(static fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))]`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `allocation_method`: `['sometimes', Rule::in(ConsortiumAllocationMethod::values())]`
    - `status`: `['sometimes', Rule::in(['ACTIVE', 'CLOSED'])]`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `supplier_id`: `$this->supplier_id`
  - `currency`: `$this->currency`
  - `allocation_method`: `$this->allocation_method`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `members`: `$this->whenLoaded('members', fn(): array => ConsortiumMemberResource::collection($this->members)->resolve($request))`
  - `price_breaks`: `$this->whenLoaded('priceBreaks', fn(): array => $this->priceBreaks->map(static fn(ConsortiumPriceBreak $break): array => ['id' => $break->id, 'item_sku' => $break->item_sku, 'min_quantity' => $break->min_quantity, 'unit_price' => $break->unit_price])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\MultiEchelonInventory\Http\Resources\ConsortiumMemberResource`**:
    - `id`: `$this->id`
    - `consortium_id`: `$this->consortium_id`
    - `consortium_code`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->code)`
    - `consortium_name`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->name)`
    - `member_tenant_id`: `$this->member_tenant_id`
    - `member_name`: `$this->whenLoaded('memberTenant', fn(): ?string => $this->memberTenant?->name)`
    - `status`: `$this->status`
    - `share_pct`: `$this->share_pct`
    - `is_coordinator`: `$this->is_coordinator`
    - `invited_at`: `$this->invited_at?->toIso8601String()`
    - `consented_at`: `$this->consented_at?->toIso8601String()`
    - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['members.memberTenant:id,name', 'priceBreaks']`
- **Service / Action Calls**: `$this->consortia->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/consortia/{id}/members`

- **Route Name**: `inventory-optimization.consortia.members.invite`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController@invite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\InviteConsortiumMemberRequest`
  - **Regole**:
    - `member_tenant_id`: `['required', 'uuid']`
    - `share_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumMemberResource`
  - `id`: `$this->id`
  - `consortium_id`: `$this->consortium_id`
  - `consortium_code`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->code)`
  - `consortium_name`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->name)`
  - `member_tenant_id`: `$this->member_tenant_id`
  - `member_name`: `$this->whenLoaded('memberTenant', fn(): ?string => $this->memberTenant?->name)`
  - `status`: `$this->status`
  - `share_pct`: `$this->share_pct`
  - `is_coordinator`: `$this->is_coordinator`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `consented_at`: `$this->consented_at?->toIso8601String()`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'memberTenant:id,name'`
- **Service / Action Calls**: `$this->consortia->invite()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory-optimization/consortia/{id}/members/{memberId}`

- **Route Name**: `inventory-optimization.consortia.members.update`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`, `memberId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\UpdateConsortiumMemberRequest`
  - **Regole**:
    - `share_pct`: `['present', 'nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumMemberResource`
  - `id`: `$this->id`
  - `consortium_id`: `$this->consortium_id`
  - `consortium_code`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->code)`
  - `consortium_name`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->name)`
  - `member_tenant_id`: `$this->member_tenant_id`
  - `member_name`: `$this->whenLoaded('memberTenant', fn(): ?string => $this->memberTenant?->name)`
  - `status`: `$this->status`
  - `share_pct`: `$this->share_pct`
  - `is_coordinator`: `$this->is_coordinator`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `consented_at`: `$this->consented_at?->toIso8601String()`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'memberTenant:id,name'`
- **Service / Action Calls**: `$this->consortia->updateShare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/inventory-optimization/consortia/{id}/members/{memberId}`

- **Route Name**: `inventory-optimization.consortia.members.destroy`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`, `memberId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\ConsortiumDecisionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, __('inventory_optimization.messages.consortium_member_removed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consortia->removeMember()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory-optimization/consortia/{id}/price-breaks`

- **Route Name**: `inventory-optimization.consortia.price-breaks`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumController@syncPriceBreaks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\SyncPriceBreaksRequest`
  - **Regole**:
    - `breaks`: `['present', 'array', 'max:100']`
    - `breaks.*.item_sku`: `['nullable', 'string', 'max:80']`
    - `breaks.*.min_quantity`: `['required', 'numeric', 'gt:0', 'max:99999999']`
    - `breaks.*.unit_price`: `['required', 'numeric', 'min:0', 'max:99999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `supplier_id`: `$this->supplier_id`
  - `currency`: `$this->currency`
  - `allocation_method`: `$this->allocation_method`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `members`: `$this->whenLoaded('members', fn(): array => ConsortiumMemberResource::collection($this->members)->resolve($request))`
  - `price_breaks`: `$this->whenLoaded('priceBreaks', fn(): array => $this->priceBreaks->map(static fn(ConsortiumPriceBreak $break): array => ['id' => $break->id, 'item_sku' => $break->item_sku, 'min_quantity' => $break->min_quantity, 'unit_price' => $break->unit_price])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\MultiEchelonInventory\Http\Resources\ConsortiumMemberResource`**:
    - `id`: `$this->id`
    - `consortium_id`: `$this->consortium_id`
    - `consortium_code`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->code)`
    - `consortium_name`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->name)`
    - `member_tenant_id`: `$this->member_tenant_id`
    - `member_name`: `$this->whenLoaded('memberTenant', fn(): ?string => $this->memberTenant?->name)`
    - `status`: `$this->status`
    - `share_pct`: `$this->share_pct`
    - `is_coordinator`: `$this->is_coordinator`
    - `invited_at`: `$this->invited_at?->toIso8601String()`
    - `consented_at`: `$this->consented_at?->toIso8601String()`
    - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['members.memberTenant:id,name', 'priceBreaks']`
- **Service / Action Calls**: `$this->consortia->syncPriceBreaks()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/consortia/{id}/runs`

- **Route Name**: `inventory-optimization.consortia.runs.index`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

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

### `POST /api/v1/inventory-optimization/consortia/{id}/runs`

- **Route Name**: `inventory-optimization.consortia.runs.generate`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\ConsortiumDecisionRequest`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumRunResource`
  - `id`: `$this->id`
  - `consortium_id`: `$this->consortium_id`
  - `run_date`: `$this->run_date->toDateString()`
  - `status`: `$this->status`
  - `allocation_method`: `$this->allocation_method`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `members_count`: `$this->members_count`
  - `total_quantity`: `$this->total_quantity`
  - `base_amount`: `$this->base_amount`
  - `total_amount`: `$this->total_amount`
  - `savings_amount`: `$this->savings_amount`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `purchase_requisition_number`: `$this->purchase_requisition_number`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `ordered_at`: `$this->ordered_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(ConsortiumRunLine $line): array => ['id' => $line->id, 'item_sku' => $line->item_sku, 'item_name' => $line->item_name, 'total_quantity' => $line->total_quantity, 'base_unit_price' => $line->base_unit_price, 'unit_price' => $line->unit_price, 'price_break_min_quantity' => $line->price_break_min_quantity, 'base_amount' => $line->base_amount, 'total_amount' => $line->total_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->runs->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/consortium-invitations`

- **Route Name**: `inventory-optimization.consortium-invitations.index`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController@invitations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumMemberResource`
  - `id`: `$this->id`
  - `consortium_id`: `$this->consortium_id`
  - `consortium_code`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->code)`
  - `consortium_name`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->name)`
  - `member_tenant_id`: `$this->member_tenant_id`
  - `member_name`: `$this->whenLoaded('memberTenant', fn(): ?string => $this->memberTenant?->name)`
  - `status`: `$this->status`
  - `share_pct`: `$this->share_pct`
  - `is_coordinator`: `$this->is_coordinator`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `consented_at`: `$this->consented_at?->toIso8601String()`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consortia->invitationsOfCurrentCompany()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/consortium-invitations/{id}/respond`

- **Route Name**: `inventory-optimization.consortium-invitations.respond`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumMemberController@respond`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\RespondConsortiumInvitationRequest`
  - **Regole**:
    - `decision`: `['required', Rule::in(['accept', 'decline', 'withdraw'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumMemberResource`
  - `id`: `$this->id`
  - `consortium_id`: `$this->consortium_id`
  - `consortium_code`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->code)`
  - `consortium_name`: `$this->whenLoaded('consortium', fn(): ?string => $this->consortium?->name)`
  - `member_tenant_id`: `$this->member_tenant_id`
  - `member_name`: `$this->whenLoaded('memberTenant', fn(): ?string => $this->memberTenant?->name)`
  - `status`: `$this->status`
  - `share_pct`: `$this->share_pct`
  - `is_coordinator`: `$this->is_coordinator`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `consented_at`: `$this->consented_at?->toIso8601String()`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consortia->respond()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/consortium-runs/{id}`

- **Route Name**: `inventory-optimization.consortium-runs.show`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumRunResource`
  - `id`: `$this->id`
  - `consortium_id`: `$this->consortium_id`
  - `run_date`: `$this->run_date->toDateString()`
  - `status`: `$this->status`
  - `allocation_method`: `$this->allocation_method`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `members_count`: `$this->members_count`
  - `total_quantity`: `$this->total_quantity`
  - `base_amount`: `$this->base_amount`
  - `total_amount`: `$this->total_amount`
  - `savings_amount`: `$this->savings_amount`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `purchase_requisition_number`: `$this->purchase_requisition_number`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `ordered_at`: `$this->ordered_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(ConsortiumRunLine $line): array => ['id' => $line->id, 'item_sku' => $line->item_sku, 'item_name' => $line->item_name, 'total_quantity' => $line->total_quantity, 'base_unit_price' => $line->base_unit_price, 'unit_price' => $line->unit_price, 'price_break_min_quantity' => $line->price_break_min_quantity, 'base_amount' => $line->base_amount, 'total_amount' => $line->total_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/consortium-runs/{id}/approve`

- **Route Name**: `inventory-optimization.consortium-runs.approve`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\ConsortiumDecisionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumRunResource`
  - `id`: `$this->id`
  - `consortium_id`: `$this->consortium_id`
  - `run_date`: `$this->run_date->toDateString()`
  - `status`: `$this->status`
  - `allocation_method`: `$this->allocation_method`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `members_count`: `$this->members_count`
  - `total_quantity`: `$this->total_quantity`
  - `base_amount`: `$this->base_amount`
  - `total_amount`: `$this->total_amount`
  - `savings_amount`: `$this->savings_amount`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `purchase_requisition_number`: `$this->purchase_requisition_number`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `ordered_at`: `$this->ordered_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(ConsortiumRunLine $line): array => ['id' => $line->id, 'item_sku' => $line->item_sku, 'item_name' => $line->item_name, 'total_quantity' => $line->total_quantity, 'base_unit_price' => $line->base_unit_price, 'unit_price' => $line->unit_price, 'price_break_min_quantity' => $line->price_break_min_quantity, 'base_amount' => $line->base_amount, 'total_amount' => $line->total_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->runs->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/consortium-runs/{id}/cancel`

- **Route Name**: `inventory-optimization.consortium-runs.cancel`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\ConsortiumDecisionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumRunResource`
  - `id`: `$this->id`
  - `consortium_id`: `$this->consortium_id`
  - `run_date`: `$this->run_date->toDateString()`
  - `status`: `$this->status`
  - `allocation_method`: `$this->allocation_method`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `members_count`: `$this->members_count`
  - `total_quantity`: `$this->total_quantity`
  - `base_amount`: `$this->base_amount`
  - `total_amount`: `$this->total_amount`
  - `savings_amount`: `$this->savings_amount`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `purchase_requisition_number`: `$this->purchase_requisition_number`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `ordered_at`: `$this->ordered_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(ConsortiumRunLine $line): array => ['id' => $line->id, 'item_sku' => $line->item_sku, 'item_name' => $line->item_name, 'total_quantity' => $line->total_quantity, 'base_unit_price' => $line->base_unit_price, 'unit_price' => $line->unit_price, 'price_break_min_quantity' => $line->price_break_min_quantity, 'base_amount' => $line->base_amount, 'total_amount' => $line->total_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/consortium-runs/{id}/order`

- **Route Name**: `inventory-optimization.consortium-runs.order`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@order`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\ConsortiumDecisionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ConsortiumRunResource`
  - `id`: `$this->id`
  - `consortium_id`: `$this->consortium_id`
  - `run_date`: `$this->run_date->toDateString()`
  - `status`: `$this->status`
  - `allocation_method`: `$this->allocation_method`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `members_count`: `$this->members_count`
  - `total_quantity`: `$this->total_quantity`
  - `base_amount`: `$this->base_amount`
  - `total_amount`: `$this->total_amount`
  - `savings_amount`: `$this->savings_amount`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `purchase_requisition_number`: `$this->purchase_requisition_number`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `ordered_at`: `$this->ordered_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(ConsortiumRunLine $line): array => ['id' => $line->id, 'item_sku' => $line->item_sku, 'item_name' => $line->item_name, 'total_quantity' => $line->total_quantity, 'base_unit_price' => $line->base_unit_price, 'unit_price' => $line->unit_price, 'price_break_min_quantity' => $line->price_break_min_quantity, 'base_amount' => $line->base_amount, 'total_amount' => $line->total_amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->runs->order()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/consortium-runs/{id}/statements`

- **Route Name**: `inventory-optimization.consortium-runs.statements`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@statements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->statements->forRun(ConsortiumRun::query()->findOrFail($id)), __('inventory_optimization.messages.ok'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->forRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/consortium-statements`

- **Route Name**: `inventory-optimization.consortium-statements`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ConsortiumRunController@ownStatements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->statements->forCurrentCompany(), __('inventory_optimization.messages.ok'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->forCurrentCompany()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/matrix`

- **Route Name**: `inventory-optimization.matrix`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\MatrixController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\WarehouseScopeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `$this->warehouseRules()`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->queries->matrix($request->validated('warehouse_id')), __('inventory_optimization.messages.ok'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->matrix()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/matrix/items`

- **Route Name**: `inventory-optimization.matrix.items`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\MatrixController@items`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\MatrixItemsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['warehouse_id' => $this->warehouseRules(), 'quadrant' => ['sometimes', 'nullable', Rule::in(AbcXyzClassifier::quadrants())]] + $this->pagingRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->matrixItems()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/parameters`

- **Route Name**: `inventory-optimization.parameters.index`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ParameterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\ParametersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['warehouse_id' => $this->warehouseRules(), 'quadrant' => ['sometimes', 'nullable', Rule::in(AbcXyzClassifier::quadrants())], 'reorder_status' => ['sometimes', 'nullable', Rule::in(['below_rop', 'ok'])], 'suggested_action' => ['sometimes', 'nullable', Rule::in(SuggestedAction::values())]] + $this->pagingRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->parameters()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/parameters/{id}`

- **Route Name**: `inventory-optimization.parameters.show`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\ParameterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\SeasonalIndexResource`
  - `stock_item_id`: `$this->stock_item_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `month`: `$this->month`
  - `seasonality_index`: `$this->seasonality_index`
  - `historical_avg_demand`: `$this->historical_avg_demand`
  - `de_seasonalized_demand`: `$this->de_seasonalized_demand`
  - `is_default`: `$this->is_default`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\ParameterResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `sku`: `$this->item?->sku`
  - `name`: `$this->item?->name`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_name`: `$this->warehouse?->name`
  - `quadrant`: `$this->combined_quadrant`
  - `calculation_date`: `$this->calculation_date->toDateString()`
  - `avg_daily_demand`: `$this->avg_daily_demand`
  - `seasonal_daily_demand`: `$this->seasonal_daily_demand`
  - `demand_std_dev`: `$this->demand_std_dev`
  - `avg_lead_time_days`: `$this->avg_lead_time_days`
  - `lead_time_std_dev_days`: `$this->lead_time_std_dev_days`
  - `target_service_level_pct`: `$this->target_service_level_pct`
  - `z_score`: `$this->z_score`
  - `safety_stock_qty`: `$this->safety_stock_qty`
  - `reorder_point_qty`: `$this->reorder_point_qty`
  - `economic_order_quantity`: `$this->economic_order_quantity`
  - `annual_demand`: `$this->annual_demand`
  - `ordering_cost`: `$this->ordering_cost`
  - `unit_holding_cost`: `$this->unit_holding_cost`
  - `current_stock_qty`: `$this->current_stock_qty`
  - `needed_qty`: `$this->needed_qty`
  - `suggested_po_qty`: `$this->suggested_po_qty`
  - `suggested_action`: `$this->suggested_action`
  - `below_rop`: `$this->isBelowReorderPoint()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->parameterDetail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/policies`

- **Route Name**: `inventory-optimization.policies.show`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\PolicyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\WarehouseScopeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `$this->warehouseRules()`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `abc_criterion`: `$this->abc_criterion`
  - `abc_a_pct`: `$this->abc_a_pct`
  - `abc_b_pct`: `$this->abc_b_pct`
  - `abc_c_pct`: `$this->abc_c_pct`
  - `lookback_months`: `$this->lookback_months`
  - `xyz_x_max_cv`: `$this->xyz_x_max_cv`
  - `xyz_y_max_cv`: `$this->xyz_y_max_cv`
  - `intermittent_zero_ratio`: `$this->intermittent_zero_ratio`
  - `croston_alpha`: `$this->croston_alpha`
  - `service_levels`: `$levels`
  - `excess_stock_days`: `$this->excess_stock_days`
  - `ordering_cost`: `$this->ordering_cost`
  - `holding_cost_rate_pct`: `$this->holding_cost_rate_pct`
  - `review_period_days`: `$this->review_period_days`
  - `default_lead_time_days`: `$this->default_lead_time_days`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policies->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory-optimization/policies`

- **Route Name**: `inventory-optimization.policies.update`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\PolicyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\UpdatePolicyRequest`
  - `authorize()`: `return Gate::allows('inventory.manage');`
  - **Regole**:
    - `__raw__`: `return ['warehouse_id' => $this->warehouseRules(), 'abc_criterion' => ['sometimes', Rule::in(AbcCriterion::values())], 'abc_a_pct' => ['required_with:abc_b_pct,abc_c_pct', 'numeric', 'min:1', 'max:98'], 'abc_b_pct' => ['required_with:abc_a_pct,abc_c_pct', 'numeric', 'min:1', 'max:98'], 'abc_c_pct' => ['required_with:abc_a_pct,abc_b_pct', 'numeric', 'min:0', 'max:98'], 'lookback_months' => ['sometimes', 'integer', 'min:3', 'max:36'], 'xyz_x_max_cv' => ['sometimes', 'numeric', 'min:0.01', 'max:10'], 'xyz_y_max_cv' => ['sometimes', 'numeric', 'gt:xyz_x_max_cv', 'max:20'], 'intermittent_zero_ratio' => ['sometimes', 'numeric', 'min:0.1', 'max:0.99'], 'croston_alpha' => ['sometimes', 'numeric', 'min:0.1', 'max:0.3'], 'excess_stock_days' => ['sometimes', 'integer', 'min:1', 'max:730'], 'ordering_cost' => ['sometimes', 'numeric', 'min:0', 'max:1000000'], 'holding_cost_rate_pct' => ['sometimes', 'numeric', 'min:0', 'max:100'], 'review_period_days' => ['sometimes', 'integer', 'min:1', 'max:365'], 'default_lead_time_days' => ['sometimes', 'integer', 'min:0', 'max:365'], 'is_active' => ['sometimes', 'boolean']] + $this->serviceLevelRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `abc_criterion`: `$this->abc_criterion`
  - `abc_a_pct`: `$this->abc_a_pct`
  - `abc_b_pct`: `$this->abc_b_pct`
  - `abc_c_pct`: `$this->abc_c_pct`
  - `lookback_months`: `$this->lookback_months`
  - `xyz_x_max_cv`: `$this->xyz_x_max_cv`
  - `xyz_y_max_cv`: `$this->xyz_y_max_cv`
  - `intermittent_zero_ratio`: `$this->intermittent_zero_ratio`
  - `croston_alpha`: `$this->croston_alpha`
  - `service_levels`: `$levels`
  - `excess_stock_days`: `$this->excess_stock_days`
  - `ordering_cost`: `$this->ordering_cost`
  - `holding_cost_rate_pct`: `$this->holding_cost_rate_pct`
  - `review_period_days`: `$this->review_period_days`
  - `default_lead_time_days`: `$this->default_lead_time_days`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policies->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/purchase-drafts`

- **Route Name**: `inventory-optimization.purchase-drafts.index`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\PurchaseDraftController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item:id,sku,name', 'warehouse:id,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/purchase-drafts`

- **Route Name**: `inventory-optimization.purchase-drafts.store`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\PurchaseDraftController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\CreatePurchaseDraftsRequest`
  - **Regole**:
    - `calculation_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `calculation_ids.*`: `['required', 'uuid', 'distinct']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->drafts->createFromCalculations($request->validated('calculation_ids'), $request->user()?->id), __('inventory_optimization.messages.purchase_draft_created'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->drafts->createFromCalculations()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/recalculate`

- **Route Name**: `inventory-optimization.recalculate`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\RecalculationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\RecalculateRequest`
  - `authorize()`: `return Gate::allows('inventory.manage');`
  - **Regole**:
    - `warehouse_id`: `$this->warehouseRules()`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($summary, __('inventory_optimization.messages.recalculated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runner->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/seasonal-indices`

- **Route Name**: `inventory-optimization.seasonal-indices`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\MatrixController@seasonalIndices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\SeasonalIndicesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `$this->warehouseRules()`
    - `stock_item_id`: `['nullable', 'uuid', Rule::exists('stock_items', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\SeasonalIndexResource`
  - `stock_item_id`: `$this->stock_item_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `month`: `$this->month`
  - `seasonality_index`: `$this->seasonality_index`
  - `historical_avg_demand`: `$this->historical_avg_demand`
  - `de_seasonalized_demand`: `$this->de_seasonalized_demand`
  - `is_default`: `$this->is_default`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->seasonalIndices()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/simulate`

- **Route Name**: `inventory-optimization.simulate`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\AnalyticsController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\SimulateRequest`
  - `authorize()`: `return $this->routeIs('inventory-optimization.simulate.apply') ? Gate::allows('inventory.manage') : true;`
  - **Regole**:
    - `__raw__`: `return ['warehouse_id' => $this->warehouseRules(), 'service_levels' => ['required', 'array', 'min:1']] + $this->serviceLevelRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->analytics->simulate($data['warehouse_id'] ?? null, $data['service_levels']), __('inventory_optimization.messages.simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->simulate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/simulate/apply`

- **Route Name**: `inventory-optimization.simulate.apply`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\AnalyticsController@apply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\SimulateRequest`
  - `authorize()`: `return $this->routeIs('inventory-optimization.simulate.apply') ? Gate::allows('inventory.manage') : true;`
  - **Regole**:
    - `__raw__`: `return ['warehouse_id' => $this->warehouseRules(), 'service_levels' => ['required', 'array', 'min:1']] + $this->serviceLevelRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `abc_criterion`: `$this->abc_criterion`
  - `abc_a_pct`: `$this->abc_a_pct`
  - `abc_b_pct`: `$this->abc_b_pct`
  - `abc_c_pct`: `$this->abc_c_pct`
  - `lookback_months`: `$this->lookback_months`
  - `xyz_x_max_cv`: `$this->xyz_x_max_cv`
  - `xyz_y_max_cv`: `$this->xyz_y_max_cv`
  - `intermittent_zero_ratio`: `$this->intermittent_zero_ratio`
  - `croston_alpha`: `$this->croston_alpha`
  - `service_levels`: `$levels`
  - `excess_stock_days`: `$this->excess_stock_days`
  - `ordering_cost`: `$this->ordering_cost`
  - `holding_cost_rate_pct`: `$this->holding_cost_rate_pct`
  - `review_period_days`: `$this->review_period_days`
  - `default_lead_time_days`: `$this->default_lead_time_days`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policies->applyServiceLevels()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory-optimization/transfers`

- **Route Name**: `inventory-optimization.transfers.index`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\TransferSuggestionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\TransfersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['warehouse_id' => $this->warehouseRules(), 'status' => ['sometimes', 'nullable', Rule::in(TransferSuggestionStatus::values())]] + $this->pagingRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->transfers()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/transfers/bulk-approve`

- **Route Name**: `inventory-optimization.transfers.bulk-approve`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\TransferSuggestionController@bulkApprove`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\BulkApproveTransfersRequest`
  - `authorize()`: `return Gate::allows('inventory.manage');`
  - **Regole**:
    - `ids`: `['required', 'array', 'min:1', 'max:200']`
    - `ids.*`: `['uuid', 'distinct']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->suggestions->approveMany($request->validated('ids'), $request->user()?->id), __('inventory_optimization.messages.transfers_bulk_approved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->suggestions->approveMany()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/transfers/{id}/approve`

- **Route Name**: `inventory-optimization.transfers.approve`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\TransferSuggestionController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\ApproveTransferRequest`
  - `authorize()`: `return Gate::allows('inventory.manage');`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\TransferSuggestionResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `sku`: `$this->item?->sku`
  - `name`: `$this->item?->name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `source_warehouse_name`: `$this->sourceWarehouse?->name`
  - `destination_warehouse_id`: `$this->destination_warehouse_id`
  - `destination_warehouse_name`: `$this->destinationWarehouse?->name`
  - `suggested_qty`: `$this->suggested_qty`
  - `source_available_qty`: `$this->source_available_qty`
  - `source_excess_qty`: `$this->source_excess_qty`
  - `destination_current_qty`: `$this->destination_current_qty`
  - `destination_rop`: `$this->destination_rop`
  - `estimated_transfer_cost`: `$this->estimated_transfer_cost`
  - `estimated_po_savings`: `$this->estimated_po_savings`
  - `status`: `$this->status`
  - `generated_transfer_order_id`: `$this->generated_transfer_order_id`
  - `generated_transfer_number`: `$this->transferOrder?->transfer_number`
  - `rejection_reason`: `$this->rejection_reason`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item:id,sku,name', 'sourceWarehouse:id,name', 'destinationWarehouse:id,name', 'transferOrder:id,transfer_number']`
- **Service / Action Calls**: `$this->suggestions->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory-optimization/transfers/{id}/reject`

- **Route Name**: `inventory-optimization.transfers.reject`
- **Action**: `Modules\MultiEchelonInventory\Http\Controllers\TransferSuggestionController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiEchelonInventory\Http\Requests\RejectTransferRequest`
  - `authorize()`: `return Gate::allows('inventory.manage');`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiEchelonInventory\Http\Resources\TransferSuggestionResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `sku`: `$this->item?->sku`
  - `name`: `$this->item?->name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `source_warehouse_name`: `$this->sourceWarehouse?->name`
  - `destination_warehouse_id`: `$this->destination_warehouse_id`
  - `destination_warehouse_name`: `$this->destinationWarehouse?->name`
  - `suggested_qty`: `$this->suggested_qty`
  - `source_available_qty`: `$this->source_available_qty`
  - `source_excess_qty`: `$this->source_excess_qty`
  - `destination_current_qty`: `$this->destination_current_qty`
  - `destination_rop`: `$this->destination_rop`
  - `estimated_transfer_cost`: `$this->estimated_transfer_cost`
  - `estimated_po_savings`: `$this->estimated_po_savings`
  - `status`: `$this->status`
  - `generated_transfer_order_id`: `$this->generated_transfer_order_id`
  - `generated_transfer_number`: `$this->transferOrder?->transfer_number`
  - `rejection_reason`: `$this->rejection_reason`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item:id,sku,name', 'sourceWarehouse:id,name', 'destinationWarehouse:id,name', 'transferOrder:id,transfer_number']`
- **Service / Action Calls**: `$this->suggestions->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

