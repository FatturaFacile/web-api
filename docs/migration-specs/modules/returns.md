# Modulo: RETURNS

Totale endpoint: **57**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/returns/advance-replacements` | `api.v1.returns.advance-replacements.index` | `Modules\Returns\Http\Controllers\AdvanceReplacementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/advance-replacements` | `api.v1.returns.advance-replacements.store` | `Modules\Returns\Http\Controllers\AdvanceReplacementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/advance-replacements/scan-overdue` | `api.v1.returns.advance-replacements.scan-overdue` | `Modules\Returns\Http\Controllers\AdvanceReplacementController@scanOverdue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/advance-replacements/{id}/bill-overdue` | `api.v1.returns.advance-replacements.bill-overdue` | `Modules\Returns\Http\Controllers\AdvanceReplacementController@billOverdue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/advance-replacements/{id}/receive-defective` | `api.v1.returns.advance-replacements.receive-defective` | `Modules\Returns\Http\Controllers\AdvanceReplacementController@receiveDefective` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/claims` | `api.v1.returns.claims.index` | `Modules\Returns\Http\Controllers\WarrantyClaimController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/claims` | `api.v1.returns.claims.store` | `Modules\Returns\Http\Controllers\WarrantyClaimController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/claims/{id}` | `api.v1.returns.claims.show` | `Modules\Returns\Http\Controllers\WarrantyClaimController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/claims/{id}/accept` | `api.v1.returns.claims.accept` | `Modules\Returns\Http\Controllers\WarrantyClaimController@accept` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/claims/{id}/reject` | `api.v1.returns.claims.reject` | `Modules\Returns\Http\Controllers\WarrantyClaimController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/claims/{id}/resolve` | `api.v1.returns.claims.resolve` | `Modules\Returns\Http\Controllers\WarrantyClaimController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/credit-note-check` | `api.v1.returns.credit-note-check` | `Modules\Returns\Http\Controllers\CustomerReturnController@creditNoteCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/credit-notes` | `api.v1.returns.credit-notes.store` | `Modules\Returns\Http\Controllers\CustomerReturnController@issueCreditNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/customer-returns` | `api.v1.returns.customer-returns.index` | `Modules\Returns\Http\Controllers\CustomerReturnController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/customer-returns` | `api.v1.returns.customer-returns.store` | `Modules\Returns\Http\Controllers\CustomerReturnController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/customer-returns/{id}` | `api.v1.returns.customer-returns.show` | `Modules\Returns\Http\Controllers\CustomerReturnController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/customer-returns/{id}/approve` | `api.v1.returns.customer-returns.approve` | `Modules\Returns\Http\Controllers\CustomerReturnController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/customer-returns/{id}/label` | `api.v1.returns.customer-returns.label` | `Modules\Returns\Http\Controllers\CustomerReturnController@label` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/customer-returns/{id}/receive` | `api.v1.returns.customer-returns.receive` | `Modules\Returns\Http\Controllers\CustomerReturnController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/eligibility-check` | `api.v1.returns.eligibility-check` | `Modules\Returns\Http\Controllers\CustomerReturnController@eligibilityCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/grading-inspections` | `api.v1.returns.grading-inspections.index` | `Modules\Returns\Http\Controllers\ReturnGradingController@indexInspections` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/grading-inspections` | `api.v1.returns.grading-inspections.store` | `Modules\Returns\Http\Controllers\ReturnGradingController@storeInspection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/reason-codes` | `api.v1.returns.reason-codes.index` | `Modules\Returns\Http\Controllers\SettingsController@reasons` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/reason-codes` | `api.v1.returns.reason-codes.store` | `Modules\Returns\Http\Controllers\SettingsController@storeReason` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `PUT` | `/api/v1/returns/reason-codes/{id}` | `api.v1.returns.reason-codes.update` | `Modules\Returns\Http\Controllers\SettingsController@updateReason` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `DELETE` | `/api/v1/returns/reason-codes/{id}` | `api.v1.returns.reason-codes.destroy` | `Modules\Returns\Http\Controllers\SettingsController@destroyReason` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/refurbished-items` | `api.v1.returns.refurbished-items.index` | `Modules\Returns\Http\Controllers\ReturnGradingController@indexRefurbished` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/refurbished-items/{id}/complete-work-order` | `api.v1.returns.refurbished-items.complete-work-order` | `Modules\Returns\Http\Controllers\ReturnGradingController@completeWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/reverse-logistics/config` | `api.v1.returns.reverse-logistics.config` | `Modules\Returns\Http\Controllers\ReverseLogisticsConfigController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/rmas` | `api.v1.returns.rmas.index` | `Modules\Returns\Http\Controllers\RmaController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/rmas` | `api.v1.returns.rmas.store` | `Modules\Returns\Http\Controllers\RmaController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/rmas/{id}` | `api.v1.returns.rmas.show` | `Modules\Returns\Http\Controllers\RmaController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `PUT` | `/api/v1/returns/rmas/{id}` | `api.v1.returns.rmas.update` | `Modules\Returns\Http\Controllers\RmaController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/rmas/{id}/approve` | `api.v1.returns.rmas.approve` | `Modules\Returns\Http\Controllers\RmaController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/rmas/{id}/close` | `api.v1.returns.rmas.close` | `Modules\Returns\Http\Controllers\RmaController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/rmas/{id}/inspect` | `api.v1.returns.rmas.inspect` | `Modules\Returns\Http\Controllers\RmaController@inspect` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/rmas/{id}/receive` | `api.v1.returns.rmas.receive` | `Modules\Returns\Http\Controllers\RmaController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/rmas/{id}/reject` | `api.v1.returns.rmas.reject` | `Modules\Returns\Http\Controllers\RmaController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/rmas/{id}/resolve` | `api.v1.returns.rmas.resolve` | `Modules\Returns\Http\Controllers\RmaController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/settings` | `api.v1.returns.settings.show` | `Modules\Returns\Http\Controllers\SettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `PUT` | `/api/v1/returns/settings` | `api.v1.returns.settings.update` | `Modules\Returns\Http\Controllers\SettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/sources` | `api.v1.returns.sources` | `Modules\Returns\Http\Controllers\RmaController@sources` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/summary` | `api.v1.returns.summary` | `Modules\Returns\Http\Controllers\SummaryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/supplier-returns` | `api.v1.returns.supplier-returns.index` | `Modules\Returns\Http\Controllers\SupplierReturnController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/supplier-returns` | `api.v1.returns.supplier-returns.store` | `Modules\Returns\Http\Controllers\SupplierReturnController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/supplier-returns/{id}` | `api.v1.returns.supplier-returns.show` | `Modules\Returns\Http\Controllers\SupplierReturnController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `PUT` | `/api/v1/returns/supplier-returns/{id}` | `api.v1.returns.supplier-returns.update` | `Modules\Returns\Http\Controllers\SupplierReturnController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/supplier-returns/{id}/cancel` | `api.v1.returns.supplier-returns.cancel` | `Modules\Returns\Http\Controllers\SupplierReturnController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/supplier-returns/{id}/close` | `api.v1.returns.supplier-returns.close` | `Modules\Returns\Http\Controllers\SupplierReturnController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/supplier-returns/{id}/credit` | `api.v1.returns.supplier-returns.credit` | `Modules\Returns\Http\Controllers\SupplierReturnController@credit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/supplier-returns/{id}/ship` | `api.v1.returns.supplier-returns.ship` | `Modules\Returns\Http\Controllers\SupplierReturnController@ship` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/warranties` | `api.v1.returns.warranties.index` | `Modules\Returns\Http\Controllers\WarrantyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/warranties` | `api.v1.returns.warranties.store` | `Modules\Returns\Http\Controllers\WarrantyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/warranties/{id}` | `api.v1.returns.warranties.show` | `Modules\Returns\Http\Controllers\WarrantyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `PUT` | `/api/v1/returns/warranties/{id}` | `api.v1.returns.warranties.update` | `Modules\Returns\Http\Controllers\WarrantyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `GET|HEAD` | `/api/v1/returns/warranties/{id}/validity` | `api.v1.returns.warranties.validity` | `Modules\Returns\Http\Controllers\WarrantyController@validity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |
| `POST` | `/api/v1/returns/warranties/{id}/void` | `api.v1.returns.warranties.void` | `Modules\Returns\Http\Controllers\WarrantyController@void` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/returns/advance-replacements`

