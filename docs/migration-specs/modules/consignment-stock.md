# Modulo: CONSIGNMENT STOCK

Totale endpoint: **18**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/consignment-stock/agreements` | `consignment-stock.agreements.index` | `Modules\ConsignmentStock\Http\Controllers\AgreementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `POST` | `/api/v1/consignment-stock/agreements` | `consignment-stock.agreements.store` | `Modules\ConsignmentStock\Http\Controllers\AgreementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `GET|HEAD` | `/api/v1/consignment-stock/agreements/{id}` | `consignment-stock.agreements.show` | `Modules\ConsignmentStock\Http\Controllers\AgreementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `PUT` | `/api/v1/consignment-stock/agreements/{id}` | `consignment-stock.agreements.update` | `Modules\ConsignmentStock\Http\Controllers\AgreementController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `DELETE` | `/api/v1/consignment-stock/agreements/{id}` | `consignment-stock.agreements.destroy` | `Modules\ConsignmentStock\Http\Controllers\AgreementController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `POST` | `/api/v1/consignment-stock/agreements/{id}/consumption` | `consignment-stock.consumption.store` | `Modules\ConsignmentStock\Http\Controllers\ConsumptionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `POST` | `/api/v1/consignment-stock/agreements/{id}/consumption/preview` | `consignment-stock.consumption.preview` | `Modules\ConsignmentStock\Http\Controllers\ConsumptionController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `POST` | `/api/v1/consignment-stock/agreements/{id}/dispatch` | `consignment-stock.agreements.dispatch` | `Modules\ConsignmentStock\Http\Controllers\AgreementController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `POST` | `/api/v1/consignment-stock/agreements/{id}/replenish` | `consignment-stock.agreements.replenish` | `Modules\ConsignmentStock\Http\Controllers\AgreementController@replenish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `POST` | `/api/v1/consignment-stock/agreements/{id}/returns` | `consignment-stock.agreements.returns` | `Modules\ConsignmentStock\Http\Controllers\AgreementController@returns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `GET|HEAD` | `/api/v1/consignment-stock/dashboard` | `consignment-stock.dashboard` | `Modules\ConsignmentStock\Http\Controllers\ReportController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `GET|HEAD` | `/api/v1/consignment-stock/declarations` | `consignment-stock.declarations.index` | `Modules\ConsignmentStock\Http\Controllers\ConsumptionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `GET|HEAD` | `/api/v1/consignment-stock/lots` | `consignment-stock.lots.index` | `Modules\ConsignmentStock\Http\Controllers\LotPositionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `POST` | `/api/v1/consignment-stock/lots/{id}/force-invoice` | `consignment-stock.lots.force-invoice` | `Modules\ConsignmentStock\Http\Controllers\LotPositionController@forceInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `GET|HEAD` | `/api/v1/consignment-stock/register` | `consignment-stock.register` | `Modules\ConsignmentStock\Http\Controllers\ReportController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `GET|HEAD` | `/api/v1/consignment-stock/register/export` | `consignment-stock.register.export` | `Modules\ConsignmentStock\Http\Controllers\ReportController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `GET|HEAD` | `/api/v1/consignment-stock/replenishment-suggestions` | `consignment-stock.replenishment` | `Modules\ConsignmentStock\Http\Controllers\ReportController@replenishment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |
| `GET|HEAD` | `/api/v1/consignment-stock/valuation` | `consignment-stock.valuation` | `Modules\ConsignmentStock\Http\Controllers\ReportController@valuation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/consignment-stock/agreements`

