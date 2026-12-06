# Modulo: PACKAGING COMPLIANCE

Totale endpoint: **29**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/contacts/{id}/environmental-profile` | `packaging.profile.show` | `Modules\PackagingCompliance\Http\Controllers\PartnerProfileController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `PUT` | `/api/v1/contacts/{id}/environmental-profile` | `packaging.profile.update` | `Modules\PackagingCompliance\Http\Controllers\PartnerProfileController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/ddt/{id}/packaging` | `packaging.ddt.show` | `Modules\PackagingCompliance\Http\Controllers\DocumentPackagingController@deliveryNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/ddt/{id}/packaging/suggestions` | `packaging.ddt.suggestions` | `Modules\PackagingCompliance\Http\Controllers\DocumentPackagingController@suggestions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/invoices/{id}/packaging` | `packaging.invoice.show` | `Modules\PackagingCompliance\Http\Controllers\DocumentPackagingController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `POST` | `/api/v1/invoices/{id}/packaging/recalculate` | `packaging.invoice.recalculate` | `Modules\PackagingCompliance\Http\Controllers\DocumentPackagingController@recalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/packaging/container-types` | `packaging.containers.index` | `Modules\PackagingCompliance\Http\Controllers\ContainerTypeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `POST` | `/api/v1/packaging/container-types` | `packaging.containers.store` | `Modules\PackagingCompliance\Http\Controllers\ContainerTypeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `PUT` | `/api/v1/packaging/container-types/{id}` | `packaging.containers.update` | `Modules\PackagingCompliance\Http\Controllers\ContainerTypeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `DELETE` | `/api/v1/packaging/container-types/{id}` | `packaging.containers.destroy` | `Modules\PackagingCompliance\Http\Controllers\ContainerTypeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/packaging/declarations` | `packaging.declarations.index` | `Modules\PackagingCompliance\Http\Controllers\DeclarationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `POST` | `/api/v1/packaging/declarations` | `packaging.declarations.store` | `Modules\PackagingCompliance\Http\Controllers\DeclarationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `POST` | `/api/v1/packaging/declarations/preview` | `packaging.declarations.preview` | `Modules\PackagingCompliance\Http\Controllers\DeclarationController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/packaging/declarations/{id}` | `packaging.declarations.show` | `Modules\PackagingCompliance\Http\Controllers\DeclarationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/packaging/declarations/{id}/export` | `packaging.declarations.export` | `Modules\PackagingCompliance\Http\Controllers\DeclarationController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `POST` | `/api/v1/packaging/declarations/{id}/finalize` | `packaging.declarations.finalize` | `Modules\PackagingCompliance\Http\Controllers\DeclarationController@finalize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `POST` | `/api/v1/packaging/estimate` | `packaging.estimate` | `Modules\PackagingCompliance\Http\Controllers\ProductPackagingController@estimate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/packaging/options` | `packaging.options` | `Modules\PackagingCompliance\Http\Controllers\OptionsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/packaging/returnables/balances` | `packaging.returnables.balances` | `Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController@balances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/packaging/returnables/ledger` | `packaging.returnables.ledger` | `Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController@ledger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `POST` | `/api/v1/packaging/returnables/movements` | `packaging.returnables.record` | `Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController@record` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/packaging/returnables/partners/{id}/statement` | `packaging.returnables.statement` | `Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController@statement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `POST` | `/api/v1/packaging/returnables/reconcile` | `packaging.returnables.reconcile` | `Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/packaging/tariffs` | `packaging.tariffs.index` | `Modules\PackagingCompliance\Http\Controllers\TariffController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `POST` | `/api/v1/packaging/tariffs` | `packaging.tariffs.store` | `Modules\PackagingCompliance\Http\Controllers\TariffController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `PUT` | `/api/v1/packaging/tariffs/{id}` | `packaging.tariffs.update` | `Modules\PackagingCompliance\Http\Controllers\TariffController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `DELETE` | `/api/v1/packaging/tariffs/{id}` | `packaging.tariffs.destroy` | `Modules\PackagingCompliance\Http\Controllers\TariffController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `GET|HEAD` | `/api/v1/products/{id}/packaging-spec` | `packaging.spec.show` | `Modules\PackagingCompliance\Http\Controllers\ProductPackagingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |
| `PUT` | `/api/v1/products/{id}/packaging-spec` | `packaging.spec.update` | `Modules\PackagingCompliance\Http\Controllers\ProductPackagingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/contacts/{id}/environmental-profile`

