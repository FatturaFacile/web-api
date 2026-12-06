# Modulo: SUBCONTRACTING

Totale endpoint: **17**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/subcontracting/cross-border` | `subcontracting.cross-border` | `Modules\Subcontracting\Http\Controllers\SubcontractingReportController@crossBorder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `GET|HEAD` | `/api/v1/subcontracting/dashboard` | `subcontracting.dashboard` | `Modules\Subcontracting\Http\Controllers\SubcontractingReportController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `GET|HEAD` | `/api/v1/subcontracting/lookups` | `subcontracting.lookups` | `Modules\Subcontracting\Http\Controllers\SubcontractingReportController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `GET|HEAD` | `/api/v1/subcontracting/orders` | `subcontracting.orders.index` | `Modules\Subcontracting\Http\Controllers\SubcontractingOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `POST` | `/api/v1/subcontracting/orders` | `subcontracting.orders.store` | `Modules\Subcontracting\Http\Controllers\SubcontractingOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `GET|HEAD` | `/api/v1/subcontracting/orders/{id}` | `subcontracting.orders.show` | `Modules\Subcontracting\Http\Controllers\SubcontractingOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `POST` | `/api/v1/subcontracting/orders/{id}/cancel` | `subcontracting.orders.cancel` | `Modules\Subcontracting\Http\Controllers\SubcontractingOrderController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `POST` | `/api/v1/subcontracting/orders/{id}/confirm` | `subcontracting.orders.confirm` | `Modules\Subcontracting\Http\Controllers\SubcontractingOrderController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `POST` | `/api/v1/subcontracting/orders/{id}/deliver` | `subcontracting.orders.deliver` | `Modules\Subcontracting\Http\Controllers\ActiveFlowController@deliver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `POST` | `/api/v1/subcontracting/orders/{id}/dispatch` | `subcontracting.orders.dispatch` | `Modules\Subcontracting\Http\Controllers\PassiveFlowController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `POST` | `/api/v1/subcontracting/orders/{id}/production` | `subcontracting.orders.production` | `Modules\Subcontracting\Http\Controllers\ActiveFlowController@production` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `POST` | `/api/v1/subcontracting/orders/{id}/receive` | `subcontracting.orders.receive` | `Modules\Subcontracting\Http\Controllers\PassiveFlowController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `POST` | `/api/v1/subcontracting/orders/{id}/receive-customer-materials` | `subcontracting.orders.receive-customer-materials` | `Modules\Subcontracting\Http\Controllers\ActiveFlowController@receiveMaterials` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `POST` | `/api/v1/subcontracting/orders/{id}/receive-preview` | `subcontracting.orders.receive-preview` | `Modules\Subcontracting\Http\Controllers\PassiveFlowController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `POST` | `/api/v1/subcontracting/orders/{id}/return-unused` | `subcontracting.orders.return-unused` | `Modules\Subcontracting\Http\Controllers\PassiveFlowController@returnUnused` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `GET|HEAD` | `/api/v1/subcontracting/register` | `subcontracting.register` | `Modules\Subcontracting\Http\Controllers\SubcontractingReportController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |
| `GET|HEAD` | `/api/v1/subcontracting/register/export/{format}` | `subcontracting.register.export` | `Modules\Subcontracting\Http\Controllers\SubcontractingReportController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/subcontracting/cross-border`

- **Route Name**: `subcontracting.cross-border`
- **Action**: `Modules\Subcontracting\Http\Controllers\SubcontractingReportController@crossBorder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\CrossBorderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customs_regime`: `['nullable', Rule::enum(CustomsProcessingRegime::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->reports->crossBorder($this->tenantId(), $request->validated('customs_regime')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->crossBorder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subcontracting/dashboard`

- **Route Name**: `subcontracting.dashboard`
- **Action**: `Modules\Subcontracting\Http\Controllers\SubcontractingReportController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\DashboardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `direction`: `['nullable', Rule::enum(Direction::class)]`
    - `partner_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `lot_id`: `['nullable', 'uuid']`
    - `deadline_status`: `['nullable', Rule::enum(DeadlineStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->reports->dashboard($this->tenantId(), $request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->dashboard()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subcontracting/lookups`

- **Route Name**: `subcontracting.lookups`
- **Action**: `Modules\Subcontracting\Http\Controllers\SubcontractingReportController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['directions' => Direction::values(), 'subcontracting_types' => SubcontractingType::values(), 'statuses' => OrderStatus::values(), 'customs_regimes' => CustomsProcessingRegime::values(), 'movement_types' => LedgerMovementType::values(), 'deadline_statuses' => DeadlineStatus::values()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subcontracting/orders`

- **Route Name**: `subcontracting.orders.index`
- **Action**: `Modules\Subcontracting\Http\Controllers\SubcontractingOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\OrderIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `direction`: `['nullable', Rule::enum(Direction::class)]`
    - `status`: `['nullable', Rule::enum(OrderStatus::class)]`
    - `partner_id`: `['nullable', 'uuid']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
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

### `POST /api/v1/subcontracting/orders`