- **Route Name**: `api.v1.returns.advance-replacements.index`
- **Action**: `Modules\Returns\Http\Controllers\AdvanceReplacementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Returns\Http\Resources\AdvanceReplacementResource`
  - `id`: `$this->id`
  - `replacement_number`: `$this->replacement_number`
  - `customer_return_id`: `$this->customer_return_id`
  - `rma_id`: `$this->rma_id`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `original_invoice_id`: `$this->original_invoice_id`
  - `faulty_product_id`: `$this->faulty_product_id`
  - `faulty_product_name`: `$this->faultyProduct?->name`
  - `faulty_serial_number`: `$this->faulty_serial_number`
  - `replacement_product_id`: `$this->replacement_product_id`
  - `replacement_product_name`: `$this->replacementProduct?->name`
  - `replacement_serial_number`: `$this->replacement_serial_number`
  - `replacement_unit_type`: `$this->replacement_unit_type`
  - `refurbished_item_id`: `$this->refurbished_item_id`
  - `quantity`: `$this->quantity`
  - `warehouse_id`: `$this->warehouse_id`
  - `outbound_stock_movement_id`: `$this->outbound_stock_movement_id`
  - `status`: `$this->status`
  - `is_overdue`: `$isOverdue`
  - `shipped_on`: `$this->shipped_on->toDateString()`
  - `sla_days`: `$this->sla_days`
  - `return_due_on`: `$this->return_due_on->toDateString()`
  - `defective_received_at`: `$this->defective_received_at?->toIso8601String()`
  - `penalty_amount`: `$this->penalty_amount`
  - `currency`: `$this->currency`
  - `penalty_invoice_id`: `$this->penalty_invoice_id`
  - `penalty_invoice_number`: `$this->penalty_invoice_number`
  - `billed_at`: `$this->billed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AdvanceReplacement::class`
- **Eager Loading (`with`/`load`)**: `['contact', 'customerReturn', 'faultyProduct', 'replacementProduct']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/advance-replacements`

- **Route Name**: `api.v1.returns.advance-replacements.store`
- **Action**: `Modules\Returns\Http\Controllers\AdvanceReplacementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\AdvanceReplacementStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_return_id`: `['nullable', 'uuid']`
    - `rma_id`: `['nullable', 'uuid']`
    - `contact_id`: `['required', 'uuid']`
    - `original_invoice_id`: `['nullable', 'uuid']`
    - `faulty_product_id`: `['required', 'uuid']`
    - `faulty_serial_number`: `['nullable', 'string', 'max:100']`
    - `replacement_product_id`: `['nullable', 'uuid']`
    - `replacement_serial_number`: `['nullable', 'string', 'max:100']`
    - `replacement_unit_type`: `['nullable', Rule::in(AdvanceReplacement::UnitTypes)]`
    - `refurbished_item_id`: `['nullable', 'uuid']`
    - `quantity`: `['nullable', 'numeric', 'gt:0']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `shipped_on`: `['nullable', 'date_format:Y-m-d']`
    - `sla_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `penalty_amount`: `['nullable', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\AdvanceReplacementResource`
  - `id`: `$this->id`
  - `replacement_number`: `$this->replacement_number`
  - `customer_return_id`: `$this->customer_return_id`
  - `rma_id`: `$this->rma_id`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `original_invoice_id`: `$this->original_invoice_id`
  - `faulty_product_id`: `$this->faulty_product_id`
  - `faulty_product_name`: `$this->faultyProduct?->name`
  - `faulty_serial_number`: `$this->faulty_serial_number`
  - `replacement_product_id`: `$this->replacement_product_id`
  - `replacement_product_name`: `$this->replacementProduct?->name`
  - `replacement_serial_number`: `$this->replacement_serial_number`
  - `replacement_unit_type`: `$this->replacement_unit_type`
  - `refurbished_item_id`: `$this->refurbished_item_id`
  - `quantity`: `$this->quantity`
  - `warehouse_id`: `$this->warehouse_id`
  - `outbound_stock_movement_id`: `$this->outbound_stock_movement_id`
  - `status`: `$this->status`
  - `is_overdue`: `$isOverdue`
  - `shipped_on`: `$this->shipped_on->toDateString()`
  - `sla_days`: `$this->sla_days`
  - `return_due_on`: `$this->return_due_on->toDateString()`
  - `defective_received_at`: `$this->defective_received_at?->toIso8601String()`
  - `penalty_amount`: `$this->penalty_amount`
  - `currency`: `$this->currency`
  - `penalty_invoice_id`: `$this->penalty_invoice_id`
  - `penalty_invoice_number`: `$this->penalty_invoice_number`
  - `billed_at`: `$this->billed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', AdvanceReplacement::class`
- **Service / Action Calls**: `$this->replacements->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/returns/advance-replacements/scan-overdue`

- **Route Name**: `api.v1.returns.advance-replacements.scan-overdue`
- **Action**: `Modules\Returns\Http\Controllers\AdvanceReplacementController@scanOverdue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['billed_count' => $billed]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', AdvanceReplacement::class`
- **Service / Action Calls**: `$this->replacements->processOverdueForTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/advance-replacements/{id}/bill-overdue`

- **Route Name**: `api.v1.returns.advance-replacements.bill-overdue`
- **Action**: `Modules\Returns\Http\Controllers\AdvanceReplacementController@billOverdue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\AdvanceReplacementBillRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `force`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\AdvanceReplacementResource`
  - `id`: `$this->id`
  - `replacement_number`: `$this->replacement_number`
  - `customer_return_id`: `$this->customer_return_id`
  - `rma_id`: `$this->rma_id`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `original_invoice_id`: `$this->original_invoice_id`
  - `faulty_product_id`: `$this->faulty_product_id`
  - `faulty_product_name`: `$this->faultyProduct?->name`
  - `faulty_serial_number`: `$this->faulty_serial_number`
  - `replacement_product_id`: `$this->replacement_product_id`
  - `replacement_product_name`: `$this->replacementProduct?->name`
  - `replacement_serial_number`: `$this->replacement_serial_number`
  - `replacement_unit_type`: `$this->replacement_unit_type`
  - `refurbished_item_id`: `$this->refurbished_item_id`
  - `quantity`: `$this->quantity`
  - `warehouse_id`: `$this->warehouse_id`
  - `outbound_stock_movement_id`: `$this->outbound_stock_movement_id`
  - `status`: `$this->status`
  - `is_overdue`: `$isOverdue`
  - `shipped_on`: `$this->shipped_on->toDateString()`
  - `sla_days`: `$this->sla_days`
  - `return_due_on`: `$this->return_due_on->toDateString()`
  - `defective_received_at`: `$this->defective_received_at?->toIso8601String()`
  - `penalty_amount`: `$this->penalty_amount`
  - `currency`: `$this->currency`
  - `penalty_invoice_id`: `$this->penalty_invoice_id`
  - `penalty_invoice_number`: `$this->penalty_invoice_number`
  - `billed_at`: `$this->billed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $record`
- **Service / Action Calls**: `$this->replacements->billOverdue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/advance-replacements/{id}/receive-defective`

- **Route Name**: `api.v1.returns.advance-replacements.receive-defective`
- **Action**: `Modules\Returns\Http\Controllers\AdvanceReplacementController@receiveDefective`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\AdvanceReplacementReceiveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\AdvanceReplacementResource`
  - `id`: `$this->id`
  - `replacement_number`: `$this->replacement_number`
  - `customer_return_id`: `$this->customer_return_id`
  - `rma_id`: `$this->rma_id`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `original_invoice_id`: `$this->original_invoice_id`
  - `faulty_product_id`: `$this->faulty_product_id`
  - `faulty_product_name`: `$this->faultyProduct?->name`
  - `faulty_serial_number`: `$this->faulty_serial_number`
  - `replacement_product_id`: `$this->replacement_product_id`
  - `replacement_product_name`: `$this->replacementProduct?->name`
  - `replacement_serial_number`: `$this->replacement_serial_number`
  - `replacement_unit_type`: `$this->replacement_unit_type`
  - `refurbished_item_id`: `$this->refurbished_item_id`
  - `quantity`: `$this->quantity`
  - `warehouse_id`: `$this->warehouse_id`
  - `outbound_stock_movement_id`: `$this->outbound_stock_movement_id`
  - `status`: `$this->status`
  - `is_overdue`: `$isOverdue`
  - `shipped_on`: `$this->shipped_on->toDateString()`
  - `sla_days`: `$this->sla_days`
  - `return_due_on`: `$this->return_due_on->toDateString()`
  - `defective_received_at`: `$this->defective_received_at?->toIso8601String()`
  - `penalty_amount`: `$this->penalty_amount`
  - `currency`: `$this->currency`
  - `penalty_invoice_id`: `$this->penalty_invoice_id`
  - `penalty_invoice_number`: `$this->penalty_invoice_number`
  - `billed_at`: `$this->billed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->replacements->receiveDefective()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/claims`

- **Route Name**: `api.v1.returns.claims.index`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyClaimController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(WarrantyClaim::Statuses)]`
  - `warranty_id`: `['nullable', 'uuid']`
  - `rma_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyClaimResource`
  - `id`: `$this->id`
  - `claim_number`: `$this->claim_number`
  - `warranty_id`: `$this->warranty_id`
  - `serial_number`: `$this->warranty?->serial_number`
  - `lot_number`: `$this->warranty?->lot_number`
  - `rma_id`: `$this->rma_id`
  - `rma_number`: `$this->rma?->rma_number`
  - `claim_date`: `$this->claim_date->toDateString()`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_valid`: `$this->is_valid`
  - `validity_note`: `$this->validity_note`
  - `decision_notes`: `$this->decision_notes`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WarrantyClaim::class`
