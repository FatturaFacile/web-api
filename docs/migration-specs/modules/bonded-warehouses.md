# Modulo: BONDED WAREHOUSES

Totale endpoint: **25**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/bonded-warehouses/aeo/audits` | `bonded-warehouses.aeo.audits` | `Modules\BondedWarehouses\Http\Controllers\AeoController@audits` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/aeo/dashboard` | `bonded-warehouses.aeo.dashboard` | `Modules\BondedWarehouses\Http\Controllers\AeoController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `POST` | `/api/v1/bonded-warehouses/aeo/reconciliation` | `bonded-warehouses.aeo.reconciliation` | `Modules\BondedWarehouses\Http\Controllers\AeoController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/authorizations` | `bonded-warehouses.authorizations.index` | `Modules\BondedWarehouses\Http\Controllers\AuthorizationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `POST` | `/api/v1/bonded-warehouses/authorizations` | `bonded-warehouses.authorizations.store` | `Modules\BondedWarehouses\Http\Controllers\AuthorizationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/authorizations/{id}` | `bonded-warehouses.authorizations.show` | `Modules\BondedWarehouses\Http\Controllers\AuthorizationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `PUT` | `/api/v1/bonded-warehouses/authorizations/{id}` | `bonded-warehouses.authorizations.update` | `Modules\BondedWarehouses\Http\Controllers\AuthorizationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `DELETE` | `/api/v1/bonded-warehouses/authorizations/{id}` | `bonded-warehouses.authorizations.destroy` | `Modules\BondedWarehouses\Http\Controllers\AuthorizationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/cgu/ledger` | `bonded-warehouses.cgu.ledger` | `Modules\BondedWarehouses\Http\Controllers\CguController@ledger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/cgu/plafond` | `bonded-warehouses.cgu.plafond` | `Modules\BondedWarehouses\Http\Controllers\CguController@plafond` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/dashboard` | `bonded-warehouses.dashboard` | `Modules\BondedWarehouses\Http\Controllers\OverviewController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/exports/{dataset}.{format}` | `bonded-warehouses.exports` | `Modules\BondedWarehouses\Http\Controllers\ExportController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/mrn-lots` | `bonded-warehouses.mrn-lots.index` | `Modules\BondedWarehouses\Http\Controllers\MrnLotController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `POST` | `/api/v1/bonded-warehouses/mrn-lots` | `bonded-warehouses.mrn-lots.store` | `Modules\BondedWarehouses\Http\Controllers\MrnLotController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `POST` | `/api/v1/bonded-warehouses/mrn-lots/discharge` | `bonded-warehouses.mrn-lots.discharge` | `Modules\BondedWarehouses\Http\Controllers\MrnLotController@discharge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `POST` | `/api/v1/bonded-warehouses/mrn-lots/discharge/simulate` | `bonded-warehouses.mrn-lots.discharge.simulate` | `Modules\BondedWarehouses\Http\Controllers\MrnLotController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/mrn-lots/{id}` | `bonded-warehouses.mrn-lots.show` | `Modules\BondedWarehouses\Http\Controllers\MrnLotController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/mrn-proposals` | `bonded-warehouses.mrn-proposals.index` | `Modules\BondedWarehouses\Http\Controllers\MrnLotProposalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `POST` | `/api/v1/bonded-warehouses/mrn-proposals/{id}/confirm` | `bonded-warehouses.mrn-proposals.confirm` | `Modules\BondedWarehouses\Http\Controllers\MrnLotProposalController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `POST` | `/api/v1/bonded-warehouses/mrn-proposals/{id}/reject` | `bonded-warehouses.mrn-proposals.reject` | `Modules\BondedWarehouses\Http\Controllers\MrnLotProposalController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/reference` | `bonded-warehouses.reference` | `Modules\BondedWarehouses\Http\Controllers\OverviewController@reference` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `GET|HEAD` | `/api/v1/bonded-warehouses/vat-register` | `bonded-warehouses.vat-register.index` | `Modules\BondedWarehouses\Http\Controllers\VatDepotController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `POST` | `/api/v1/bonded-warehouses/vat-register/extraction` | `bonded-warehouses.vat-register.extraction` | `Modules\BondedWarehouses\Http\Controllers\VatDepotController@extract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `POST` | `/api/v1/bonded-warehouses/vat-register/extraction/preview` | `bonded-warehouses.vat-register.extraction.preview` | `Modules\BondedWarehouses\Http\Controllers\VatDepotController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |
| `POST` | `/api/v1/bonded-warehouses/vat-register/inbound` | `bonded-warehouses.vat-register.inbound` | `Modules\BondedWarehouses\Http\Controllers\VatDepotController@inbound` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/bonded-warehouses/aeo/audits`