- **Route Name**: `packaging.profile.show`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\PartnerProfileController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\PartnerProfileResource`
  - `contact_id`: `$this->contact_id`
  - `conai_status`: `$this->conai_status`
  - `exemption_plafond_percentage`: `(float) $this->exemption_plafond_percentage`
  - `exemption_protocol_reference`: `$this->exemption_protocol_reference`
  - `exemption_valid_until`: `$this->exemption_valid_until?->toDateString()`
  - `display_mode`: `$this->display_mode`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/contacts/{id}/environmental-profile`

- **Route Name**: `packaging.profile.update`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\PartnerProfileController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\SavePartnerProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `conai_status`: `['required', Rule::enum(ConaiStatus::class)]`
    - `exemption_plafond_percentage`: `[Rule::requiredIf(fn(): bool => $this->input('conai_status') === $exporter), 'nullable', 'numeric', 'min:0', 'max:100']`
    - `exemption_protocol_reference`: `[Rule::requiredIf(fn(): bool => $this->input('conai_status') === $exporter), 'nullable', 'string', 'max:120']`
    - `exemption_valid_until`: `['nullable', 'date']`
    - `display_mode`: `['nullable', Rule::enum(DisplayMode::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\PartnerProfileResource`
  - `contact_id`: `$this->contact_id`
  - `conai_status`: `$this->conai_status`
  - `exemption_plafond_percentage`: `(float) $this->exemption_plafond_percentage`
  - `exemption_protocol_reference`: `$this->exemption_protocol_reference`
  - `exemption_valid_until`: `$this->exemption_valid_until?->toDateString()`
  - `display_mode`: `$this->display_mode`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ddt/{id}/packaging`

- **Route Name**: `packaging.ddt.show`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\DocumentPackagingController@deliveryNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\LedgerEntryResource`
  - `id`: `$this->id`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$partner === null ? null : ($company !== '' ? $company : trim($partner->first_name . ' ' . $partner->last_name))`
  - `partner_role`: `$this->partner_role`
  - `document_type`: `$this->document_type`
  - `document_id`: `$this->document_id`
  - `document_date`: `$this->document_date->toDateString()`
  - `due_return_date`: `$this->due_return_date?->toDateString()`
  - `container_type_id`: `$this->container_type_id`
  - `container_code`: `$type?->code`
  - `container_name`: `$type?->name`
  - `container_type`: `$this->container_type`
  - `movement_type`: `$this->movement_type`
  - `delivered_qty`: `(float) $this->delivered_qty`
  - `returned_qty`: `(float) $this->returned_qty`
  - `billed_qty`: `(float) $this->billed_qty`
  - `open_unreturned_qty`: `(float) $this->open_unreturned_qty`
  - `balance_at_partner`: `(float) $this->balance_at_partner`
  - `deposit_unit_value`: `(float) $this->deposit_unit_value`
  - `deposit_total_amount`: `(float) $this->deposit_total_amount`
  - `currency`: `$this->currency`
  - `vat_exempt_regime`: `$this->vat_exempt_regime`
  - `billing_status`: `$this->billing_status`
  - `is_overdue`: `$this->due_return_date !== null && (float) $this->open_unreturned_qty > 0 && $this->due_return_date->toDateString() < CarbonImmutable::now()->toDateString()`
  - `billed_invoice_id`: `$this->billed_invoice_id`
  - `deposit_invoice_id`: `$this->deposit_invoice_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ddt/{id}/packaging/suggestions`

- **Route Name**: `packaging.ddt.suggestions`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\DocumentPackagingController@suggestions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['containers' => $service->suggestions($id)], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoices/{id}/packaging`

