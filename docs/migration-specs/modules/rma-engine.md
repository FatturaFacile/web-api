# Modulo: RMA ENGINE

Totale endpoint: **18**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/rma-engine/analytics/return-rates` | `api.v1.rma-engine.analytics.return-rates` | `Modules\RmaEngine\Http\Controllers\AnalyticsController@returnRates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `GET|HEAD` | `/api/v1/rma-engine/carriers` | `api.v1.rma-engine.carriers` | `Modules\RmaEngine\Http\Controllers\RmaController@carriers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `GET|HEAD` | `/api/v1/rma-engine/photos` | `api.v1.rma-engine.photos.show` | `Modules\RmaEngine\Http\Controllers\PhotoController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `POST` | `/api/v1/rma-engine/photos` | `api.v1.rma-engine.photos.store` | `Modules\RmaEngine\Http\Controllers\PhotoController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `GET|HEAD` | `/api/v1/rma-engine/policies` | `api.v1.rma-engine.policies.index` | `Modules\RmaEngine\Http\Controllers\PolicyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `PUT` | `/api/v1/rma-engine/policies` | `api.v1.rma-engine.policies.upsert` | `Modules\RmaEngine\Http\Controllers\PolicyController@upsert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `GET|HEAD` | `/api/v1/rma-engine/rmas` | `api.v1.rma-engine.rmas.index` | `Modules\RmaEngine\Http\Controllers\RmaController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `POST` | `/api/v1/rma-engine/rmas` | `api.v1.rma-engine.rmas.store` | `Modules\RmaEngine\Http\Controllers\RmaController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `GET|HEAD` | `/api/v1/rma-engine/rmas/{id}` | `api.v1.rma-engine.rmas.show` | `Modules\RmaEngine\Http\Controllers\RmaController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `POST` | `/api/v1/rma-engine/rmas/{id}/approve` | `api.v1.rma-engine.rmas.approve` | `Modules\RmaEngine\Http\Controllers\RmaController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `GET|HEAD` | `/api/v1/rma-engine/rmas/{id}/label` | `api.v1.rma-engine.rmas.label.show` | `Modules\RmaEngine\Http\Controllers\RmaController@label` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `POST` | `/api/v1/rma-engine/rmas/{id}/label` | `api.v1.rma-engine.rmas.label.store` | `Modules\RmaEngine\Http\Controllers\RmaController@generateLabel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `POST` | `/api/v1/rma-engine/rmas/{id}/receive-inspect` | `api.v1.rma-engine.rmas.receive-inspect` | `Modules\RmaEngine\Http\Controllers\RmaController@receiveInspect` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `POST` | `/api/v1/rma-engine/rmas/{id}/settle` | `api.v1.rma-engine.rmas.settle` | `Modules\RmaEngine\Http\Controllers\RmaController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `POST` | `/api/v1/rma-engine/rmas/{id}/settlement/preview` | `api.v1.rma-engine.rmas.settlement.preview` | `Modules\RmaEngine\Http\Controllers\RmaController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `GET|HEAD` | `/api/v1/rma-engine/scan/{barcode}` | `api.v1.rma-engine.scan` | `Modules\RmaEngine\Http\Controllers\RmaController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `GET|HEAD` | `/api/v1/rma-engine/sources` | `api.v1.rma-engine.sources` | `Modules\RmaEngine\Http\Controllers\RmaController@sources` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |
| `GET|HEAD` | `/api/v1/rma-engine/summary` | `api.v1.rma-engine.summary` | `Modules\RmaEngine\Http\Controllers\RmaController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/rma-engine/analytics/return-rates`

- **Route Name**: `api.v1.rma-engine.analytics.return-rates`
- **Action**: `Modules\RmaEngine\Http\Controllers\AnalyticsController@returnRates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->handle($this->tenantId(), $request->query()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RmaAuthorization::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rma-engine/carriers`

- **Route Name**: `api.v1.rma-engine.carriers`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@carriers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(static fn(string $code, string $name): array => ['code' => $code, 'name' => $name], array_keys($labels->carriers()), $labels->carriers()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RmaAuthorization::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rma-engine/photos`

- **Route Name**: `api.v1.rma-engine.photos.show`
- **Action**: `Modules\RmaEngine\Http\Controllers\PhotoController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `path`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RmaAuthorization::class`
- **Service / Action Calls**: `$this->photos->read()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rma-engine/photos`

- **Route Name**: `api.v1.rma-engine.photos.store`
- **Action**: `Modules\RmaEngine\Http\Controllers\PhotoController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\RmaEngine\Http\Requests\UploadPhotosRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `photos`: `['required', 'array', 'min:1', 'max:10']`
    - `photos.*`: `['file', 'image', 'max:8192']`
    - `kind`: `['sometimes', Rule::in(['customer', 'warehouse'])]`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->photos->store($this->tenantId(), $request->file('photos'), (string) $request->validated('kind', 'customer')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RmaAuthorization::class`
- **Service / Action Calls**: `$this->photos->store()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rma-engine/policies`

- **Route Name**: `api.v1.rma-engine.policies.index`
- **Action**: `Modules\RmaEngine\Http\Controllers\PolicyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\RmaEngine\Http\Resources\RmaPolicyResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `fiscal_country`: `$this->fiscal_country->value`
  - `return_window_days`: `$this->return_window_days`
  - `warranty_months`: `$this->warranty_months`
  - `restocking_fee_percent`: `$this->restocking_fee_percent`
  - `default_carrier_code`: `$this->default_carrier_code`
  - `require_lot_match`: `$this->require_lot_match`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RmaAuthorization::class`
- **Service / Action Calls**: `$this->policies->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/rma-engine/policies`

- **Route Name**: `api.v1.rma-engine.policies.upsert`
- **Action**: `Modules\RmaEngine\Http\Controllers\PolicyController@upsert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\RmaEngine\Http\Requests\UpdatePolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `fiscal_country`: `['required', Rule::in(['IT', 'CH'])]`
    - `return_window_days`: `['required', 'integer', 'between:0,730']`
    - `warranty_months`: `['required', 'integer', 'between:0,120']`
    - `restocking_fee_percent`: `['required', 'numeric', 'between:0,100']`
    - `default_carrier_code`: `['nullable', Rule::in(['swiss_post', 'dhl', 'brt', 'gls'])]`
    - `require_lot_match`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\RmaEngine\Http\Resources\RmaPolicyResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `fiscal_country`: `$this->fiscal_country->value`
  - `return_window_days`: `$this->return_window_days`
  - `warranty_months`: `$this->warranty_months`
  - `restocking_fee_percent`: `$this->restocking_fee_percent`
  - `default_carrier_code`: `$this->default_carrier_code`
  - `require_lot_match`: `$this->require_lot_match`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', new RmaAuthorization(['tenant_id' => $this->tenantId(`
- **Service / Action Calls**: `$this->policies->upsert()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rma-engine/rmas`

- **Route Name**: `api.v1.rma-engine.rmas.index`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\RmaEngine\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : trim((string) ($customer->company_name ?: $customer->first_name . ' ' . $customer->last_name))`
  - `original_sales_order_id`: `$this->original_sales_order_id`
  - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
  - `original_pos_order_id`: `$this->original_pos_order_id`
  - `return_channel`: `$this->return_channel->value`
  - `status`: `$this->status->value`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->status->allowedTargets())`
  - `fiscal_country`: `$this->fiscal_country->value`
  - `currency`: `$this->currency`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_code`: `$this->carrier_code`
  - `tracking_number`: `$this->tracking_number`
  - `return_label_url`: `$this->return_label_url`
  - `rma_barcode`: `$this->rma_barcode`
  - `requested_at`: `$this->requested_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `in_transit_at`: `$this->in_transit_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `window_overridden`: `$this->window_overridden`
  - `total_refund_amount`: `$this->total_refund_amount`
  - `settlement_summary`: `$this->settlement_summary`
  - `lines`: `RmaLineResource::collection($this->whenLoaded('lines'))`
  - `history`: `$this->whenLoaded('history', fn(): array => $this->history->map(static fn($entry): array => ['id' => $entry->id, 'from_status' => $entry->from_status, 'to_status' => $entry->to_status, 'actor_id' => $entry->actor_id, 'note' => $entry->note, 'metadata' => $entry->metadata, 'created_at' => $entry->created_at?->toIso8601String()])->all())`
  - `inspection_logs`: `$this->whenLoaded('inspectionLogs', fn(): array => $this->inspectionLogs->map(static fn($log): array => ['id' => $log->id, 'rma_line_id' => $log->rma_line_id, 'action' => $log->action, 'source' => $log->source, 'quantity' => $log->quantity, 'disposition' => $log->disposition, 'photos' => $log->photos ?? [], 'notes' => $log->notes, 'stock_movement_id' => $log->stock_movement_id, 'supplier_return_id' => $log->supplier_return_id, 'operator_id' => $log->operator_id, 'created_at' => $log->created_at?->toIso8601String()])->all())`
  - `documents`: `$this->whenLoaded('documents', fn(): array => $this->documents->map(static fn($document): array => ['id' => $document->id, 'rma_line_id' => $document->rma_line_id, 'document_type' => $document->document_type->value, 'document_id' => $document->document_id, 'reference' => $document->reference, 'amount' => $document->amount, 'meta' => $document->meta])->all())`
  - **Nested Resource `Modules\RmaEngine\Http\Resources\RmaLineResource`**:
    - `id`: `$this->id`
    - `original_order_line_id`: `$this->original_order_line_id`
    - `original_invoice_line_id`: `$this->original_invoice_line_id`
    - `original_pos_line_id`: `$this->original_pos_line_id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `supplier_id`: `$this->supplier_id`
    - `lot_or_serial_id`: `$this->lot_or_serial_id`
    - `lot_number`: `$this->lot_number`
    - `serial_number`: `$this->serial_number`
    - `requested_qty`: `$this->requested_qty`
    - `approved_qty`: `$this->approved_qty`
    - `received_qty`: `$this->received_qty`
    - `unit_price`: `$this->unit_price`
    - `tax_rate`: `$this->tax_rate`
    - `return_reason_code`: `$this->return_reason_code->value`
    - `inspection_disposition`: `$this->inspection_disposition?->value`
    - `financial_resolution`: `$this->financial_resolution?->value`
    - `restocking_fee_percent`: `$this->restocking_fee_percent`
    - `restocking_fee_amount`: `$this->restocking_fee_amount`
    - `net_refund_amount`: `$this->net_refund_amount`
    - `replacement_product_id`: `$this->replacement_product_id`
    - `inspection_notes`: `$this->inspection_notes`
    - `photo_attachments`: `$this->photo_attachments ?? []`
    - `settled_at`: `$this->settled_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RmaAuthorization::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rma-engine/rmas`

- **Route Name**: `api.v1.rma-engine.rmas.store`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\RmaEngine\Http\Requests\CreateRmaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['required', 'uuid']`
    - `return_channel`: `['required', Rule::in(ReturnChannel::values())]`
    - `source_type`: `['required', Rule::in([ReturnSource::Invoice, ReturnSource::SalesOrder, ReturnSource::PosSale])]`
    - `source_id`: `['required', 'uuid']`
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `override_window`: `['sometimes', 'boolean']`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.source_line_id`: `['required', 'uuid']`
    - `lines.*.requested_qty`: `['required', 'numeric', 'gt:0']`
    - `lines.*.return_reason_code`: `['required', Rule::in(ReturnReasonCode::values())]`
    - `lines.*.lot_number`: `['nullable', 'string', 'max:80']`
    - `lines.*.serial_number`: `['nullable', 'string', 'max:80']`
    - `lines.*.photo_attachments`: `['nullable', 'array', 'max:10']`
    - `lines.*.photo_attachments.*.path`: `['required', 'string', 'max:300']`
    - `lines.*.photo_attachments.*.name`: `['nullable', 'string', 'max:200']`
    - `lines.*.photo_attachments.*.kind`: `['nullable', Rule::in(['customer', 'warehouse'])]`
- **FormRequest**: `Modules\RmaEngine\Application\Handlers\CreateRmaRequestHandler`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->present($rma))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RmaAuthorization::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rma-engine/rmas/{id}`

- **Route Name**: `api.v1.rma-engine.rmas.show`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->present($rma))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $rma`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rma-engine/rmas/{id}/approve`

- **Route Name**: `api.v1.rma-engine.rmas.approve`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\RmaEngine\Http\Requests\ApproveRmaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['sometimes', 'array', 'max:200']`
    - `lines.*.line_id`: `['required', 'uuid']`
    - `lines.*.approved_qty`: `['required', 'numeric', 'min:0']`
    - `carrier_code`: `['nullable', Rule::in(['swiss_post', 'dhl', 'brt', 'gls'])]`
    - `generate_label`: `['sometimes', 'boolean']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `rejection_reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($rma))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', RmaAuthorization::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rma-engine/rmas/{id}/label`