- **Route Name**: `bonded-warehouses.aeo.audits`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\AeoController@audits`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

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

### `GET|HEAD /api/v1/bonded-warehouses/aeo/dashboard`

- **Route Name**: `bonded-warehouses.aeo.dashboard`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\AeoController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->aeoDashboard(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bonded-warehouses/aeo/reconciliation`

- **Route Name**: `bonded-warehouses.aeo.reconciliation`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\AeoController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\RunReconciliationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `authorization_id`: `['required', 'uuid', Rule::exists('customs_warehouse_authorizations', 'id')->where('tenant_id', $tenantId)]`
    - `audit_date`: `['sometimes', 'date']`
    - `partner_checks`: `['sometimes', 'array', 'max:50']`
    - `partner_checks.*.partner_or_carrier_name`: `['required', 'string', 'max:190']`
    - `partner_checks.*.partner_aeo_status`: `['required', Rule::enum(AeoStatus::class)]`
    - `partner_checks.*.security_seal_verified`: `['required', 'boolean']`
    - `partner_checks.*.findings`: `['nullable', 'string', 'max:2000']`
    - `partner_checks.*.corrective_action`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BondedWarehouses\Http\Resources\AeoAuditResource`
  - `id`: `$this->id`
  - `authorization_id`: `$this->authorization_id`
  - `audit_type`: `$this->audit_type->value`
  - `audit_date`: `$this->audit_date->format('Y-m-d')`
  - `mrn_lot_id`: `$this->mrn_lot_id`
  - `product_id`: `$this->product_id`
  - `wms_physical_quantity`: `$this->wms_physical_quantity`
  - `customs_ledger_quantity`: `$this->customs_ledger_quantity`
  - `discrepancy_quantity`: `$this->discrepancy_quantity`
  - `discrepancy_status`: `$this->discrepancy_status->value`
  - `partner_or_carrier_name`: `$this->partner_or_carrier_name`
  - `partner_aeo_status`: `$this->partner_aeo_status?->value`
  - `security_seal_verified`: `$this->security_seal_verified`
  - `findings`: `$this->findings`
  - `corrective_action`: `$this->corrective_action`
  - `auditor_user_id`: `$this->auditor_user_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bonded-warehouses/authorizations`

- **Route Name**: `bonded-warehouses.authorizations.index`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\AuthorizationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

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

### `POST /api/v1/bonded-warehouses/authorizations`

- **Route Name**: `bonded-warehouses.authorizations.store`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\AuthorizationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\SaveAuthorizationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `authorization_code`: `['required', 'string', 'max:60', Rule::unique('customs_warehouse_authorizations', 'authorization_code')->where('tenant_id', $tenantId)->ignore($id)->whereNull('deleted_at')]`
    - `customs_office_code`: `['required', 'string', 'max:30']`
    - `regime_type`: `['required', Rule::enum(RegimeType::class)]`
    - `warehouse_subtype`: `['required', Rule::enum(WarehouseSubtype::class)]`
    - `cgu_guarantee_reference`: `['nullable', 'string', 'max:80']`
    - `cgu_max_ceiling_amount`: `['required', 'numeric', 'min:0', 'max:9999999999999.99']`
    - `currency`: `['required', Rule::in(['EUR', 'CHF'])]`
    - `aeo_certificate_number`: `['nullable', 'string', 'max:60', 'required_unless:aeo_status,None']`
    - `aeo_status`: `['required', Rule::enum(AeoStatus::class)]`
    - `aeo_next_audit_date`: `['nullable', 'date']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BondedWarehouses\Http\Resources\AuthorizationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `authorization_code`: `$this->authorization_code`
  - `customs_office_code`: `$this->customs_office_code`
  - `regime_type`: `$this->regime_type->value`
  - `warehouse_subtype`: `$this->warehouse_subtype->value`
  - `cgu_guarantee_reference`: `$this->cgu_guarantee_reference`
  - `cgu_max_ceiling_amount`: `$this->cgu_max_ceiling_amount`
  - `cgu_utilized_amount`: `$this->cgu_utilized_amount`
  - `cgu_available_amount`: `$this->availablePlafond()`
  - `cgu_utilization_percent`: `$this->utilizationPercent()`
  - `currency`: `$this->currency`
  - `aeo_certificate_number`: `$this->aeo_certificate_number`
  - `aeo_status`: `$this->aeo_status->value`
  - `aeo_next_audit_date`: `$this->aeo_next_audit_date?->format('Y-m-d')`
  - `valid_from`: `$this->valid_from->format('Y-m-d')`
  - `valid_to`: `$this->valid_to?->format('Y-m-d')`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bonded-warehouses/authorizations/{id}`

- **Route Name**: `bonded-warehouses.authorizations.show`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\AuthorizationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BondedWarehouses\Http\Resources\AuthorizationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `authorization_code`: `$this->authorization_code`
  - `customs_office_code`: `$this->customs_office_code`
  - `regime_type`: `$this->regime_type->value`
  - `warehouse_subtype`: `$this->warehouse_subtype->value`
  - `cgu_guarantee_reference`: `$this->cgu_guarantee_reference`
  - `cgu_max_ceiling_amount`: `$this->cgu_max_ceiling_amount`
  - `cgu_utilized_amount`: `$this->cgu_utilized_amount`
  - `cgu_available_amount`: `$this->availablePlafond()`
  - `cgu_utilization_percent`: `$this->utilizationPercent()`
  - `currency`: `$this->currency`
  - `aeo_certificate_number`: `$this->aeo_certificate_number`
  - `aeo_status`: `$this->aeo_status->value`
  - `aeo_next_audit_date`: `$this->aeo_next_audit_date?->format('Y-m-d')`
  - `valid_from`: `$this->valid_from->format('Y-m-d')`
  - `valid_to`: `$this->valid_to?->format('Y-m-d')`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/bonded-warehouses/authorizations/{id}`