- **Route Name**: `subcontracting.orders.store`
- **Action**: `Modules\Subcontracting\Http\Controllers\SubcontractingOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\CreateSubcontractingOrderRequest`
  - `authorize()`: `return $this->user()?->can('create', SubcontractingOrder::class) ?? false;`
  - **Regole**:
    - `direction`: `['required', Rule::enum(Direction::class)]`
    - `subcontracting_type`: `['required', Rule::enum(SubcontractingType::class)]`
    - `partner_id`: `['required', 'uuid']`
    - `output_product_id`: `['required', 'uuid']`
    - `planned_quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `unit_service_cost`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `expected_return_date`: `['nullable', 'date']`
    - `bom_id`: `['nullable', 'uuid']`
    - `linked_production_order_id`: `['nullable', 'uuid']`
    - `linked_production_order_operation_id`: `['nullable', 'uuid']`
    - `routing_operation_label`: `['nullable', 'string', 'max:200']`
    - `source_warehouse_id`: `['nullable', 'uuid']`
    - `customs_regime`: `['nullable', Rule::enum(CustomsProcessingRegime::class)]`
    - `customs_declaration_id`: `['nullable', 'uuid']`
    - `linked_service_purchase_order_id`: `['nullable', 'uuid']`
    - `linked_customer_sales_order_id`: `['nullable', 'uuid']`
    - `generate_service_purchase_order`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `components`: `['nullable', 'array', 'max:200']`
    - `components.*.component_product_id`: `['required', 'uuid']`
    - `components.*.unit_of_measure`: `['nullable', 'string', 'max:20']`
    - `components.*.required_qty_per_unit`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `components.*.lot_id`: `['nullable', 'uuid']`
    - `components.*.serial_number`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Subcontracting\Http\Resources\SubcontractingOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `direction`: `$this->direction->value`
  - `subcontracting_type`: `$this->subcontracting_type->value`
  - `status`: `$this->status->value`
  - `partner_type`: `$this->partner_type`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$this->partner_name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontractor_warehouse_id`: `$this->subcontractor_warehouse_id`
  - `bom_id`: `$this->bom_id`
  - `linked_production_order_id`: `$this->linked_production_order_id`
  - `linked_production_order_operation_id`: `$this->linked_production_order_operation_id`
  - `routing_operation_label`: `$this->routing_operation_label`
  - `linked_service_purchase_order_id`: `$this->linked_service_purchase_order_id`
  - `linked_customer_sales_order_id`: `$this->linked_customer_sales_order_id`
  - `outgoing_material_ddt_id`: `$this->outgoing_material_ddt_id`
  - `inbound_return_document_type`: `$this->inbound_return_document_type`
  - `inbound_return_document_id`: `$this->inbound_return_document_id`
  - `inbound_return_document_number`: `$this->inbound_return_document_number`
  - `output_product_id`: `$this->output_product_id`
  - `output_product_sku`: `$products[$this->output_product_id]->sku ?? null`
  - `output_product_name`: `$products[$this->output_product_id]->name ?? null`
  - `planned_quantity`: `$this->planned_quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `delivered_quantity`: `$this->delivered_quantity`
  - `open_quantity`: `$this->openQuantity()`
  - `unit_service_cost`: `$this->unit_service_cost`
  - `currency`: `$this->currency`
  - `expected_return_date`: `$this->expected_return_date?->toDateString()`
  - `customs_regime`: `$this->customs_regime->value`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `capitalized_service_amount`: `$this->capitalized_service_amount`
  - `capitalized_unit_cost`: `$this->capitalized_unit_cost`
  - `service_billing`: `$this->service_billing`
  - `zero_balance_sheet_value`: `$this->direction->isCustomerOwned()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `components`: `$this->whenLoaded('components', fn(): array => $this->components->map(static fn(SubcontractingOrderComponent $c): array => ['id' => $c->id, 'component_product_id' => $c->component_product_id, 'sku' => $products[$c->component_product_id]->sku ?? null, 'product_name' => $products[$c->component_product_id]->name ?? null, 'unit_of_measure' => $c->unit_of_measure, 'required_qty_per_unit' => $c->required_qty_per_unit, 'total_planned_qty' => $c->total_planned_qty, 'dispatched_qty' => $c->dispatched_qty, 'consumed_qty' => $c->consumed_qty, 'scrap_qty' => $c->scrap_qty, 'returned_unused_qty' => $c->returned_unused_qty, 'held_qty' => $c->heldQuantity(), 'to_dispatch_qty' => $c->toDispatchQuantity(), 'lot_id' => $c->lot_id, 'serial_number' => $c->serial_number])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->orders->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subcontracting/orders/{id}`

- **Route Name**: `subcontracting.orders.show`
- **Action**: `Modules\Subcontracting\Http\Controllers\SubcontractingOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Subcontracting\Http\Resources\SubcontractingOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `direction`: `$this->direction->value`
  - `subcontracting_type`: `$this->subcontracting_type->value`
  - `status`: `$this->status->value`
  - `partner_type`: `$this->partner_type`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$this->partner_name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontractor_warehouse_id`: `$this->subcontractor_warehouse_id`
  - `bom_id`: `$this->bom_id`
  - `linked_production_order_id`: `$this->linked_production_order_id`
  - `linked_production_order_operation_id`: `$this->linked_production_order_operation_id`
  - `routing_operation_label`: `$this->routing_operation_label`
  - `linked_service_purchase_order_id`: `$this->linked_service_purchase_order_id`
  - `linked_customer_sales_order_id`: `$this->linked_customer_sales_order_id`
  - `outgoing_material_ddt_id`: `$this->outgoing_material_ddt_id`
  - `inbound_return_document_type`: `$this->inbound_return_document_type`
  - `inbound_return_document_id`: `$this->inbound_return_document_id`
  - `inbound_return_document_number`: `$this->inbound_return_document_number`
  - `output_product_id`: `$this->output_product_id`
  - `output_product_sku`: `$products[$this->output_product_id]->sku ?? null`
  - `output_product_name`: `$products[$this->output_product_id]->name ?? null`
  - `planned_quantity`: `$this->planned_quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `delivered_quantity`: `$this->delivered_quantity`
  - `open_quantity`: `$this->openQuantity()`
  - `unit_service_cost`: `$this->unit_service_cost`
  - `currency`: `$this->currency`
  - `expected_return_date`: `$this->expected_return_date?->toDateString()`
  - `customs_regime`: `$this->customs_regime->value`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `capitalized_service_amount`: `$this->capitalized_service_amount`
  - `capitalized_unit_cost`: `$this->capitalized_unit_cost`
  - `service_billing`: `$this->service_billing`
  - `zero_balance_sheet_value`: `$this->direction->isCustomerOwned()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `components`: `$this->whenLoaded('components', fn(): array => $this->components->map(static fn(SubcontractingOrderComponent $c): array => ['id' => $c->id, 'component_product_id' => $c->component_product_id, 'sku' => $products[$c->component_product_id]->sku ?? null, 'product_name' => $products[$c->component_product_id]->name ?? null, 'unit_of_measure' => $c->unit_of_measure, 'required_qty_per_unit' => $c->required_qty_per_unit, 'total_planned_qty' => $c->total_planned_qty, 'dispatched_qty' => $c->dispatched_qty, 'consumed_qty' => $c->consumed_qty, 'scrap_qty' => $c->scrap_qty, 'returned_unused_qty' => $c->returned_unused_qty, 'held_qty' => $c->heldQuantity(), 'to_dispatch_qty' => $c->toDispatchQuantity(), 'lot_id' => $c->lot_id, 'serial_number' => $c->serial_number])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'components'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subcontracting/orders/{id}/cancel`