- **Route Name**: `packaging.invoice.show`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\DocumentPackagingController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->invoice($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoices/{id}/packaging/recalculate`

- **Route Name**: `packaging.invoice.recalculate`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\DocumentPackagingController@recalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->invoice($id), $this->message('recalculated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/packaging/container-types`

- **Route Name**: `packaging.containers.index`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ContainerTypeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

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

### `POST /api/v1/packaging/container-types`

- **Route Name**: `packaging.containers.store`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ContainerTypeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\SaveContainerTypeRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('code'))) {
    $this->merge(['code' => strtoupper(trim($this->input('code')))]);
}`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('returnable_container_types', 'code')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `container_type`: `['required', Rule::enum(ContainerKind::class)]`
    - `name`: `['required', 'string', 'max:160']`
    - `product_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `deposit_unit_value`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `currency`: `['required', 'string', Rule::in(['EUR', 'CHF'])]`
    - `max_return_days`: `['required', 'integer', 'min:1', 'max:3650']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\ContainerTypeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `container_type`: `$this->container_type`
  - `name`: `$this->name`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->relationLoaded('product') ? $this->product?->name : null`
  - `deposit_unit_value`: `(float) $this->deposit_unit_value`
  - `currency`: `$this->currency`
  - `max_return_days`: `$this->max_return_days`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/packaging/container-types/{id}`

- **Route Name**: `packaging.containers.update`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ContainerTypeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\SaveContainerTypeRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('code'))) {
    $this->merge(['code' => strtoupper(trim($this->input('code')))]);
}`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('returnable_container_types', 'code')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `container_type`: `['required', Rule::enum(ContainerKind::class)]`
    - `name`: `['required', 'string', 'max:160']`
    - `product_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `deposit_unit_value`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `currency`: `['required', 'string', Rule::in(['EUR', 'CHF'])]`
    - `max_return_days`: `['required', 'integer', 'min:1', 'max:3650']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\ContainerTypeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `container_type`: `$this->container_type`
  - `name`: `$this->name`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->relationLoaded('product') ? $this->product?->name : null`
  - `deposit_unit_value`: `(float) $this->deposit_unit_value`
  - `currency`: `$this->currency`
  - `max_return_days`: `$this->max_return_days`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/packaging/container-types/{id}`