- **Route Name**: `bonded-warehouses.authorizations.update`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\AuthorizationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\SaveAuthorizationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `authorization_code`: `['required', 'string', 'max:60', Rule::unique('customs_warehouse_authorizations', 'authorization_code')->where('tenant_id', $tenantId)->ignore($id)->whereNull('deleted_at')]`
    - `customs_office_code`: `['required', 'string', 'max:30']`
    - `regime_type`: `['required', Rule::enum(RegimeType::class)]`
    - `warehouse_subtype`: `['required', Rule::enum(WarehouseSubtype::class)]`
    - `cgu_guarantee_reference`: `['nullable', 'string', 'max:80']`
    - `cgu_max_ceiling_amount`: `['required', 'numeric', 'min:0', 'max:9999999999999.99']`
    - `currency`: `['required', Rule::in(['EUR', 'CHF'])]`
    - `aeo_certificate_number`: `['nullable', 'string', 'max:60', 'required_unless:aeo_status,None']`
    - `aeo_status`: `['required', Rule::enum(AeoStatus::class)]`
    - `aeo_next_audit_date`: `['nullable', 'date']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BondedWarehouses\Http\Resources\AuthorizationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `authorization_code`: `$this->authorization_code`
  - `customs_office_code`: `$this->customs_office_code`
  - `regime_type`: `$this->regime_type->value`
  - `warehouse_subtype`: `$this->warehouse_subtype->value`
  - `cgu_guarantee_reference`: `$this->cgu_guarantee_reference`
  - `cgu_max_ceiling_amount`: `$this->cgu_max_ceiling_amount`
  - `cgu_utilized_amount`: `$this->cgu_utilized_amount`
  - `cgu_available_amount`: `$this->availablePlafond()`
  - `cgu_utilization_percent`: `$this->utilizationPercent()`
  - `currency`: `$this->currency`
  - `aeo_certificate_number`: `$this->aeo_certificate_number`
  - `aeo_status`: `$this->aeo_status->value`
  - `aeo_next_audit_date`: `$this->aeo_next_audit_date?->format('Y-m-d')`
  - `valid_from`: `$this->valid_from->format('Y-m-d')`
  - `valid_to`: `$this->valid_to?->format('Y-m-d')`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ((float) $request->validated('cgu_max_ceiling_amount') + 0.004 < (float) $authorization->cgu_utilized_amount)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/bonded-warehouses/authorizations/{id}`

- **Route Name**: `bonded-warehouses.authorizations.destroy`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\AuthorizationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `successResponse(null, $this->message('authorization_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($authorization->lots()->exists() || (float) $authorization->cgu_utilized_amount > 0.0)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bonded-warehouses/cgu/ledger`

- **Route Name**: `bonded-warehouses.cgu.ledger`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\CguController@ledger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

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

### `GET|HEAD /api/v1/bonded-warehouses/cgu/plafond`

- **Route Name**: `bonded-warehouses.cgu.plafond`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\CguController@plafond`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->plafond(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bonded-warehouses/dashboard`

