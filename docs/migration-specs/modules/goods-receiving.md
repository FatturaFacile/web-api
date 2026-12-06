# Modulo: GOODS RECEIVING

Totale endpoint: **24**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/goods-receipts` | `goods-receiving.index` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/goods-receipts` | `goods-receiving.store` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/goods-receipts/lookups/items` | `goods-receiving.lookups.items` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController@items` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/goods-receipts/lookups/locations` | `goods-receiving.lookups.locations` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController@locations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/goods-receipts/lookups/suppliers` | `goods-receiving.lookups.suppliers` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController@suppliers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/goods-receipts/lookups/warehouses` | `goods-receiving.lookups.warehouses` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController@warehouses` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/goods-receipts/po-lookup` | `goods-receiving.po-lookup` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController@purchaseOrders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/goods-receipts/qc-rules` | `goods-receiving.qc-rules.index` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@qcRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/goods-receipts/qc-rules` | `goods-receiving.qc-rules.save` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@saveQcRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/goods-receipts/qc-rules/{id}` | `goods-receiving.qc-rules.delete` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@deleteQcRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/goods-receipts/tolerance-settings` | `goods-receiving.tolerances.index` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@tolerances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/goods-receipts/tolerance-settings` | `goods-receiving.tolerances.save` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@saveTolerance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/goods-receipts/tolerance-settings/{id}` | `goods-receiving.tolerances.delete` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@deleteTolerance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/goods-receipts/{id}` | `goods-receiving.show` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/goods-receipts/{id}` | `goods-receiving.update` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/goods-receipts/{id}` | `goods-receiving.destroy` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/goods-receipts/{id}/approve-tolerance` | `goods-receiving.approve-tolerance` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@approveTolerance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/goods-receipts/{id}/cancel` | `goods-receiving.cancel` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/goods-receipts/{id}/lines/{lineId}/ncr` | `goods-receiving.raise-ncr` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@raiseNcr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/goods-receipts/{id}/lines/{lineId}/quality-resolution` | `goods-receiving.quality-resolution` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@resolveQuality` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/goods-receipts/{id}/post` | `goods-receiving.post` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/goods-receipts/{id}/reject-tolerance` | `goods-receiving.reject-tolerance` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@rejectTolerance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/goods-receipts/{id}/voucher` | `goods-receiving.voucher` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@voucher` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/goods-receipts/{id}/voucher-pdf` | `goods-receiving.voucher-pdf` | `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@voucherPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/goods-receipts`

- **Route Name**: `goods-receiving.index`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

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

### `POST /api/v1/goods-receipts`