- **Route Name**: `api.v1.rma-engine.rmas.label.show`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@label`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $rma`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rma-engine/rmas/{id}/label`

- **Route Name**: `api.v1.rma-engine.rmas.label.store`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@generateLabel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\RmaEngine\Http\Requests\GenerateLabelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `carrier_code`: `['required', Rule::in(['swiss_post', 'dhl', 'brt', 'gls'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($rma))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', RmaAuthorization::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rma-engine/rmas/{id}/receive-inspect`

- **Route Name**: `api.v1.rma-engine.rmas.receive-inspect`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@receiveInspect`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\RmaEngine\Http\Requests\ReceiveInspectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source`: `['sometimes', Rule::in(['web', 'wms'])]`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `lines`: `['sometimes', 'array', 'max:200']`
    - `lines.*.line_id`: `['required', 'uuid']`
    - `lines.*.received_qty`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.disposition`: `['nullable', Rule::in(InspectionDisposition::values())]`
    - `lines.*.supplier_id`: `['nullable', 'uuid']`
    - `lines.*.warehouse_id`: `['nullable', 'uuid']`
    - `lines.*.notes`: `['nullable', 'string', 'max:2000']`
    - `lines.*.photos`: `['nullable', 'array', 'max:10']`
    - `lines.*.photos.*.path`: `['required', 'string', 'max:300']`
    - `lines.*.photos.*.name`: `['nullable', 'string', 'max:200']`
    - `lines.*.photos.*.kind`: `['nullable', Rule::in(['customer', 'warehouse'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($rma))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', RmaAuthorization::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rma-engine/rmas/{id}/settle`

- **Route Name**: `api.v1.rma-engine.rmas.settle`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\RmaEngine\Http\Requests\SettleRmaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolutions`: `['sometimes', 'array', 'max:200']`
    - `resolutions.*.line_id`: `['required', 'uuid']`
    - `resolutions.*.financial_resolution`: `['required', Rule::in(FinancialResolution::values())]`
    - `resolutions.*.restocking_fee_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `resolutions.*.replacement_product_id`: `['nullable', 'uuid']`
    - `issue_credit_note_now`: `['sometimes', 'boolean']`
    - `refund_method`: `['sometimes', Rule::in([SettleRmaFinancialResolutionCommand::RefundCreditNoteOnly, SettleRmaFinancialResolutionCommand::RefundBankTransfer])]`
    - `refund_iban`: `['nullable', 'string', 'max:34']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($rma->load(self::Relations)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', RmaAuthorization::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rma-engine/rmas/{id}/settlement/preview`

- **Route Name**: `api.v1.rma-engine.rmas.settlement.preview`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\RmaEngine\Http\Requests\SettleRmaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolutions`: `['sometimes', 'array', 'max:200']`
    - `resolutions.*.line_id`: `['required', 'uuid']`
    - `resolutions.*.financial_resolution`: `['required', Rule::in(FinancialResolution::values())]`
    - `resolutions.*.restocking_fee_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `resolutions.*.replacement_product_id`: `['nullable', 'uuid']`
    - `issue_credit_note_now`: `['sometimes', 'boolean']`
    - `refund_method`: `['sometimes', Rule::in([SettleRmaFinancialResolutionCommand::RefundCreditNoteOnly, SettleRmaFinancialResolutionCommand::RefundBankTransfer])]`
    - `refund_iban`: `['nullable', 'string', 'max:34']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->preview($this->tenantId(), $id, $request->validated('resolutions') ?? [])->toArray())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', RmaAuthorization::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rma-engine/scan/{barcode}`

- **Route Name**: `api.v1.rma-engine.scan`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: `barcode`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->present($rma))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RmaAuthorization::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rma-engine/sources`

- **Route Name**: `api.v1.rma-engine.sources`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@sources`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `customer_id`
  - `type`
  - `search`
  - `legal_entity_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(fn($source): array => $eligibility->describe($this->tenantId(), $source, $legalEntity), $found))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RmaAuthorization::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rma-engine/summary`

- **Route Name**: `api.v1.rma-engine.summary`
- **Action**: `Modules\RmaEngine\Http\Controllers\RmaController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rma_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->summary($request->query()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RmaAuthorization::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