- **Route Name**: `bonded-warehouses.dashboard`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\OverviewController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->overview(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bonded-warehouses/exports/{dataset}.{format}`

- **Route Name**: `bonded-warehouses.exports`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\ExportController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: `dataset`, `format`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($format === 'pdf')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bonded-warehouses/mrn-lots`

- **Route Name**: `bonded-warehouses.mrn-lots.index`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\MrnLotController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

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

### `POST /api/v1/bonded-warehouses/mrn-lots`

- **Route Name**: `bonded-warehouses.mrn-lots.store`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\MrnLotController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\RegisterInboundMrnRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('mrn_number'))) {
    $this->merge(['mrn_number' => CustomsCodes::normalizeMrn($this->input('mrn_number'))]);
}`
  - **Regole**:
    - `authorization_id`: `['required', 'uuid', Rule::exists('customs_warehouse_authorizations', 'id')->where('tenant_id', $tenantId)]`
    - `mrn_number`: `['required', 'string', 'size:18', 'regex:/^\d{2}[A-Z]{2}[A-Z0-9]{14}$/']`
    - `mrn_item_number`: `['sometimes', 'integer', 'min:1', 'max:999']`
    - `declaration_type`: `['required', Rule::enum(DeclarationType::class)]`
    - `entry_date`: `['required', 'date']`
    - `product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `wms_lot_id`: `['nullable', 'uuid', Rule::exists('stock_lots', 'id')->where('tenant_id', $tenantId)]`
    - `taric_hs_code`: `['required', 'string', 'regex:/^\d{8}(\d{2})?$/']`
    - `country_of_origin`: `['required', 'string', 'size:2', 'alpha']`
    - `preferential_origin`: `['sometimes', 'boolean']`
    - `preferential_agreement_code`: `['nullable', 'string', 'max:30', 'required_if:preferential_origin,true']`
    - `initial_quantity`: `['required', 'numeric', 'gt:0', 'max:999999999999.9999']`
    - `unit_of_measure`: `['sometimes', 'string', 'max:10']`
    - `initial_net_weight_kg`: `['required', 'numeric', 'min:0']`
    - `initial_gross_weight_kg`: `['nullable', 'numeric', 'min:0', 'gte:initial_net_weight_kg']`
    - `customs_statistical_value`: `['required', 'numeric', 'min:0']`
    - `duty_rate_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `vat_rate_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `suspended_duty_amount`: `['nullable', 'numeric', 'min:0']`
    - `suspended_vat_amount`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BondedWarehouses\Http\Resources\MrnLotResource`
  - `id`: `$this->id`
  - `authorization_id`: `$this->authorization_id`
  - `authorization_code`: `$this->whenLoaded('authorization', fn(): string => $this->authorization->authorization_code)`
  - `regime_type`: `$this->whenLoaded('authorization', fn(): string => $this->authorization->regime_type->value)`
  - `currency`: `$this->whenLoaded('authorization', fn(): string => $this->authorization->currency)`
  - `mrn_number`: `$this->mrn_number`
  - `mrn_item_number`: `$this->mrn_item_number`
  - `declaration_type`: `$this->declaration_type->value`
  - `entry_date`: `$this->entry_date->format('Y-m-d')`
  - `product_id`: `$this->product_id`
  - `wms_lot_id`: `$this->wms_lot_id`
  - `taric_hs_code`: `$this->taric_hs_code`
  - `country_of_origin`: `$this->country_of_origin`
  - `preferential_origin`: `$this->preferential_origin`
  - `preferential_agreement_code`: `$this->preferential_agreement_code`
  - `initial_quantity`: `$this->initial_quantity`
  - `remaining_quantity`: `$this->remaining_quantity`
  - `unit_of_measure`: `$this->unit_of_measure`
  - `initial_net_weight_kg`: `$this->initial_net_weight_kg`
  - `remaining_net_weight_kg`: `$this->remaining_net_weight_kg`
  - `initial_gross_weight_kg`: `$this->initial_gross_weight_kg`
  - `remaining_gross_weight_kg`: `$this->remaining_gross_weight_kg`
  - `customs_statistical_value`: `$this->customs_statistical_value`
  - `duty_rate_percent`: `$this->duty_rate_percent`
  - `vat_rate_percent`: `$this->vat_rate_percent`
  - `suspended_duty_amount`: `$this->suspended_duty_amount`
  - `suspended_vat_amount`: `$this->suspended_vat_amount`
  - `cgu_engaged_amount`: `$this->cgu_engaged_amount`
  - `customs_status`: `$this->customs_status->value`
  - `discharges`: `DischargeMovementResource::collection($this->whenLoaded('discharges'))`
  - **Nested Resource `Modules\BondedWarehouses\Http\Resources\DischargeMovementResource`**:
    - `id`: `$this->id`
    - `authorization_id`: `$this->authorization_id`
    - `mrn_lot_id`: `$this->mrn_lot_id`
    - `discharge_type`: `$this->discharge_type->value`
    - `discharge_mrn_number`: `$this->discharge_mrn_number`
    - `discharge_date`: `$this->discharge_date->format('Y-m-d')`
    - `allocation_method`: `$this->allocation_method->value`
    - `discharged_quantity`: `$this->discharged_quantity`
    - `discharged_net_weight_kg`: `$this->discharged_net_weight_kg`
    - `released_customs_value`: `$this->released_customs_value`
    - `paid_duty_amount`: `$this->paid_duty_amount`
    - `paid_vat_amount`: `$this->paid_vat_amount`
    - `extinguished_duty_amount`: `$this->extinguished_duty_amount`
    - `extinguished_vat_amount`: `$this->extinguished_vat_amount`
    - `cgu_released_amount`: `$this->cgu_released_amount`
    - `usual_handling_code`: `$this->usual_handling_code`
    - `usual_handling_notes`: `$this->usual_handling_notes`
    - `customs_prospectus_document_id`: `$this->customs_prospectus_document_id`
    - `created_by`: `$this->created_by`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'authorization:id,authorization_code,regime_type,currency'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/bonded-warehouses/mrn-lots/discharge`