- **Route Name**: `packaging.containers.destroy`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ContainerTypeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('container_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/packaging/declarations`

- **Route Name**: `packaging.declarations.index`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\DeclarationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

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

### `POST /api/v1/packaging/declarations`

- **Route Name**: `packaging.declarations.store`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\DeclarationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\DeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country_iso`: `['required', 'string', Rule::in(['IT', 'CH'])]`
    - `consortium_or_form_code`: `['required', Rule::enum(DeclarationForm::class)]`
    - `period_type`: `['required', Rule::enum(PeriodType::class)]`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['nullable', 'date', 'after_or_equal:period_start']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `country_iso`: `$this->country_iso`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `consortium_or_form_code`: `$this->consortium_or_form_code`
  - `total_weight_kg`: `(float) $this->total_weight_kg`
  - `total_units`: `(float) $this->total_units`
  - `exempt_amount`: `(float) $this->exempt_amount`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(EnvironmentalDeclarationLine $line): array => ['tariff_code' => $line->tariff_code, 'material' => $line->material, 'total_weight_kg' => (float) $line->total_weight_kg, 'total_weight_tons' => (float) $line->total_weight_tons, 'total_units' => (float) $line->total_units, 'exempt_weight_kg' => (float) $line->exempt_weight_kg, 'exempt_amount' => (float) $line->exempt_amount, 'net_weight_kg' => (float) $line->net_weight_kg, 'net_units' => (float) $line->net_units, 'contribution_amount' => (float) $line->contribution_amount])->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/packaging/declarations/preview`

- **Route Name**: `packaging.declarations.preview`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\DeclarationController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\DeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country_iso`: `['required', 'string', Rule::in(['IT', 'CH'])]`
    - `consortium_or_form_code`: `['required', Rule::enum(DeclarationForm::class)]`
    - `period_type`: `['required', Rule::enum(PeriodType::class)]`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['nullable', 'date', 'after_or_equal:period_start']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `country_iso`: `$this->country_iso`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `consortium_or_form_code`: `$this->consortium_or_form_code`
  - `total_weight_kg`: `(float) $this->total_weight_kg`
  - `total_units`: `(float) $this->total_units`
  - `exempt_amount`: `(float) $this->exempt_amount`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(EnvironmentalDeclarationLine $line): array => ['tariff_code' => $line->tariff_code, 'material' => $line->material, 'total_weight_kg' => (float) $line->total_weight_kg, 'total_weight_tons' => (float) $line->total_weight_tons, 'total_units' => (float) $line->total_units, 'exempt_weight_kg' => (float) $line->exempt_weight_kg, 'exempt_amount' => (float) $line->exempt_amount, 'net_weight_kg' => (float) $line->net_weight_kg, 'net_units' => (float) $line->net_units, 'contribution_amount' => (float) $line->contribution_amount])->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/packaging/declarations/{id}`

- **Route Name**: `packaging.declarations.show`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\DeclarationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `country_iso`: `$this->country_iso`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `consortium_or_form_code`: `$this->consortium_or_form_code`
  - `total_weight_kg`: `(float) $this->total_weight_kg`
  - `total_units`: `(float) $this->total_units`
  - `exempt_amount`: `(float) $this->exempt_amount`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(EnvironmentalDeclarationLine $line): array => ['tariff_code' => $line->tariff_code, 'material' => $line->material, 'total_weight_kg' => (float) $line->total_weight_kg, 'total_weight_tons' => (float) $line->total_weight_tons, 'total_units' => (float) $line->total_units, 'exempt_weight_kg' => (float) $line->exempt_weight_kg, 'exempt_amount' => (float) $line->exempt_amount, 'net_weight_kg' => (float) $line->net_weight_kg, 'net_units' => (float) $line->net_units, 'contribution_amount' => (float) $line->contribution_amount])->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/packaging/declarations/{id}/export`

- **Route Name**: `packaging.declarations.export`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\DeclarationController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\ExportDeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `format`: `['required', Rule::in(['csv', 'pdf', 'xml'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/packaging/declarations/{id}/finalize`

- **Route Name**: `packaging.declarations.finalize`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\DeclarationController@finalize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\DeclarationResource`
  - `id`: `$this->id`
  - `country_iso`: `$this->country_iso`
  - `period_type`: `$this->period_type`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `consortium_or_form_code`: `$this->consortium_or_form_code`
  - `total_weight_kg`: `(float) $this->total_weight_kg`
  - `total_units`: `(float) $this->total_units`
  - `exempt_amount`: `(float) $this->exempt_amount`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(EnvironmentalDeclarationLine $line): array => ['tariff_code' => $line->tariff_code, 'material' => $line->material, 'total_weight_kg' => (float) $line->total_weight_kg, 'total_weight_tons' => (float) $line->total_weight_tons, 'total_units' => (float) $line->total_units, 'exempt_weight_kg' => (float) $line->exempt_weight_kg, 'exempt_amount' => (float) $line->exempt_amount, 'net_weight_kg' => (float) $line->net_weight_kg, 'net_units' => (float) $line->net_units, 'contribution_amount' => (float) $line->contribution_amount])->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/packaging/estimate`

- **Route Name**: `packaging.estimate`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ProductPackagingController@estimate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\EstimatePackagingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = app(TenantContext::class)->getTenantId();
return ['product_id' => ['required', 'uuid'], 'quantity' => ['required', 'numeric', 'gt:0', 'max:100000000'], 'contact_id' => ['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')], 'date' => ['nullable', 'date'], 'levels' => ['nullable', 'array', 'max:3']] + SaveProductPackagingRequest::levelRules('levels.*.');`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->estimate((string) $data['product_id'], (string) $data['quantity'], $data['contact_id'] ?? null, $data['date'] ?? null, $data['levels'] ?? null), $this->message('estimated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/packaging/options`

- **Route Name**: `packaging.options`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\OptionsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($options->all(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/packaging/returnables/balances`

- **Route Name**: `packaging.returnables.balances`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController@balances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\LedgerFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `partner_id`: `['nullable', 'uuid']`
    - `partner_role`: `['nullable', Rule::enum(PartnerRole::class)]`
    - `container_type_id`: `['nullable', 'uuid']`
    - `container_kind`: `['nullable', Rule::enum(ContainerKind::class)]`
    - `billing_status`: `['nullable', Rule::enum(BillingStatus::class)]`
    - `overdue`: `['nullable', 'boolean']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result['balances'], $this->message('listed'), 200, ['total_deposit_held' => $result['total_deposit_held'], 'overdue_partners' => $result['overdue_partners']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/packaging/returnables/ledger`

- **Route Name**: `packaging.returnables.ledger`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController@ledger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\LedgerFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `partner_id`: `['nullable', 'uuid']`
    - `partner_role`: `['nullable', Rule::enum(PartnerRole::class)]`
    - `container_type_id`: `['nullable', 'uuid']`
    - `container_kind`: `['nullable', Rule::enum(ContainerKind::class)]`
    - `billing_status`: `['nullable', Rule::enum(BillingStatus::class)]`
    - `overdue`: `['nullable', 'boolean']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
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

### `POST /api/v1/packaging/returnables/movements`

- **Route Name**: `packaging.returnables.record`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController@record`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\RecordMovementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `partner_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `partner_role`: `['required', Rule::enum(PartnerRole::class)]`
    - `container_type_id`: `['required', 'uuid', Rule::exists('returnable_container_types', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `movement_type`: `['required', Rule::in(MovementType::manual())]`
    - `quantity`: `['required', 'numeric', 'max:1000000', $this->input('movement_type') === MovementType::Adjustment->value ? 'not_in:0' : 'gt:0']`
    - `document_type`: `['nullable', Rule::in(['manual', 'delivery_note', 'invoice'])]`
    - `document_id`: `['nullable', 'uuid', 'required_if:document_type,delivery_note,invoice']`
    - `document_date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\LedgerEntryResource`
  - `id`: `$this->id`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$partner === null ? null : ($company !== '' ? $company : trim($partner->first_name . ' ' . $partner->last_name))`
  - `partner_role`: `$this->partner_role`
  - `document_type`: `$this->document_type`
  - `document_id`: `$this->document_id`
  - `document_date`: `$this->document_date->toDateString()`
  - `due_return_date`: `$this->due_return_date?->toDateString()`
  - `container_type_id`: `$this->container_type_id`
  - `container_code`: `$type?->code`
  - `container_name`: `$type?->name`
  - `container_type`: `$this->container_type`
  - `movement_type`: `$this->movement_type`
  - `delivered_qty`: `(float) $this->delivered_qty`
  - `returned_qty`: `(float) $this->returned_qty`
  - `billed_qty`: `(float) $this->billed_qty`
  - `open_unreturned_qty`: `(float) $this->open_unreturned_qty`
  - `balance_at_partner`: `(float) $this->balance_at_partner`
  - `deposit_unit_value`: `(float) $this->deposit_unit_value`
  - `deposit_total_amount`: `(float) $this->deposit_total_amount`
  - `currency`: `$this->currency`
  - `vat_exempt_regime`: `$this->vat_exempt_regime`
  - `billing_status`: `$this->billing_status`
  - `is_overdue`: `$this->due_return_date !== null && (float) $this->open_unreturned_qty > 0 && $this->due_return_date->toDateString() < CarbonImmutable::now()->toDateString()`
  - `billed_invoice_id`: `$this->billed_invoice_id`
  - `deposit_invoice_id`: `$this->deposit_invoice_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['partner', 'containerTypeModel']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/packaging/returnables/partners/{id}/statement`

- **Route Name**: `packaging.returnables.statement`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController@statement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\LedgerEntryResource`
  - `id`: `$this->id`
  - `partner_id`: `$this->partner_id`
  - `partner_name`: `$partner === null ? null : ($company !== '' ? $company : trim($partner->first_name . ' ' . $partner->last_name))`
  - `partner_role`: `$this->partner_role`
  - `document_type`: `$this->document_type`
  - `document_id`: `$this->document_id`
  - `document_date`: `$this->document_date->toDateString()`
  - `due_return_date`: `$this->due_return_date?->toDateString()`
  - `container_type_id`: `$this->container_type_id`
  - `container_code`: `$type?->code`
  - `container_name`: `$type?->name`
  - `container_type`: `$this->container_type`
  - `movement_type`: `$this->movement_type`
  - `delivered_qty`: `(float) $this->delivered_qty`
  - `returned_qty`: `(float) $this->returned_qty`
  - `billed_qty`: `(float) $this->billed_qty`
  - `open_unreturned_qty`: `(float) $this->open_unreturned_qty`
  - `balance_at_partner`: `(float) $this->balance_at_partner`
  - `deposit_unit_value`: `(float) $this->deposit_unit_value`
  - `deposit_total_amount`: `(float) $this->deposit_total_amount`
  - `currency`: `$this->currency`
  - `vat_exempt_regime`: `$this->vat_exempt_regime`
  - `billing_status`: `$this->billing_status`
  - `is_overdue`: `$this->due_return_date !== null && (float) $this->open_unreturned_qty > 0 && $this->due_return_date->toDateString() < CarbonImmutable::now()->toDateString()`
  - `billed_invoice_id`: `$this->billed_invoice_id`
  - `deposit_invoice_id`: `$this->deposit_invoice_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/packaging/returnables/reconcile`

- **Route Name**: `packaging.returnables.reconcile`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\ReconcileContainersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `partner_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `reference_date`: `['nullable', 'date']`
    - `emit`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message($result['invoices'] === [] ? 'nothing_to_bill' : 'containers_billed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/packaging/tariffs`

- **Route Name**: `packaging.tariffs.index`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\TariffController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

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

### `POST /api/v1/packaging/tariffs`

- **Route Name**: `packaging.tariffs.store`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\TariffController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\SaveTariffRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('tariff_code'))) {
    $this->merge(['tariff_code' => strtoupper(trim($this->input('tariff_code')))]);
}`
  - **Regole**:
    - `scheme`: `['required', Rule::enum(TariffScheme::class)]`
    - `tariff_code`: `['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/']`
    - `material`: `['nullable', Rule::enum(PackagingMaterial::class)]`
    - `basis`: `['required', Rule::enum(TariffBasis::class)]`
    - `rate_per_ton`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `rate_per_kg`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `rate_per_unit`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `currency`: `['required', 'string', Rule::in(['EUR', 'CHF'])]`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `custom_label`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\TariffResource`
  - `id`: `$this->id`
  - `country_iso`: `$this->country_iso`
  - `scheme`: `$this->scheme`
  - `tariff_code`: `$this->tariff_code`
  - `material`: `$this->material`
  - `basis`: `$this->basis`
  - `rate_per_ton`: `$float($this->rate_per_ton)`
  - `rate_per_kg`: `$float($this->rate_per_kg)`
  - `rate_per_unit`: `$float($this->rate_per_unit)`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `label_key`: `$this->label_key`
  - `custom_label`: `$this->custom_label`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/packaging/tariffs/{id}`

- **Route Name**: `packaging.tariffs.update`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\TariffController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\SaveTariffRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('tariff_code'))) {
    $this->merge(['tariff_code' => strtoupper(trim($this->input('tariff_code')))]);
}`
  - **Regole**:
    - `scheme`: `['required', Rule::enum(TariffScheme::class)]`
    - `tariff_code`: `['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/']`
    - `material`: `['nullable', Rule::enum(PackagingMaterial::class)]`
    - `basis`: `['required', Rule::enum(TariffBasis::class)]`
    - `rate_per_ton`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `rate_per_kg`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `rate_per_unit`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `currency`: `['required', 'string', Rule::in(['EUR', 'CHF'])]`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `custom_label`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\TariffResource`
  - `id`: `$this->id`
  - `country_iso`: `$this->country_iso`
  - `scheme`: `$this->scheme`
  - `tariff_code`: `$this->tariff_code`
  - `material`: `$this->material`
  - `basis`: `$this->basis`
  - `rate_per_ton`: `$float($this->rate_per_ton)`
  - `rate_per_kg`: `$float($this->rate_per_kg)`
  - `rate_per_unit`: `$float($this->rate_per_unit)`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `label_key`: `$this->label_key`
  - `custom_label`: `$this->custom_label`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/packaging/tariffs/{id}`

- **Route Name**: `packaging.tariffs.destroy`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\TariffController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('tariff_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/products/{id}/packaging-spec`

- **Route Name**: `packaging.spec.show`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ProductPackagingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\ProductSpecResource`
  - `id`: `$this->id`
  - `level`: `$this->level`
  - `material`: `$this->material`
  - `units_per_package`: `$this->units_per_package`
  - `packaging_unit_weight_kg`: `(float) $this->packaging_unit_weight_kg`
  - `returnable_container_type_id`: `$this->returnable_container_type_id`
  - `swico_sens_tariff_code_ch`: `$this->swico_sens_tariff_code_ch`
  - `inobat_battery_category_ch`: `$this->inobat_battery_category_ch`
  - `vetroswiss_prs_code_ch`: `$this->vetroswiss_prs_code_ch`
  - `battery_weight_kg`: `$this->battery_weight_kg === null ? null : (float) $this->battery_weight_kg`
  - `units_subject_to_vrg`: `$this->units_subject_to_vrg`
  - `conai_paid_upstream`: `$this->conai_paid_upstream`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/products/{id}/packaging-spec`

- **Route Name**: `packaging.spec.update`
- **Action**: `Modules\PackagingCompliance\Http\Controllers\ProductPackagingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:packaging_compliance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PackagingCompliance\Http\Requests\SaveProductPackagingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['levels' => ['present', 'array', 'max:3']] + self::levelRules('levels.*.');`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PackagingCompliance\Http\Resources\ProductSpecResource`
  - `id`: `$this->id`
  - `level`: `$this->level`
  - `material`: `$this->material`
  - `units_per_package`: `$this->units_per_package`
  - `packaging_unit_weight_kg`: `(float) $this->packaging_unit_weight_kg`
  - `returnable_container_type_id`: `$this->returnable_container_type_id`
  - `swico_sens_tariff_code_ch`: `$this->swico_sens_tariff_code_ch`
  - `inobat_battery_category_ch`: `$this->inobat_battery_category_ch`
  - `vetroswiss_prs_code_ch`: `$this->vetroswiss_prs_code_ch`
  - `battery_weight_kg`: `$this->battery_weight_kg === null ? null : (float) $this->battery_weight_kg`
  - `units_subject_to_vrg`: `$this->units_subject_to_vrg`
  - `conai_paid_upstream`: `$this->conai_paid_upstream`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