- **Route Name**: `subcontracting.orders.cancel`
- **Action**: `Modules\Subcontracting\Http\Controllers\SubcontractingOrderController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\OrderActionRequest`
  - `authorize()`: `$order = SubcontractingOrder::query()->whereKey($this->route('id'))->first();
return $order instanceof SubcontractingOrder && ($this->user()?->can('update', $order) ?? false);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Subcontracting\Http\Resources\SubcontractingOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `direction`: `$this->direction->value`
  - `subcontracting_type`: `$this->subcontracting_type->value`
  - `status`: `$this->status->value`
  - `partner_type`: `$this->partner_type`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$this->partner_name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontractor_warehouse_id`: `$this->subcontractor_warehouse_id`
  - `bom_id`: `$this->bom_id`
  - `linked_production_order_id`: `$this->linked_production_order_id`
  - `linked_production_order_operation_id`: `$this->linked_production_order_operation_id`
  - `routing_operation_label`: `$this->routing_operation_label`
  - `linked_service_purchase_order_id`: `$this->linked_service_purchase_order_id`
  - `linked_customer_sales_order_id`: `$this->linked_customer_sales_order_id`
  - `outgoing_material_ddt_id`: `$this->outgoing_material_ddt_id`
  - `inbound_return_document_type`: `$this->inbound_return_document_type`
  - `inbound_return_document_id`: `$this->inbound_return_document_id`
  - `inbound_return_document_number`: `$this->inbound_return_document_number`
  - `output_product_id`: `$this->output_product_id`
  - `output_product_sku`: `$products[$this->output_product_id]->sku ?? null`
  - `output_product_name`: `$products[$this->output_product_id]->name ?? null`
  - `planned_quantity`: `$this->planned_quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `delivered_quantity`: `$this->delivered_quantity`
  - `open_quantity`: `$this->openQuantity()`
  - `unit_service_cost`: `$this->unit_service_cost`
  - `currency`: `$this->currency`
  - `expected_return_date`: `$this->expected_return_date?->toDateString()`
  - `customs_regime`: `$this->customs_regime->value`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `capitalized_service_amount`: `$this->capitalized_service_amount`
  - `capitalized_unit_cost`: `$this->capitalized_unit_cost`
  - `service_billing`: `$this->service_billing`
  - `zero_balance_sheet_value`: `$this->direction->isCustomerOwned()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `components`: `$this->whenLoaded('components', fn(): array => $this->components->map(static fn(SubcontractingOrderComponent $c): array => ['id' => $c->id, 'component_product_id' => $c->component_product_id, 'sku' => $products[$c->component_product_id]->sku ?? null, 'product_name' => $products[$c->component_product_id]->name ?? null, 'unit_of_measure' => $c->unit_of_measure, 'required_qty_per_unit' => $c->required_qty_per_unit, 'total_planned_qty' => $c->total_planned_qty, 'dispatched_qty' => $c->dispatched_qty, 'consumed_qty' => $c->consumed_qty, 'scrap_qty' => $c->scrap_qty, 'returned_unused_qty' => $c->returned_unused_qty, 'held_qty' => $c->heldQuantity(), 'to_dispatch_qty' => $c->toDispatchQuantity(), 'lot_id' => $c->lot_id, 'serial_number' => $c->serial_number])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->orders->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subcontracting/orders/{id}/confirm`