- **Eager Loading (`with`/`load`)**: `['warranty', 'rma']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/claims`

- **Route Name**: `api.v1.returns.claims.store`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyClaimController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\WarrantyClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warranty_id`: `['required', 'uuid']`
    - `rma_id`: `['nullable', 'uuid']`
    - `claim_date`: `['nullable', 'date_format:Y-m-d']`
    - `description`: `['required', 'string', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyClaimResource`
  - `id`: `$this->id`
  - `claim_number`: `$this->claim_number`
  - `warranty_id`: `$this->warranty_id`
  - `serial_number`: `$this->warranty?->serial_number`
  - `lot_number`: `$this->warranty?->lot_number`
  - `rma_id`: `$this->rma_id`
  - `rma_number`: `$this->rma?->rma_number`
  - `claim_date`: `$this->claim_date->toDateString()`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_valid`: `$this->is_valid`
  - `validity_note`: `$this->validity_note`
  - `decision_notes`: `$this->decision_notes`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WarrantyClaim::class`
- **Eager Loading (`with`/`load`)**: `['warranty', 'rma']`
- **Service / Action Calls**: `$this->warranties->createClaim()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/claims/{id}`

- **Route Name**: `api.v1.returns.claims.show`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyClaimController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyClaimResource`
  - `id`: `$this->id`
  - `claim_number`: `$this->claim_number`
  - `warranty_id`: `$this->warranty_id`
  - `serial_number`: `$this->warranty?->serial_number`
  - `lot_number`: `$this->warranty?->lot_number`
  - `rma_id`: `$this->rma_id`
  - `rma_number`: `$this->rma?->rma_number`
  - `claim_date`: `$this->claim_date->toDateString()`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_valid`: `$this->is_valid`
  - `validity_note`: `$this->validity_note`
  - `decision_notes`: `$this->decision_notes`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $claim`
- **Eager Loading (`with`/`load`)**: `['warranty', 'rma']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/claims/{id}/accept`

- **Route Name**: `api.v1.returns.claims.accept`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyClaimController@accept`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\ClaimAcceptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `override_validity`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyClaimResource`
  - `id`: `$this->id`
  - `claim_number`: `$this->claim_number`
  - `warranty_id`: `$this->warranty_id`
  - `serial_number`: `$this->warranty?->serial_number`
  - `lot_number`: `$this->warranty?->lot_number`
  - `rma_id`: `$this->rma_id`
  - `rma_number`: `$this->rma?->rma_number`
  - `claim_date`: `$this->claim_date->toDateString()`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_valid`: `$this->is_valid`
  - `validity_note`: `$this->validity_note`
  - `decision_notes`: `$this->decision_notes`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $claim`
- **Eager Loading (`with`/`load`)**: `['warranty', 'rma']`
- **Service / Action Calls**: `$this->warranties->accept()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/claims/{id}/reject`

- **Route Name**: `api.v1.returns.claims.reject`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyClaimController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyClaimResource`
  - `id`: `$this->id`
  - `claim_number`: `$this->claim_number`
  - `warranty_id`: `$this->warranty_id`
  - `serial_number`: `$this->warranty?->serial_number`
  - `lot_number`: `$this->warranty?->lot_number`
  - `rma_id`: `$this->rma_id`
  - `rma_number`: `$this->rma?->rma_number`
  - `claim_date`: `$this->claim_date->toDateString()`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_valid`: `$this->is_valid`
  - `validity_note`: `$this->validity_note`
  - `decision_notes`: `$this->decision_notes`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $claim`
- **Eager Loading (`with`/`load`)**: `['warranty', 'rma']`
- **Service / Action Calls**: `$this->warranties->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/claims/{id}/resolve`

- **Route Name**: `api.v1.returns.claims.resolve`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyClaimController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyClaimResource`
  - `id`: `$this->id`
  - `claim_number`: `$this->claim_number`
  - `warranty_id`: `$this->warranty_id`
  - `serial_number`: `$this->warranty?->serial_number`
  - `lot_number`: `$this->warranty?->lot_number`
  - `rma_id`: `$this->rma_id`
  - `rma_number`: `$this->rma?->rma_number`
  - `claim_date`: `$this->claim_date->toDateString()`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_valid`: `$this->is_valid`
  - `validity_note`: `$this->validity_note`
  - `decision_notes`: `$this->decision_notes`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $claim`
- **Eager Loading (`with`/`load`)**: `['warranty', 'rma']`
- **Service / Action Calls**: `$this->warranties->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/credit-note-check`

- **Route Name**: `api.v1.returns.credit-note-check`
- **Action**: `Modules\Returns\Http\Controllers\CustomerReturnController@creditNoteCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\CreditNoteFiscalCheckRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_return_id`: `['required', 'uuid']`
    - `credit_note_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->creditNotes->check($this->tenantId(), $record, $validated['credit_note_date'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Service / Action Calls**: `$this->creditNotes->check()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/credit-notes`

- **Route Name**: `api.v1.returns.credit-notes.store`
- **Action**: `Modules\Returns\Http\Controllers\CustomerReturnController@issueCreditNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\IssueReturnCreditNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_return_id`: `['required', 'uuid']`
    - `date`: `['nullable', 'date_format:Y-m-d']`
    - `apply_n2_2`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['credit_note_id' => (string) $creditNote->id, 'invoice_number' => (string) $creditNote->invoice_number, 'document_type' => $creditNote->document_type, 'vat_nature' => $creditNote->vat_nature, 'total_net' => (string) $creditNote->total_net, 'total_tax' => (string) $creditNote->total_tax, 'total_gross' => (string) $creditNote->total_gross, 'customer_return_id' => $record->id]], Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $record`
- **Service / Action Calls**: `$this->creditNotes->issueCreditNote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/customer-returns`

- **Route Name**: `api.v1.returns.customer-returns.index`
- **Action**: `Modules\Returns\Http\Controllers\CustomerReturnController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `channel`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Returns\Http\Resources\CustomerReturnResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `rma_barcode`: `$this->rma_barcode`
  - `return_tracking_number`: `$this->return_tracking_number`
  - `carrier`: `$this->carrier`
  - `status`: `$this->status`
  - `channel`: `$this->channel`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `invoice_date`: `$this->invoice?->date?->toDateString()`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `delivery_note_number`: `$this->deliveryNote->document_number ?? $this->deliveryNote->ddt_number ?? null`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `within_return_window`: `$this->within_return_window`
  - `within_warranty_window`: `$this->within_warranty_window`
  - `window_overridden`: `$this->window_overridden`
  - `days_since_purchase`: `$this->days_since_purchase`
  - `restocking_fee_applicable`: `$this->restocking_fee_applicable`
  - `restocking_fee_percent`: `$this->restocking_fee_percent`
  - `restocking_fee_amount`: `$this->restocking_fee_amount`
  - `gross_return_amount`: `$this->gross_return_amount`
  - `net_refundable_amount`: `$this->net_refundable_amount`
  - `photo_urls`: `$this->photo_urls ?? []`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `resolution_type`: `$this->resolution_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(CustomerReturnLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'delivery_note_item_id' => $line->delivery_note_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'tax_rate' => $line->tax_rate, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'grade' => $line->grade, 'disposition' => $line->disposition, 'photo_urls' => $line->photo_urls ?? [], 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomerReturn::class`
- **Eager Loading (`with`/`load`)**: `['lines', 'contact', 'invoice', 'deliveryNote']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/customer-returns`

- **Route Name**: `api.v1.returns.customer-returns.store`
- **Action**: `Modules\Returns\Http\Controllers\CustomerReturnController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\CustomerReturnStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid']`
    - `invoice_id`: `['nullable', 'uuid']`
    - `delivery_note_id`: `['nullable', 'uuid']`
    - `sales_order_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `reason_code`: `['required', 'string', 'max:40']`
    - `channel`: `['nullable', Rule::in(CustomerReturn::Channels)]`
    - `requested_on`: `['nullable', 'date_format:Y-m-d']`
    - `override_window`: `['nullable', 'boolean']`
    - `restocking_fee_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `carrier`: `['nullable', 'string', 'max:80']`
    - `return_tracking_number`: `['nullable', 'string', 'max:100']`
    - `photo_urls`: `['nullable', 'array']`
    - `photo_urls.*`: `['string', 'max:500']`
    - `customer_notes`: `['nullable', 'string', 'max:2000']`
    - `internal_notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.invoice_item_id`: `['nullable', 'uuid']`
    - `lines.*.delivery_note_item_id`: `['nullable', 'uuid']`
    - `lines.*.sales_order_item_id`: `['nullable', 'uuid']`
    - `lines.*.product_id`: `['nullable', 'uuid']`
    - `lines.*.description`: `['nullable', 'string', 'max:255']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.serial_number`: `['nullable', 'string', 'max:100']`
    - `lines.*.lot_number`: `['nullable', 'string', 'max:100']`
    - `lines.*.reason_code`: `['nullable', 'string', 'max:40']`
    - `lines.*.photo_urls`: `['nullable', 'array']`
    - `lines.*.photo_urls.*`: `['string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\CustomerReturnResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `rma_barcode`: `$this->rma_barcode`
  - `return_tracking_number`: `$this->return_tracking_number`
  - `carrier`: `$this->carrier`
  - `status`: `$this->status`
  - `channel`: `$this->channel`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `invoice_date`: `$this->invoice?->date?->toDateString()`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `delivery_note_number`: `$this->deliveryNote->document_number ?? $this->deliveryNote->ddt_number ?? null`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `within_return_window`: `$this->within_return_window`
  - `within_warranty_window`: `$this->within_warranty_window`
  - `window_overridden`: `$this->window_overridden`
  - `days_since_purchase`: `$this->days_since_purchase`
  - `restocking_fee_applicable`: `$this->restocking_fee_applicable`
  - `restocking_fee_percent`: `$this->restocking_fee_percent`
  - `restocking_fee_amount`: `$this->restocking_fee_amount`
  - `gross_return_amount`: `$this->gross_return_amount`
  - `net_refundable_amount`: `$this->net_refundable_amount`
  - `photo_urls`: `$this->photo_urls ?? []`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `resolution_type`: `$this->resolution_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(CustomerReturnLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'delivery_note_item_id' => $line->delivery_note_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'tax_rate' => $line->tax_rate, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'grade' => $line->grade, 'disposition' => $line->disposition, 'photo_urls' => $line->photo_urls ?? [], 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomerReturn::class`
- **Service / Action Calls**: `$this->returns->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/customer-returns/{id}`

- **Route Name**: `api.v1.returns.customer-returns.show`
- **Action**: `Modules\Returns\Http\Controllers\CustomerReturnController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Returns\Http\Resources\CustomerReturnResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `rma_barcode`: `$this->rma_barcode`
  - `return_tracking_number`: `$this->return_tracking_number`
  - `carrier`: `$this->carrier`
  - `status`: `$this->status`
  - `channel`: `$this->channel`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `invoice_date`: `$this->invoice?->date?->toDateString()`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `delivery_note_number`: `$this->deliveryNote->document_number ?? $this->deliveryNote->ddt_number ?? null`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `within_return_window`: `$this->within_return_window`
  - `within_warranty_window`: `$this->within_warranty_window`
  - `window_overridden`: `$this->window_overridden`
  - `days_since_purchase`: `$this->days_since_purchase`
  - `restocking_fee_applicable`: `$this->restocking_fee_applicable`
  - `restocking_fee_percent`: `$this->restocking_fee_percent`
  - `restocking_fee_amount`: `$this->restocking_fee_amount`
  - `gross_return_amount`: `$this->gross_return_amount`
  - `net_refundable_amount`: `$this->net_refundable_amount`
  - `photo_urls`: `$this->photo_urls ?? []`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `resolution_type`: `$this->resolution_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(CustomerReturnLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'delivery_note_item_id' => $line->delivery_note_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'tax_rate' => $line->tax_rate, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'grade' => $line->grade, 'disposition' => $line->disposition, 'photo_urls' => $line->photo_urls ?? [], 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['lines', 'contact', 'invoice', 'deliveryNote']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/customer-returns/{id}/approve`

- **Route Name**: `api.v1.returns.customer-returns.approve`
- **Action**: `Modules\Returns\Http\Controllers\CustomerReturnController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Returns\Http\Resources\CustomerReturnResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `rma_barcode`: `$this->rma_barcode`
  - `return_tracking_number`: `$this->return_tracking_number`
  - `carrier`: `$this->carrier`
  - `status`: `$this->status`
  - `channel`: `$this->channel`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `invoice_date`: `$this->invoice?->date?->toDateString()`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `delivery_note_number`: `$this->deliveryNote->document_number ?? $this->deliveryNote->ddt_number ?? null`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `within_return_window`: `$this->within_return_window`
  - `within_warranty_window`: `$this->within_warranty_window`
  - `window_overridden`: `$this->window_overridden`
  - `days_since_purchase`: `$this->days_since_purchase`
  - `restocking_fee_applicable`: `$this->restocking_fee_applicable`
  - `restocking_fee_percent`: `$this->restocking_fee_percent`
  - `restocking_fee_amount`: `$this->restocking_fee_amount`
  - `gross_return_amount`: `$this->gross_return_amount`
  - `net_refundable_amount`: `$this->net_refundable_amount`
  - `photo_urls`: `$this->photo_urls ?? []`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `resolution_type`: `$this->resolution_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(CustomerReturnLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'delivery_note_item_id' => $line->delivery_note_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'tax_rate' => $line->tax_rate, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'grade' => $line->grade, 'disposition' => $line->disposition, 'photo_urls' => $line->photo_urls ?? [], 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $record`
- **Service / Action Calls**: `$this->returns->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/customer-returns/{id}/label`

- **Route Name**: `api.v1.returns.customer-returns.label`
- **Action**: `Modules\Returns\Http\Controllers\CustomerReturnController@label`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->eligibility->buildShippingLabel($record->rma_number, $record->rma_barcode, $record->carrier, $record->return_tracking_number)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Service / Action Calls**: `$this->eligibility->buildShippingLabel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/customer-returns/{id}/receive`

- **Route Name**: `api.v1.returns.customer-returns.receive`
- **Action**: `Modules\Returns\Http\Controllers\CustomerReturnController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\CustomerReturnReceiveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `lines`: `['nullable', 'array']`
    - `lines.*.id`: `['required', 'uuid']`
    - `lines.*.quantity_received`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\CustomerReturnResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `rma_barcode`: `$this->rma_barcode`
  - `return_tracking_number`: `$this->return_tracking_number`
  - `carrier`: `$this->carrier`
  - `status`: `$this->status`
  - `channel`: `$this->channel`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `invoice_date`: `$this->invoice?->date?->toDateString()`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `delivery_note_number`: `$this->deliveryNote->document_number ?? $this->deliveryNote->ddt_number ?? null`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `within_return_window`: `$this->within_return_window`
  - `within_warranty_window`: `$this->within_warranty_window`
  - `window_overridden`: `$this->window_overridden`
  - `days_since_purchase`: `$this->days_since_purchase`
  - `restocking_fee_applicable`: `$this->restocking_fee_applicable`
  - `restocking_fee_percent`: `$this->restocking_fee_percent`
  - `restocking_fee_amount`: `$this->restocking_fee_amount`
  - `gross_return_amount`: `$this->gross_return_amount`
  - `net_refundable_amount`: `$this->net_refundable_amount`
  - `photo_urls`: `$this->photo_urls ?? []`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `resolution_type`: `$this->resolution_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(CustomerReturnLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'delivery_note_item_id' => $line->delivery_note_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'tax_rate' => $line->tax_rate, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'grade' => $line->grade, 'disposition' => $line->disposition, 'photo_urls' => $line->photo_urls ?? [], 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->returns->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/eligibility-check`

- **Route Name**: `api.v1.returns.eligibility-check`
- **Action**: `Modules\Returns\Http\Controllers\CustomerReturnController@eligibilityCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\EligibilityCheckRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid']`
    - `invoice_id`: `['nullable', 'uuid']`
    - `delivery_note_id`: `['nullable', 'uuid']`
    - `reason_code`: `['required', 'string', 'max:40']`
    - `requested_on`: `['nullable', 'date_format:Y-m-d']`
    - `restocking_fee_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.invoice_item_id`: `['nullable', 'uuid']`
    - `lines.*.delivery_note_item_id`: `['nullable', 'uuid']`
    - `lines.*.product_id`: `['nullable', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->eligibility->evaluate($this->tenantId(), $request->validated())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomerReturn::class`
- **Service / Action Calls**: `$this->eligibility->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/grading-inspections`

- **Route Name**: `api.v1.returns.grading-inspections.index`
- **Action**: `Modules\Returns\Http\Controllers\ReturnGradingController@indexInspections`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `grade`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Returns\Http\Resources\ReturnGradingInspectionResource`
  - `id`: `$this->id`
  - `inspection_number`: `$this->inspection_number`
  - `customer_return_id`: `$this->customer_return_id`
  - `customer_return_line_id`: `$this->customer_return_line_id`
  - `rma_id`: `$this->rma_id`
  - `rma_line_id`: `$this->rma_line_id`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->product?->name`
  - `product_sku`: `$this->product?->sku`
  - `serial_number`: `$this->serial_number`
  - `lot_number`: `$this->lot_number`
  - `quantity_inspected`: `$this->quantity_inspected`
  - `grade`: `$this->grade`
  - `disposition`: `$this->disposition`
  - `checklist`: `$this->checklist ?? []`
  - `photo_urls`: `$this->photo_urls`
  - `original_unit_cost`: `$this->original_unit_cost`
  - `devaluation_percent`: `$this->devaluation_percent`
  - `revalued_unit_cost`: `$this->revalued_unit_cost`
  - `target_warehouse_id`: `$this->target_warehouse_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_return_id`: `$this->supplier_return_id`
  - `refurbished_item_id`: `$this->refurbished_item_id`
  - `refurbished_sku`: `$this->refurbishedItem?->refurbished_sku`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `inspector_notes`: `$this->inspector_notes`
  - `inspected_at`: `$this->inspected_at->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ReturnGradingInspection::class`
- **Eager Loading (`with`/`load`)**: `['product', 'customerReturn', 'refurbishedItem']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/grading-inspections`

- **Route Name**: `api.v1.returns.grading-inspections.store`
- **Action**: `Modules\Returns\Http\Controllers\ReturnGradingController@storeInspection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\ReturnGradingStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_return_id`: `['nullable', 'uuid']`
    - `customer_return_line_id`: `['nullable', 'uuid']`
    - `rma_id`: `['nullable', 'uuid']`
    - `rma_line_id`: `['nullable', 'uuid']`
    - `product_id`: `['required', 'uuid']`
    - `serial_number`: `['nullable', 'string', 'max:100']`
    - `lot_number`: `['nullable', 'string', 'max:100']`
    - `quantity_inspected`: `['required', 'numeric', 'gt:0']`
    - `grade`: `['required', Rule::in(ReturnGradingInspection::Grades)]`
    - `disposition`: `['required', Rule::in(ReturnGradingInspection::Dispositions)]`
    - `checklist`: `['nullable', 'array']`
    - `photo_urls`: `['required', 'array', 'min:1']`
    - `photo_urls.*`: `['required', 'string', 'max:500']`
    - `original_unit_cost`: `['nullable', 'numeric', 'min:0']`
    - `devaluation_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `refurbishment_cost`: `['nullable', 'numeric', 'min:0']`
    - `suggested_sale_price`: `['nullable', 'numeric', 'min:0']`
    - `target_warehouse_id`: `['nullable', 'uuid']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `inspector_notes`: `['nullable', 'string', 'max:2000']`
    - `work_order_status`: `['nullable', 'string', 'max:30']`
    - `work_order_steps`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\ReturnGradingInspectionResource`
  - `id`: `$this->id`
  - `inspection_number`: `$this->inspection_number`
  - `customer_return_id`: `$this->customer_return_id`
  - `customer_return_line_id`: `$this->customer_return_line_id`
  - `rma_id`: `$this->rma_id`
  - `rma_line_id`: `$this->rma_line_id`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->product?->name`
  - `product_sku`: `$this->product?->sku`
  - `serial_number`: `$this->serial_number`
  - `lot_number`: `$this->lot_number`
  - `quantity_inspected`: `$this->quantity_inspected`
  - `grade`: `$this->grade`
  - `disposition`: `$this->disposition`
  - `checklist`: `$this->checklist ?? []`
  - `photo_urls`: `$this->photo_urls`
  - `original_unit_cost`: `$this->original_unit_cost`
  - `devaluation_percent`: `$this->devaluation_percent`
  - `revalued_unit_cost`: `$this->revalued_unit_cost`
  - `target_warehouse_id`: `$this->target_warehouse_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_return_id`: `$this->supplier_return_id`
  - `refurbished_item_id`: `$this->refurbished_item_id`
  - `refurbished_sku`: `$this->refurbishedItem?->refurbished_sku`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `inspector_notes`: `$this->inspector_notes`
  - `inspected_at`: `$this->inspected_at->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ReturnGradingInspection::class`
- **Service / Action Calls**: `$this->grading->inspectAndGrade()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/reason-codes`

- **Route Name**: `api.v1.returns.reason-codes.index`
- **Action**: `Modules\Returns\Http\Controllers\SettingsController@reasons`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Returns\Http\Resources\ReasonCodeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `label`: `$this->label`
  - `is_defect`: `$this->is_defect`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ReturnReasonCode::class`
- **Service / Action Calls**: `$this->settings->reasonCodes()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/reason-codes`

- **Route Name**: `api.v1.returns.reason-codes.store`
- **Action**: `Modules\Returns\Http\Controllers\SettingsController@storeReason`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\ReasonCodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['code' => ['required', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/'], 'label' => ['required', 'string', 'max:120'], 'is_defect' => ['sometimes', 'boolean'], 'is_active' => ['sometimes', 'boolean']];
if ($this->isMethod('PUT')) {
    unset($rules['code']);
    $rules['label'] = ['sometimes', ...$rules['label']];
}
return $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\ReasonCodeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `label`: `$this->label`
  - `is_defect`: `$this->is_defect`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ReturnReasonCode::class`
- **Service / Action Calls**: `$this->settings->createReason()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/returns/reason-codes/{id}`

- **Route Name**: `api.v1.returns.reason-codes.update`
- **Action**: `Modules\Returns\Http\Controllers\SettingsController@updateReason`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\ReasonCodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['code' => ['required', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/'], 'label' => ['required', 'string', 'max:120'], 'is_defect' => ['sometimes', 'boolean'], 'is_active' => ['sometimes', 'boolean']];
if ($this->isMethod('PUT')) {
    unset($rules['code']);
    $rules['label'] = ['sometimes', ...$rules['label']];
}
return $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\ReasonCodeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `label`: `$this->label`
  - `is_defect`: `$this->is_defect`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $reason`
- **Service / Action Calls**: `$this->settings->updateReason()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/returns/reason-codes/{id}`

- **Route Name**: `api.v1.returns.reason-codes.destroy`
- **Action**: `Modules\Returns\Http\Controllers\SettingsController@destroyReason`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['deleted' => $this->settings->deleteReason($reason)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $reason`
- **Service / Action Calls**: `$this->settings->deleteReason()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/refurbished-items`

- **Route Name**: `api.v1.returns.refurbished-items.index`
- **Action**: `Modules\Returns\Http\Controllers\ReturnGradingController@indexRefurbished`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `grade`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Returns\Http\Resources\RefurbishedItemResource`
  - `id`: `$this->id`
  - `refurbished_sku`: `$this->refurbished_sku`
  - `original_product_id`: `$this->original_product_id`
  - `original_product_name`: `$this->originalProduct?->name`
  - `original_product_sku`: `$this->originalProduct?->sku`
  - `refurbished_product_id`: `$this->refurbished_product_id`
  - `return_grading_inspection_id`: `$this->return_grading_inspection_id`
  - `customer_return_id`: `$this->customer_return_id`
  - `rma_id`: `$this->rma_id`
  - `grade`: `$this->grade`
  - `serial_number`: `$this->serial_number`
  - `lot_number`: `$this->lot_number`
  - `quantity`: `$this->quantity`
  - `original_cost`: `$this->original_cost`
  - `devaluation_percent`: `$this->devaluation_percent`
  - `refurbishment_cost`: `$this->refurbishment_cost`
  - `new_unit_cost`: `$this->new_unit_cost`
  - `suggested_sale_price`: `$this->suggested_sale_price`
  - `warehouse_id`: `$this->warehouse_id`
  - `work_order_status`: `$this->work_order_status`
  - `work_order_steps`: `$this->work_order_steps ?? []`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `is_available`: `$this->is_available`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RefurbishedItem::class`
- **Eager Loading (`with`/`load`)**: `['originalProduct', 'refurbishedProduct']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/refurbished-items/{id}/complete-work-order`

- **Route Name**: `api.v1.returns.refurbished-items.complete-work-order`
- **Action**: `Modules\Returns\Http\Controllers\ReturnGradingController@completeWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\RefurbishedWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `work_order_status`: `['nullable', Rule::in(RefurbishedItem::WorkOrderStatuses)]`
    - `work_order_steps`: `['nullable', 'array']`
    - `refurbishment_cost`: `['nullable', 'numeric', 'min:0']`
    - `suggested_sale_price`: `['nullable', 'numeric', 'min:0']`
    - `is_available`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\RefurbishedItemResource`
  - `id`: `$this->id`
  - `refurbished_sku`: `$this->refurbished_sku`
  - `original_product_id`: `$this->original_product_id`
  - `original_product_name`: `$this->originalProduct?->name`
  - `original_product_sku`: `$this->originalProduct?->sku`
  - `refurbished_product_id`: `$this->refurbished_product_id`
  - `return_grading_inspection_id`: `$this->return_grading_inspection_id`
  - `customer_return_id`: `$this->customer_return_id`
  - `rma_id`: `$this->rma_id`
  - `grade`: `$this->grade`
  - `serial_number`: `$this->serial_number`
  - `lot_number`: `$this->lot_number`
  - `quantity`: `$this->quantity`
  - `original_cost`: `$this->original_cost`
  - `devaluation_percent`: `$this->devaluation_percent`
  - `refurbishment_cost`: `$this->refurbishment_cost`
  - `new_unit_cost`: `$this->new_unit_cost`
  - `suggested_sale_price`: `$this->suggested_sale_price`
  - `warehouse_id`: `$this->warehouse_id`
  - `work_order_status`: `$this->work_order_status`
  - `work_order_steps`: `$this->work_order_steps ?? []`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `is_available`: `$this->is_available`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $item`
- **Service / Action Calls**: `$this->grading->completeWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/reverse-logistics/config`

- **Route Name**: `api.v1.returns.reverse-logistics.config`
- **Action**: `Modules\Returns\Http\Controllers\ReverseLogisticsConfigController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['settings' => ['return_window_days' => $setting->return_window_days, 'warranty_window_days' => $setting->warranty_window_days, 'default_restocking_fee_percent' => $setting->default_restocking_fee_percent, 'advance_replacement_sla_days' => $setting->advance_replacement_sla_days, 'outlet_devaluation_grade_b_percent' => $setting->outlet_devaluation_grade_b_percent, 'outlet_devaluation_grade_c_percent' => $setting->outlet_devaluation_grade_c_percent], 'reason_codes' => collect($this->settings->reasonCodes($tenantId, true))->map(static fn($r)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomerReturn::class`
- **Service / Action Calls**: `$this->settings->settings()`, `$this->settings->reasonCodes()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/rmas`

- **Route Name**: `api.v1.returns.rmas.index`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(Rma::Statuses)]`
  - `contact_id`: `['nullable', 'uuid']`
  - `reason_code`: `['nullable', 'string', 'max:40']`
  - `search`: `['nullable', 'string', 'max:100']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `window_overridden`: `$this->window_overridden`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `resolution_type`: `$this->resolution_type`
  - `refund_amount`: `$this->refund_amount`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolution_notes`: `$this->resolution_notes`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `Rma::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(RmaLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'disposition' => $line->disposition, 'disposition_warehouse_id' => $line->disposition_warehouse_id, 'supplier_id' => $line->supplier_id, 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Rma::class`
- **Eager Loading (`with`/`load`)**: `['lines', 'contact', 'invoice']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/rmas`

- **Route Name**: `api.v1.returns.rmas.store`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\RmaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason_code`: `['sometimes', 'required', 'string', 'max:40']`
    - `requested_on`: `['sometimes', 'required', 'date_format:Y-m-d']`
    - `override_window`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `window_overridden`: `$this->window_overridden`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `resolution_type`: `$this->resolution_type`
  - `refund_amount`: `$this->refund_amount`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolution_notes`: `$this->resolution_notes`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `Rma::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(RmaLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'disposition' => $line->disposition, 'disposition_warehouse_id' => $line->disposition_warehouse_id, 'supplier_id' => $line->supplier_id, 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Rma::class`
- **Service / Action Calls**: `$this->rmas->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/rmas/{id}`

- **Route Name**: `api.v1.returns.rmas.show`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Returns\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `window_overridden`: `$this->window_overridden`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `resolution_type`: `$this->resolution_type`
  - `refund_amount`: `$this->refund_amount`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolution_notes`: `$this->resolution_notes`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `Rma::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(RmaLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'disposition' => $line->disposition, 'disposition_warehouse_id' => $line->disposition_warehouse_id, 'supplier_id' => $line->supplier_id, 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $rma`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/returns/rmas/{id}`

- **Route Name**: `api.v1.returns.rmas.update`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\RmaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason_code`: `['sometimes', 'required', 'string', 'max:40']`
    - `requested_on`: `['sometimes', 'required', 'date_format:Y-m-d']`
    - `override_window`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `window_overridden`: `$this->window_overridden`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `resolution_type`: `$this->resolution_type`
  - `refund_amount`: `$this->refund_amount`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolution_notes`: `$this->resolution_notes`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `Rma::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(RmaLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'disposition' => $line->disposition, 'disposition_warehouse_id' => $line->disposition_warehouse_id, 'supplier_id' => $line->supplier_id, 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rma`
- **Service / Action Calls**: `$this->rmas->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/rmas/{id}/approve`

- **Route Name**: `api.v1.returns.rmas.approve`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\RmaApproveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `window_overridden`: `$this->window_overridden`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `resolution_type`: `$this->resolution_type`
  - `refund_amount`: `$this->refund_amount`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolution_notes`: `$this->resolution_notes`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `Rma::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(RmaLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'disposition' => $line->disposition, 'disposition_warehouse_id' => $line->disposition_warehouse_id, 'supplier_id' => $line->supplier_id, 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $rma`
- **Service / Action Calls**: `$this->rmas->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/rmas/{id}/close`

- **Route Name**: `api.v1.returns.rmas.close`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Returns\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `window_overridden`: `$this->window_overridden`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `resolution_type`: `$this->resolution_type`
  - `refund_amount`: `$this->refund_amount`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolution_notes`: `$this->resolution_notes`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `Rma::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(RmaLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'disposition' => $line->disposition, 'disposition_warehouse_id' => $line->disposition_warehouse_id, 'supplier_id' => $line->supplier_id, 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rma`
- **Service / Action Calls**: `$this->rmas->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/rmas/{id}/inspect`

- **Route Name**: `api.v1.returns.rmas.inspect`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@inspect`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\RmaInspectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.id`: `['required', 'uuid']`
    - `lines.*.quantity_inspected`: `['nullable', 'numeric', 'gt:0', 'max:99999999']`
    - `lines.*.disposition`: `['required', Rule::in(RmaLine::Dispositions)]`
    - `lines.*.warehouse_id`: `['nullable', 'uuid']`
    - `lines.*.supplier_id`: `['nullable', 'uuid']`
    - `lines.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `window_overridden`: `$this->window_overridden`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `resolution_type`: `$this->resolution_type`
  - `refund_amount`: `$this->refund_amount`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolution_notes`: `$this->resolution_notes`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `Rma::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(RmaLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'disposition' => $line->disposition, 'disposition_warehouse_id' => $line->disposition_warehouse_id, 'supplier_id' => $line->supplier_id, 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rma`
- **Service / Action Calls**: `$this->rmas->inspect()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/rmas/{id}/receive`

- **Route Name**: `api.v1.returns.rmas.receive`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\RmaReceiveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `lines`: `['nullable', 'array']`
    - `lines.*.id`: `['required', 'uuid']`
    - `lines.*.quantity_received`: `['required', 'numeric', 'min:0', 'max:99999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `window_overridden`: `$this->window_overridden`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `resolution_type`: `$this->resolution_type`
  - `refund_amount`: `$this->refund_amount`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolution_notes`: `$this->resolution_notes`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `Rma::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(RmaLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'disposition' => $line->disposition, 'disposition_warehouse_id' => $line->disposition_warehouse_id, 'supplier_id' => $line->supplier_id, 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rma`
- **Service / Action Calls**: `$this->rmas->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/rmas/{id}/reject`

- **Route Name**: `api.v1.returns.rmas.reject`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `window_overridden`: `$this->window_overridden`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `resolution_type`: `$this->resolution_type`
  - `refund_amount`: `$this->refund_amount`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolution_notes`: `$this->resolution_notes`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `Rma::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(RmaLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'disposition' => $line->disposition, 'disposition_warehouse_id' => $line->disposition_warehouse_id, 'supplier_id' => $line->supplier_id, 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $rma`
- **Service / Action Calls**: `$this->rmas->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/rmas/{id}/resolve`

- **Route Name**: `api.v1.returns.rmas.resolve`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\RmaResolveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolution_type`: `['required', Rule::in(Rma::ResolutionTypes)]`
    - `refund_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `credit_note_reference`: `['nullable', 'string', 'max:100']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\RmaResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason_code`: `$this->reason_code`
  - `requested_on`: `$this->requested_on->toDateString()`
  - `window_overridden`: `$this->window_overridden`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `resolution_type`: `$this->resolution_type`
  - `refund_amount`: `$this->refund_amount`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolution_notes`: `$this->resolution_notes`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `Rma::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(RmaLine $line): array => ['id' => $line->id, 'invoice_item_id' => $line->invoice_item_id, 'sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'quantity_received' => $line->quantity_received, 'quantity_inspected' => $line->quantity_inspected, 'unit_price' => $line->unit_price, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'reason_code' => $line->reason_code, 'disposition' => $line->disposition, 'disposition_warehouse_id' => $line->disposition_warehouse_id, 'supplier_id' => $line->supplier_id, 'inspection_notes' => $line->inspection_notes, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $rma`
- **Service / Action Calls**: `$this->rmas->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/settings`

- **Route Name**: `api.v1.returns.settings.show`
- **Action**: `Modules\Returns\Http\Controllers\SettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->payload()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ReturnsSetting::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/returns/settings`

- **Route Name**: `api.v1.returns.settings.update`
- **Action**: `Modules\Returns\Http\Controllers\SettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\ReturnsSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `return_window_days`: `['required', 'integer', 'min:0', 'max:3650']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->payload()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ReturnsSetting::class`
- **Service / Action Calls**: `$this->settings->updateWindow()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/sources`

- **Route Name**: `api.v1.returns.sources`
- **Action**: `Modules\Returns\Http\Controllers\RmaController@sources`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `contact_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->rmas->sources($this->tenantId(), $filters['contact_id'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Rma::class`
- **Service / Action Calls**: `$this->rmas->sources()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/summary`

- **Route Name**: `api.v1.returns.summary`
- **Action**: `Modules\Returns\Http\Controllers\SummaryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->summary->summarize($this->tenantId(), $filters['from'] ?? null, $filters['to'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Rma::class`
- **Service / Action Calls**: `$this->summary->summarize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/supplier-returns`

- **Route Name**: `api.v1.returns.supplier-returns.index`
- **Action**: `Modules\Returns\Http\Controllers\SupplierReturnController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(SupplierReturn::Statuses)]`
  - `supplier_id`: `['nullable', 'uuid']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\SupplierReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `status`: `$this->status`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `rma_id`: `$this->rma_id`
  - `reason_code`: `$this->reason_code`
  - `carrier`: `$this->carrier`
  - `tracking_number`: `$this->tracking_number`
  - `currency`: `$this->currency`
  - `credit_expected`: `$this->credit_expected`
  - `credit_received`: `$this->credit_received`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `SupplierReturn::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(SupplierReturnLine $line): array => ['id' => $line->id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'unit_cost' => $line->unit_cost, 'goods_receipt_item_id' => $line->goods_receipt_item_id, 'rma_line_id' => $line->rma_line_id, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierReturn::class`
- **Eager Loading (`with`/`load`)**: `['lines', 'supplier']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/supplier-returns`

- **Route Name**: `api.v1.returns.supplier-returns.store`
- **Action**: `Modules\Returns\Http\Controllers\SupplierReturnController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\SupplierReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['supplier_id' => ['required', 'uuid'], 'warehouse_id' => ['nullable', 'uuid'], 'rma_id' => ['nullable', 'uuid'], 'reason_code' => ['nullable', 'string', 'max:40'], 'carrier' => ['nullable', 'string', 'max:100'], 'tracking_number' => ['nullable', 'string', 'max:100'], 'currency' => ['nullable', 'string', 'size:3'], 'credit_expected' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'notes' => ['nullable', 'string', 'max:2000'], 'lines' => ['required', 'array', 'min:1', 'max:200'], 'lines.*.product_id' => ['required', 'uuid'], 'lines.*.description' => ['nullable', 'string', 'max:255'], 'lines.*.quantity' => ['required', 'numeric', 'gt:0', 'max:99999999'], 'lines.*.unit_cost' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'lines.*.goods_receipt_item_id' => ['nullable', 'uuid'], 'lines.*.rma_line_id' => ['nullable', 'uuid'], 'lines.*.serial_number' => ['nullable', 'string', 'max:100'], 'lines.*.lot_number' => ['nullable', 'string', 'max:100']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\SupplierReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `status`: `$this->status`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `rma_id`: `$this->rma_id`
  - `reason_code`: `$this->reason_code`
  - `carrier`: `$this->carrier`
  - `tracking_number`: `$this->tracking_number`
  - `currency`: `$this->currency`
  - `credit_expected`: `$this->credit_expected`
  - `credit_received`: `$this->credit_received`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `SupplierReturn::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(SupplierReturnLine $line): array => ['id' => $line->id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'unit_cost' => $line->unit_cost, 'goods_receipt_item_id' => $line->goods_receipt_item_id, 'rma_line_id' => $line->rma_line_id, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SupplierReturn::class`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->returns->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/supplier-returns/{id}`

- **Route Name**: `api.v1.returns.supplier-returns.show`
- **Action**: `Modules\Returns\Http\Controllers\SupplierReturnController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Returns\Http\Resources\SupplierReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `status`: `$this->status`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `rma_id`: `$this->rma_id`
  - `reason_code`: `$this->reason_code`
  - `carrier`: `$this->carrier`
  - `tracking_number`: `$this->tracking_number`
  - `currency`: `$this->currency`
  - `credit_expected`: `$this->credit_expected`
  - `credit_received`: `$this->credit_received`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `SupplierReturn::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(SupplierReturnLine $line): array => ['id' => $line->id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'unit_cost' => $line->unit_cost, 'goods_receipt_item_id' => $line->goods_receipt_item_id, 'rma_line_id' => $line->rma_line_id, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $return`
- **Eager Loading (`with`/`load`)**: `['lines', 'supplier']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/returns/supplier-returns/{id}`

- **Route Name**: `api.v1.returns.supplier-returns.update`
- **Action**: `Modules\Returns\Http\Controllers\SupplierReturnController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\SupplierReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['supplier_id' => ['required', 'uuid'], 'warehouse_id' => ['nullable', 'uuid'], 'rma_id' => ['nullable', 'uuid'], 'reason_code' => ['nullable', 'string', 'max:40'], 'carrier' => ['nullable', 'string', 'max:100'], 'tracking_number' => ['nullable', 'string', 'max:100'], 'currency' => ['nullable', 'string', 'size:3'], 'credit_expected' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'notes' => ['nullable', 'string', 'max:2000'], 'lines' => ['required', 'array', 'min:1', 'max:200'], 'lines.*.product_id' => ['required', 'uuid'], 'lines.*.description' => ['nullable', 'string', 'max:255'], 'lines.*.quantity' => ['required', 'numeric', 'gt:0', 'max:99999999'], 'lines.*.unit_cost' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'lines.*.goods_receipt_item_id' => ['nullable', 'uuid'], 'lines.*.rma_line_id' => ['nullable', 'uuid'], 'lines.*.serial_number' => ['nullable', 'string', 'max:100'], 'lines.*.lot_number' => ['nullable', 'string', 'max:100']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\SupplierReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `status`: `$this->status`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `rma_id`: `$this->rma_id`
  - `reason_code`: `$this->reason_code`
  - `carrier`: `$this->carrier`
  - `tracking_number`: `$this->tracking_number`
  - `currency`: `$this->currency`
  - `credit_expected`: `$this->credit_expected`
  - `credit_received`: `$this->credit_received`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `SupplierReturn::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(SupplierReturnLine $line): array => ['id' => $line->id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'unit_cost' => $line->unit_cost, 'goods_receipt_item_id' => $line->goods_receipt_item_id, 'rma_line_id' => $line->rma_line_id, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $return`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->returns->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/supplier-returns/{id}/cancel`

- **Route Name**: `api.v1.returns.supplier-returns.cancel`
- **Action**: `Modules\Returns\Http\Controllers\SupplierReturnController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Returns\Http\Resources\SupplierReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `status`: `$this->status`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `rma_id`: `$this->rma_id`
  - `reason_code`: `$this->reason_code`
  - `carrier`: `$this->carrier`
  - `tracking_number`: `$this->tracking_number`
  - `currency`: `$this->currency`
  - `credit_expected`: `$this->credit_expected`
  - `credit_received`: `$this->credit_received`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `SupplierReturn::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(SupplierReturnLine $line): array => ['id' => $line->id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'unit_cost' => $line->unit_cost, 'goods_receipt_item_id' => $line->goods_receipt_item_id, 'rma_line_id' => $line->rma_line_id, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $return`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->returns->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/supplier-returns/{id}/close`

- **Route Name**: `api.v1.returns.supplier-returns.close`
- **Action**: `Modules\Returns\Http\Controllers\SupplierReturnController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Returns\Http\Resources\SupplierReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `status`: `$this->status`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `rma_id`: `$this->rma_id`
  - `reason_code`: `$this->reason_code`
  - `carrier`: `$this->carrier`
  - `tracking_number`: `$this->tracking_number`
  - `currency`: `$this->currency`
  - `credit_expected`: `$this->credit_expected`
  - `credit_received`: `$this->credit_received`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `SupplierReturn::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(SupplierReturnLine $line): array => ['id' => $line->id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'unit_cost' => $line->unit_cost, 'goods_receipt_item_id' => $line->goods_receipt_item_id, 'rma_line_id' => $line->rma_line_id, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $return`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->returns->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/supplier-returns/{id}/credit`

- **Route Name**: `api.v1.returns.supplier-returns.credit`
- **Action**: `Modules\Returns\Http\Controllers\SupplierReturnController@credit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\SupplierReturnCreditRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `credit_received`: `['required', 'numeric', 'min:0', 'max:9999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\SupplierReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `status`: `$this->status`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `rma_id`: `$this->rma_id`
  - `reason_code`: `$this->reason_code`
  - `carrier`: `$this->carrier`
  - `tracking_number`: `$this->tracking_number`
  - `currency`: `$this->currency`
  - `credit_expected`: `$this->credit_expected`
  - `credit_received`: `$this->credit_received`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `SupplierReturn::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(SupplierReturnLine $line): array => ['id' => $line->id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'unit_cost' => $line->unit_cost, 'goods_receipt_item_id' => $line->goods_receipt_item_id, 'rma_line_id' => $line->rma_line_id, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $return`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->returns->credit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/supplier-returns/{id}/ship`

- **Route Name**: `api.v1.returns.supplier-returns.ship`
- **Action**: `Modules\Returns\Http\Controllers\SupplierReturnController@ship`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\SupplierReturnShipRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `carrier`: `['nullable', 'string', 'max:100']`
    - `tracking_number`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\SupplierReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `status`: `$this->status`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `rma_id`: `$this->rma_id`
  - `reason_code`: `$this->reason_code`
  - `carrier`: `$this->carrier`
  - `tracking_number`: `$this->tracking_number`
  - `currency`: `$this->currency`
  - `credit_expected`: `$this->credit_expected`
  - `credit_received`: `$this->credit_received`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `allowed_transitions`: `SupplierReturn::Transitions[$this->status] ?? []`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(SupplierReturnLine $line): array => ['id' => $line->id, 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => $line->quantity, 'unit_cost' => $line->unit_cost, 'goods_receipt_item_id' => $line->goods_receipt_item_id, 'rma_line_id' => $line->rma_line_id, 'serial_number' => $line->serial_number, 'lot_number' => $line->lot_number, 'stock_movement_id' => $line->stock_movement_id])->values()->all() : []`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $return`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->returns->ship()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/warranties`

- **Route Name**: `api.v1.returns.warranties.index`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `expired`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(Warranty::Statuses)]`
  - `product_id`: `['nullable', 'uuid']`
  - `contact_id`: `['nullable', 'uuid']`
  - `search`: `['nullable', 'string', 'max:100']`
  - `expiring`: `['nullable', 'integer', 'min:1', 'max:3650']`
  - `expired`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->product?->name`
  - `product_sku`: `$this->product?->sku`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `serial_number`: `$this->serial_number`
  - `lot_number`: `$this->lot_number`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `coverage_type`: `$this->coverage_type`
  - `coverage_terms`: `$this->coverage_terms`
  - `status`: `$this->status`
  - `void_reason`: `$this->void_reason`
  - `validity`: `app(WarrantyService::class)->validity($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Warranty::class`
- **Eager Loading (`with`/`load`)**: `['product', 'contact']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/warranties`

- **Route Name**: `api.v1.returns.warranties.store`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\WarrantyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `starts_on`: `['sometimes', 'required', 'date_format:Y-m-d']`
    - `ends_on`: `['sometimes', 'required', 'date_format:Y-m-d']`
    - `coverage_type`: `$rules['coverage_type']`
    - `coverage_terms`: `$rules['coverage_terms']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->product?->name`
  - `product_sku`: `$this->product?->sku`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `serial_number`: `$this->serial_number`
  - `lot_number`: `$this->lot_number`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `coverage_type`: `$this->coverage_type`
  - `coverage_terms`: `$this->coverage_terms`
  - `status`: `$this->status`
  - `void_reason`: `$this->void_reason`
  - `validity`: `app(WarrantyService::class)->validity($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Warranty::class`
- **Eager Loading (`with`/`load`)**: `['product', 'contact']`
- **Service / Action Calls**: `$this->warranties->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/warranties/{id}`

- **Route Name**: `api.v1.returns.warranties.show`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->product?->name`
  - `product_sku`: `$this->product?->sku`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `serial_number`: `$this->serial_number`
  - `lot_number`: `$this->lot_number`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `coverage_type`: `$this->coverage_type`
  - `coverage_terms`: `$this->coverage_terms`
  - `status`: `$this->status`
  - `void_reason`: `$this->void_reason`
  - `validity`: `app(WarrantyService::class)->validity($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $warranty`
- **Eager Loading (`with`/`load`)**: `['product', 'contact']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/returns/warranties/{id}`

- **Route Name**: `api.v1.returns.warranties.update`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\WarrantyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `starts_on`: `['sometimes', 'required', 'date_format:Y-m-d']`
    - `ends_on`: `['sometimes', 'required', 'date_format:Y-m-d']`
    - `coverage_type`: `$rules['coverage_type']`
    - `coverage_terms`: `$rules['coverage_terms']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->product?->name`
  - `product_sku`: `$this->product?->sku`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `serial_number`: `$this->serial_number`
  - `lot_number`: `$this->lot_number`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `coverage_type`: `$this->coverage_type`
  - `coverage_terms`: `$this->coverage_terms`
  - `status`: `$this->status`
  - `void_reason`: `$this->void_reason`
  - `validity`: `app(WarrantyService::class)->validity($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $warranty`
- **Eager Loading (`with`/`load`)**: `['product', 'contact']`
- **Service / Action Calls**: `$this->warranties->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/returns/warranties/{id}/validity`

- **Route Name**: `api.v1.returns.warranties.validity`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyController@validity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `on`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->warranties->validity($warranty, $filters['on'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $warranty`
- **Service / Action Calls**: `$this->warranties->validity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/returns/warranties/{id}/void`

- **Route Name**: `api.v1.returns.warranties.void`
- **Action**: `Modules\Returns\Http\Controllers\WarrantyController@void`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:returns`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Returns\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Returns\Http\Resources\WarrantyResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->product?->name`
  - `product_sku`: `$this->product?->sku`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->contact?->company_name ?: trim((string) $this->contact?->first_name . ' ' . (string) $this->contact?->last_name)`
  - `invoice_id`: `$this->invoice_id`
  - `serial_number`: `$this->serial_number`
  - `lot_number`: `$this->lot_number`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `coverage_type`: `$this->coverage_type`
  - `coverage_terms`: `$this->coverage_terms`
  - `status`: `$this->status`
  - `void_reason`: `$this->void_reason`
  - `validity`: `app(WarrantyService::class)->validity($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $warranty`
- **Eager Loading (`with`/`load`)**: `['product', 'contact']`
- **Service / Action Calls**: `$this->warranties->void()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