- **Route Name**: `goods-receiving.store`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GoodsReceiving\Http\Requests\SaveGoodsReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purchase_order_id`: `['required', 'uuid', Rule::exists('purchase_orders', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `warehouse_id`: `['required', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `supplier_ddt_number`: `['required', 'string', 'max:80']`
    - `supplier_ddt_date`: `['nullable', 'date']`
    - `physical_arrival_date`: `['required', 'date']`
    - `carrier_name`: `['nullable', 'string', 'max:160']`
    - `tracking_number`: `['nullable', 'string', 'max:120']`
    - `package_count`: `['required', 'integer', 'min:0', 'max:100000']`
    - `package_condition`: `['required', Rule::enum(PackageCondition::class)]`
    - `package_condition_notes`: `['nullable', 'required_unless:package_condition,' . PackageCondition::Intact->value, 'string', 'max:2000']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.purchase_order_line_id`: `['required', 'uuid']`
    - `lines.*.received_quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `lines.*.rejected_quantity`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `lines.*.is_final_delivery`: `['nullable', 'boolean']`
    - `lines.*.destination_location_id`: `['nullable', 'uuid']`
    - `lines.*.notes`: `['nullable', 'string', 'max:2000']`
    - `lines.*.tracking`: `['nullable', 'array', 'max:5000']`
    - `lines.*.tracking.*.lot_number`: `['nullable', 'string', 'max:80']`
    - `lines.*.tracking.*.serial_number`: `['nullable', 'string', 'max:120']`
    - `lines.*.tracking.*.expiration_date`: `['nullable', 'date']`
    - `lines.*.tracking.*.manufacturing_date`: `['nullable', 'date']`
    - `lines.*.tracking.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `lines.*.tracking.*.storage_location_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GoodsReceiving\Http\Resources\GoodsReceiptResource`
  - `id`: `(string) $this->id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `(string) $this->purchase_order_id`
  - `purchase_order_number`: `$this->getAttribute('purchase_order_number')`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->getAttribute('supplier_name')`
  - `warehouse_id`: `$this->warehouse_id !== null ? (string) $this->warehouse_id : null`
  - `warehouse_name`: `$this->getAttribute('warehouse_name')`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `physical_arrival_date`: `$this->physical_arrival_date->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `package_count`: `$this->package_count`
  - `package_condition`: `$this->package_condition->value`
  - `package_condition_notes`: `$this->package_condition_notes`
  - `tolerance_decision`: `$this->tolerance_decision`
  - `tolerance_approved_by_name`: `$this->getAttribute('approver_name')`
  - `tolerance_approved_at`: `$this->tolerance_approved_at?->toIso8601String()`
  - `tolerance_approval_notes`: `$this->tolerance_approval_notes`
  - `tolerance_rejected_at`: `$this->tolerance_rejected_at?->toIso8601String()`
  - `tolerance_rejection_notes`: `$this->tolerance_rejection_notes`
  - `internal_voucher_generated_at`: `$this->internal_voucher_generated_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines_count`: `(int) ($this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : 0))`
  - `has_quality_control`: `(bool) ($this->getAttribute('has_quality_control') ?? $this->relationLoaded('lines') && $this->lines->contains(static fn($line): bool => $line->requires_quality_control))`
  - `tolerance_warnings`: `$this->tolerance_warnings ?? []`
  - `abilities`: `['update' => $can('update', $this->resource), 'delete' => $can('delete', $this->resource), 'post' => $can('post', $this->resource), 'approve_tolerance' => $can('approveTolerance', $this->resource), 'reject_tolerance' => $can('rejectTolerance', $this->resource), 'resolve_quality' => $can('resolveQuality', $this->resource), 'raise_ncr' => $can('raiseNcr', $this->resource), 'cancel' => $can('cancel', $this->resource), 'download_voucher' => $can('downloadVoucher', $this->resource)]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `lines`: `GoodsReceiptLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GoodsReceiving\Http\Resources\GoodsReceiptLineResource`**:
    - `id`: `(string) $this->id`
    - `purchase_order_line_id`: `(string) $this->purchase_order_line_id`
    - `line_number`: `$this->line_number`
    - `item_id`: `$this->item_id !== null ? (string) $this->item_id : null`
    - `item_sku`: `$this->getAttribute('item_sku')`
    - `description`: `$this->getAttribute('description')`
    - `ordered_quantity`: `(string) $this->ordered_quantity`
    - `previously_received_quantity`: `(string) $this->previously_received_quantity`
    - `received_quantity`: `(string) $this->received_quantity`
    - `accepted_quantity`: `(string) $this->accepted_quantity`
    - `quarantined_quantity`: `(string) $this->quarantined_quantity`
    - `rejected_quantity`: `(string) $this->rejected_quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `remaining_quantity`: `$remaining`
    - `tolerance_status`: `$this->tolerance_status->value`
    - `variance_pct`: `(string) $this->variance_pct`
    - `over_delivery_pct_applied`: `(string) $this->over_delivery_pct_applied`
    - `under_delivery_pct_applied`: `(string) $this->under_delivery_pct_applied`
    - `enforcement_mode`: `$this->enforcement_mode->value`
    - `is_final_delivery`: `$this->is_final_delivery`
    - `requires_quality_control`: `$this->requires_quality_control`
    - `quality_status`: `$this->quality_status->value`
    - `quality_inspection_id`: `$this->quality_inspection_id !== null ? (string) $this->quality_inspection_id : null`
    - `quality_inspection_number`: `$inspection['number'] ?? null`
    - `quality_inspection_status`: `$inspection['status'] ?? null`
    - `quality_resolved_at`: `$this->quality_resolved_at?->toIso8601String()`
    - `quality_resolution_notes`: `$this->quality_resolution_notes`
    - `ncr_id`: `$this->ncr_id !== null ? (string) $this->ncr_id : null`
    - `ncr_number`: `$this->ncr_number`
    - `ncr_severity`: `$this->ncr_severity`
    - `ncr_raised_at`: `$this->ncr_raised_at?->toIso8601String()`
    - `destination_location_id`: `$this->destination_location_id !== null ? (string) $this->destination_location_id : null`
    - `destination_location_code`: `$this->getAttribute('destination_location_code')`
    - `notes`: `$this->notes`
    - `tracking_requirements`: `$this->getAttribute('tracking_requirements') ?? ['lot_required' => false, 'serial_required' => false, 'expiry_required' => false]`
    - `tracking`: `$this->tracking->map(static fn($entry): array => ['id' => (string) $entry->id, 'lot_number' => $entry->lot_number, 'serial_number' => $entry->serial_number, 'expiration_date' => $entry->expiration_date?->toDateString(), 'manufacturing_date' => $entry->manufacturing_date?->toDateString(), 'quantity' => (string) $entry->quantity, 'storage_location_id' => $entry->storage_location_id !== null ? (string) $entry->storage_location_id : null, 'storage_location_code' => $entry->getAttribute('storage_location_code')])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/goods-receipts/lookups/items`

- **Route Name**: `goods-receiving.lookups.items`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController@items`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->items(request()->query('q') !== null ? (string) request()->query('q') : null), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/goods-receipts/lookups/locations`

- **Route Name**: `goods-receiving.lookups.locations`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController@locations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->locations((string) request()->query('warehouse_id')), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/goods-receipts/lookups/suppliers`

- **Route Name**: `goods-receiving.lookups.suppliers`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController@suppliers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->suppliers(request()->query('q') !== null ? (string) request()->query('q') : null), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/goods-receipts/lookups/warehouses`

- **Route Name**: `goods-receiving.lookups.warehouses`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController@warehouses`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->warehouses(), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/goods-receipts/po-lookup`

- **Route Name**: `goods-receiving.po-lookup`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController@purchaseOrders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->lookup(request()->query('q') !== null ? (string) request()->query('q') : null, request()->query('barcode') !== null ? (string) request()->query('barcode') : null, request()->query('supplier_id') !== null ? (string) request()->query('supplier_id') : null), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/goods-receipts/qc-rules`

- **Route Name**: `goods-receiving.qc-rules.index`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@qcRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->qcRules(), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/goods-receipts/qc-rules`

- **Route Name**: `goods-receiving.qc-rules.save`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@saveQcRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GoodsReceiving\Http\Requests\SaveQcRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scope_type`: `['required', Rule::in(QcScope::values())]`
    - `scope_id`: `['required', 'uuid']`
    - `is_required`: `['required', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['id' => (string) $rule->id, 'scope_type' => $rule->scope_type->value, 'scope_id' => (string) $rule->scope_id, 'is_required' => $rule->is_required, 'notes' => $rule->notes], $this->message('settings_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/goods-receipts/qc-rules/{id}`

- **Route Name**: `goods-receiving.qc-rules.delete`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@deleteQcRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('settings_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/goods-receipts/tolerance-settings`

- **Route Name**: `goods-receiving.tolerances.index`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@tolerances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($result['items'], $this->message('listed'), 200, ['effective_tenant_default' => $result['effective_tenant_default']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/goods-receipts/tolerance-settings`

- **Route Name**: `goods-receiving.tolerances.save`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@saveTolerance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GoodsReceiving\Http\Requests\SaveToleranceSettingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scope_type`: `['required', Rule::in(ToleranceScope::values())]`
    - `scope_id`: `['nullable', 'required_unless:scope_type,' . ToleranceScope::Tenant->value, 'uuid']`
    - `over_delivery_tolerance_pct`: `['required', 'numeric', 'min:0', 'max:100']`
    - `under_delivery_tolerance_pct`: `['required', 'numeric', 'min:0', 'max:100']`
    - `enforcement_mode`: `['required', Rule::enum(EnforcementMode::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['id' => (string) $setting->id, 'scope_type' => $setting->scope_type->value, 'scope_id' => $setting->scope_id !== null ? (string) $setting->scope_id : null, 'over_delivery_tolerance_pct' => (string) $setting->over_delivery_tolerance_pct, 'under_delivery_tolerance_pct' => (string) $setting->under_delivery_tolerance_pct, 'enforcement_mode' => $setting->enforcement_mode->value], $this->message('settings_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/goods-receipts/tolerance-settings/{id}`

- **Route Name**: `goods-receiving.tolerances.delete`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController@deleteTolerance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('settings_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/goods-receipts/{id}`

- **Route Name**: `goods-receiving.show`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GoodsReceiving\Http\Resources\GoodsReceiptResource`
  - `id`: `(string) $this->id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `(string) $this->purchase_order_id`
  - `purchase_order_number`: `$this->getAttribute('purchase_order_number')`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->getAttribute('supplier_name')`
  - `warehouse_id`: `$this->warehouse_id !== null ? (string) $this->warehouse_id : null`
  - `warehouse_name`: `$this->getAttribute('warehouse_name')`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `physical_arrival_date`: `$this->physical_arrival_date->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `package_count`: `$this->package_count`
  - `package_condition`: `$this->package_condition->value`
  - `package_condition_notes`: `$this->package_condition_notes`
  - `tolerance_decision`: `$this->tolerance_decision`
  - `tolerance_approved_by_name`: `$this->getAttribute('approver_name')`
  - `tolerance_approved_at`: `$this->tolerance_approved_at?->toIso8601String()`
  - `tolerance_approval_notes`: `$this->tolerance_approval_notes`
  - `tolerance_rejected_at`: `$this->tolerance_rejected_at?->toIso8601String()`
  - `tolerance_rejection_notes`: `$this->tolerance_rejection_notes`
  - `internal_voucher_generated_at`: `$this->internal_voucher_generated_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines_count`: `(int) ($this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : 0))`
  - `has_quality_control`: `(bool) ($this->getAttribute('has_quality_control') ?? $this->relationLoaded('lines') && $this->lines->contains(static fn($line): bool => $line->requires_quality_control))`
  - `tolerance_warnings`: `$this->tolerance_warnings ?? []`
  - `abilities`: `['update' => $can('update', $this->resource), 'delete' => $can('delete', $this->resource), 'post' => $can('post', $this->resource), 'approve_tolerance' => $can('approveTolerance', $this->resource), 'reject_tolerance' => $can('rejectTolerance', $this->resource), 'resolve_quality' => $can('resolveQuality', $this->resource), 'raise_ncr' => $can('raiseNcr', $this->resource), 'cancel' => $can('cancel', $this->resource), 'download_voucher' => $can('downloadVoucher', $this->resource)]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `lines`: `GoodsReceiptLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GoodsReceiving\Http\Resources\GoodsReceiptLineResource`**:
    - `id`: `(string) $this->id`
    - `purchase_order_line_id`: `(string) $this->purchase_order_line_id`
    - `line_number`: `$this->line_number`
    - `item_id`: `$this->item_id !== null ? (string) $this->item_id : null`
    - `item_sku`: `$this->getAttribute('item_sku')`
    - `description`: `$this->getAttribute('description')`
    - `ordered_quantity`: `(string) $this->ordered_quantity`
    - `previously_received_quantity`: `(string) $this->previously_received_quantity`
    - `received_quantity`: `(string) $this->received_quantity`
    - `accepted_quantity`: `(string) $this->accepted_quantity`
    - `quarantined_quantity`: `(string) $this->quarantined_quantity`
    - `rejected_quantity`: `(string) $this->rejected_quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `remaining_quantity`: `$remaining`
    - `tolerance_status`: `$this->tolerance_status->value`
    - `variance_pct`: `(string) $this->variance_pct`
    - `over_delivery_pct_applied`: `(string) $this->over_delivery_pct_applied`
    - `under_delivery_pct_applied`: `(string) $this->under_delivery_pct_applied`
    - `enforcement_mode`: `$this->enforcement_mode->value`
    - `is_final_delivery`: `$this->is_final_delivery`
    - `requires_quality_control`: `$this->requires_quality_control`
    - `quality_status`: `$this->quality_status->value`
    - `quality_inspection_id`: `$this->quality_inspection_id !== null ? (string) $this->quality_inspection_id : null`
    - `quality_inspection_number`: `$inspection['number'] ?? null`
    - `quality_inspection_status`: `$inspection['status'] ?? null`
    - `quality_resolved_at`: `$this->quality_resolved_at?->toIso8601String()`
    - `quality_resolution_notes`: `$this->quality_resolution_notes`
    - `ncr_id`: `$this->ncr_id !== null ? (string) $this->ncr_id : null`
    - `ncr_number`: `$this->ncr_number`
    - `ncr_severity`: `$this->ncr_severity`
    - `ncr_raised_at`: `$this->ncr_raised_at?->toIso8601String()`
    - `destination_location_id`: `$this->destination_location_id !== null ? (string) $this->destination_location_id : null`
    - `destination_location_code`: `$this->getAttribute('destination_location_code')`
    - `notes`: `$this->notes`
    - `tracking_requirements`: `$this->getAttribute('tracking_requirements') ?? ['lot_required' => false, 'serial_required' => false, 'expiry_required' => false]`
    - `tracking`: `$this->tracking->map(static fn($entry): array => ['id' => (string) $entry->id, 'lot_number' => $entry->lot_number, 'serial_number' => $entry->serial_number, 'expiration_date' => $entry->expiration_date?->toDateString(), 'manufacturing_date' => $entry->manufacturing_date?->toDateString(), 'quantity' => (string) $entry->quantity, 'storage_location_id' => $entry->storage_location_id !== null ? (string) $entry->storage_location_id : null, 'storage_location_code' => $entry->getAttribute('storage_location_code')])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/goods-receipts/{id}`

- **Route Name**: `goods-receiving.update`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GoodsReceiving\Http\Requests\SaveGoodsReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purchase_order_id`: `['required', 'uuid', Rule::exists('purchase_orders', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `warehouse_id`: `['required', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `supplier_ddt_number`: `['required', 'string', 'max:80']`
    - `supplier_ddt_date`: `['nullable', 'date']`
    - `physical_arrival_date`: `['required', 'date']`
    - `carrier_name`: `['nullable', 'string', 'max:160']`
    - `tracking_number`: `['nullable', 'string', 'max:120']`
    - `package_count`: `['required', 'integer', 'min:0', 'max:100000']`
    - `package_condition`: `['required', Rule::enum(PackageCondition::class)]`
    - `package_condition_notes`: `['nullable', 'required_unless:package_condition,' . PackageCondition::Intact->value, 'string', 'max:2000']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.purchase_order_line_id`: `['required', 'uuid']`
    - `lines.*.received_quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `lines.*.rejected_quantity`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `lines.*.is_final_delivery`: `['nullable', 'boolean']`
    - `lines.*.destination_location_id`: `['nullable', 'uuid']`
    - `lines.*.notes`: `['nullable', 'string', 'max:2000']`
    - `lines.*.tracking`: `['nullable', 'array', 'max:5000']`
    - `lines.*.tracking.*.lot_number`: `['nullable', 'string', 'max:80']`
    - `lines.*.tracking.*.serial_number`: `['nullable', 'string', 'max:120']`
    - `lines.*.tracking.*.expiration_date`: `['nullable', 'date']`
    - `lines.*.tracking.*.manufacturing_date`: `['nullable', 'date']`
    - `lines.*.tracking.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `lines.*.tracking.*.storage_location_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GoodsReceiving\Http\Resources\GoodsReceiptResource`
  - `id`: `(string) $this->id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `(string) $this->purchase_order_id`
  - `purchase_order_number`: `$this->getAttribute('purchase_order_number')`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->getAttribute('supplier_name')`
  - `warehouse_id`: `$this->warehouse_id !== null ? (string) $this->warehouse_id : null`
  - `warehouse_name`: `$this->getAttribute('warehouse_name')`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `physical_arrival_date`: `$this->physical_arrival_date->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `package_count`: `$this->package_count`
  - `package_condition`: `$this->package_condition->value`
  - `package_condition_notes`: `$this->package_condition_notes`
  - `tolerance_decision`: `$this->tolerance_decision`
  - `tolerance_approved_by_name`: `$this->getAttribute('approver_name')`
  - `tolerance_approved_at`: `$this->tolerance_approved_at?->toIso8601String()`
  - `tolerance_approval_notes`: `$this->tolerance_approval_notes`
  - `tolerance_rejected_at`: `$this->tolerance_rejected_at?->toIso8601String()`
  - `tolerance_rejection_notes`: `$this->tolerance_rejection_notes`
  - `internal_voucher_generated_at`: `$this->internal_voucher_generated_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines_count`: `(int) ($this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : 0))`
  - `has_quality_control`: `(bool) ($this->getAttribute('has_quality_control') ?? $this->relationLoaded('lines') && $this->lines->contains(static fn($line): bool => $line->requires_quality_control))`
  - `tolerance_warnings`: `$this->tolerance_warnings ?? []`
  - `abilities`: `['update' => $can('update', $this->resource), 'delete' => $can('delete', $this->resource), 'post' => $can('post', $this->resource), 'approve_tolerance' => $can('approveTolerance', $this->resource), 'reject_tolerance' => $can('rejectTolerance', $this->resource), 'resolve_quality' => $can('resolveQuality', $this->resource), 'raise_ncr' => $can('raiseNcr', $this->resource), 'cancel' => $can('cancel', $this->resource), 'download_voucher' => $can('downloadVoucher', $this->resource)]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `lines`: `GoodsReceiptLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GoodsReceiving\Http\Resources\GoodsReceiptLineResource`**:
    - `id`: `(string) $this->id`
    - `purchase_order_line_id`: `(string) $this->purchase_order_line_id`
    - `line_number`: `$this->line_number`
    - `item_id`: `$this->item_id !== null ? (string) $this->item_id : null`
    - `item_sku`: `$this->getAttribute('item_sku')`
    - `description`: `$this->getAttribute('description')`
    - `ordered_quantity`: `(string) $this->ordered_quantity`
    - `previously_received_quantity`: `(string) $this->previously_received_quantity`
    - `received_quantity`: `(string) $this->received_quantity`
    - `accepted_quantity`: `(string) $this->accepted_quantity`
    - `quarantined_quantity`: `(string) $this->quarantined_quantity`
    - `rejected_quantity`: `(string) $this->rejected_quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `remaining_quantity`: `$remaining`
    - `tolerance_status`: `$this->tolerance_status->value`
    - `variance_pct`: `(string) $this->variance_pct`
    - `over_delivery_pct_applied`: `(string) $this->over_delivery_pct_applied`
    - `under_delivery_pct_applied`: `(string) $this->under_delivery_pct_applied`
    - `enforcement_mode`: `$this->enforcement_mode->value`
    - `is_final_delivery`: `$this->is_final_delivery`
    - `requires_quality_control`: `$this->requires_quality_control`
    - `quality_status`: `$this->quality_status->value`
    - `quality_inspection_id`: `$this->quality_inspection_id !== null ? (string) $this->quality_inspection_id : null`
    - `quality_inspection_number`: `$inspection['number'] ?? null`
    - `quality_inspection_status`: `$inspection['status'] ?? null`
    - `quality_resolved_at`: `$this->quality_resolved_at?->toIso8601String()`
    - `quality_resolution_notes`: `$this->quality_resolution_notes`
    - `ncr_id`: `$this->ncr_id !== null ? (string) $this->ncr_id : null`
    - `ncr_number`: `$this->ncr_number`
    - `ncr_severity`: `$this->ncr_severity`
    - `ncr_raised_at`: `$this->ncr_raised_at?->toIso8601String()`
    - `destination_location_id`: `$this->destination_location_id !== null ? (string) $this->destination_location_id : null`
    - `destination_location_code`: `$this->getAttribute('destination_location_code')`
    - `notes`: `$this->notes`
    - `tracking_requirements`: `$this->getAttribute('tracking_requirements') ?? ['lot_required' => false, 'serial_required' => false, 'expiry_required' => false]`
    - `tracking`: `$this->tracking->map(static fn($entry): array => ['id' => (string) $entry->id, 'lot_number' => $entry->lot_number, 'serial_number' => $entry->serial_number, 'expiration_date' => $entry->expiration_date?->toDateString(), 'manufacturing_date' => $entry->manufacturing_date?->toDateString(), 'quantity' => (string) $entry->quantity, 'storage_location_id' => $entry->storage_location_id !== null ? (string) $entry->storage_location_id : null, 'storage_location_code' => $entry->getAttribute('storage_location_code')])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/goods-receipts/{id}`

- **Route Name**: `goods-receiving.destroy`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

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

### `POST /api/v1/goods-receipts/{id}/approve-tolerance`

- **Route Name**: `goods-receiving.approve-tolerance`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@approveTolerance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GoodsReceiving\Http\Requests\ToleranceDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notes`: `['required', 'string', 'min:3', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GoodsReceiving\Http\Resources\GoodsReceiptResource`
  - `id`: `(string) $this->id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `(string) $this->purchase_order_id`
  - `purchase_order_number`: `$this->getAttribute('purchase_order_number')`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->getAttribute('supplier_name')`
  - `warehouse_id`: `$this->warehouse_id !== null ? (string) $this->warehouse_id : null`
  - `warehouse_name`: `$this->getAttribute('warehouse_name')`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `physical_arrival_date`: `$this->physical_arrival_date->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `package_count`: `$this->package_count`
  - `package_condition`: `$this->package_condition->value`
  - `package_condition_notes`: `$this->package_condition_notes`
  - `tolerance_decision`: `$this->tolerance_decision`
  - `tolerance_approved_by_name`: `$this->getAttribute('approver_name')`
  - `tolerance_approved_at`: `$this->tolerance_approved_at?->toIso8601String()`
  - `tolerance_approval_notes`: `$this->tolerance_approval_notes`
  - `tolerance_rejected_at`: `$this->tolerance_rejected_at?->toIso8601String()`
  - `tolerance_rejection_notes`: `$this->tolerance_rejection_notes`
  - `internal_voucher_generated_at`: `$this->internal_voucher_generated_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines_count`: `(int) ($this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : 0))`
  - `has_quality_control`: `(bool) ($this->getAttribute('has_quality_control') ?? $this->relationLoaded('lines') && $this->lines->contains(static fn($line): bool => $line->requires_quality_control))`
  - `tolerance_warnings`: `$this->tolerance_warnings ?? []`
  - `abilities`: `['update' => $can('update', $this->resource), 'delete' => $can('delete', $this->resource), 'post' => $can('post', $this->resource), 'approve_tolerance' => $can('approveTolerance', $this->resource), 'reject_tolerance' => $can('rejectTolerance', $this->resource), 'resolve_quality' => $can('resolveQuality', $this->resource), 'raise_ncr' => $can('raiseNcr', $this->resource), 'cancel' => $can('cancel', $this->resource), 'download_voucher' => $can('downloadVoucher', $this->resource)]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `lines`: `GoodsReceiptLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GoodsReceiving\Http\Resources\GoodsReceiptLineResource`**:
    - `id`: `(string) $this->id`
    - `purchase_order_line_id`: `(string) $this->purchase_order_line_id`
    - `line_number`: `$this->line_number`
    - `item_id`: `$this->item_id !== null ? (string) $this->item_id : null`
    - `item_sku`: `$this->getAttribute('item_sku')`
    - `description`: `$this->getAttribute('description')`
    - `ordered_quantity`: `(string) $this->ordered_quantity`
    - `previously_received_quantity`: `(string) $this->previously_received_quantity`
    - `received_quantity`: `(string) $this->received_quantity`
    - `accepted_quantity`: `(string) $this->accepted_quantity`
    - `quarantined_quantity`: `(string) $this->quarantined_quantity`
    - `rejected_quantity`: `(string) $this->rejected_quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `remaining_quantity`: `$remaining`
    - `tolerance_status`: `$this->tolerance_status->value`
    - `variance_pct`: `(string) $this->variance_pct`
    - `over_delivery_pct_applied`: `(string) $this->over_delivery_pct_applied`
    - `under_delivery_pct_applied`: `(string) $this->under_delivery_pct_applied`
    - `enforcement_mode`: `$this->enforcement_mode->value`
    - `is_final_delivery`: `$this->is_final_delivery`
    - `requires_quality_control`: `$this->requires_quality_control`
    - `quality_status`: `$this->quality_status->value`
    - `quality_inspection_id`: `$this->quality_inspection_id !== null ? (string) $this->quality_inspection_id : null`
    - `quality_inspection_number`: `$inspection['number'] ?? null`
    - `quality_inspection_status`: `$inspection['status'] ?? null`
    - `quality_resolved_at`: `$this->quality_resolved_at?->toIso8601String()`
    - `quality_resolution_notes`: `$this->quality_resolution_notes`
    - `ncr_id`: `$this->ncr_id !== null ? (string) $this->ncr_id : null`
    - `ncr_number`: `$this->ncr_number`
    - `ncr_severity`: `$this->ncr_severity`
    - `ncr_raised_at`: `$this->ncr_raised_at?->toIso8601String()`
    - `destination_location_id`: `$this->destination_location_id !== null ? (string) $this->destination_location_id : null`
    - `destination_location_code`: `$this->getAttribute('destination_location_code')`
    - `notes`: `$this->notes`
    - `tracking_requirements`: `$this->getAttribute('tracking_requirements') ?? ['lot_required' => false, 'serial_required' => false, 'expiry_required' => false]`
    - `tracking`: `$this->tracking->map(static fn($entry): array => ['id' => (string) $entry->id, 'lot_number' => $entry->lot_number, 'serial_number' => $entry->serial_number, 'expiration_date' => $entry->expiration_date?->toDateString(), 'manufacturing_date' => $entry->manufacturing_date?->toDateString(), 'quantity' => (string) $entry->quantity, 'storage_location_id' => $entry->storage_location_id !== null ? (string) $entry->storage_location_id : null, 'storage_location_code' => $entry->getAttribute('storage_location_code')])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/goods-receipts/{id}/cancel`

- **Route Name**: `goods-receiving.cancel`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GoodsReceiving\Http\Resources\GoodsReceiptResource`
  - `id`: `(string) $this->id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `(string) $this->purchase_order_id`
  - `purchase_order_number`: `$this->getAttribute('purchase_order_number')`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->getAttribute('supplier_name')`
  - `warehouse_id`: `$this->warehouse_id !== null ? (string) $this->warehouse_id : null`
  - `warehouse_name`: `$this->getAttribute('warehouse_name')`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `physical_arrival_date`: `$this->physical_arrival_date->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `package_count`: `$this->package_count`
  - `package_condition`: `$this->package_condition->value`
  - `package_condition_notes`: `$this->package_condition_notes`
  - `tolerance_decision`: `$this->tolerance_decision`
  - `tolerance_approved_by_name`: `$this->getAttribute('approver_name')`
  - `tolerance_approved_at`: `$this->tolerance_approved_at?->toIso8601String()`
  - `tolerance_approval_notes`: `$this->tolerance_approval_notes`
  - `tolerance_rejected_at`: `$this->tolerance_rejected_at?->toIso8601String()`
  - `tolerance_rejection_notes`: `$this->tolerance_rejection_notes`
  - `internal_voucher_generated_at`: `$this->internal_voucher_generated_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines_count`: `(int) ($this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : 0))`
  - `has_quality_control`: `(bool) ($this->getAttribute('has_quality_control') ?? $this->relationLoaded('lines') && $this->lines->contains(static fn($line): bool => $line->requires_quality_control))`
  - `tolerance_warnings`: `$this->tolerance_warnings ?? []`
  - `abilities`: `['update' => $can('update', $this->resource), 'delete' => $can('delete', $this->resource), 'post' => $can('post', $this->resource), 'approve_tolerance' => $can('approveTolerance', $this->resource), 'reject_tolerance' => $can('rejectTolerance', $this->resource), 'resolve_quality' => $can('resolveQuality', $this->resource), 'raise_ncr' => $can('raiseNcr', $this->resource), 'cancel' => $can('cancel', $this->resource), 'download_voucher' => $can('downloadVoucher', $this->resource)]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `lines`: `GoodsReceiptLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GoodsReceiving\Http\Resources\GoodsReceiptLineResource`**:
    - `id`: `(string) $this->id`
    - `purchase_order_line_id`: `(string) $this->purchase_order_line_id`
    - `line_number`: `$this->line_number`
    - `item_id`: `$this->item_id !== null ? (string) $this->item_id : null`
    - `item_sku`: `$this->getAttribute('item_sku')`
    - `description`: `$this->getAttribute('description')`
    - `ordered_quantity`: `(string) $this->ordered_quantity`
    - `previously_received_quantity`: `(string) $this->previously_received_quantity`
    - `received_quantity`: `(string) $this->received_quantity`
    - `accepted_quantity`: `(string) $this->accepted_quantity`
    - `quarantined_quantity`: `(string) $this->quarantined_quantity`
    - `rejected_quantity`: `(string) $this->rejected_quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `remaining_quantity`: `$remaining`
    - `tolerance_status`: `$this->tolerance_status->value`
    - `variance_pct`: `(string) $this->variance_pct`
    - `over_delivery_pct_applied`: `(string) $this->over_delivery_pct_applied`
    - `under_delivery_pct_applied`: `(string) $this->under_delivery_pct_applied`
    - `enforcement_mode`: `$this->enforcement_mode->value`
    - `is_final_delivery`: `$this->is_final_delivery`
    - `requires_quality_control`: `$this->requires_quality_control`
    - `quality_status`: `$this->quality_status->value`
    - `quality_inspection_id`: `$this->quality_inspection_id !== null ? (string) $this->quality_inspection_id : null`
    - `quality_inspection_number`: `$inspection['number'] ?? null`
    - `quality_inspection_status`: `$inspection['status'] ?? null`
    - `quality_resolved_at`: `$this->quality_resolved_at?->toIso8601String()`
    - `quality_resolution_notes`: `$this->quality_resolution_notes`
    - `ncr_id`: `$this->ncr_id !== null ? (string) $this->ncr_id : null`
    - `ncr_number`: `$this->ncr_number`
    - `ncr_severity`: `$this->ncr_severity`
    - `ncr_raised_at`: `$this->ncr_raised_at?->toIso8601String()`
    - `destination_location_id`: `$this->destination_location_id !== null ? (string) $this->destination_location_id : null`
    - `destination_location_code`: `$this->getAttribute('destination_location_code')`
    - `notes`: `$this->notes`
    - `tracking_requirements`: `$this->getAttribute('tracking_requirements') ?? ['lot_required' => false, 'serial_required' => false, 'expiry_required' => false]`
    - `tracking`: `$this->tracking->map(static fn($entry): array => ['id' => (string) $entry->id, 'lot_number' => $entry->lot_number, 'serial_number' => $entry->serial_number, 'expiration_date' => $entry->expiration_date?->toDateString(), 'manufacturing_date' => $entry->manufacturing_date?->toDateString(), 'quantity' => (string) $entry->quantity, 'storage_location_id' => $entry->storage_location_id !== null ? (string) $entry->storage_location_id : null, 'storage_location_code' => $entry->getAttribute('storage_location_code')])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/goods-receipts/{id}/lines/{lineId}/ncr`

- **Route Name**: `goods-receiving.raise-ncr`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@raiseNcr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GoodsReceiving\Http\Requests\RaiseNonConformanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `severity`: `['required', Rule::in(['minor', 'major', 'critical'])]`
    - `title`: `['nullable', 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'max:999999999']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GoodsReceiving\Http\Resources\GoodsReceiptResource`
  - `id`: `(string) $this->id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `(string) $this->purchase_order_id`
  - `purchase_order_number`: `$this->getAttribute('purchase_order_number')`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->getAttribute('supplier_name')`
  - `warehouse_id`: `$this->warehouse_id !== null ? (string) $this->warehouse_id : null`
  - `warehouse_name`: `$this->getAttribute('warehouse_name')`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `physical_arrival_date`: `$this->physical_arrival_date->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `package_count`: `$this->package_count`
  - `package_condition`: `$this->package_condition->value`
  - `package_condition_notes`: `$this->package_condition_notes`
  - `tolerance_decision`: `$this->tolerance_decision`
  - `tolerance_approved_by_name`: `$this->getAttribute('approver_name')`
  - `tolerance_approved_at`: `$this->tolerance_approved_at?->toIso8601String()`
  - `tolerance_approval_notes`: `$this->tolerance_approval_notes`
  - `tolerance_rejected_at`: `$this->tolerance_rejected_at?->toIso8601String()`
  - `tolerance_rejection_notes`: `$this->tolerance_rejection_notes`
  - `internal_voucher_generated_at`: `$this->internal_voucher_generated_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines_count`: `(int) ($this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : 0))`
  - `has_quality_control`: `(bool) ($this->getAttribute('has_quality_control') ?? $this->relationLoaded('lines') && $this->lines->contains(static fn($line): bool => $line->requires_quality_control))`
  - `tolerance_warnings`: `$this->tolerance_warnings ?? []`
  - `abilities`: `['update' => $can('update', $this->resource), 'delete' => $can('delete', $this->resource), 'post' => $can('post', $this->resource), 'approve_tolerance' => $can('approveTolerance', $this->resource), 'reject_tolerance' => $can('rejectTolerance', $this->resource), 'resolve_quality' => $can('resolveQuality', $this->resource), 'raise_ncr' => $can('raiseNcr', $this->resource), 'cancel' => $can('cancel', $this->resource), 'download_voucher' => $can('downloadVoucher', $this->resource)]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `lines`: `GoodsReceiptLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GoodsReceiving\Http\Resources\GoodsReceiptLineResource`**:
    - `id`: `(string) $this->id`
    - `purchase_order_line_id`: `(string) $this->purchase_order_line_id`
    - `line_number`: `$this->line_number`
    - `item_id`: `$this->item_id !== null ? (string) $this->item_id : null`
    - `item_sku`: `$this->getAttribute('item_sku')`
    - `description`: `$this->getAttribute('description')`
    - `ordered_quantity`: `(string) $this->ordered_quantity`
    - `previously_received_quantity`: `(string) $this->previously_received_quantity`
    - `received_quantity`: `(string) $this->received_quantity`
    - `accepted_quantity`: `(string) $this->accepted_quantity`
    - `quarantined_quantity`: `(string) $this->quarantined_quantity`
    - `rejected_quantity`: `(string) $this->rejected_quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `remaining_quantity`: `$remaining`
    - `tolerance_status`: `$this->tolerance_status->value`
    - `variance_pct`: `(string) $this->variance_pct`
    - `over_delivery_pct_applied`: `(string) $this->over_delivery_pct_applied`
    - `under_delivery_pct_applied`: `(string) $this->under_delivery_pct_applied`
    - `enforcement_mode`: `$this->enforcement_mode->value`
    - `is_final_delivery`: `$this->is_final_delivery`
    - `requires_quality_control`: `$this->requires_quality_control`
    - `quality_status`: `$this->quality_status->value`
    - `quality_inspection_id`: `$this->quality_inspection_id !== null ? (string) $this->quality_inspection_id : null`
    - `quality_inspection_number`: `$inspection['number'] ?? null`
    - `quality_inspection_status`: `$inspection['status'] ?? null`
    - `quality_resolved_at`: `$this->quality_resolved_at?->toIso8601String()`
    - `quality_resolution_notes`: `$this->quality_resolution_notes`
    - `ncr_id`: `$this->ncr_id !== null ? (string) $this->ncr_id : null`
    - `ncr_number`: `$this->ncr_number`
    - `ncr_severity`: `$this->ncr_severity`
    - `ncr_raised_at`: `$this->ncr_raised_at?->toIso8601String()`
    - `destination_location_id`: `$this->destination_location_id !== null ? (string) $this->destination_location_id : null`
    - `destination_location_code`: `$this->getAttribute('destination_location_code')`
    - `notes`: `$this->notes`
    - `tracking_requirements`: `$this->getAttribute('tracking_requirements') ?? ['lot_required' => false, 'serial_required' => false, 'expiry_required' => false]`
    - `tracking`: `$this->tracking->map(static fn($entry): array => ['id' => (string) $entry->id, 'lot_number' => $entry->lot_number, 'serial_number' => $entry->serial_number, 'expiration_date' => $entry->expiration_date?->toDateString(), 'manufacturing_date' => $entry->manufacturing_date?->toDateString(), 'quantity' => (string) $entry->quantity, 'storage_location_id' => $entry->storage_location_id !== null ? (string) $entry->storage_location_id : null, 'storage_location_code' => $entry->getAttribute('storage_location_code')])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/goods-receipts/{id}/lines/{lineId}/quality-resolution`

- **Route Name**: `goods-receiving.quality-resolution`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@resolveQuality`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GoodsReceiving\Http\Requests\QualityResolutionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `outcome`: `['required', Rule::enum(QualityOutcome::class)]`
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'max:999999999']`
    - `destination_location_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GoodsReceiving\Http\Resources\GoodsReceiptResource`
  - `id`: `(string) $this->id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `(string) $this->purchase_order_id`
  - `purchase_order_number`: `$this->getAttribute('purchase_order_number')`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->getAttribute('supplier_name')`
  - `warehouse_id`: `$this->warehouse_id !== null ? (string) $this->warehouse_id : null`
  - `warehouse_name`: `$this->getAttribute('warehouse_name')`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `physical_arrival_date`: `$this->physical_arrival_date->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `package_count`: `$this->package_count`
  - `package_condition`: `$this->package_condition->value`
  - `package_condition_notes`: `$this->package_condition_notes`
  - `tolerance_decision`: `$this->tolerance_decision`
  - `tolerance_approved_by_name`: `$this->getAttribute('approver_name')`
  - `tolerance_approved_at`: `$this->tolerance_approved_at?->toIso8601String()`
  - `tolerance_approval_notes`: `$this->tolerance_approval_notes`
  - `tolerance_rejected_at`: `$this->tolerance_rejected_at?->toIso8601String()`
  - `tolerance_rejection_notes`: `$this->tolerance_rejection_notes`
  - `internal_voucher_generated_at`: `$this->internal_voucher_generated_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines_count`: `(int) ($this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : 0))`
  - `has_quality_control`: `(bool) ($this->getAttribute('has_quality_control') ?? $this->relationLoaded('lines') && $this->lines->contains(static fn($line): bool => $line->requires_quality_control))`
  - `tolerance_warnings`: `$this->tolerance_warnings ?? []`
  - `abilities`: `['update' => $can('update', $this->resource), 'delete' => $can('delete', $this->resource), 'post' => $can('post', $this->resource), 'approve_tolerance' => $can('approveTolerance', $this->resource), 'reject_tolerance' => $can('rejectTolerance', $this->resource), 'resolve_quality' => $can('resolveQuality', $this->resource), 'raise_ncr' => $can('raiseNcr', $this->resource), 'cancel' => $can('cancel', $this->resource), 'download_voucher' => $can('downloadVoucher', $this->resource)]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `lines`: `GoodsReceiptLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GoodsReceiving\Http\Resources\GoodsReceiptLineResource`**:
    - `id`: `(string) $this->id`
    - `purchase_order_line_id`: `(string) $this->purchase_order_line_id`
    - `line_number`: `$this->line_number`
    - `item_id`: `$this->item_id !== null ? (string) $this->item_id : null`
    - `item_sku`: `$this->getAttribute('item_sku')`
    - `description`: `$this->getAttribute('description')`
    - `ordered_quantity`: `(string) $this->ordered_quantity`
    - `previously_received_quantity`: `(string) $this->previously_received_quantity`
    - `received_quantity`: `(string) $this->received_quantity`
    - `accepted_quantity`: `(string) $this->accepted_quantity`
    - `quarantined_quantity`: `(string) $this->quarantined_quantity`
    - `rejected_quantity`: `(string) $this->rejected_quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `remaining_quantity`: `$remaining`
    - `tolerance_status`: `$this->tolerance_status->value`
    - `variance_pct`: `(string) $this->variance_pct`
    - `over_delivery_pct_applied`: `(string) $this->over_delivery_pct_applied`
    - `under_delivery_pct_applied`: `(string) $this->under_delivery_pct_applied`
    - `enforcement_mode`: `$this->enforcement_mode->value`
    - `is_final_delivery`: `$this->is_final_delivery`
    - `requires_quality_control`: `$this->requires_quality_control`
    - `quality_status`: `$this->quality_status->value`
    - `quality_inspection_id`: `$this->quality_inspection_id !== null ? (string) $this->quality_inspection_id : null`
    - `quality_inspection_number`: `$inspection['number'] ?? null`
    - `quality_inspection_status`: `$inspection['status'] ?? null`
    - `quality_resolved_at`: `$this->quality_resolved_at?->toIso8601String()`
    - `quality_resolution_notes`: `$this->quality_resolution_notes`
    - `ncr_id`: `$this->ncr_id !== null ? (string) $this->ncr_id : null`
    - `ncr_number`: `$this->ncr_number`
    - `ncr_severity`: `$this->ncr_severity`
    - `ncr_raised_at`: `$this->ncr_raised_at?->toIso8601String()`
    - `destination_location_id`: `$this->destination_location_id !== null ? (string) $this->destination_location_id : null`
    - `destination_location_code`: `$this->getAttribute('destination_location_code')`
    - `notes`: `$this->notes`
    - `tracking_requirements`: `$this->getAttribute('tracking_requirements') ?? ['lot_required' => false, 'serial_required' => false, 'expiry_required' => false]`
    - `tracking`: `$this->tracking->map(static fn($entry): array => ['id' => (string) $entry->id, 'lot_number' => $entry->lot_number, 'serial_number' => $entry->serial_number, 'expiration_date' => $entry->expiration_date?->toDateString(), 'manufacturing_date' => $entry->manufacturing_date?->toDateString(), 'quantity' => (string) $entry->quantity, 'storage_location_id' => $entry->storage_location_id !== null ? (string) $entry->storage_location_id : null, 'storage_location_code' => $entry->getAttribute('storage_location_code')])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/goods-receipts/{id}/post`

- **Route Name**: `goods-receiving.post`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GoodsReceiving\Http\Resources\GoodsReceiptResource`
  - `id`: `(string) $this->id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `(string) $this->purchase_order_id`
  - `purchase_order_number`: `$this->getAttribute('purchase_order_number')`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->getAttribute('supplier_name')`
  - `warehouse_id`: `$this->warehouse_id !== null ? (string) $this->warehouse_id : null`
  - `warehouse_name`: `$this->getAttribute('warehouse_name')`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `physical_arrival_date`: `$this->physical_arrival_date->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `package_count`: `$this->package_count`
  - `package_condition`: `$this->package_condition->value`
  - `package_condition_notes`: `$this->package_condition_notes`
  - `tolerance_decision`: `$this->tolerance_decision`
  - `tolerance_approved_by_name`: `$this->getAttribute('approver_name')`
  - `tolerance_approved_at`: `$this->tolerance_approved_at?->toIso8601String()`
  - `tolerance_approval_notes`: `$this->tolerance_approval_notes`
  - `tolerance_rejected_at`: `$this->tolerance_rejected_at?->toIso8601String()`
  - `tolerance_rejection_notes`: `$this->tolerance_rejection_notes`
  - `internal_voucher_generated_at`: `$this->internal_voucher_generated_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines_count`: `(int) ($this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : 0))`
  - `has_quality_control`: `(bool) ($this->getAttribute('has_quality_control') ?? $this->relationLoaded('lines') && $this->lines->contains(static fn($line): bool => $line->requires_quality_control))`
  - `tolerance_warnings`: `$this->tolerance_warnings ?? []`
  - `abilities`: `['update' => $can('update', $this->resource), 'delete' => $can('delete', $this->resource), 'post' => $can('post', $this->resource), 'approve_tolerance' => $can('approveTolerance', $this->resource), 'reject_tolerance' => $can('rejectTolerance', $this->resource), 'resolve_quality' => $can('resolveQuality', $this->resource), 'raise_ncr' => $can('raiseNcr', $this->resource), 'cancel' => $can('cancel', $this->resource), 'download_voucher' => $can('downloadVoucher', $this->resource)]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `lines`: `GoodsReceiptLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GoodsReceiving\Http\Resources\GoodsReceiptLineResource`**:
    - `id`: `(string) $this->id`
    - `purchase_order_line_id`: `(string) $this->purchase_order_line_id`
    - `line_number`: `$this->line_number`
    - `item_id`: `$this->item_id !== null ? (string) $this->item_id : null`
    - `item_sku`: `$this->getAttribute('item_sku')`
    - `description`: `$this->getAttribute('description')`
    - `ordered_quantity`: `(string) $this->ordered_quantity`
    - `previously_received_quantity`: `(string) $this->previously_received_quantity`
    - `received_quantity`: `(string) $this->received_quantity`
    - `accepted_quantity`: `(string) $this->accepted_quantity`
    - `quarantined_quantity`: `(string) $this->quarantined_quantity`
    - `rejected_quantity`: `(string) $this->rejected_quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `remaining_quantity`: `$remaining`
    - `tolerance_status`: `$this->tolerance_status->value`
    - `variance_pct`: `(string) $this->variance_pct`
    - `over_delivery_pct_applied`: `(string) $this->over_delivery_pct_applied`
    - `under_delivery_pct_applied`: `(string) $this->under_delivery_pct_applied`
    - `enforcement_mode`: `$this->enforcement_mode->value`
    - `is_final_delivery`: `$this->is_final_delivery`
    - `requires_quality_control`: `$this->requires_quality_control`
    - `quality_status`: `$this->quality_status->value`
    - `quality_inspection_id`: `$this->quality_inspection_id !== null ? (string) $this->quality_inspection_id : null`
    - `quality_inspection_number`: `$inspection['number'] ?? null`
    - `quality_inspection_status`: `$inspection['status'] ?? null`
    - `quality_resolved_at`: `$this->quality_resolved_at?->toIso8601String()`
    - `quality_resolution_notes`: `$this->quality_resolution_notes`
    - `ncr_id`: `$this->ncr_id !== null ? (string) $this->ncr_id : null`
    - `ncr_number`: `$this->ncr_number`
    - `ncr_severity`: `$this->ncr_severity`
    - `ncr_raised_at`: `$this->ncr_raised_at?->toIso8601String()`
    - `destination_location_id`: `$this->destination_location_id !== null ? (string) $this->destination_location_id : null`
    - `destination_location_code`: `$this->getAttribute('destination_location_code')`
    - `notes`: `$this->notes`
    - `tracking_requirements`: `$this->getAttribute('tracking_requirements') ?? ['lot_required' => false, 'serial_required' => false, 'expiry_required' => false]`
    - `tracking`: `$this->tracking->map(static fn($entry): array => ['id' => (string) $entry->id, 'lot_number' => $entry->lot_number, 'serial_number' => $entry->serial_number, 'expiration_date' => $entry->expiration_date?->toDateString(), 'manufacturing_date' => $entry->manufacturing_date?->toDateString(), 'quantity' => (string) $entry->quantity, 'storage_location_id' => $entry->storage_location_id !== null ? (string) $entry->storage_location_id : null, 'storage_location_code' => $entry->getAttribute('storage_location_code')])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/goods-receipts/{id}/reject-tolerance`

- **Route Name**: `goods-receiving.reject-tolerance`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@rejectTolerance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GoodsReceiving\Http\Requests\ToleranceDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notes`: `['required', 'string', 'min:3', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GoodsReceiving\Http\Resources\GoodsReceiptResource`
  - `id`: `(string) $this->id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `(string) $this->purchase_order_id`
  - `purchase_order_number`: `$this->getAttribute('purchase_order_number')`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->getAttribute('supplier_name')`
  - `warehouse_id`: `$this->warehouse_id !== null ? (string) $this->warehouse_id : null`
  - `warehouse_name`: `$this->getAttribute('warehouse_name')`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `physical_arrival_date`: `$this->physical_arrival_date->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `package_count`: `$this->package_count`
  - `package_condition`: `$this->package_condition->value`
  - `package_condition_notes`: `$this->package_condition_notes`
  - `tolerance_decision`: `$this->tolerance_decision`
  - `tolerance_approved_by_name`: `$this->getAttribute('approver_name')`
  - `tolerance_approved_at`: `$this->tolerance_approved_at?->toIso8601String()`
  - `tolerance_approval_notes`: `$this->tolerance_approval_notes`
  - `tolerance_rejected_at`: `$this->tolerance_rejected_at?->toIso8601String()`
  - `tolerance_rejection_notes`: `$this->tolerance_rejection_notes`
  - `internal_voucher_generated_at`: `$this->internal_voucher_generated_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines_count`: `(int) ($this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : 0))`
  - `has_quality_control`: `(bool) ($this->getAttribute('has_quality_control') ?? $this->relationLoaded('lines') && $this->lines->contains(static fn($line): bool => $line->requires_quality_control))`
  - `tolerance_warnings`: `$this->tolerance_warnings ?? []`
  - `abilities`: `['update' => $can('update', $this->resource), 'delete' => $can('delete', $this->resource), 'post' => $can('post', $this->resource), 'approve_tolerance' => $can('approveTolerance', $this->resource), 'reject_tolerance' => $can('rejectTolerance', $this->resource), 'resolve_quality' => $can('resolveQuality', $this->resource), 'raise_ncr' => $can('raiseNcr', $this->resource), 'cancel' => $can('cancel', $this->resource), 'download_voucher' => $can('downloadVoucher', $this->resource)]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `lines`: `GoodsReceiptLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GoodsReceiving\Http\Resources\GoodsReceiptLineResource`**:
    - `id`: `(string) $this->id`
    - `purchase_order_line_id`: `(string) $this->purchase_order_line_id`
    - `line_number`: `$this->line_number`
    - `item_id`: `$this->item_id !== null ? (string) $this->item_id : null`
    - `item_sku`: `$this->getAttribute('item_sku')`
    - `description`: `$this->getAttribute('description')`
    - `ordered_quantity`: `(string) $this->ordered_quantity`
    - `previously_received_quantity`: `(string) $this->previously_received_quantity`
    - `received_quantity`: `(string) $this->received_quantity`
    - `accepted_quantity`: `(string) $this->accepted_quantity`
    - `quarantined_quantity`: `(string) $this->quarantined_quantity`
    - `rejected_quantity`: `(string) $this->rejected_quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `remaining_quantity`: `$remaining`
    - `tolerance_status`: `$this->tolerance_status->value`
    - `variance_pct`: `(string) $this->variance_pct`
    - `over_delivery_pct_applied`: `(string) $this->over_delivery_pct_applied`
    - `under_delivery_pct_applied`: `(string) $this->under_delivery_pct_applied`
    - `enforcement_mode`: `$this->enforcement_mode->value`
    - `is_final_delivery`: `$this->is_final_delivery`
    - `requires_quality_control`: `$this->requires_quality_control`
    - `quality_status`: `$this->quality_status->value`
    - `quality_inspection_id`: `$this->quality_inspection_id !== null ? (string) $this->quality_inspection_id : null`
    - `quality_inspection_number`: `$inspection['number'] ?? null`
    - `quality_inspection_status`: `$inspection['status'] ?? null`
    - `quality_resolved_at`: `$this->quality_resolved_at?->toIso8601String()`
    - `quality_resolution_notes`: `$this->quality_resolution_notes`
    - `ncr_id`: `$this->ncr_id !== null ? (string) $this->ncr_id : null`
    - `ncr_number`: `$this->ncr_number`
    - `ncr_severity`: `$this->ncr_severity`
    - `ncr_raised_at`: `$this->ncr_raised_at?->toIso8601String()`
    - `destination_location_id`: `$this->destination_location_id !== null ? (string) $this->destination_location_id : null`
    - `destination_location_code`: `$this->getAttribute('destination_location_code')`
    - `notes`: `$this->notes`
    - `tracking_requirements`: `$this->getAttribute('tracking_requirements') ?? ['lot_required' => false, 'serial_required' => false, 'expiry_required' => false]`
    - `tracking`: `$this->tracking->map(static fn($entry): array => ['id' => (string) $entry->id, 'lot_number' => $entry->lot_number, 'serial_number' => $entry->serial_number, 'expiration_date' => $entry->expiration_date?->toDateString(), 'manufacturing_date' => $entry->manufacturing_date?->toDateString(), 'quantity' => (string) $entry->quantity, 'storage_location_id' => $entry->storage_location_id !== null ? (string) $entry->storage_location_id : null, 'storage_location_code' => $entry->getAttribute('storage_location_code')])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/goods-receipts/{id}/voucher`

- **Route Name**: `goods-receiving.voucher`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@voucher`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($voucher->payload($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/goods-receipts/{id}/voucher-pdf`

- **Route Name**: `goods-receiving.voucher-pdf`
- **Action**: `Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController@voucherPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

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