- **Route Name**: `subcontracting.orders.confirm`
- **Action**: `Modules\Subcontracting\Http\Controllers\SubcontractingOrderController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\OrderActionRequest`
  - `authorize()`: `$order = SubcontractingOrder::query()->whereKey($this->route('id'))->first();
return $order instanceof SubcontractingOrder && ($this->user()?->can('update', $order) ?? false);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Subcontracting\Http\Resources\SubcontractingOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `direction`: `$this->direction->value`
  - `subcontracting_type`: `$this->subcontracting_type->value`
  - `status`: `$this->status->value`
  - `partner_type`: `$this->partner_type`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$this->partner_name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontractor_warehouse_id`: `$this->subcontractor_warehouse_id`
  - `bom_id`: `$this->bom_id`
  - `linked_production_order_id`: `$this->linked_production_order_id`
  - `linked_production_order_operation_id`: `$this->linked_production_order_operation_id`
  - `routing_operation_label`: `$this->routing_operation_label`
  - `linked_service_purchase_order_id`: `$this->linked_service_purchase_order_id`
  - `linked_customer_sales_order_id`: `$this->linked_customer_sales_order_id`
  - `outgoing_material_ddt_id`: `$this->outgoing_material_ddt_id`
  - `inbound_return_document_type`: `$this->inbound_return_document_type`
  - `inbound_return_document_id`: `$this->inbound_return_document_id`
  - `inbound_return_document_number`: `$this->inbound_return_document_number`
  - `output_product_id`: `$this->output_product_id`
  - `output_product_sku`: `$products[$this->output_product_id]->sku ?? null`
  - `output_product_name`: `$products[$this->output_product_id]->name ?? null`
  - `planned_quantity`: `$this->planned_quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `delivered_quantity`: `$this->delivered_quantity`
  - `open_quantity`: `$this->openQuantity()`
  - `unit_service_cost`: `$this->unit_service_cost`
  - `currency`: `$this->currency`
  - `expected_return_date`: `$this->expected_return_date?->toDateString()`
  - `customs_regime`: `$this->customs_regime->value`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `capitalized_service_amount`: `$this->capitalized_service_amount`
  - `capitalized_unit_cost`: `$this->capitalized_unit_cost`
  - `service_billing`: `$this->service_billing`
  - `zero_balance_sheet_value`: `$this->direction->isCustomerOwned()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `components`: `$this->whenLoaded('components', fn(): array => $this->components->map(static fn(SubcontractingOrderComponent $c): array => ['id' => $c->id, 'component_product_id' => $c->component_product_id, 'sku' => $products[$c->component_product_id]->sku ?? null, 'product_name' => $products[$c->component_product_id]->name ?? null, 'unit_of_measure' => $c->unit_of_measure, 'required_qty_per_unit' => $c->required_qty_per_unit, 'total_planned_qty' => $c->total_planned_qty, 'dispatched_qty' => $c->dispatched_qty, 'consumed_qty' => $c->consumed_qty, 'scrap_qty' => $c->scrap_qty, 'returned_unused_qty' => $c->returned_unused_qty, 'held_qty' => $c->heldQuantity(), 'to_dispatch_qty' => $c->toDispatchQuantity(), 'lot_id' => $c->lot_id, 'serial_number' => $c->serial_number])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->orders->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subcontracting/orders/{id}/deliver`