- **Route Name**: `bonded-warehouses.mrn-lots.discharge`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\MrnLotController@discharge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\DischargeRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('discharge_mrn_number'))) {
    $this->merge(['discharge_mrn_number' => CustomsCodes::normalizeMrn($this->input('discharge_mrn_number'))]);
}`
  - **Regole**:
    - `authorization_id`: `['required', 'uuid', Rule::exists('customs_warehouse_authorizations', 'id')->where('tenant_id', $tenantId)]`
    - `discharge_type`: `['required', Rule::enum(DischargeType::class)]`
    - `allocation_method`: `['required', Rule::enum(AllocationMethod::class)]`
    - `discharge_date`: `['required', 'date']`
    - `product_id`: `[$fifo, 'nullable', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `quantity`: `[$fifo, 'nullable', 'numeric', 'gt:0']`
    - `allocations`: `[$specific, 'nullable', 'array', 'min:1']`
    - `allocations.*.mrn_lot_id`: `['required_with:allocations', 'uuid', Rule::exists('customs_bonded_mrn_lots', 'id')->where('tenant_id', $tenantId)]`
    - `allocations.*.quantity`: `['required_with:allocations', 'numeric', 'gt:0']`
    - `allocations.*.net_weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `discharge_mrn_number`: `[$simulating ? 'nullable' : 'required_unless:discharge_type,' . DischargeType::UsualHandlingAnnex7103->value, 'nullable', 'string', 'size:18', 'regex:/^\d{2}[A-Z]{2}[A-Z0-9]{14}$/']`
    - `usual_handling_code`: `['required_if:discharge_type,' . DischargeType::UsualHandlingAnnex7103->value, 'nullable', Rule::in(UsualHandlingOperation::values())]`
    - `usual_handling_notes`: `['nullable', 'string', 'max:2000']`
    - `customs_prospectus_document_id`: `['nullable', 'uuid', Rule::exists('customs_goods_declarations', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($handler->handle(ExecuteBondedStockDischargeCommand::fromArray($request->validated(), $this->userId())), $this->message('discharge_executed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/bonded-warehouses/mrn-lots/discharge/simulate`

- **Route Name**: `bonded-warehouses.mrn-lots.discharge.simulate`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\MrnLotController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\DischargeRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('discharge_mrn_number'))) {
    $this->merge(['discharge_mrn_number' => CustomsCodes::normalizeMrn($this->input('discharge_mrn_number'))]);
}`
  - **Regole**:
    - `authorization_id`: `['required', 'uuid', Rule::exists('customs_warehouse_authorizations', 'id')->where('tenant_id', $tenantId)]`
    - `discharge_type`: `['required', Rule::enum(DischargeType::class)]`
    - `allocation_method`: `['required', Rule::enum(AllocationMethod::class)]`
    - `discharge_date`: `['required', 'date']`
    - `product_id`: `[$fifo, 'nullable', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `quantity`: `[$fifo, 'nullable', 'numeric', 'gt:0']`
    - `allocations`: `[$specific, 'nullable', 'array', 'min:1']`
    - `allocations.*.mrn_lot_id`: `['required_with:allocations', 'uuid', Rule::exists('customs_bonded_mrn_lots', 'id')->where('tenant_id', $tenantId)]`
    - `allocations.*.quantity`: `['required_with:allocations', 'numeric', 'gt:0']`
    - `allocations.*.net_weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `discharge_mrn_number`: `[$simulating ? 'nullable' : 'required_unless:discharge_type,' . DischargeType::UsualHandlingAnnex7103->value, 'nullable', 'string', 'size:18', 'regex:/^\d{2}[A-Z]{2}[A-Z0-9]{14}$/']`
    - `usual_handling_code`: `['required_if:discharge_type,' . DischargeType::UsualHandlingAnnex7103->value, 'nullable', Rule::in(UsualHandlingOperation::values())]`
    - `usual_handling_notes`: `['nullable', 'string', 'max:2000']`
    - `customs_prospectus_document_id`: `['nullable', 'uuid', Rule::exists('customs_goods_declarations', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(ExecuteBondedStockDischargeCommand::fromArray($request->validated(), $this->userId(), true)), $this->message('discharge_simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bonded-warehouses/mrn-lots/{id}`

- **Route Name**: `bonded-warehouses.mrn-lots.show`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\MrnLotController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BondedWarehouses\Http\Resources\MrnLotResource`
  - `id`: `$this->id`
  - `authorization_id`: `$this->authorization_id`
  - `authorization_code`: `$this->whenLoaded('authorization', fn(): string => $this->authorization->authorization_code)`
  - `regime_type`: `$this->whenLoaded('authorization', fn(): string => $this->authorization->regime_type->value)`
  - `currency`: `$this->whenLoaded('authorization', fn(): string => $this->authorization->currency)`
  - `mrn_number`: `$this->mrn_number`
  - `mrn_item_number`: `$this->mrn_item_number`
  - `declaration_type`: `$this->declaration_type->value`
  - `entry_date`: `$this->entry_date->format('Y-m-d')`
  - `product_id`: `$this->product_id`
  - `wms_lot_id`: `$this->wms_lot_id`
  - `taric_hs_code`: `$this->taric_hs_code`
  - `country_of_origin`: `$this->country_of_origin`
  - `preferential_origin`: `$this->preferential_origin`
  - `preferential_agreement_code`: `$this->preferential_agreement_code`
  - `initial_quantity`: `$this->initial_quantity`
  - `remaining_quantity`: `$this->remaining_quantity`
  - `unit_of_measure`: `$this->unit_of_measure`
  - `initial_net_weight_kg`: `$this->initial_net_weight_kg`
  - `remaining_net_weight_kg`: `$this->remaining_net_weight_kg`
  - `initial_gross_weight_kg`: `$this->initial_gross_weight_kg`
  - `remaining_gross_weight_kg`: `$this->remaining_gross_weight_kg`
  - `customs_statistical_value`: `$this->customs_statistical_value`
  - `duty_rate_percent`: `$this->duty_rate_percent`
  - `vat_rate_percent`: `$this->vat_rate_percent`
  - `suspended_duty_amount`: `$this->suspended_duty_amount`
  - `suspended_vat_amount`: `$this->suspended_vat_amount`
  - `cgu_engaged_amount`: `$this->cgu_engaged_amount`
  - `customs_status`: `$this->customs_status->value`
  - `discharges`: `DischargeMovementResource::collection($this->whenLoaded('discharges'))`
  - **Nested Resource `Modules\BondedWarehouses\Http\Resources\DischargeMovementResource`**:
    - `id`: `$this->id`
    - `authorization_id`: `$this->authorization_id`
    - `mrn_lot_id`: `$this->mrn_lot_id`
    - `discharge_type`: `$this->discharge_type->value`
    - `discharge_mrn_number`: `$this->discharge_mrn_number`
    - `discharge_date`: `$this->discharge_date->format('Y-m-d')`
    - `allocation_method`: `$this->allocation_method->value`
    - `discharged_quantity`: `$this->discharged_quantity`
    - `discharged_net_weight_kg`: `$this->discharged_net_weight_kg`
    - `released_customs_value`: `$this->released_customs_value`
    - `paid_duty_amount`: `$this->paid_duty_amount`
    - `paid_vat_amount`: `$this->paid_vat_amount`
    - `extinguished_duty_amount`: `$this->extinguished_duty_amount`
    - `extinguished_vat_amount`: `$this->extinguished_vat_amount`
    - `cgu_released_amount`: `$this->cgu_released_amount`
    - `usual_handling_code`: `$this->usual_handling_code`
    - `usual_handling_notes`: `$this->usual_handling_notes`
    - `customs_prospectus_document_id`: `$this->customs_prospectus_document_id`
    - `created_by`: `$this->created_by`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bonded-warehouses/mrn-proposals`

- **Route Name**: `bonded-warehouses.mrn-proposals.index`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\MrnLotProposalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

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
  - Branch: `if (is_string(request()->query('status')) && request()->query('status') !== '')`
  - Branch: `if (is_string(request()->query('mrn')) && request()->query('mrn') !== '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bonded-warehouses/mrn-proposals/{id}/confirm`

- **Route Name**: `bonded-warehouses.mrn-proposals.confirm`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\MrnLotProposalController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\ConfirmMrnLotProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `authorization_id`: `['required', 'uuid', Rule::exists('customs_warehouse_authorizations', 'id')->where('tenant_id', $tenantId)]`
    - `vat_rate_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `duty_rate_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `product_id`: `['sometimes', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `quantity`: `['sometimes', 'numeric', 'gt:0', 'max:999999999999.9999']`
    - `unit_of_measure`: `['sometimes', 'string', 'max:10']`
    - `country_of_origin`: `['sometimes', 'string', 'size:2', 'alpha']`
    - `wms_lot_id`: `['nullable', 'uuid', Rule::exists('stock_lots', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse(['mrn_lot_id' => (string) $lot->id, 'mrn_number' => $lot->mrn_number, 'mrn_item_number' => $lot->mrn_item_number], $this->message('mrn_registered'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/bonded-warehouses/mrn-proposals/{id}/reject`

- **Route Name**: `bonded-warehouses.mrn-proposals.reject`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\MrnLotProposalController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\RejectMrnLotProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BondedWarehouses\Http\Resources\MrnLotProposalResource`
  - `id`: `(string) $this->id`
  - `customs_declaration_id`: `$this->customs_declaration_id`
  - `customs_declaration_item_id`: `$this->customs_declaration_item_id`
  - `trigger`: `$this->trigger`
  - `mrn_number`: `$this->mrn`
  - `mrn_item_number`: `$this->mrn_item_number`
  - `product_id`: `$this->product_id`
  - `taric_hs_code`: `$this->taric_hs_code`
  - `country_of_origin`: `$this->country_of_origin`
  - `suggested_quantity`: `$this->suggested_quantity`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `customs_statistical_value`: `$this->customs_statistical_value`
  - `duty_rate_percent`: `$this->duty_rate_percent`
  - `entry_date`: `$this->entry_date->toDateString()`
  - `suggested_authorization_id`: `$this->suggested_authorization_id`
  - `status`: `$this->status`
  - `bonded_mrn_lot_id`: `$this->bonded_mrn_lot_id`
  - `failure_reason`: `$this->failure_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bonded-warehouses/reference`

- **Route Name**: `bonded-warehouses.reference`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\OverviewController@reference`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['regime_types' => RegimeType::values(), 'warehouse_subtypes' => WarehouseSubtype::values(), 'aeo_statuses' => AeoStatus::values(), 'declaration_types' => DeclarationType::values(), 'customs_statuses' => CustomsStatus::values(), 'discharge_types' => DischargeType::values(), 'allocation_methods' => AllocationMethod::values(), 'usual_handling_operations' => UsualHandlingOperation::values(), 'cgu_reference_types' => CguReferenceType::values(), 'cgu_directions' => CguDirection::values(), 'vat_movement_types' => VatDepotMovementType::values(), 'sdi_document_types' => SdiDocumentType::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bonded-warehouses/vat-register`

- **Route Name**: `bonded-warehouses.vat-register.index`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\VatDepotController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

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

### `POST /api/v1/bonded-warehouses/vat-register/extraction`

- **Route Name**: `bonded-warehouses.vat-register.extraction`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\VatDepotController@extract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\VatDepotExtractionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `authorization_id`: `['required', 'uuid', Rule::exists('customs_warehouse_authorizations', 'id')->where('tenant_id', $tenantId)]`
    - `movement_type`: `['required', Rule::in([VatDepotMovementType::ExtractionTD22->value, $td23, VatDepotMovementType::ExtractionLetterOfIntent->value])]`
    - `movement_date`: `['required', 'date']`
    - `product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `lot_reference`: `['nullable', 'string', 'max:100']`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `base_goods_value`: `['required', 'numeric', 'min:0']`
    - `storage_and_processing_services_value`: `['sometimes', 'numeric', 'min:0']`
    - `vat_rate_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `f24_payment_reference`: `['required_if:movement_type,' . $td23, 'prohibited_unless:movement_type,' . $td23, 'nullable', 'string', 'max:60']`
    - `f24_payment_date`: `['required_if:movement_type,' . $td23, 'prohibited_unless:movement_type,' . $td23, 'nullable', 'date']`
    - `declaration_of_intent_id`: `['nullable', 'uuid']`
    - `self_contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BondedWarehouses\Http\Resources\VatRegisterResource`
  - `id`: `$this->id`
  - `authorization_id`: `$this->authorization_id`
  - `register_progressive_number`: `$this->register_progressive_number`
  - `movement_type`: `$this->movement_type->value`
  - `movement_date`: `$this->movement_date->format('Y-m-d')`
  - `product_id`: `$this->product_id`
  - `lot_reference`: `$this->lot_reference`
  - `quantity`: `$this->quantity`
  - `base_goods_value`: `$this->base_goods_value`
  - `storage_and_processing_services_value`: `$this->storage_and_processing_services_value`
  - `total_taxable_extraction_base`: `$this->total_taxable_extraction_base`
  - `vat_rate_percent`: `$this->vat_rate_percent`
  - `vat_amount`: `$this->vat_amount`
  - `self_invoice_id`: `$this->self_invoice_id`
  - `sdi_document_type`: `$this->sdi_document_type->value`
  - `f24_payment_reference`: `$this->f24_payment_reference`
  - `f24_payment_date`: `$this->f24_payment_date?->format('Y-m-d')`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/bonded-warehouses/vat-register/extraction/preview`

- **Route Name**: `bonded-warehouses.vat-register.extraction.preview`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\VatDepotController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\VatDepotExtractionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `authorization_id`: `['required', 'uuid', Rule::exists('customs_warehouse_authorizations', 'id')->where('tenant_id', $tenantId)]`
    - `movement_type`: `['required', Rule::in([VatDepotMovementType::ExtractionTD22->value, $td23, VatDepotMovementType::ExtractionLetterOfIntent->value])]`
    - `movement_date`: `['required', 'date']`
    - `product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `lot_reference`: `['nullable', 'string', 'max:100']`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `base_goods_value`: `['required', 'numeric', 'min:0']`
    - `storage_and_processing_services_value`: `['sometimes', 'numeric', 'min:0']`
    - `vat_rate_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `f24_payment_reference`: `['required_if:movement_type,' . $td23, 'prohibited_unless:movement_type,' . $td23, 'nullable', 'string', 'max:60']`
    - `f24_payment_date`: `['required_if:movement_type,' . $td23, 'prohibited_unless:movement_type,' . $td23, 'nullable', 'date']`
    - `declaration_of_intent_id`: `['nullable', 'uuid']`
    - `self_contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->preview(ExecuteVatDepotExtractionAndEmitSelfInvoiceCommand::fromArray($request->validated(), $this->userId())), $this->message('extraction_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bonded-warehouses/vat-register/inbound`

- **Route Name**: `bonded-warehouses.vat-register.inbound`
- **Action**: `Modules\BondedWarehouses\Http\Controllers\VatDepotController@inbound`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bonded_warehouses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BondedWarehouses\Http\Requests\RegisterVatDepotInboundRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `authorization_id`: `['required', 'uuid', Rule::exists('customs_warehouse_authorizations', 'id')->where('tenant_id', $tenantId)]`
    - `movement_type`: `['required', Rule::in([VatDepotMovementType::InboundFreeCirculation->value, VatDepotMovementType::InboundIntraEU->value, VatDepotMovementType::InternalTransferNoVAT->value])]`
    - `movement_date`: `['required', 'date']`
    - `product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `lot_reference`: `['nullable', 'string', 'max:100']`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `base_goods_value`: `['required', 'numeric', 'min:0']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BondedWarehouses\Http\Resources\VatRegisterResource`
  - `id`: `$this->id`
  - `authorization_id`: `$this->authorization_id`
  - `register_progressive_number`: `$this->register_progressive_number`
  - `movement_type`: `$this->movement_type->value`
  - `movement_date`: `$this->movement_date->format('Y-m-d')`
  - `product_id`: `$this->product_id`
  - `lot_reference`: `$this->lot_reference`
  - `quantity`: `$this->quantity`
  - `base_goods_value`: `$this->base_goods_value`
  - `storage_and_processing_services_value`: `$this->storage_and_processing_services_value`
  - `total_taxable_extraction_base`: `$this->total_taxable_extraction_base`
  - `vat_rate_percent`: `$this->vat_rate_percent`
  - `vat_amount`: `$this->vat_amount`
  - `self_invoice_id`: `$this->self_invoice_id`
  - `sdi_document_type`: `$this->sdi_document_type->value`
  - `f24_payment_reference`: `$this->f24_payment_reference`
  - `f24_payment_date`: `$this->f24_payment_date?->format('Y-m-d')`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

