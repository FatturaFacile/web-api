# Modulo: SWISS VAT

Totale endpoint: **26**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/swiss-vat/adjustments` | `swiss-vat.adjustments.index` | `Modules\SwissVat\Http\Controllers\InputTaxAdjustmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `POST` | `/api/v1/swiss-vat/adjustments` | `swiss-vat.adjustments.store` | `Modules\SwissVat\Http\Controllers\InputTaxAdjustmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `PUT` | `/api/v1/swiss-vat/adjustments/{id}` | `swiss-vat.adjustments.update` | `Modules\SwissVat\Http\Controllers\InputTaxAdjustmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `DELETE` | `/api/v1/swiss-vat/adjustments/{id}` | `swiss-vat.adjustments.destroy` | `Modules\SwissVat\Http\Controllers\InputTaxAdjustmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `POST` | `/api/v1/swiss-vat/adjustments/{id}/approve` | `swiss-vat.adjustments.approve` | `Modules\SwissVat\Http\Controllers\InputTaxAdjustmentController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `GET|HEAD` | `/api/v1/swiss-vat/bezugsteuer` | `swiss-vat.bezugsteuer.index` | `Modules\SwissVat\Http\Controllers\BezugsteuerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `POST` | `/api/v1/swiss-vat/bezugsteuer` | `swiss-vat.bezugsteuer.store` | `Modules\SwissVat\Http\Controllers\BezugsteuerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `POST` | `/api/v1/swiss-vat/bezugsteuer/detect` | `swiss-vat.bezugsteuer.detect` | `Modules\SwissVat\Http\Controllers\BezugsteuerController@detect` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `POST` | `/api/v1/swiss-vat/bezugsteuer/{id}/confirm` | `swiss-vat.bezugsteuer.confirm` | `Modules\SwissVat\Http\Controllers\BezugsteuerController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `POST` | `/api/v1/swiss-vat/bezugsteuer/{id}/exclude` | `swiss-vat.bezugsteuer.exclude` | `Modules\SwissVat\Http\Controllers\BezugsteuerController@exclude` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `GET|HEAD` | `/api/v1/swiss-vat/config` | `swiss-vat.config.show` | `Modules\SwissVat\Http\Controllers\SwissVatConfigController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `PUT` | `/api/v1/swiss-vat/config` | `swiss-vat.config.update` | `Modules\SwissVat\Http\Controllers\SwissVatConfigController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `GET|HEAD` | `/api/v1/swiss-vat/exports/{id}/download` | `swiss-vat.exports.download` | `Modules\SwissVat\Http\Controllers\SwissVatReturnController@downloadExport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `GET|HEAD` | `/api/v1/swiss-vat/returns` | `swiss-vat.returns.index` | `Modules\SwissVat\Http\Controllers\SwissVatReturnController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `POST` | `/api/v1/swiss-vat/returns/calculate` | `swiss-vat.returns.calculate` | `Modules\SwissVat\Http\Controllers\SwissVatReturnController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `GET|HEAD` | `/api/v1/swiss-vat/returns/{id}` | `swiss-vat.returns.show` | `Modules\SwissVat\Http\Controllers\SwissVatReturnController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `POST` | `/api/v1/swiss-vat/returns/{id}/export-xml` | `swiss-vat.returns.export-xml` | `Modules\SwissVat\Http\Controllers\SwissVatReturnController@exportXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `GET|HEAD` | `/api/v1/swiss-vat/returns/{id}/exports` | `swiss-vat.returns.exports` | `Modules\SwissVat\Http\Controllers\SwissVatReturnController@exports` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `POST` | `/api/v1/swiss-vat/returns/{id}/finalize` | `swiss-vat.returns.finalize` | `Modules\SwissVat\Http\Controllers\SwissVatReturnController@finalize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `GET|HEAD` | `/api/v1/swiss-vat/returns/{id}/flow` | `swiss-vat.returns.flow` | `Modules\SwissVat\Http\Controllers\SwissVatReturnController@flow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `GET|HEAD` | `/api/v1/swiss-vat/returns/{id}/reconciliation` | `swiss-vat.returns.reconciliation` | `Modules\SwissVat\Http\Controllers\SwissVatReturnController@reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `POST` | `/api/v1/swiss-vat/returns/{id}/validate` | `swiss-vat.returns.validate` | `Modules\SwissVat\Http\Controllers\SwissVatReturnController@validateXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `GET|HEAD` | `/api/v1/swiss-vat/sss-sectors` | `swiss-vat.sss-sectors.index` | `Modules\SwissVat\Http\Controllers\SwissVatTaxCodeController@sssSectors` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `GET|HEAD` | `/api/v1/swiss-vat/tax-codes` | `swiss-vat.tax-codes.index` | `Modules\SwissVat\Http\Controllers\SwissVatTaxCodeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read` |
| `POST` | `/api/v1/swiss-vat/tax-codes` | `swiss-vat.tax-codes.store` | `Modules\SwissVat\Http\Controllers\SwissVatTaxCodeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |
| `PUT` | `/api/v1/swiss-vat/tax-codes/{id}` | `swiss-vat.tax-codes.update` | `Modules\SwissVat\Http\Controllers\SwissVatTaxCodeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/swiss-vat/adjustments`

- **Route Name**: `swiss-vat.adjustments.index`
- **Action**: `Modules\SwissVat\Http\Controllers\InputTaxAdjustmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SwissVat\Http\Resources\InputTaxAdjustmentResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `$this->swiss_vat_return_id ? (string) $this->swiss_vat_return_id : null`
  - `adjustment_type`: `$this->adjustment_type`
  - `afc_box`: `$this->afc_box`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `asset_category`: `$this->asset_category`
  - `description`: `$this->description`
  - `reference_document`: `$this->reference_document`
  - `original_cost_chf`: `$this->original_cost_chf !== null ? (string) $this->original_cost_chf : null`
  - `original_vat_rate`: `$this->original_vat_rate !== null ? (string) $this->original_vat_rate : null`
  - `years_elapsed`: `$this->years_elapsed`
  - `private_or_exempt_ratio`: `$this->private_or_exempt_ratio !== null ? (string) $this->private_or_exempt_ratio : null`
  - `adjustment_amount_chf`: `(string) $this->adjustment_amount_chf`
  - `legal_basis`: `$this->legal_basis`
  - `status`: `$this->status`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->adjustments->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/adjustments`

- **Route Name**: `swiss-vat.adjustments.store`
- **Action**: `Modules\SwissVat\Http\Controllers\InputTaxAdjustmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\StoreInputTaxAdjustmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `adjustment_type`: `['required', 'string', Rule::in(['autoconsumo', 'degrassazione', 'mixed_use_reduction', 'subsidy_reduction'])]`
    - `effective_date`: `['required', 'date']`
    - `asset_category`: `['nullable', 'string', Rule::in(['movable', 'real_estate', 'service', 'general'])]`
    - `description`: `['required', 'string', 'max:255']`
    - `reference_document`: `['nullable', 'string', 'max:100']`
    - `original_cost_chf`: `['nullable', 'numeric', 'gt:0']`
    - `original_vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `years_elapsed`: `['nullable', 'integer', 'min:0', 'max:30']`
    - `private_or_exempt_ratio`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `adjustment_amount_chf`: `['nullable', 'numeric', 'gt:0']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\InputTaxAdjustmentResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `$this->swiss_vat_return_id ? (string) $this->swiss_vat_return_id : null`
  - `adjustment_type`: `$this->adjustment_type`
  - `afc_box`: `$this->afc_box`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `asset_category`: `$this->asset_category`
  - `description`: `$this->description`
  - `reference_document`: `$this->reference_document`
  - `original_cost_chf`: `$this->original_cost_chf !== null ? (string) $this->original_cost_chf : null`
  - `original_vat_rate`: `$this->original_vat_rate !== null ? (string) $this->original_vat_rate : null`
  - `years_elapsed`: `$this->years_elapsed`
  - `private_or_exempt_ratio`: `$this->private_or_exempt_ratio !== null ? (string) $this->private_or_exempt_ratio : null`
  - `adjustment_amount_chf`: `(string) $this->adjustment_amount_chf`
  - `legal_basis`: `$this->legal_basis`
  - `status`: `$this->status`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->adjustments->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/swiss-vat/adjustments/{id}`

- **Route Name**: `swiss-vat.adjustments.update`
- **Action**: `Modules\SwissVat\Http\Controllers\InputTaxAdjustmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\UpdateInputTaxAdjustmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `adjustment_type`: `['sometimes', 'string', Rule::in(['autoconsumo', 'degrassazione', 'mixed_use_reduction', 'subsidy_reduction'])]`
    - `effective_date`: `['sometimes', 'date']`
    - `asset_category`: `['nullable', 'string', Rule::in(['movable', 'real_estate', 'service', 'general'])]`
    - `description`: `['sometimes', 'string', 'max:255']`
    - `reference_document`: `['nullable', 'string', 'max:100']`
    - `original_cost_chf`: `['nullable', 'numeric', 'gt:0']`
    - `original_vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `years_elapsed`: `['nullable', 'integer', 'min:0', 'max:30']`
    - `private_or_exempt_ratio`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `adjustment_amount_chf`: `['nullable', 'numeric', 'gt:0']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\InputTaxAdjustmentResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `$this->swiss_vat_return_id ? (string) $this->swiss_vat_return_id : null`
  - `adjustment_type`: `$this->adjustment_type`
  - `afc_box`: `$this->afc_box`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `asset_category`: `$this->asset_category`
  - `description`: `$this->description`
  - `reference_document`: `$this->reference_document`
  - `original_cost_chf`: `$this->original_cost_chf !== null ? (string) $this->original_cost_chf : null`
  - `original_vat_rate`: `$this->original_vat_rate !== null ? (string) $this->original_vat_rate : null`
  - `years_elapsed`: `$this->years_elapsed`
  - `private_or_exempt_ratio`: `$this->private_or_exempt_ratio !== null ? (string) $this->private_or_exempt_ratio : null`
  - `adjustment_amount_chf`: `(string) $this->adjustment_amount_chf`
  - `legal_basis`: `$this->legal_basis`
  - `status`: `$this->status`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->adjustments->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/swiss-vat/adjustments/{id}`

- **Route Name**: `swiss-vat.adjustments.destroy`
- **Action**: `Modules\SwissVat\Http\Controllers\InputTaxAdjustmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('swiss_vat.messages.adjustment_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->adjustments->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/adjustments/{id}/approve`

- **Route Name**: `swiss-vat.adjustments.approve`
- **Action**: `Modules\SwissVat\Http\Controllers\InputTaxAdjustmentController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\EmptySwissVatActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\InputTaxAdjustmentResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `$this->swiss_vat_return_id ? (string) $this->swiss_vat_return_id : null`
  - `adjustment_type`: `$this->adjustment_type`
  - `afc_box`: `$this->afc_box`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `asset_category`: `$this->asset_category`
  - `description`: `$this->description`
  - `reference_document`: `$this->reference_document`
  - `original_cost_chf`: `$this->original_cost_chf !== null ? (string) $this->original_cost_chf : null`
  - `original_vat_rate`: `$this->original_vat_rate !== null ? (string) $this->original_vat_rate : null`
  - `years_elapsed`: `$this->years_elapsed`
  - `private_or_exempt_ratio`: `$this->private_or_exempt_ratio !== null ? (string) $this->private_or_exempt_ratio : null`
  - `adjustment_amount_chf`: `(string) $this->adjustment_amount_chf`
  - `legal_basis`: `$this->legal_basis`
  - `status`: `$this->status`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->adjustments->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-vat/bezugsteuer`

- **Route Name**: `swiss-vat.bezugsteuer.index`
- **Action**: `Modules\SwissVat\Http\Controllers\BezugsteuerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `period_from`
  - `period_to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SwissVat\Http\Resources\BezugsteuerEntryResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `$this->swiss_vat_return_id ? (string) $this->swiss_vat_return_id : null`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `supplier_id`: `$this->supplier_id ? (string) $this->supplier_id : null`
  - `supplier_name`: `$this->supplier_name`
  - `supplier_country`: `$this->supplier_country`
  - `supplier_vat_number`: `$this->supplier_vat_number`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `service_category`: `$this->service_category`
  - `description`: `$this->description`
  - `currency`: `$this->currency`
  - `original_net_amount`: `(string) $this->original_net_amount`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `net_amount_chf`: `(string) $this->net_amount_chf`
  - `vat_rate_percent`: `(string) $this->vat_rate_percent`
  - `tax_amount_chf`: `(string) $this->tax_amount_chf`
  - `deductible_input_tax_chf`: `(string) $this->deductible_input_tax_chf`
  - `afc_box`: `$this->afc_box`
  - `detection_source`: `$this->detection_source`
  - `detection_reason`: `$this->detection_reason`
  - `status`: `$this->status`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bezugsteuer->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/bezugsteuer`

- **Route Name**: `swiss-vat.bezugsteuer.store`
- **Action**: `Modules\SwissVat\Http\Controllers\BezugsteuerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\StoreBezugsteuerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['nullable', 'uuid']`
    - `supplier_name`: `['required', 'string', 'max:190']`
    - `supplier_country`: `['required', 'string', 'size:2']`
    - `supplier_vat_number`: `['nullable', 'string', 'max:50']`
    - `invoice_number`: `['nullable', 'string', 'max:80']`
    - `invoice_date`: `['required', 'date']`
    - `service_category`: `['nullable', 'string', Rule::in(['software_cloud', 'consulting', 'it_services', 'telecom', 'royalties', 'marketing', 'other_cross_border_service', 'import_service'])]`
    - `description`: `['required', 'string', 'max:255']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `original_net_amount`: `['required', 'numeric', 'gt:0']`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0']`
    - `vat_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\BezugsteuerEntryResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `$this->swiss_vat_return_id ? (string) $this->swiss_vat_return_id : null`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `supplier_id`: `$this->supplier_id ? (string) $this->supplier_id : null`
  - `supplier_name`: `$this->supplier_name`
  - `supplier_country`: `$this->supplier_country`
  - `supplier_vat_number`: `$this->supplier_vat_number`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `service_category`: `$this->service_category`
  - `description`: `$this->description`
  - `currency`: `$this->currency`
  - `original_net_amount`: `(string) $this->original_net_amount`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `net_amount_chf`: `(string) $this->net_amount_chf`
  - `vat_rate_percent`: `(string) $this->vat_rate_percent`
  - `tax_amount_chf`: `(string) $this->tax_amount_chf`
  - `deductible_input_tax_chf`: `(string) $this->deductible_input_tax_chf`
  - `afc_box`: `$this->afc_box`
  - `detection_source`: `$this->detection_source`
  - `detection_reason`: `$this->detection_reason`
  - `status`: `$this->status`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bezugsteuer->createManual()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/bezugsteuer/detect`

- **Route Name**: `swiss-vat.bezugsteuer.detect`
- **Action**: `Modules\SwissVat\Http\Controllers\BezugsteuerController@detect`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\DetectBezugsteuerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_from`: `['required', 'date']`
    - `period_to`: `['required', 'date', 'after_or_equal:period_from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\BezugsteuerEntryResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `$this->swiss_vat_return_id ? (string) $this->swiss_vat_return_id : null`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `supplier_id`: `$this->supplier_id ? (string) $this->supplier_id : null`
  - `supplier_name`: `$this->supplier_name`
  - `supplier_country`: `$this->supplier_country`
  - `supplier_vat_number`: `$this->supplier_vat_number`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `service_category`: `$this->service_category`
  - `description`: `$this->description`
  - `currency`: `$this->currency`
  - `original_net_amount`: `(string) $this->original_net_amount`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `net_amount_chf`: `(string) $this->net_amount_chf`
  - `vat_rate_percent`: `(string) $this->vat_rate_percent`
  - `tax_amount_chf`: `(string) $this->tax_amount_chf`
  - `deductible_input_tax_chf`: `(string) $this->deductible_input_tax_chf`
  - `afc_box`: `$this->afc_box`
  - `detection_source`: `$this->detection_source`
  - `detection_reason`: `$this->detection_reason`
  - `status`: `$this->status`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bezugsteuer->detectForPeriod()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/bezugsteuer/{id}/confirm`

- **Route Name**: `swiss-vat.bezugsteuer.confirm`
- **Action**: `Modules\SwissVat\Http\Controllers\BezugsteuerController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\EmptySwissVatActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\BezugsteuerEntryResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `$this->swiss_vat_return_id ? (string) $this->swiss_vat_return_id : null`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `supplier_id`: `$this->supplier_id ? (string) $this->supplier_id : null`
  - `supplier_name`: `$this->supplier_name`
  - `supplier_country`: `$this->supplier_country`
  - `supplier_vat_number`: `$this->supplier_vat_number`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `service_category`: `$this->service_category`
  - `description`: `$this->description`
  - `currency`: `$this->currency`
  - `original_net_amount`: `(string) $this->original_net_amount`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `net_amount_chf`: `(string) $this->net_amount_chf`
  - `vat_rate_percent`: `(string) $this->vat_rate_percent`
  - `tax_amount_chf`: `(string) $this->tax_amount_chf`
  - `deductible_input_tax_chf`: `(string) $this->deductible_input_tax_chf`
  - `afc_box`: `$this->afc_box`
  - `detection_source`: `$this->detection_source`
  - `detection_reason`: `$this->detection_reason`
  - `status`: `$this->status`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bezugsteuer->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/bezugsteuer/{id}/exclude`

- **Route Name**: `swiss-vat.bezugsteuer.exclude`
- **Action**: `Modules\SwissVat\Http\Controllers\BezugsteuerController@exclude`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\EmptySwissVatActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\BezugsteuerEntryResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `$this->swiss_vat_return_id ? (string) $this->swiss_vat_return_id : null`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `supplier_id`: `$this->supplier_id ? (string) $this->supplier_id : null`
  - `supplier_name`: `$this->supplier_name`
  - `supplier_country`: `$this->supplier_country`
  - `supplier_vat_number`: `$this->supplier_vat_number`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date->toDateString()`
  - `service_category`: `$this->service_category`
  - `description`: `$this->description`
  - `currency`: `$this->currency`
  - `original_net_amount`: `(string) $this->original_net_amount`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `net_amount_chf`: `(string) $this->net_amount_chf`
  - `vat_rate_percent`: `(string) $this->vat_rate_percent`
  - `tax_amount_chf`: `(string) $this->tax_amount_chf`
  - `deductible_input_tax_chf`: `(string) $this->deductible_input_tax_chf`
  - `afc_box`: `$this->afc_box`
  - `detection_source`: `$this->detection_source`
  - `detection_reason`: `$this->detection_reason`
  - `status`: `$this->status`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bezugsteuer->exclude()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-vat/config`

- **Route Name**: `swiss-vat.config.show`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatConfigController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatConfigResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `$this->tenant_id ? (string) $this->tenant_id : null`
  - `uid_mwst`: `$this->uid_mwst`
  - `accounting_method`: `$this->accounting_method`
  - `consideration_basis`: `$this->consideration_basis`
  - `reporting_frequency`: `$this->reporting_frequency`
  - `sss_rate_primary`: `$this->sss_rate_primary !== null ? (string) $this->sss_rate_primary : null`
  - `sss_rate_secondary`: `$this->sss_rate_secondary !== null ? (string) $this->sss_rate_secondary : null`
  - `sss_sector_primary`: `$this->sss_sector_primary`
  - `sss_sector_secondary`: `$this->sss_sector_secondary`
  - `rounding_mode`: `$this->rounding_mode`
  - `auto_detect_bezugsteuer`: `(bool) $this->auto_detect_bezugsteuer`
  - `bezugsteuer_threshold_chf`: `(string) $this->bezugsteuer_threshold_chf`
  - `default_currency`: `$this->default_currency`
  - `canton`: `$this->canton`
  - `gl_accounts`: `$this->gl_accounts ?? []`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configService->getOrDefault()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/swiss-vat/config`

- **Route Name**: `swiss-vat.config.update`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatConfigController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\UpsertSwissVatConfigRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `uid_mwst`: `['nullable', 'string', 'max:32']`
    - `accounting_method`: `['required', 'string', Rule::in(['effective', 'saldosteuersatz'])]`
    - `consideration_basis`: `['required', 'string', Rule::in(['agreed', 'received'])]`
    - `reporting_frequency`: `['required', 'string', Rule::in(['quarterly', 'semiannual', 'monthly'])]`
    - `sss_rate_primary`: `['nullable', 'numeric', 'min:0.1', 'max:10']`
    - `sss_rate_secondary`: `['nullable', 'numeric', 'min:0.1', 'max:10']`
    - `sss_sector_primary`: `['nullable', 'string', 'max:120']`
    - `sss_sector_secondary`: `['nullable', 'string', 'max:120']`
    - `rounding_mode`: `['nullable', 'string', Rule::in(['chf_005', 'standard_001'])]`
    - `auto_detect_bezugsteuer`: `['nullable', 'boolean']`
    - `bezugsteuer_threshold_chf`: `['nullable', 'numeric', 'min:0']`
    - `default_currency`: `['nullable', 'string', 'size:3']`
    - `canton`: `['nullable', 'string', 'max:4']`
    - `gl_accounts`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatConfigResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `$this->tenant_id ? (string) $this->tenant_id : null`
  - `uid_mwst`: `$this->uid_mwst`
  - `accounting_method`: `$this->accounting_method`
  - `consideration_basis`: `$this->consideration_basis`
  - `reporting_frequency`: `$this->reporting_frequency`
  - `sss_rate_primary`: `$this->sss_rate_primary !== null ? (string) $this->sss_rate_primary : null`
  - `sss_rate_secondary`: `$this->sss_rate_secondary !== null ? (string) $this->sss_rate_secondary : null`
  - `sss_sector_primary`: `$this->sss_sector_primary`
  - `sss_sector_secondary`: `$this->sss_sector_secondary`
  - `rounding_mode`: `$this->rounding_mode`
  - `auto_detect_bezugsteuer`: `(bool) $this->auto_detect_bezugsteuer`
  - `bezugsteuer_threshold_chf`: `(string) $this->bezugsteuer_threshold_chf`
  - `default_currency`: `$this->default_currency`
  - `canton`: `$this->canton`
  - `gl_accounts`: `$this->gl_accounts ?? []`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->upsertHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-vat/exports/{id}/download`

- **Route Name**: `swiss-vat.exports.download`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatReturnController@downloadExport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->findExport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-vat/returns`

- **Route Name**: `swiss-vat.returns.index`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatReturnController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatReturnResource`
  - `id`: `(string) $this->id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_type`: `$this->period_type`
  - `period_number`: `(int) $this->period_number`
  - `period_label`: `$this->period_label`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `accounting_method`: `$this->accounting_method`
  - `consideration_basis`: `$this->consideration_basis`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `declaration_form`: `$this->afc_boxes['form'] ?? null`
  - `box_200_total_turnover`: `(string) $this->box_200_total_turnover`
  - `box_289_total_deductions`: `(string) $this->box_289_total_deductions`
  - `box_299_taxable_turnover`: `(string) $this->box_299_taxable_turnover`
  - `box_399_total_output_tax`: `(string) $this->box_399_total_output_tax`
  - `box_479_total_input_tax`: `(string) $this->box_479_total_input_tax`
  - `box_500_payable_amount`: `(string) $this->box_500_payable_amount`
  - `box_510_credit_amount`: `(string) $this->box_510_credit_amount`
  - `gross_turnover`: `(string) $this->gross_turnover`
  - `invoiced_vat_total`: `(string) $this->invoiced_vat_total`
  - `forfeited_input_vat`: `(string) $this->forfeited_input_vat`
  - `sss_revenue_adjustment`: `(string) $this->sss_revenue_adjustment`
  - `bezugsteuer_base`: `(string) $this->bezugsteuer_base`
  - `bezugsteuer_tax`: `(string) $this->bezugsteuer_tax`
  - `adjustments_box_410`: `(string) $this->adjustments_box_410`
  - `adjustments_box_415`: `(string) $this->adjustments_box_415`
  - `adjustments_box_420`: `(string) $this->adjustments_box_420`
  - `afc_boxes`: `$this->afc_boxes ?? []`
  - `quadratura_passed`: `(bool) $this->quadratura_passed`
  - `quadratura_report`: `$this->quadratura_report ?? []`
  - `reconciliation_lines`: `$this->reconciliation_lines ?? []`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `suissetax_reference`: `$this->suissetax_reference`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/returns/calculate`

- **Route Name**: `swiss-vat.returns.calculate`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatReturnController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\CalculateSwissVatReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year`: `['required', 'integer', 'between:2018,2100']`
    - `period_type`: `['nullable', 'string', Rule::in(['quarterly', 'semiannual', 'monthly'])]`
    - `period_number`: `['required', 'integer', 'between:1,12']`
    - `accounting_method`: `['nullable', 'string', Rule::in(['effective', 'saldosteuersatz'])]`
    - `consideration_basis`: `['nullable', 'string', Rule::in(['agreed', 'received'])]`
    - `sales_lines`: `['nullable', 'array']`
    - `purchase_lines`: `['nullable', 'array']`
    - `other_flows`: `['nullable', 'array']`
    - `reductions_box_235`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatReturnResource`
  - `id`: `(string) $this->id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_type`: `$this->period_type`
  - `period_number`: `(int) $this->period_number`
  - `period_label`: `$this->period_label`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `accounting_method`: `$this->accounting_method`
  - `consideration_basis`: `$this->consideration_basis`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `declaration_form`: `$this->afc_boxes['form'] ?? null`
  - `box_200_total_turnover`: `(string) $this->box_200_total_turnover`
  - `box_289_total_deductions`: `(string) $this->box_289_total_deductions`
  - `box_299_taxable_turnover`: `(string) $this->box_299_taxable_turnover`
  - `box_399_total_output_tax`: `(string) $this->box_399_total_output_tax`
  - `box_479_total_input_tax`: `(string) $this->box_479_total_input_tax`
  - `box_500_payable_amount`: `(string) $this->box_500_payable_amount`
  - `box_510_credit_amount`: `(string) $this->box_510_credit_amount`
  - `gross_turnover`: `(string) $this->gross_turnover`
  - `invoiced_vat_total`: `(string) $this->invoiced_vat_total`
  - `forfeited_input_vat`: `(string) $this->forfeited_input_vat`
  - `sss_revenue_adjustment`: `(string) $this->sss_revenue_adjustment`
  - `bezugsteuer_base`: `(string) $this->bezugsteuer_base`
  - `bezugsteuer_tax`: `(string) $this->bezugsteuer_tax`
  - `adjustments_box_410`: `(string) $this->adjustments_box_410`
  - `adjustments_box_415`: `(string) $this->adjustments_box_415`
  - `adjustments_box_420`: `(string) $this->adjustments_box_420`
  - `afc_boxes`: `$this->afc_boxes ?? []`
  - `quadratura_passed`: `(bool) $this->quadratura_passed`
  - `quadratura_report`: `$this->quadratura_report ?? []`
  - `reconciliation_lines`: `$this->reconciliation_lines ?? []`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `suissetax_reference`: `$this->suissetax_reference`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configService->getOrDefault()`, `$this->calculateHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-vat/returns/{id}`

- **Route Name**: `swiss-vat.returns.show`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatReturnController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatReturnResource`
  - `id`: `(string) $this->id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_type`: `$this->period_type`
  - `period_number`: `(int) $this->period_number`
  - `period_label`: `$this->period_label`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `accounting_method`: `$this->accounting_method`
  - `consideration_basis`: `$this->consideration_basis`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `declaration_form`: `$this->afc_boxes['form'] ?? null`
  - `box_200_total_turnover`: `(string) $this->box_200_total_turnover`
  - `box_289_total_deductions`: `(string) $this->box_289_total_deductions`
  - `box_299_taxable_turnover`: `(string) $this->box_299_taxable_turnover`
  - `box_399_total_output_tax`: `(string) $this->box_399_total_output_tax`
  - `box_479_total_input_tax`: `(string) $this->box_479_total_input_tax`
  - `box_500_payable_amount`: `(string) $this->box_500_payable_amount`
  - `box_510_credit_amount`: `(string) $this->box_510_credit_amount`
  - `gross_turnover`: `(string) $this->gross_turnover`
  - `invoiced_vat_total`: `(string) $this->invoiced_vat_total`
  - `forfeited_input_vat`: `(string) $this->forfeited_input_vat`
  - `sss_revenue_adjustment`: `(string) $this->sss_revenue_adjustment`
  - `bezugsteuer_base`: `(string) $this->bezugsteuer_base`
  - `bezugsteuer_tax`: `(string) $this->bezugsteuer_tax`
  - `adjustments_box_410`: `(string) $this->adjustments_box_410`
  - `adjustments_box_415`: `(string) $this->adjustments_box_415`
  - `adjustments_box_420`: `(string) $this->adjustments_box_420`
  - `afc_boxes`: `$this->afc_boxes ?? []`
  - `quadratura_passed`: `(bool) $this->quadratura_passed`
  - `quadratura_report`: `$this->quadratura_report ?? []`
  - `reconciliation_lines`: `$this->reconciliation_lines ?? []`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `suissetax_reference`: `$this->suissetax_reference`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/returns/{id}/export-xml`

- **Route Name**: `swiss-vat.returns.export-xml`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatReturnController@exportXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\EmptySwissVatActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatXmlExportResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `(string) $this->swiss_vat_return_id`
  - `accounting_method`: `$this->accounting_method`
  - `period_label`: `$this->period_label`
  - `schema_version`: `$this->schema_version`
  - `file_name`: `$this->file_name`
  - `sha256_checksum`: `$this->sha256_checksum`
  - `xsd_valid`: `(bool) $this->xsd_valid`
  - `quadratura_passed`: `(bool) $this->quadratura_passed`
  - `validation_errors`: `$this->validation_errors ?? []`
  - `exported_at`: `$this->exported_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exportHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-vat/returns/{id}/exports`

- **Route Name**: `swiss-vat.returns.exports`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatReturnController@exports`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatXmlExportResource`
  - `id`: `(string) $this->id`
  - `swiss_vat_return_id`: `(string) $this->swiss_vat_return_id`
  - `accounting_method`: `$this->accounting_method`
  - `period_label`: `$this->period_label`
  - `schema_version`: `$this->schema_version`
  - `file_name`: `$this->file_name`
  - `sha256_checksum`: `$this->sha256_checksum`
  - `xsd_valid`: `(bool) $this->xsd_valid`
  - `quadratura_passed`: `(bool) $this->quadratura_passed`
  - `validation_errors`: `$this->validation_errors ?? []`
  - `exported_at`: `$this->exported_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->listExports()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/returns/{id}/finalize`

- **Route Name**: `swiss-vat.returns.finalize`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatReturnController@finalize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\EmptySwissVatActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatReturnResource`
  - `id`: `(string) $this->id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_type`: `$this->period_type`
  - `period_number`: `(int) $this->period_number`
  - `period_label`: `$this->period_label`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `accounting_method`: `$this->accounting_method`
  - `consideration_basis`: `$this->consideration_basis`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `declaration_form`: `$this->afc_boxes['form'] ?? null`
  - `box_200_total_turnover`: `(string) $this->box_200_total_turnover`
  - `box_289_total_deductions`: `(string) $this->box_289_total_deductions`
  - `box_299_taxable_turnover`: `(string) $this->box_299_taxable_turnover`
  - `box_399_total_output_tax`: `(string) $this->box_399_total_output_tax`
  - `box_479_total_input_tax`: `(string) $this->box_479_total_input_tax`
  - `box_500_payable_amount`: `(string) $this->box_500_payable_amount`
  - `box_510_credit_amount`: `(string) $this->box_510_credit_amount`
  - `gross_turnover`: `(string) $this->gross_turnover`
  - `invoiced_vat_total`: `(string) $this->invoiced_vat_total`
  - `forfeited_input_vat`: `(string) $this->forfeited_input_vat`
  - `sss_revenue_adjustment`: `(string) $this->sss_revenue_adjustment`
  - `bezugsteuer_base`: `(string) $this->bezugsteuer_base`
  - `bezugsteuer_tax`: `(string) $this->bezugsteuer_tax`
  - `adjustments_box_410`: `(string) $this->adjustments_box_410`
  - `adjustments_box_415`: `(string) $this->adjustments_box_415`
  - `adjustments_box_420`: `(string) $this->adjustments_box_420`
  - `afc_boxes`: `$this->afc_boxes ?? []`
  - `quadratura_passed`: `(bool) $this->quadratura_passed`
  - `quadratura_report`: `$this->quadratura_report ?? []`
  - `reconciliation_lines`: `$this->reconciliation_lines ?? []`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `suissetax_reference`: `$this->suissetax_reference`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->finalizeHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-vat/returns/{id}/flow`

- **Route Name**: `swiss-vat.returns.flow`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatReturnController@flow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($flow->status($this->tenantId(), $id))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-vat/returns/{id}/reconciliation`

- **Route Name**: `swiss-vat.returns.reconciliation`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatReturnController@reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($report)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliationHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/returns/{id}/validate`

- **Route Name**: `swiss-vat.returns.validate`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatReturnController@validateXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\EmptySwissVatActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result->toArray())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->validateXml()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-vat/sss-sectors`

- **Route Name**: `swiss-vat.sss-sectors.index`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatTaxCodeController@sssSectors`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($sectors)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogService->saldosteuersatzSectors()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-vat/tax-codes`

- **Route Name**: `swiss-vat.tax-codes.index`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatTaxCodeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatTaxCodeResource`
  - `id`: `(string) $this->id`
  - `is_global`: `$this->tenant_id === null`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `rate_type`: `$this->rate_type`
  - `exemption_type`: `$this->exemption_type`
  - `rate_percent`: `(string) $this->rate_percent`
  - `afc_box`: `$this->afc_box`
  - `is_bezugsteuer`: `(bool) $this->is_bezugsteuer`
  - `is_input_tax_deductible`: `(bool) $this->is_input_tax_deductible`
  - `sss_sector_code`: `$this->sss_sector_code`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configService->listTaxCodes()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-vat/tax-codes`

- **Route Name**: `swiss-vat.tax-codes.store`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatTaxCodeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\StoreSwissVatTaxCodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40']`
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:500']`
    - `rate_type`: `['required', 'string', Rule::in(['standard', 'reduced', 'accommodation', 'zero_exempt', 'saldosteuersatz', 'bezugsteuer'])]`
    - `exemption_type`: `['nullable', 'string', Rule::in(['none', 'exempt_with_deduction', 'exempt_without_deduction', 'out_of_scope'])]`
    - `rate_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `afc_box`: `['required', 'string', 'max:10']`
    - `is_bezugsteuer`: `['nullable', 'boolean']`
    - `is_input_tax_deductible`: `['nullable', 'boolean']`
    - `sss_sector_code`: `['nullable', 'string', 'max:30']`
    - `effective_from`: `['required', 'date']`
    - `effective_to`: `['nullable', 'date', 'after_or_equal:effective_from']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatTaxCodeResource`
  - `id`: `(string) $this->id`
  - `is_global`: `$this->tenant_id === null`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `rate_type`: `$this->rate_type`
  - `exemption_type`: `$this->exemption_type`
  - `rate_percent`: `(string) $this->rate_percent`
  - `afc_box`: `$this->afc_box`
  - `is_bezugsteuer`: `(bool) $this->is_bezugsteuer`
  - `is_input_tax_deductible`: `(bool) $this->is_input_tax_deductible`
  - `sss_sector_code`: `$this->sss_sector_code`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configService->createTaxCode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/swiss-vat/tax-codes/{id}`

- **Route Name**: `swiss-vat.tax-codes.update`
- **Action**: `Modules\SwissVat\Http\Controllers\SwissVatTaxCodeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_vat`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissVat\Http\Requests\UpdateSwissVatTaxCodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:500']`
    - `rate_type`: `['sometimes', 'string', Rule::in(['standard', 'reduced', 'accommodation', 'zero_exempt', 'saldosteuersatz', 'bezugsteuer'])]`
    - `exemption_type`: `['sometimes', 'string', Rule::in(['none', 'exempt_with_deduction', 'exempt_without_deduction', 'out_of_scope'])]`
    - `rate_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `afc_box`: `['sometimes', 'string', 'max:10']`
    - `is_bezugsteuer`: `['sometimes', 'boolean']`
    - `is_input_tax_deductible`: `['sometimes', 'boolean']`
    - `sss_sector_code`: `['nullable', 'string', 'max:30']`
    - `effective_from`: `['sometimes', 'date']`
    - `effective_to`: `['nullable', 'date']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissVat\Http\Resources\SwissVatTaxCodeResource`
  - `id`: `(string) $this->id`
  - `is_global`: `$this->tenant_id === null`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `rate_type`: `$this->rate_type`
  - `exemption_type`: `$this->exemption_type`
  - `rate_percent`: `(string) $this->rate_percent`
  - `afc_box`: `$this->afc_box`
  - `is_bezugsteuer`: `(bool) $this->is_bezugsteuer`
  - `is_input_tax_deductible`: `(bool) $this->is_input_tax_deductible`
  - `sss_sector_code`: `$this->sss_sector_code`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configService->updateTaxCode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