- **Route Name**: `subcontracting.orders.deliver`
- **Action**: `Modules\Subcontracting\Http\Controllers\ActiveFlowController@deliver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\DeliverActiveGoodsRequest`
  - `authorize()`: `$order = SubcontractingOrder::query()->whereKey($this->route('id'))->first();
return $order instanceof SubcontractingOrder && ($this->user()?->can('dispatch', $order) ?? false);`
  - **Regole**:
    - `quantity`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `return_unused_materials`: `['nullable', 'boolean']`
    - `date`: `['nullable', 'date']`
    - `carrier_name`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Subcontracting\Http\Resources\SubcontractingOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `direction`: `$this->direction->value`
  - `subcontracting_type`: `$this->subcontracting_type->value`
  - `status`: `$this->status->value`
  - `partner_type`: `$this->partner_type`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$this->partner_name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontractor_warehouse_id`: `$this->subcontractor_warehouse_id`
  - `bom_id`: `$this->bom_id`
  - `linked_production_order_id`: `$this->linked_production_order_id`
  - `linked_production_order_operation_id`: `$this->linked_production_order_operation_id`
  - `routing_operation_label`: `$this->routing_operation_label`
  - `linked_service_purchase_order_id`: `$this->linked_service_purchase_order_id`
  - `linked_customer_sales_order_id`: `$this->linked_customer_sales_order_id`
  - `outgoing_material_ddt_id`: `$this->outgoing_material_ddt_id`
  - `inbound_return_document_type`: `$this->inbound_return_document_type`
  - `inbound_return_document_id`: `$this->inbound_return_document_id`
  - `inbound_return_document_number`: `$this->inbound_return_document_number`
  - `output_product_id`: `$this->output_product_id`
  - `output_product_sku`: `$products[$this->output_product_id]->sku ?? null`
  - `output_product_name`: `$products[$this->output_product_id]->name ?? null`
  - `planned_quantity`: `$this->planned_quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `delivered_quantity`: `$this->delivered_quantity`
  - `open_quantity`: `$this->openQuantity()`
  - `unit_service_cost`: `$this->unit_service_cost`
  - `currency`: `$this->currency`
  - `expected_return_date`: `$this->expected_return_date?->toDateString()`
  - `customs_regime`: `$this->customs_regime->value`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `capitalized_service_amount`: `$this->capitalized_service_amount`
  - `capitalized_unit_cost`: `$this->capitalized_unit_cost`
  - `service_billing`: `$this->service_billing`
  - `zero_balance_sheet_value`: `$this->direction->isCustomerOwned()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `components`: `$this->whenLoaded('components', fn(): array => $this->components->map(static fn(SubcontractingOrderComponent $c): array => ['id' => $c->id, 'component_product_id' => $c->component_product_id, 'sku' => $products[$c->component_product_id]->sku ?? null, 'product_name' => $products[$c->component_product_id]->name ?? null, 'unit_of_measure' => $c->unit_of_measure, 'required_qty_per_unit' => $c->required_qty_per_unit, 'total_planned_qty' => $c->total_planned_qty, 'dispatched_qty' => $c->dispatched_qty, 'consumed_qty' => $c->consumed_qty, 'scrap_qty' => $c->scrap_qty, 'returned_unused_qty' => $c->returned_unused_qty, 'held_qty' => $c->heldQuantity(), 'to_dispatch_qty' => $c->toDispatchQuantity(), 'lot_id' => $c->lot_id, 'serial_number' => $c->serial_number])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->active->deliver()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subcontracting/orders/{id}/dispatch`

- **Route Name**: `subcontracting.orders.dispatch`
- **Action**: `Modules\Subcontracting\Http\Controllers\PassiveFlowController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\QuantityLinesRequest`
  - `authorize()`: `$order = SubcontractingOrder::query()->whereKey($this->route('id'))->first();
return $order instanceof SubcontractingOrder && ($this->user()?->can($this->ability(), $order) ?? false);`
  - **Regole**:
    - `lines`: `['nullable', 'array', 'max:200']`
    - `lines.*.component_id`: `['required', 'uuid', 'distinct']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `date`: `['nullable', 'date']`
    - `carrier_name`: `['nullable', 'string', 'max:255']`
    - `customer_ddt_number`: `['nullable', 'string', 'max:60']`
    - `customer_ddt_date`: `['nullable', 'date']`
    - `customer_ddt_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Subcontracting\Http\Resources\SubcontractingOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `direction`: `$this->direction->value`
  - `subcontracting_type`: `$this->subcontracting_type->value`
  - `status`: `$this->status->value`
  - `partner_type`: `$this->partner_type`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$this->partner_name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontractor_warehouse_id`: `$this->subcontractor_warehouse_id`
  - `bom_id`: `$this->bom_id`
  - `linked_production_order_id`: `$this->linked_production_order_id`
  - `linked_production_order_operation_id`: `$this->linked_production_order_operation_id`
  - `routing_operation_label`: `$this->routing_operation_label`
  - `linked_service_purchase_order_id`: `$this->linked_service_purchase_order_id`
  - `linked_customer_sales_order_id`: `$this->linked_customer_sales_order_id`
  - `outgoing_material_ddt_id`: `$this->outgoing_material_ddt_id`
  - `inbound_return_document_type`: `$this->inbound_return_document_type`
  - `inbound_return_document_id`: `$this->inbound_return_document_id`
  - `inbound_return_document_number`: `$this->inbound_return_document_number`
  - `output_product_id`: `$this->output_product_id`
  - `output_product_sku`: `$products[$this->output_product_id]->sku ?? null`
  - `output_product_name`: `$products[$this->output_product_id]->name ?? null`
  - `planned_quantity`: `$this->planned_quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `delivered_quantity`: `$this->delivered_quantity`
  - `open_quantity`: `$this->openQuantity()`
  - `unit_service_cost`: `$this->unit_service_cost`
  - `currency`: `$this->currency`
  - `expected_return_date`: `$this->expected_return_date?->toDateString()`
  - `customs_regime`: `$this->customs_regime->value`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `capitalized_service_amount`: `$this->capitalized_service_amount`
  - `capitalized_unit_cost`: `$this->capitalized_unit_cost`
  - `service_billing`: `$this->service_billing`
  - `zero_balance_sheet_value`: `$this->direction->isCustomerOwned()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `components`: `$this->whenLoaded('components', fn(): array => $this->components->map(static fn(SubcontractingOrderComponent $c): array => ['id' => $c->id, 'component_product_id' => $c->component_product_id, 'sku' => $products[$c->component_product_id]->sku ?? null, 'product_name' => $products[$c->component_product_id]->name ?? null, 'unit_of_measure' => $c->unit_of_measure, 'required_qty_per_unit' => $c->required_qty_per_unit, 'total_planned_qty' => $c->total_planned_qty, 'dispatched_qty' => $c->dispatched_qty, 'consumed_qty' => $c->consumed_qty, 'scrap_qty' => $c->scrap_qty, 'returned_unused_qty' => $c->returned_unused_qty, 'held_qty' => $c->heldQuantity(), 'to_dispatch_qty' => $c->toDispatchQuantity(), 'lot_id' => $c->lot_id, 'serial_number' => $c->serial_number])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passive->dispatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subcontracting/orders/{id}/production`

- **Route Name**: `subcontracting.orders.production`
- **Action**: `Modules\Subcontracting\Http\Controllers\ActiveFlowController@production`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\RecordActiveProductionRequest`
  - `authorize()`: `$order = SubcontractingOrder::query()->whereKey($this->route('id'))->first();
return $order instanceof SubcontractingOrder && ($this->user()?->can('receive', $order) ?? false);`
  - **Regole**:
    - `good_quantity`: `['required', 'numeric', 'min:0', 'max:999999999']`
    - `scrap_quantity`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `date`: `['nullable', 'date']`
    - `production_order_id`: `['nullable', 'uuid']`
    - `components`: `['nullable', 'array', 'max:200']`
    - `components.*.component_id`: `['required', 'uuid', 'distinct']`
    - `components.*.consumed_qty`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `components.*.scrap_qty`: `['nullable', 'numeric', 'min:0', 'max:999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Subcontracting\Http\Resources\SubcontractingOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `direction`: `$this->direction->value`
  - `subcontracting_type`: `$this->subcontracting_type->value`
  - `status`: `$this->status->value`
  - `partner_type`: `$this->partner_type`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$this->partner_name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontractor_warehouse_id`: `$this->subcontractor_warehouse_id`
  - `bom_id`: `$this->bom_id`
  - `linked_production_order_id`: `$this->linked_production_order_id`
  - `linked_production_order_operation_id`: `$this->linked_production_order_operation_id`
  - `routing_operation_label`: `$this->routing_operation_label`
  - `linked_service_purchase_order_id`: `$this->linked_service_purchase_order_id`
  - `linked_customer_sales_order_id`: `$this->linked_customer_sales_order_id`
  - `outgoing_material_ddt_id`: `$this->outgoing_material_ddt_id`
  - `inbound_return_document_type`: `$this->inbound_return_document_type`
  - `inbound_return_document_id`: `$this->inbound_return_document_id`
  - `inbound_return_document_number`: `$this->inbound_return_document_number`
  - `output_product_id`: `$this->output_product_id`
  - `output_product_sku`: `$products[$this->output_product_id]->sku ?? null`
  - `output_product_name`: `$products[$this->output_product_id]->name ?? null`
  - `planned_quantity`: `$this->planned_quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `delivered_quantity`: `$this->delivered_quantity`
  - `open_quantity`: `$this->openQuantity()`
  - `unit_service_cost`: `$this->unit_service_cost`
  - `currency`: `$this->currency`
  - `expected_return_date`: `$this->expected_return_date?->toDateString()`
  - `customs_regime`: `$this->customs_regime->value`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `capitalized_service_amount`: `$this->capitalized_service_amount`
  - `capitalized_unit_cost`: `$this->capitalized_unit_cost`
  - `service_billing`: `$this->service_billing`
  - `zero_balance_sheet_value`: `$this->direction->isCustomerOwned()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `components`: `$this->whenLoaded('components', fn(): array => $this->components->map(static fn(SubcontractingOrderComponent $c): array => ['id' => $c->id, 'component_product_id' => $c->component_product_id, 'sku' => $products[$c->component_product_id]->sku ?? null, 'product_name' => $products[$c->component_product_id]->name ?? null, 'unit_of_measure' => $c->unit_of_measure, 'required_qty_per_unit' => $c->required_qty_per_unit, 'total_planned_qty' => $c->total_planned_qty, 'dispatched_qty' => $c->dispatched_qty, 'consumed_qty' => $c->consumed_qty, 'scrap_qty' => $c->scrap_qty, 'returned_unused_qty' => $c->returned_unused_qty, 'held_qty' => $c->heldQuantity(), 'to_dispatch_qty' => $c->toDispatchQuantity(), 'lot_id' => $c->lot_id, 'serial_number' => $c->serial_number])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->active->recordProduction()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subcontracting/orders/{id}/receive`

- **Route Name**: `subcontracting.orders.receive`
- **Action**: `Modules\Subcontracting\Http\Controllers\PassiveFlowController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\ReceiveGoodsRequest`
  - `authorize()`: `$order = SubcontractingOrder::query()->whereKey($this->route('id'))->first();
return $order instanceof SubcontractingOrder && ($this->user()?->can('receive', $order) ?? false);`
  - **Regole**:
    - `good_quantity`: `['required', 'numeric', 'min:0', 'max:999999999']`
    - `scrap_quantity`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `date`: `['nullable', 'date']`
    - `vendor_ddt_number`: `['nullable', 'string', 'max:60']`
    - `vendor_ddt_date`: `['nullable', 'date']`
    - `inbound_document_type`: `['nullable', 'string', 'in:delivery_note,purchase_receipt']`
    - `inbound_document_id`: `['nullable', 'uuid']`
    - `output_warehouse_id`: `['nullable', 'uuid']`
    - `components`: `['nullable', 'array', 'max:200']`
    - `components.*.component_id`: `['required', 'uuid', 'distinct']`
    - `components.*.consumed_qty`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `components.*.scrap_qty`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Subcontracting\Http\Resources\SubcontractingOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `direction`: `$this->direction->value`
  - `subcontracting_type`: `$this->subcontracting_type->value`
  - `status`: `$this->status->value`
  - `partner_type`: `$this->partner_type`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$this->partner_name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontractor_warehouse_id`: `$this->subcontractor_warehouse_id`
  - `bom_id`: `$this->bom_id`
  - `linked_production_order_id`: `$this->linked_production_order_id`
  - `linked_production_order_operation_id`: `$this->linked_production_order_operation_id`
  - `routing_operation_label`: `$this->routing_operation_label`
  - `linked_service_purchase_order_id`: `$this->linked_service_purchase_order_id`
  - `linked_customer_sales_order_id`: `$this->linked_customer_sales_order_id`
  - `outgoing_material_ddt_id`: `$this->outgoing_material_ddt_id`
  - `inbound_return_document_type`: `$this->inbound_return_document_type`
  - `inbound_return_document_id`: `$this->inbound_return_document_id`
  - `inbound_return_document_number`: `$this->inbound_return_document_number`
  - `output_product_id`: `$this->output_product_id`
  - `output_product_sku`: `$products[$this->output_product_id]->sku ?? null`
  - `output_product_name`: `$products[$this->output_product_id]->name ?? null`
  - `planned_quantity`: `$this->planned_quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `delivered_quantity`: `$this->delivered_quantity`
  - `open_quantity`: `$this->openQuantity()`
  - `unit_service_cost`: `$this->unit_service_cost`
  - `currency`: `$this->currency`
  - `expected_return_date`: `$this->expected_return_date?->toDateString()`
  - `customs_regime`: `$this->customs_regime->value`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `capitalized_service_amount`: `$this->capitalized_service_amount`
  - `capitalized_unit_cost`: `$this->capitalized_unit_cost`
  - `service_billing`: `$this->service_billing`
  - `zero_balance_sheet_value`: `$this->direction->isCustomerOwned()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `components`: `$this->whenLoaded('components', fn(): array => $this->components->map(static fn(SubcontractingOrderComponent $c): array => ['id' => $c->id, 'component_product_id' => $c->component_product_id, 'sku' => $products[$c->component_product_id]->sku ?? null, 'product_name' => $products[$c->component_product_id]->name ?? null, 'unit_of_measure' => $c->unit_of_measure, 'required_qty_per_unit' => $c->required_qty_per_unit, 'total_planned_qty' => $c->total_planned_qty, 'dispatched_qty' => $c->dispatched_qty, 'consumed_qty' => $c->consumed_qty, 'scrap_qty' => $c->scrap_qty, 'returned_unused_qty' => $c->returned_unused_qty, 'held_qty' => $c->heldQuantity(), 'to_dispatch_qty' => $c->toDispatchQuantity(), 'lot_id' => $c->lot_id, 'serial_number' => $c->serial_number])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passive->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subcontracting/orders/{id}/receive-customer-materials`

- **Route Name**: `subcontracting.orders.receive-customer-materials`
- **Action**: `Modules\Subcontracting\Http\Controllers\ActiveFlowController@receiveMaterials`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\QuantityLinesRequest`
  - `authorize()`: `$order = SubcontractingOrder::query()->whereKey($this->route('id'))->first();
return $order instanceof SubcontractingOrder && ($this->user()?->can($this->ability(), $order) ?? false);`
  - **Regole**:
    - `lines`: `['nullable', 'array', 'max:200']`
    - `lines.*.component_id`: `['required', 'uuid', 'distinct']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `date`: `['nullable', 'date']`
    - `carrier_name`: `['nullable', 'string', 'max:255']`
    - `customer_ddt_number`: `['nullable', 'string', 'max:60']`
    - `customer_ddt_date`: `['nullable', 'date']`
    - `customer_ddt_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Subcontracting\Http\Resources\SubcontractingOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `direction`: `$this->direction->value`
  - `subcontracting_type`: `$this->subcontracting_type->value`
  - `status`: `$this->status->value`
  - `partner_type`: `$this->partner_type`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$this->partner_name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontractor_warehouse_id`: `$this->subcontractor_warehouse_id`
  - `bom_id`: `$this->bom_id`
  - `linked_production_order_id`: `$this->linked_production_order_id`
  - `linked_production_order_operation_id`: `$this->linked_production_order_operation_id`
  - `routing_operation_label`: `$this->routing_operation_label`
  - `linked_service_purchase_order_id`: `$this->linked_service_purchase_order_id`
  - `linked_customer_sales_order_id`: `$this->linked_customer_sales_order_id`
  - `outgoing_material_ddt_id`: `$this->outgoing_material_ddt_id`
  - `inbound_return_document_type`: `$this->inbound_return_document_type`
  - `inbound_return_document_id`: `$this->inbound_return_document_id`
  - `inbound_return_document_number`: `$this->inbound_return_document_number`
  - `output_product_id`: `$this->output_product_id`
  - `output_product_sku`: `$products[$this->output_product_id]->sku ?? null`
  - `output_product_name`: `$products[$this->output_product_id]->name ?? null`
  - `planned_quantity`: `$this->planned_quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `delivered_quantity`: `$this->delivered_quantity`
  - `open_quantity`: `$this->openQuantity()`
  - `unit_service_cost`: `$this->unit_service_cost`
  - `currency`: `$this->currency`
  - `expected_return_date`: `$this->expected_return_date?->toDateString()`
  - `customs_regime`: `$this->customs_regime->value`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `capitalized_service_amount`: `$this->capitalized_service_amount`
  - `capitalized_unit_cost`: `$this->capitalized_unit_cost`
  - `service_billing`: `$this->service_billing`
  - `zero_balance_sheet_value`: `$this->direction->isCustomerOwned()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `components`: `$this->whenLoaded('components', fn(): array => $this->components->map(static fn(SubcontractingOrderComponent $c): array => ['id' => $c->id, 'component_product_id' => $c->component_product_id, 'sku' => $products[$c->component_product_id]->sku ?? null, 'product_name' => $products[$c->component_product_id]->name ?? null, 'unit_of_measure' => $c->unit_of_measure, 'required_qty_per_unit' => $c->required_qty_per_unit, 'total_planned_qty' => $c->total_planned_qty, 'dispatched_qty' => $c->dispatched_qty, 'consumed_qty' => $c->consumed_qty, 'scrap_qty' => $c->scrap_qty, 'returned_unused_qty' => $c->returned_unused_qty, 'held_qty' => $c->heldQuantity(), 'to_dispatch_qty' => $c->toDispatchQuantity(), 'lot_id' => $c->lot_id, 'serial_number' => $c->serial_number])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->active->receiveCustomerMaterials()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subcontracting/orders/{id}/receive-preview`

- **Route Name**: `subcontracting.orders.receive-preview`
- **Action**: `Modules\Subcontracting\Http\Controllers\PassiveFlowController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\ReceiveGoodsRequest`
  - `authorize()`: `$order = SubcontractingOrder::query()->whereKey($this->route('id'))->first();
return $order instanceof SubcontractingOrder && ($this->user()?->can('receive', $order) ?? false);`
  - **Regole**:
    - `good_quantity`: `['required', 'numeric', 'min:0', 'max:999999999']`
    - `scrap_quantity`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `date`: `['nullable', 'date']`
    - `vendor_ddt_number`: `['nullable', 'string', 'max:60']`
    - `vendor_ddt_date`: `['nullable', 'date']`
    - `inbound_document_type`: `['nullable', 'string', 'in:delivery_note,purchase_receipt']`
    - `inbound_document_id`: `['nullable', 'uuid']`
    - `output_warehouse_id`: `['nullable', 'uuid']`
    - `components`: `['nullable', 'array', 'max:200']`
    - `components.*.component_id`: `['required', 'uuid', 'distinct']`
    - `components.*.consumed_qty`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `components.*.scrap_qty`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->passive->preview($this->ownedOrder($id), $request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passive->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subcontracting/orders/{id}/return-unused`

- **Route Name**: `subcontracting.orders.return-unused`
- **Action**: `Modules\Subcontracting\Http\Controllers\PassiveFlowController@returnUnused`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\QuantityLinesRequest`
  - `authorize()`: `$order = SubcontractingOrder::query()->whereKey($this->route('id'))->first();
return $order instanceof SubcontractingOrder && ($this->user()?->can($this->ability(), $order) ?? false);`
  - **Regole**:
    - `lines`: `['nullable', 'array', 'max:200']`
    - `lines.*.component_id`: `['required', 'uuid', 'distinct']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `date`: `['nullable', 'date']`
    - `carrier_name`: `['nullable', 'string', 'max:255']`
    - `customer_ddt_number`: `['nullable', 'string', 'max:60']`
    - `customer_ddt_date`: `['nullable', 'date']`
    - `customer_ddt_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Subcontracting\Http\Resources\SubcontractingOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `direction`: `$this->direction->value`
  - `subcontracting_type`: `$this->subcontracting_type->value`
  - `status`: `$this->status->value`
  - `partner_type`: `$this->partner_type`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$this->partner_name`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontractor_warehouse_id`: `$this->subcontractor_warehouse_id`
  - `bom_id`: `$this->bom_id`
  - `linked_production_order_id`: `$this->linked_production_order_id`
  - `linked_production_order_operation_id`: `$this->linked_production_order_operation_id`
  - `routing_operation_label`: `$this->routing_operation_label`
  - `linked_service_purchase_order_id`: `$this->linked_service_purchase_order_id`
  - `linked_customer_sales_order_id`: `$this->linked_customer_sales_order_id`
  - `outgoing_material_ddt_id`: `$this->outgoing_material_ddt_id`
  - `inbound_return_document_type`: `$this->inbound_return_document_type`
  - `inbound_return_document_id`: `$this->inbound_return_document_id`
  - `inbound_return_document_number`: `$this->inbound_return_document_number`
  - `output_product_id`: `$this->output_product_id`
  - `output_product_sku`: `$products[$this->output_product_id]->sku ?? null`
  - `output_product_name`: `$products[$this->output_product_id]->name ?? null`
  - `planned_quantity`: `$this->planned_quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `delivered_quantity`: `$this->delivered_quantity`
  - `open_quantity`: `$this->openQuantity()`
  - `unit_service_cost`: `$this->unit_service_cost`
  - `currency`: `$this->currency`
  - `expected_return_date`: `$this->expected_return_date?->toDateString()`
  - `customs_regime`: `$this->customs_regime->value`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `capitalized_service_amount`: `$this->capitalized_service_amount`
  - `capitalized_unit_cost`: `$this->capitalized_unit_cost`
  - `service_billing`: `$this->service_billing`
  - `zero_balance_sheet_value`: `$this->direction->isCustomerOwned()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `components`: `$this->whenLoaded('components', fn(): array => $this->components->map(static fn(SubcontractingOrderComponent $c): array => ['id' => $c->id, 'component_product_id' => $c->component_product_id, 'sku' => $products[$c->component_product_id]->sku ?? null, 'product_name' => $products[$c->component_product_id]->name ?? null, 'unit_of_measure' => $c->unit_of_measure, 'required_qty_per_unit' => $c->required_qty_per_unit, 'total_planned_qty' => $c->total_planned_qty, 'dispatched_qty' => $c->dispatched_qty, 'consumed_qty' => $c->consumed_qty, 'scrap_qty' => $c->scrap_qty, 'returned_unused_qty' => $c->returned_unused_qty, 'held_qty' => $c->heldQuantity(), 'to_dispatch_qty' => $c->toDispatchQuantity(), 'lot_id' => $c->lot_id, 'serial_number' => $c->serial_number])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passive->returnUnused()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subcontracting/register`

- **Route Name**: `subcontracting.register`
- **Action**: `Modules\Subcontracting\Http\Controllers\SubcontractingReportController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\RegisterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `direction`: `['nullable', Rule::enum(Direction::class)]`
    - `partner_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `order_id`: `['nullable', 'uuid']`
    - `movement_type`: `['nullable', Rule::enum(LedgerMovementType::class)]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `deadline_status`: `['nullable', Rule::enum(DeadlineStatus::class)]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($page->items(), $this->message('listed'), 200, ['current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subcontracting/register/export/{format}`

- **Route Name**: `subcontracting.register.export`
- **Action**: `Modules\Subcontracting\Http\Controllers\SubcontractingReportController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subcontracting`

#### Parametri di Route e Query String
- **Route Params**: `format`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Subcontracting\Http\Requests\RegisterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `direction`: `['nullable', Rule::enum(Direction::class)]`
    - `partner_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `order_id`: `['nullable', 'uuid']`
    - `movement_type`: `['nullable', Rule::enum(LedgerMovementType::class)]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `deadline_status`: `['nullable', Rule::enum(DeadlineStatus::class)]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->registerRows()`, `$this->exporter->csv()`, `$this->exporter->xlsx()`, `$this->exporter->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($format) => 'csv'`
  - Branch: `match ($format) => 'xlsx'`
  - Branch: `match ($format) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