- **Route Name**: `consignment-stock.agreements.index`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\AgreementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['nullable', 'uuid']`
    - `partner_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `direction`: `['nullable', Rule::in(Direction::values())]`
    - `status`: `['nullable', Rule::in(array_merge(AgreementStatus::values(), LotStatus::values()))]`
    - `traffic_light`: `['nullable', Rule::in(TrafficLight::values())]`
    - `declaration_type`: `['nullable', Rule::in(DeclarationType::values())]`
    - `movement_type`: `['nullable', Rule::in(RegisterMovementType::values())]`
    - `intrastat_section`: `['nullable', Rule::in(IntrastatSection::values())]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `format`: `['nullable', Rule::in(['csv', 'pdf'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/consignment-stock/agreements`

- **Route Name**: `consignment-stock.agreements.store`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\AgreementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\SaveAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `partner_id`: `[$required, 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `direction`: `[$required, Rule::in(Direction::values())]`
    - `agreement_type`: `[$required, Rule::in(AgreementType::values())]`
    - `fiscal_jurisdiction`: `['nullable', Rule::in(FiscalJurisdiction::values())]`
    - `statutory_max_days_limit`: `['sometimes', 'integer', 'min:1', 'max:1825']`
    - `auto_invoice_on_expiry`: `['sometimes', 'boolean']`
    - `min_stock_threshold`: `['nullable', 'numeric', 'min:0']`
    - `max_stock_threshold`: `['nullable', 'numeric', 'min:0']`
    - `status`: `[$this->isMethod('POST') ? 'prohibited' : 'sometimes', Rule::in(AgreementStatus::values())]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ConsignmentStock\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$partner?->company_name ?: ($partner !== null ? trim((string) $partner->first_name . ' ' . (string) $partner->last_name) : null)`
  - `direction`: `$this->direction->value`
  - `agreement_type`: `$this->agreement_type->value`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction->value`
  - `virtual_logical_warehouse_id`: `$this->virtual_logical_warehouse_id`
  - `virtual_warehouse_name`: `$this->relationLoaded('virtualWarehouse') ? $this->virtualWarehouse?->name : null`
  - `statutory_max_days_limit`: `$this->statutory_max_days_limit`
  - `auto_invoice_on_expiry`: `$this->auto_invoice_on_expiry`
  - `min_stock_threshold`: `$this->min_stock_threshold`
  - `max_stock_threshold`: `$this->max_stock_threshold`
  - `status`: `$this->status->value`
  - `open_qty`: `round((float) $open->sum('remaining_open_qty_at_partner'), 4)`
  - `open_value`: `round((float) $open->sum(static fn($lot): float => $lot->remaining_open_qty_at_partner * $lot->agreed_unit_price_at_delivery), 2)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/consignment-stock/agreements/{id}`

- **Route Name**: `consignment-stock.agreements.show`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\AgreementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConsignmentStock\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$partner?->company_name ?: ($partner !== null ? trim((string) $partner->first_name . ' ' . (string) $partner->last_name) : null)`
  - `direction`: `$this->direction->value`
  - `agreement_type`: `$this->agreement_type->value`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction->value`
  - `virtual_logical_warehouse_id`: `$this->virtual_logical_warehouse_id`
  - `virtual_warehouse_name`: `$this->relationLoaded('virtualWarehouse') ? $this->virtualWarehouse?->name : null`
  - `statutory_max_days_limit`: `$this->statutory_max_days_limit`
  - `auto_invoice_on_expiry`: `$this->auto_invoice_on_expiry`
  - `min_stock_threshold`: `$this->min_stock_threshold`
  - `max_stock_threshold`: `$this->max_stock_threshold`
  - `status`: `$this->status->value`
  - `open_qty`: `round((float) $open->sum('remaining_open_qty_at_partner'), 4)`
  - `open_value`: `round((float) $open->sum(static fn($lot): float => $lot->remaining_open_qty_at_partner * $lot->agreed_unit_price_at_delivery), 2)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/consignment-stock/agreements/{id}`

- **Route Name**: `consignment-stock.agreements.update`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\AgreementController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\SaveAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `partner_id`: `[$required, 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `direction`: `[$required, Rule::in(Direction::values())]`
    - `agreement_type`: `[$required, Rule::in(AgreementType::values())]`
    - `fiscal_jurisdiction`: `['nullable', Rule::in(FiscalJurisdiction::values())]`
    - `statutory_max_days_limit`: `['sometimes', 'integer', 'min:1', 'max:1825']`
    - `auto_invoice_on_expiry`: `['sometimes', 'boolean']`
    - `min_stock_threshold`: `['nullable', 'numeric', 'min:0']`
    - `max_stock_threshold`: `['nullable', 'numeric', 'min:0']`
    - `status`: `[$this->isMethod('POST') ? 'prohibited' : 'sometimes', Rule::in(AgreementStatus::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConsignmentStock\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$partner?->company_name ?: ($partner !== null ? trim((string) $partner->first_name . ' ' . (string) $partner->last_name) : null)`
  - `direction`: `$this->direction->value`
  - `agreement_type`: `$this->agreement_type->value`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction->value`
  - `virtual_logical_warehouse_id`: `$this->virtual_logical_warehouse_id`
  - `virtual_warehouse_name`: `$this->relationLoaded('virtualWarehouse') ? $this->virtualWarehouse?->name : null`
  - `statutory_max_days_limit`: `$this->statutory_max_days_limit`
  - `auto_invoice_on_expiry`: `$this->auto_invoice_on_expiry`
  - `min_stock_threshold`: `$this->min_stock_threshold`
  - `max_stock_threshold`: `$this->max_stock_threshold`
  - `status`: `$this->status->value`
  - `open_qty`: `round((float) $open->sum('remaining_open_qty_at_partner'), 4)`
  - `open_value`: `round((float) $open->sum(static fn($lot): float => $lot->remaining_open_qty_at_partner * $lot->agreed_unit_price_at_delivery), 2)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/consignment-stock/agreements/{id}`

- **Route Name**: `consignment-stock.agreements.destroy`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\AgreementController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('agreement_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/consignment-stock/agreements/{id}/consumption`

- **Route Name**: `consignment-stock.consumption.store`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\ConsumptionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\DeclareConsumptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mode`: `['required', Rule::in([DeclareConsignmentConsumptionAndInvoiceCommand::MODE_DIRECT, DeclareConsignmentConsumptionAndInvoiceCommand::MODE_SHELF_DIFFERENCE])]`
    - `period_date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `lines.*.consumed_qty`: `['required_if:mode,' . DeclareConsignmentConsumptionAndInvoiceCommand::MODE_DIRECT, 'nullable', 'numeric', 'gte:0']`
    - `lines.*.counted_remaining_qty`: `['required_if:mode,' . DeclareConsignmentConsumptionAndInvoiceCommand::MODE_SHELF_DIFFERENCE, 'nullable', 'numeric', 'gte:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse($this->payload($handler->handle($this->command($request, $id, false))), $this->message('consumption_posted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/consignment-stock/agreements/{id}/consumption/preview`

- **Route Name**: `consignment-stock.consumption.preview`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\ConsumptionController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\DeclareConsumptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mode`: `['required', Rule::in([DeclareConsignmentConsumptionAndInvoiceCommand::MODE_DIRECT, DeclareConsignmentConsumptionAndInvoiceCommand::MODE_SHELF_DIFFERENCE])]`
    - `period_date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `lines.*.consumed_qty`: `['required_if:mode,' . DeclareConsignmentConsumptionAndInvoiceCommand::MODE_DIRECT, 'nullable', 'numeric', 'gte:0']`
    - `lines.*.counted_remaining_qty`: `['required_if:mode,' . DeclareConsignmentConsumptionAndInvoiceCommand::MODE_SHELF_DIFFERENCE, 'nullable', 'numeric', 'gte:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->payload($handler->handle($this->command($request, $id, true))), $this->message('previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/consignment-stock/agreements/{id}/dispatch`

- **Route Name**: `consignment-stock.agreements.dispatch`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\AgreementController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\DispatchGoodsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `origin_warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `delivery_date`: `['nullable', 'date']`
    - `supplier_ddt_number`: `['nullable', 'string', 'max:60']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.batch_or_serial_number`: `['nullable', 'string', 'max:80']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConsignmentStock\Http\Resources\LotPositionResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `partner_name`: `$partner?->company_name ?: ($partner !== null ? trim((string) $partner->first_name . ' ' . (string) $partner->last_name) : null)`
  - `direction`: `$agreement?->direction->value`
  - `source_delivery_note_ddt_id`: `$this->source_delivery_note_ddt_id`
  - `ddt_number`: `$this->source_ddt_number`
  - `ddt_date`: `$this->source_ddt_date?->toDateString()`
  - `delivery_date`: `$this->delivery_date->toDateString()`
  - `statutory_1year_deadline_date`: `$this->statutory_1year_deadline_date->toDateString()`
  - `days_remaining`: `$days`
  - `traffic_light`: `$classifier->classify($days)->value`
  - `product_id`: `$this->product_id`
  - `product_name`: `$product?->name`
  - `sku`: `$product?->sku`
  - `batch_or_serial_number`: `$this->batch_or_serial_number`
  - `initial_delivered_qty`: `$this->initial_delivered_qty`
  - `consumed_invoiced_qty`: `$this->consumed_invoiced_qty`
  - `returned_to_main_stock_qty`: `$this->returned_to_main_stock_qty`
  - `remaining_open_qty_at_partner`: `$this->remaining_open_qty_at_partner`
  - `agreed_unit_price_at_delivery`: `$this->agreed_unit_price_at_delivery`
  - `currency`: `$this->currency`
  - `tax_rate`: `$this->tax_rate`
  - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/consignment-stock/agreements/{id}/replenish`

- **Route Name**: `consignment-stock.agreements.replenish`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\AgreementController@replenish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\ReplenishRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `origin_warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse($handler->handle($id, $data['lines'], $data['origin_warehouse_id'] ?? null, $this->userId()), $this->message('replenished'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/consignment-stock/agreements/{id}/returns`

- **Route Name**: `consignment-stock.agreements.returns`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\AgreementController@returns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\ReturnGoodsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `destination_warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.lot_position_id`: `['nullable', 'uuid', Rule::exists('consignment_stock_lot_positions', 'id')->where('tenant_id', $tenantId)]`
    - `lines.*.product_id`: `['required_without:lines.*.lot_position_id', 'nullable', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConsignmentStock\Http\Resources\LotPositionResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `partner_name`: `$partner?->company_name ?: ($partner !== null ? trim((string) $partner->first_name . ' ' . (string) $partner->last_name) : null)`
  - `direction`: `$agreement?->direction->value`
  - `source_delivery_note_ddt_id`: `$this->source_delivery_note_ddt_id`
  - `ddt_number`: `$this->source_ddt_number`
  - `ddt_date`: `$this->source_ddt_date?->toDateString()`
  - `delivery_date`: `$this->delivery_date->toDateString()`
  - `statutory_1year_deadline_date`: `$this->statutory_1year_deadline_date->toDateString()`
  - `days_remaining`: `$days`
  - `traffic_light`: `$classifier->classify($days)->value`
  - `product_id`: `$this->product_id`
  - `product_name`: `$product?->name`
  - `sku`: `$product?->sku`
  - `batch_or_serial_number`: `$this->batch_or_serial_number`
  - `initial_delivered_qty`: `$this->initial_delivered_qty`
  - `consumed_invoiced_qty`: `$this->consumed_invoiced_qty`
  - `returned_to_main_stock_qty`: `$this->returned_to_main_stock_qty`
  - `remaining_open_qty_at_partner`: `$this->remaining_open_qty_at_partner`
  - `agreed_unit_price_at_delivery`: `$this->agreed_unit_price_at_delivery`
  - `currency`: `$this->currency`
  - `tax_rate`: `$this->tax_rate`
  - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/consignment-stock/dashboard`

- **Route Name**: `consignment-stock.dashboard`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\ReportController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->execute(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/consignment-stock/declarations`

- **Route Name**: `consignment-stock.declarations.index`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\ConsumptionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['nullable', 'uuid']`
    - `partner_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `direction`: `['nullable', Rule::in(Direction::values())]`
    - `status`: `['nullable', Rule::in(array_merge(AgreementStatus::values(), LotStatus::values()))]`
    - `traffic_light`: `['nullable', Rule::in(TrafficLight::values())]`
    - `declaration_type`: `['nullable', Rule::in(DeclarationType::values())]`
    - `movement_type`: `['nullable', Rule::in(RegisterMovementType::values())]`
    - `intrastat_section`: `['nullable', Rule::in(IntrastatSection::values())]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `format`: `['nullable', Rule::in(['csv', 'pdf'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/consignment-stock/lots`

- **Route Name**: `consignment-stock.lots.index`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\LotPositionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['nullable', 'uuid']`
    - `partner_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `direction`: `['nullable', Rule::in(Direction::values())]`
    - `status`: `['nullable', Rule::in(array_merge(AgreementStatus::values(), LotStatus::values()))]`
    - `traffic_light`: `['nullable', Rule::in(TrafficLight::values())]`
    - `declaration_type`: `['nullable', Rule::in(DeclarationType::values())]`
    - `movement_type`: `['nullable', Rule::in(RegisterMovementType::values())]`
    - `intrastat_section`: `['nullable', Rule::in(IntrastatSection::values())]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `format`: `['nullable', Rule::in(['csv', 'pdf'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/consignment-stock/lots/{id}/force-invoice`

- **Route Name**: `consignment-stock.lots.force-invoice`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\LotPositionController@forceInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\ConsignmentStock\Http\Resources\LotPositionResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `partner_name`: `$partner?->company_name ?: ($partner !== null ? trim((string) $partner->first_name . ' ' . (string) $partner->last_name) : null)`
  - `direction`: `$agreement?->direction->value`
  - `source_delivery_note_ddt_id`: `$this->source_delivery_note_ddt_id`
  - `ddt_number`: `$this->source_ddt_number`
  - `ddt_date`: `$this->source_ddt_date?->toDateString()`
  - `delivery_date`: `$this->delivery_date->toDateString()`
  - `statutory_1year_deadline_date`: `$this->statutory_1year_deadline_date->toDateString()`
  - `days_remaining`: `$days`
  - `traffic_light`: `$classifier->classify($days)->value`
  - `product_id`: `$this->product_id`
  - `product_name`: `$product?->name`
  - `sku`: `$product?->sku`
  - `batch_or_serial_number`: `$this->batch_or_serial_number`
  - `initial_delivered_qty`: `$this->initial_delivered_qty`
  - `consumed_invoiced_qty`: `$this->consumed_invoiced_qty`
  - `returned_to_main_stock_qty`: `$this->returned_to_main_stock_qty`
  - `remaining_open_qty_at_partner`: `$this->remaining_open_qty_at_partner`
  - `agreed_unit_price_at_delivery`: `$this->agreed_unit_price_at_delivery`
  - `currency`: `$this->currency`
  - `tax_rate`: `$this->tax_rate`
  - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['agreement.partner', 'product']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/consignment-stock/register`

- **Route Name**: `consignment-stock.register`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\ReportController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['nullable', 'uuid']`
    - `partner_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `direction`: `['nullable', Rule::in(Direction::values())]`
    - `status`: `['nullable', Rule::in(array_merge(AgreementStatus::values(), LotStatus::values()))]`
    - `traffic_light`: `['nullable', Rule::in(TrafficLight::values())]`
    - `declaration_type`: `['nullable', Rule::in(DeclarationType::values())]`
    - `movement_type`: `['nullable', Rule::in(RegisterMovementType::values())]`
    - `intrastat_section`: `['nullable', Rule::in(IntrastatSection::values())]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `format`: `['nullable', Rule::in(['csv', 'pdf'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/consignment-stock/register/export`

- **Route Name**: `consignment-stock.register.export`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\ReportController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['nullable', 'uuid']`
    - `partner_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `direction`: `['nullable', Rule::in(Direction::values())]`
    - `status`: `['nullable', Rule::in(array_merge(AgreementStatus::values(), LotStatus::values()))]`
    - `traffic_light`: `['nullable', Rule::in(TrafficLight::values())]`
    - `declaration_type`: `['nullable', Rule::in(DeclarationType::values())]`
    - `movement_type`: `['nullable', Rule::in(RegisterMovementType::values())]`
    - `intrastat_section`: `['nullable', Rule::in(IntrastatSection::values())]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `format`: `['nullable', Rule::in(['csv', 'pdf'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/consignment-stock/replenishment-suggestions`

- **Route Name**: `consignment-stock.replenishment`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\ReportController@replenishment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConsignmentStock\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['nullable', 'uuid']`
    - `partner_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `direction`: `['nullable', Rule::in(Direction::values())]`
    - `status`: `['nullable', Rule::in(array_merge(AgreementStatus::values(), LotStatus::values()))]`
    - `traffic_light`: `['nullable', Rule::in(TrafficLight::values())]`
    - `declaration_type`: `['nullable', Rule::in(DeclarationType::values())]`
    - `movement_type`: `['nullable', Rule::in(RegisterMovementType::values())]`
    - `intrastat_section`: `['nullable', Rule::in(IntrastatSection::values())]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `format`: `['nullable', Rule::in(['csv', 'pdf'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($query->execute($request->validated('agreement_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/consignment-stock/valuation`

- **Route Name**: `consignment-stock.valuation`
- **Action**: `Modules\ConsignmentStock\Http\Controllers\ReportController@valuation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:consignment_stock`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->execute(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

