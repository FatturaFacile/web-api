# Modulo: DANGEROUS GOODS

Totale endpoint: **27**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/adr/calculate-simulation` | `adr.simulate` | `Modules\DangerousGoods\Http\Controllers\DeliveryNoteAdrController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/adr/drivers` | `adr.drivers.index` | `Modules\DangerousGoods\Http\Controllers\EquipmentController@drivers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `POST` | `/api/v1/adr/drivers` | `adr.drivers.store` | `Modules\DangerousGoods\Http\Controllers\EquipmentController@storeDriver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `PUT` | `/api/v1/adr/drivers/{id}` | `adr.drivers.update` | `Modules\DangerousGoods\Http\Controllers\EquipmentController@updateDriver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `DELETE` | `/api/v1/adr/drivers/{id}` | `adr.drivers.destroy` | `Modules\DangerousGoods\Http\Controllers\EquipmentController@destroyDriver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/adr/mixed-loading-rules` | `adr.mixed-loading-rules.index` | `Modules\DangerousGoods\Http\Controllers\UnCatalogController@rules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/adr/un-catalog` | `adr.un-catalog.index` | `Modules\DangerousGoods\Http\Controllers\UnCatalogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `POST` | `/api/v1/adr/un-catalog` | `adr.un-catalog.store` | `Modules\DangerousGoods\Http\Controllers\UnCatalogController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/adr/un-catalog/{id}` | `adr.un-catalog.show` | `Modules\DangerousGoods\Http\Controllers\UnCatalogController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `PUT` | `/api/v1/adr/un-catalog/{id}` | `adr.un-catalog.update` | `Modules\DangerousGoods\Http\Controllers\UnCatalogController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `DELETE` | `/api/v1/adr/un-catalog/{id}` | `adr.un-catalog.destroy` | `Modules\DangerousGoods\Http\Controllers\UnCatalogController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/adr/vehicles` | `adr.vehicles.index` | `Modules\DangerousGoods\Http\Controllers\EquipmentController@vehicles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `POST` | `/api/v1/adr/vehicles` | `adr.vehicles.store` | `Modules\DangerousGoods\Http\Controllers\EquipmentController@storeVehicle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `PUT` | `/api/v1/adr/vehicles/{id}` | `adr.vehicles.update` | `Modules\DangerousGoods\Http\Controllers\EquipmentController@updateVehicle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `DELETE` | `/api/v1/adr/vehicles/{id}` | `adr.vehicles.destroy` | `Modules\DangerousGoods\Http\Controllers\EquipmentController@destroyVehicle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `PUT` | `/api/v1/ddt/{id}/adr-assignment` | `adr.ddt.assignment` | `Modules\DangerousGoods\Http\Controllers\DeliveryNoteAdrController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/ddt/{id}/adr-instructions-pdf` | `adr.ddt.instructions` | `Modules\DangerousGoods\Http\Controllers\DeliveryNoteAdrController@instructions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/ddt/{id}/adr-summary` | `adr.ddt.summary` | `Modules\DangerousGoods\Http\Controllers\DeliveryNoteAdrController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/products/{id}/dangerous-profile` | `adr.profile.show` | `Modules\DangerousGoods\Http\Controllers\ProductProfileController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `PUT` | `/api/v1/products/{id}/dangerous-profile` | `adr.profile.update` | `Modules\DangerousGoods\Http\Controllers\ProductProfileController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/products/{id}/sds-revisions` | `adr.sds.index` | `Modules\DangerousGoods\Http\Controllers\SdsRevisionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `POST` | `/api/v1/products/{id}/sds-revisions` | `adr.sds.store` | `Modules\DangerousGoods\Http\Controllers\SdsRevisionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/sds-deliveries` | `adr.deliveries.index` | `Modules\DangerousGoods\Http\Controllers\SdsDeliveryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/sds-deliveries/export` | `adr.deliveries.export` | `Modules\DangerousGoods\Http\Controllers\SdsDeliveryController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `POST` | `/api/v1/sds-deliveries/manual-send` | `adr.deliveries.manual-send` | `Modules\DangerousGoods\Http\Controllers\SdsDeliveryController@manualSend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `GET|HEAD` | `/api/v1/sds-revisions/{id}/audience` | `adr.sds.audience` | `Modules\DangerousGoods\Http\Controllers\SdsRevisionController@audience` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |
| `POST` | `/api/v1/sds-revisions/{id}/publish` | `adr.sds.publish` | `Modules\DangerousGoods\Http\Controllers\SdsRevisionController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/adr/calculate-simulation`

- **Route Name**: `adr.simulate`
- **Action**: `Modules\DangerousGoods\Http\Controllers\DeliveryNoteAdrController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\SimulationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `items`: `['required', 'array', 'min:1', 'max:500']`
    - `items.*.product_id`: `['required', 'uuid', $own('products')]`
    - `items.*.quantity`: `['required', 'numeric', 'min:0', 'max:100000000']`
    - `items.*.unit`: `['nullable', 'string', 'max:10']`
    - `items.*.description`: `['nullable', 'string', 'max:255']`
    - `driver_certificate_id`: `['nullable', 'uuid', $own('adr_driver_certificates')]`
    - `vehicle_profile_id`: `['nullable', 'uuid', $own('adr_vehicle_profiles')]`
    - `date`: `['nullable', 'date']`
    - `language`: `['nullable', 'string', Rule::in((array) config('dangerous_goods.languages'))]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($compliance->simulate($data['items'], $data['driver_certificate_id'] ?? null, $data['vehicle_profile_id'] ?? null, $data['date'] ?? null, $data['language'] ?? null), $this->message('simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adr/drivers`

- **Route Name**: `adr.drivers.index`
- **Action**: `Modules\DangerousGoods\Http\Controllers\EquipmentController@drivers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\DriverCertificateResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `driver_name`: `$this->driver_name`
  - `cfp_adr_number`: `$this->cfp_adr_number`
  - `cfp_adr_classes`: `$this->cfp_adr_classes`
  - `cfp_adr_expiry_date`: `$this->cfp_adr_expiry_date->toDateString()`
  - `is_expired`: `$this->cfp_adr_expiry_date->isBefore(today())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adr/drivers`

- **Route Name**: `adr.drivers.store`
- **Action**: `Modules\DangerousGoods\Http\Controllers\EquipmentController@storeDriver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\SaveDriverCertificateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `driver_name`: `[$required, 'string', 'max:160']`
    - `cfp_adr_number`: `[$required, 'string', 'max:60']`
    - `cfp_adr_classes`: `[$required, 'array', 'min:1']`
    - `cfp_adr_classes.*`: `['string', 'regex:/^(base|tank|\*|[1-9])$/']`
    - `cfp_adr_expiry_date`: `[$required, 'date']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\DriverCertificateResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `driver_name`: `$this->driver_name`
  - `cfp_adr_number`: `$this->cfp_adr_number`
  - `cfp_adr_classes`: `$this->cfp_adr_classes`
  - `cfp_adr_expiry_date`: `$this->cfp_adr_expiry_date->toDateString()`
  - `is_expired`: `$this->cfp_adr_expiry_date->isBefore(today())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/adr/drivers/{id}`

- **Route Name**: `adr.drivers.update`
- **Action**: `Modules\DangerousGoods\Http\Controllers\EquipmentController@updateDriver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\SaveDriverCertificateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `driver_name`: `[$required, 'string', 'max:160']`
    - `cfp_adr_number`: `[$required, 'string', 'max:60']`
    - `cfp_adr_classes`: `[$required, 'array', 'min:1']`
    - `cfp_adr_classes.*`: `['string', 'regex:/^(base|tank|\*|[1-9])$/']`
    - `cfp_adr_expiry_date`: `[$required, 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\DriverCertificateResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `driver_name`: `$this->driver_name`
  - `cfp_adr_number`: `$this->cfp_adr_number`
  - `cfp_adr_classes`: `$this->cfp_adr_classes`
  - `cfp_adr_expiry_date`: `$this->cfp_adr_expiry_date->toDateString()`
  - `is_expired`: `$this->cfp_adr_expiry_date->isBefore(today())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/adr/drivers/{id}`

- **Route Name**: `adr.drivers.destroy`
- **Action**: `Modules\DangerousGoods\Http\Controllers\EquipmentController@destroyDriver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('driver_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adr/mixed-loading-rules`

- **Route Name**: `adr.mixed-loading-rules.index`
- **Action**: `Modules\DangerousGoods\Http\Controllers\UnCatalogController@rules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\MixedLoadingRuleResource`
  - `id`: `$this->id`
  - `class_a`: `$this->class_a`
  - `class_b`: `$this->class_b`
  - `rule`: `$this->rule->value`
  - `reason_code`: `$this->reason_code`
  - `source`: `$this->source->value`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adr/un-catalog`

- **Route Name**: `adr.un-catalog.index`
- **Action**: `Modules\DangerousGoods\Http\Controllers\UnCatalogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\CatalogSearchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:100']`
    - `hazard_class`: `['nullable', 'string', Rule::in(SaveUnCatalogEntryRequest::HAZARD_CLASSES)]`
    - `packing_group`: `['nullable', 'string', Rule::in(['I', 'II', 'III'])]`
    - `tunnel_code`: `['nullable', 'string', 'max:12']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`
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

### `POST /api/v1/adr/un-catalog`

- **Route Name**: `adr.un-catalog.store`
- **Action**: `Modules\DangerousGoods\Http\Controllers\UnCatalogController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\SaveUnCatalogEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `un_number`: `[$required, 'string', 'regex:/^\d{4}$/']`
    - `proper_shipping_name_it`: `[$required, 'string', 'max:300']`
    - `proper_shipping_name_de`: `[$required, 'string', 'max:300']`
    - `proper_shipping_name_fr`: `[$required, 'string', 'max:300']`
    - `proper_shipping_name_en`: `[$required, 'string', 'max:300']`
    - `hazard_class`: `[$required, 'string', Rule::in(self::HAZARD_CLASSES)]`
    - `classification_code`: `['nullable', 'string', 'max:10']`
    - `packing_group`: `['nullable', 'string', Rule::in(['I', 'II', 'III'])]`
    - `labels`: `[$required, 'array']`
    - `labels.*`: `['string', 'max:6']`
    - `tunnel_restriction_code`: `['nullable', 'string', function (string $attribute, mixed $value, \Closure $fail): void {
    if (app(TunnelCodeResolver::class)->normalize((string) $value) === null) {
        $fail($attribute);
    }
}]`
    - `transport_category`: `[$required, 'integer', 'between:0,4']`
    - `quantity_basis`: `[$required, Rule::enum(QuantityBasis::class)]`
    - `lq_max_quantity`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `lq_unit`: `['nullable', 'string', Rule::in(['ML', 'G', 'L', 'KG'])]`
    - `eq_code`: `['nullable', 'string', 'regex:/^E[0-5]$/']`
    - `special_provisions`: `['nullable', 'array']`
    - `special_provisions.*`: `['string', 'max:20']`
    - `environmental_hazard`: `['sometimes', 'boolean']`
    - `requires_technical_name`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\UnCatalogEntryResource`
  - `id`: `$this->id`
  - `catalog_key`: `$this->catalog_key`
  - `un_number`: `$this->un_number`
  - `proper_shipping_name_it`: `$this->proper_shipping_name_it`
  - `proper_shipping_name_de`: `$this->proper_shipping_name_de`
  - `proper_shipping_name_fr`: `$this->proper_shipping_name_fr`
  - `proper_shipping_name_en`: `$this->proper_shipping_name_en`
  - `hazard_class`: `$this->hazard_class`
  - `classification_code`: `$this->classification_code`
  - `packing_group`: `$this->packing_group`
  - `labels`: `$this->labels`
  - `tunnel_restriction_code`: `$this->tunnel_restriction_code`
  - `transport_category`: `$this->transport_category`
  - `quantity_basis`: `$this->quantity_basis`
  - `lq_max_quantity`: `$this->lq_max_quantity !== null ? (float) $this->lq_max_quantity : null`
  - `lq_unit`: `$this->lq_unit`
  - `eq_code`: `$this->eq_code`
  - `special_provisions`: `$this->special_provisions ?? []`
  - `environmental_hazard`: `$this->environmental_hazard`
  - `requires_technical_name`: `$this->requires_technical_name`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adr/un-catalog/{id}`

- **Route Name**: `adr.un-catalog.show`
- **Action**: `Modules\DangerousGoods\Http\Controllers\UnCatalogController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\UnCatalogEntryResource`
  - `id`: `$this->id`
  - `catalog_key`: `$this->catalog_key`
  - `un_number`: `$this->un_number`
  - `proper_shipping_name_it`: `$this->proper_shipping_name_it`
  - `proper_shipping_name_de`: `$this->proper_shipping_name_de`
  - `proper_shipping_name_fr`: `$this->proper_shipping_name_fr`
  - `proper_shipping_name_en`: `$this->proper_shipping_name_en`
  - `hazard_class`: `$this->hazard_class`
  - `classification_code`: `$this->classification_code`
  - `packing_group`: `$this->packing_group`
  - `labels`: `$this->labels`
  - `tunnel_restriction_code`: `$this->tunnel_restriction_code`
  - `transport_category`: `$this->transport_category`
  - `quantity_basis`: `$this->quantity_basis`
  - `lq_max_quantity`: `$this->lq_max_quantity !== null ? (float) $this->lq_max_quantity : null`
  - `lq_unit`: `$this->lq_unit`
  - `eq_code`: `$this->eq_code`
  - `special_provisions`: `$this->special_provisions ?? []`
  - `environmental_hazard`: `$this->environmental_hazard`
  - `requires_technical_name`: `$this->requires_technical_name`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/adr/un-catalog/{id}`

- **Route Name**: `adr.un-catalog.update`
- **Action**: `Modules\DangerousGoods\Http\Controllers\UnCatalogController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\SaveUnCatalogEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `un_number`: `[$required, 'string', 'regex:/^\d{4}$/']`
    - `proper_shipping_name_it`: `[$required, 'string', 'max:300']`
    - `proper_shipping_name_de`: `[$required, 'string', 'max:300']`
    - `proper_shipping_name_fr`: `[$required, 'string', 'max:300']`
    - `proper_shipping_name_en`: `[$required, 'string', 'max:300']`
    - `hazard_class`: `[$required, 'string', Rule::in(self::HAZARD_CLASSES)]`
    - `classification_code`: `['nullable', 'string', 'max:10']`
    - `packing_group`: `['nullable', 'string', Rule::in(['I', 'II', 'III'])]`
    - `labels`: `[$required, 'array']`
    - `labels.*`: `['string', 'max:6']`
    - `tunnel_restriction_code`: `['nullable', 'string', function (string $attribute, mixed $value, \Closure $fail): void {
    if (app(TunnelCodeResolver::class)->normalize((string) $value) === null) {
        $fail($attribute);
    }
}]`
    - `transport_category`: `[$required, 'integer', 'between:0,4']`
    - `quantity_basis`: `[$required, Rule::enum(QuantityBasis::class)]`
    - `lq_max_quantity`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `lq_unit`: `['nullable', 'string', Rule::in(['ML', 'G', 'L', 'KG'])]`
    - `eq_code`: `['nullable', 'string', 'regex:/^E[0-5]$/']`
    - `special_provisions`: `['nullable', 'array']`
    - `special_provisions.*`: `['string', 'max:20']`
    - `environmental_hazard`: `['sometimes', 'boolean']`
    - `requires_technical_name`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\UnCatalogEntryResource`
  - `id`: `$this->id`
  - `catalog_key`: `$this->catalog_key`
  - `un_number`: `$this->un_number`
  - `proper_shipping_name_it`: `$this->proper_shipping_name_it`
  - `proper_shipping_name_de`: `$this->proper_shipping_name_de`
  - `proper_shipping_name_fr`: `$this->proper_shipping_name_fr`
  - `proper_shipping_name_en`: `$this->proper_shipping_name_en`
  - `hazard_class`: `$this->hazard_class`
  - `classification_code`: `$this->classification_code`
  - `packing_group`: `$this->packing_group`
  - `labels`: `$this->labels`
  - `tunnel_restriction_code`: `$this->tunnel_restriction_code`
  - `transport_category`: `$this->transport_category`
  - `quantity_basis`: `$this->quantity_basis`
  - `lq_max_quantity`: `$this->lq_max_quantity !== null ? (float) $this->lq_max_quantity : null`
  - `lq_unit`: `$this->lq_unit`
  - `eq_code`: `$this->eq_code`
  - `special_provisions`: `$this->special_provisions ?? []`
  - `environmental_hazard`: `$this->environmental_hazard`
  - `requires_technical_name`: `$this->requires_technical_name`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/adr/un-catalog/{id}`

- **Route Name**: `adr.un-catalog.destroy`
- **Action**: `Modules\DangerousGoods\Http\Controllers\UnCatalogController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('catalog_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adr/vehicles`

- **Route Name**: `adr.vehicles.index`
- **Action**: `Modules\DangerousGoods\Http\Controllers\EquipmentController@vehicles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\VehicleProfileResource`
  - `id`: `$this->id`
  - `fleet_vehicle_id`: `$this->fleet_vehicle_id`
  - `license_plate`: `$this->license_plate`
  - `has_orange_plates`: `$this->has_orange_plates`
  - `has_adr_equipment_kit`: `$this->has_adr_equipment_kit`
  - `adr_vehicle_certificate_expiry`: `$this->adr_vehicle_certificate_expiry?->toDateString()`
  - `tunnel_permit_category`: `$this->tunnel_permit_category`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adr/vehicles`

- **Route Name**: `adr.vehicles.store`
- **Action**: `Modules\DangerousGoods\Http\Controllers\EquipmentController@storeVehicle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\SaveVehicleProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fleet_vehicle_id`: `['nullable', 'uuid']`
    - `license_plate`: `[$required, 'string', 'max:20', Rule::unique('adr_vehicle_profiles', 'license_plate')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore)]`
    - `has_orange_plates`: `['sometimes', 'boolean']`
    - `has_adr_equipment_kit`: `['sometimes', 'boolean']`
    - `adr_vehicle_certificate_expiry`: `['nullable', 'date']`
    - `tunnel_permit_category`: `['nullable', 'string', Rule::in(['A', 'B', 'C', 'D', 'E'])]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\VehicleProfileResource`
  - `id`: `$this->id`
  - `fleet_vehicle_id`: `$this->fleet_vehicle_id`
  - `license_plate`: `$this->license_plate`
  - `has_orange_plates`: `$this->has_orange_plates`
  - `has_adr_equipment_kit`: `$this->has_adr_equipment_kit`
  - `adr_vehicle_certificate_expiry`: `$this->adr_vehicle_certificate_expiry?->toDateString()`
  - `tunnel_permit_category`: `$this->tunnel_permit_category`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/adr/vehicles/{id}`

- **Route Name**: `adr.vehicles.update`
- **Action**: `Modules\DangerousGoods\Http\Controllers\EquipmentController@updateVehicle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\SaveVehicleProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fleet_vehicle_id`: `['nullable', 'uuid']`
    - `license_plate`: `[$required, 'string', 'max:20', Rule::unique('adr_vehicle_profiles', 'license_plate')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore)]`
    - `has_orange_plates`: `['sometimes', 'boolean']`
    - `has_adr_equipment_kit`: `['sometimes', 'boolean']`
    - `adr_vehicle_certificate_expiry`: `['nullable', 'date']`
    - `tunnel_permit_category`: `['nullable', 'string', Rule::in(['A', 'B', 'C', 'D', 'E'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\VehicleProfileResource`
  - `id`: `$this->id`
  - `fleet_vehicle_id`: `$this->fleet_vehicle_id`
  - `license_plate`: `$this->license_plate`
  - `has_orange_plates`: `$this->has_orange_plates`
  - `has_adr_equipment_kit`: `$this->has_adr_equipment_kit`
  - `adr_vehicle_certificate_expiry`: `$this->adr_vehicle_certificate_expiry?->toDateString()`
  - `tunnel_permit_category`: `$this->tunnel_permit_category`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/adr/vehicles/{id}`

- **Route Name**: `adr.vehicles.destroy`
- **Action**: `Modules\DangerousGoods\Http\Controllers\EquipmentController@destroyVehicle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('vehicle_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ddt/{id}/adr-assignment`

- **Route Name**: `adr.ddt.assignment`
- **Action**: `Modules\DangerousGoods\Http\Controllers\DeliveryNoteAdrController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\AssignTransportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `driver_certificate_id`: `['nullable', 'uuid', Rule::exists('adr_driver_certificates', 'id')->where('tenant_id', $tenantId)]`
    - `vehicle_profile_id`: `['nullable', 'uuid', Rule::exists('adr_vehicle_profiles', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($compliance->forDeliveryNote($note), $this->message('assigned'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ddt/{id}/adr-instructions-pdf`

- **Route Name**: `adr.ddt.instructions`
- **Action**: `Modules\DangerousGoods\Http\Controllers\DeliveryNoteAdrController@instructions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\AdrPrintRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `language`: `['nullable', 'string', Rule::in((array) config('dangerous_goods.languages'))]`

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

### `GET|HEAD /api/v1/ddt/{id}/adr-summary`

- **Route Name**: `adr.ddt.summary`
- **Action**: `Modules\DangerousGoods\Http\Controllers\DeliveryNoteAdrController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\AdrPrintRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `language`: `['nullable', 'string', Rule::in((array) config('dangerous_goods.languages'))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($compliance->forDeliveryNote($compliance->findNote($id), $request->validated('language')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/products/{id}/dangerous-profile`

- **Route Name**: `adr.profile.show`
- **Action**: `Modules\DangerousGoods\Http\Controllers\ProductProfileController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\ProductProfileResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `is_dangerous_good`: `$this->is_dangerous_good`
  - `adr_un_catalog_id`: `$this->adr_un_catalog_id`
  - `catalog_entry`: `$this->relationLoaded('catalogEntry') && $this->catalogEntry !== null ? new UnCatalogEntryResource($this->catalogEntry) : null`
  - `custom_technical_name_it`: `$this->custom_technical_name_it`
  - `custom_technical_name_de`: `$this->custom_technical_name_de`
  - `custom_technical_name_fr`: `$this->custom_technical_name_fr`
  - `custom_technical_name_en`: `$this->custom_technical_name_en`
  - `net_explosive_mass_kg`: `$float($this->net_explosive_mass_kg)`
  - `density_kg_l`: `$float($this->density_kg_l)`
  - `content_per_unit`: `$float($this->content_per_unit)`
  - `content_unit`: `$this->content_unit`
  - `is_limited_quantity`: `$this->is_limited_quantity`
  - `is_excepted_quantity`: `$this->is_excepted_quantity`
  - `ghs_pictograms`: `$this->ghs_pictograms ?? []`
  - `signal_word`: `$this->signal_word->value`
  - `hazard_statements`: `$this->hazard_statements ?? []`
  - `precautionary_statements`: `$this->precautionary_statements ?? []`
  - `ufi_code`: `$this->ufi_code`
  - `swiss_rpc_szid`: `$this->swiss_rpc_szid`
  - `cas_numbers`: `$this->cas_numbers ?? []`
  - `ec_numbers`: `$this->ec_numbers ?? []`
  - `storage_class_trgs510`: `$this->storage_class_trgs510`
  - `suva_vkf_notes`: `$this->suva_vkf_notes`
  - **Nested Resource `Modules\DangerousGoods\Http\Resources\UnCatalogEntryResource`**:
    - `id`: `$this->id`
    - `catalog_key`: `$this->catalog_key`
    - `un_number`: `$this->un_number`
    - `proper_shipping_name_it`: `$this->proper_shipping_name_it`
    - `proper_shipping_name_de`: `$this->proper_shipping_name_de`
    - `proper_shipping_name_fr`: `$this->proper_shipping_name_fr`
    - `proper_shipping_name_en`: `$this->proper_shipping_name_en`
    - `hazard_class`: `$this->hazard_class`
    - `classification_code`: `$this->classification_code`
    - `packing_group`: `$this->packing_group`
    - `labels`: `$this->labels`
    - `tunnel_restriction_code`: `$this->tunnel_restriction_code`
    - `transport_category`: `$this->transport_category`
    - `quantity_basis`: `$this->quantity_basis`
    - `lq_max_quantity`: `$this->lq_max_quantity !== null ? (float) $this->lq_max_quantity : null`
    - `lq_unit`: `$this->lq_unit`
    - `eq_code`: `$this->eq_code`
    - `special_provisions`: `$this->special_provisions ?? []`
    - `environmental_hazard`: `$this->environmental_hazard`
    - `requires_technical_name`: `$this->requires_technical_name`
    - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/products/{id}/dangerous-profile`

- **Route Name**: `adr.profile.update`
- **Action**: `Modules\DangerousGoods\Http\Controllers\ProductProfileController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\SaveProductProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `is_dangerous_good`: `['required', 'boolean']`
    - `adr_un_catalog_id`: `['nullable', 'uuid', Rule::exists('adr_un_catalog', 'id')->whereNull('deleted_at')->where(static fn($query) => $query->where(static fn($inner) => $inner->whereNull('tenant_id')->orWhere('tenant_id', $tenantId)))]`
    - `custom_technical_name_it`: `['nullable', 'string', 'max:300']`
    - `custom_technical_name_de`: `['nullable', 'string', 'max:300']`
    - `custom_technical_name_fr`: `['nullable', 'string', 'max:300']`
    - `custom_technical_name_en`: `['nullable', 'string', 'max:300']`
    - `net_explosive_mass_kg`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `density_kg_l`: `['nullable', 'numeric', 'gt:0', 'max:30']`
    - `content_per_unit`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `content_unit`: `['nullable', Rule::enum(QuantityBasis::class)]`
    - `is_limited_quantity`: `['sometimes', 'boolean']`
    - `is_excepted_quantity`: `['sometimes', 'boolean']`
    - `ghs_pictograms`: `['nullable', 'array', 'max:9']`
    - `ghs_pictograms.*`: `['string', 'regex:/^GHS0[1-9]$/', 'distinct']`
    - `signal_word`: `['nullable', Rule::enum(SignalWord::class)]`
    - `hazard_statements`: `['nullable', 'array', 'max:60']`
    - `hazard_statements.*`: `['string', 'regex:/^(EUH|H)\d{3}[A-Za-z]{0,2}(\+H\d{3}[A-Za-z]{0,2})*$/', 'distinct']`
    - `precautionary_statements`: `['nullable', 'array', 'max:80']`
    - `precautionary_statements.*`: `['string', 'regex:/^P\d{3}(\+P\d{3})*$/', 'distinct']`
    - `ufi_code`: `['nullable', 'string', 'max:19', static function (string $attribute, mixed $value, Closure $fail): void {
    if (app(UfiCode::class)->normalize((string) $value) === null) {
        $fail($attribute);
    }
}]`
    - `swiss_rpc_szid`: `['nullable', 'string', 'max:40']`
    - `cas_numbers`: `['nullable', 'array', 'max:50']`
    - `cas_numbers.*`: `['string', 'regex:/^\d{2,7}-\d{2}-\d$/']`
    - `ec_numbers`: `['nullable', 'array', 'max:50']`
    - `ec_numbers.*`: `['string', 'regex:/^\d{3}-\d{3}-\d$/']`
    - `storage_class_trgs510`: `['nullable', 'string', 'max:20']`
    - `suva_vkf_notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\ProductProfileResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `is_dangerous_good`: `$this->is_dangerous_good`
  - `adr_un_catalog_id`: `$this->adr_un_catalog_id`
  - `catalog_entry`: `$this->relationLoaded('catalogEntry') && $this->catalogEntry !== null ? new UnCatalogEntryResource($this->catalogEntry) : null`
  - `custom_technical_name_it`: `$this->custom_technical_name_it`
  - `custom_technical_name_de`: `$this->custom_technical_name_de`
  - `custom_technical_name_fr`: `$this->custom_technical_name_fr`
  - `custom_technical_name_en`: `$this->custom_technical_name_en`
  - `net_explosive_mass_kg`: `$float($this->net_explosive_mass_kg)`
  - `density_kg_l`: `$float($this->density_kg_l)`
  - `content_per_unit`: `$float($this->content_per_unit)`
  - `content_unit`: `$this->content_unit`
  - `is_limited_quantity`: `$this->is_limited_quantity`
  - `is_excepted_quantity`: `$this->is_excepted_quantity`
  - `ghs_pictograms`: `$this->ghs_pictograms ?? []`
  - `signal_word`: `$this->signal_word->value`
  - `hazard_statements`: `$this->hazard_statements ?? []`
  - `precautionary_statements`: `$this->precautionary_statements ?? []`
  - `ufi_code`: `$this->ufi_code`
  - `swiss_rpc_szid`: `$this->swiss_rpc_szid`
  - `cas_numbers`: `$this->cas_numbers ?? []`
  - `ec_numbers`: `$this->ec_numbers ?? []`
  - `storage_class_trgs510`: `$this->storage_class_trgs510`
  - `suva_vkf_notes`: `$this->suva_vkf_notes`
  - **Nested Resource `Modules\DangerousGoods\Http\Resources\UnCatalogEntryResource`**:
    - `id`: `$this->id`
    - `catalog_key`: `$this->catalog_key`
    - `un_number`: `$this->un_number`
    - `proper_shipping_name_it`: `$this->proper_shipping_name_it`
    - `proper_shipping_name_de`: `$this->proper_shipping_name_de`
    - `proper_shipping_name_fr`: `$this->proper_shipping_name_fr`
    - `proper_shipping_name_en`: `$this->proper_shipping_name_en`
    - `hazard_class`: `$this->hazard_class`
    - `classification_code`: `$this->classification_code`
    - `packing_group`: `$this->packing_group`
    - `labels`: `$this->labels`
    - `tunnel_restriction_code`: `$this->tunnel_restriction_code`
    - `transport_category`: `$this->transport_category`
    - `quantity_basis`: `$this->quantity_basis`
    - `lq_max_quantity`: `$this->lq_max_quantity !== null ? (float) $this->lq_max_quantity : null`
    - `lq_unit`: `$this->lq_unit`
    - `eq_code`: `$this->eq_code`
    - `special_provisions`: `$this->special_provisions ?? []`
    - `environmental_hazard`: `$this->environmental_hazard`
    - `requires_technical_name`: `$this->requires_technical_name`
    - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/products/{id}/sds-revisions`

- **Route Name**: `adr.sds.index`
- **Action**: `Modules\DangerousGoods\Http\Controllers\SdsRevisionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\SdsRevisionResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `version_number`: `$this->version_number`
  - `revision_date`: `$this->revision_date->toDateString()`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `language`: `$this->language`
  - `file_name`: `$this->file_name`
  - `file_hash_sha256`: `$this->file_hash_sha256`
  - `reach_compliant`: `$this->reach_compliant`
  - `opchim_compliant`: `$this->opchim_compliant`
  - `is_extended_sds`: `$this->is_extended_sds`
  - `change_summary`: `$this->change_summary`
  - `status`: `$this->status->value`
  - `published_by_user_id`: `$this->published_by_user_id`
  - `published_at`: `$this->published_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/products/{id}/sds-revisions`

- **Route Name**: `adr.sds.store`
- **Action**: `Modules\DangerousGoods\Http\Controllers\SdsRevisionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\UploadSdsRevisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:pdf', 'max:' . (int) config('dangerous_goods.sds.max_file_kilobytes', 20480)]`
    - `language`: `['required', 'string', Rule::in((array) config('dangerous_goods.languages'))]`
    - `version_number`: `['nullable', 'string', 'regex:/^\d+(\.\d+){0,2}$/', 'max:12']`
    - `revision_date`: `['required', 'date']`
    - `effective_date`: `['nullable', 'date', 'after_or_equal:revision_date']`
    - `reach_compliant`: `['sometimes', 'boolean']`
    - `opchim_compliant`: `['sometimes', 'boolean']`
    - `is_extended_sds`: `['sometimes', 'boolean']`
    - `change_summary`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\SdsRevisionResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `version_number`: `$this->version_number`
  - `revision_date`: `$this->revision_date->toDateString()`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `language`: `$this->language`
  - `file_name`: `$this->file_name`
  - `file_hash_sha256`: `$this->file_hash_sha256`
  - `reach_compliant`: `$this->reach_compliant`
  - `opchim_compliant`: `$this->opchim_compliant`
  - `is_extended_sds`: `$this->is_extended_sds`
  - `change_summary`: `$this->change_summary`
  - `status`: `$this->status->value`
  - `published_by_user_id`: `$this->published_by_user_id`
  - `published_at`: `$this->published_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sds-deliveries`

- **Route Name**: `adr.deliveries.index`
- **Action**: `Modules\DangerousGoods\Http\Controllers\SdsDeliveryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\LedgerFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', Rule::enum(DeliveryStatus::class)]`
    - `trigger`: `['nullable', Rule::enum(SdsTrigger::class)]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `format`: `['nullable', Rule::in(['csv', 'pdf'])]`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`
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

### `GET|HEAD /api/v1/sds-deliveries/export`

- **Route Name**: `adr.deliveries.export`
- **Action**: `Modules\DangerousGoods\Http\Controllers\SdsDeliveryController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\LedgerFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', Rule::enum(DeliveryStatus::class)]`
    - `trigger`: `['nullable', Rule::enum(SdsTrigger::class)]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `format`: `['nullable', Rule::in(['csv', 'pdf'])]`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`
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

### `POST /api/v1/sds-deliveries/manual-send`

- **Route Name**: `adr.deliveries.manual-send`
- **Action**: `Modules\DangerousGoods\Http\Controllers\SdsDeliveryController@manualSend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\ManualSdsSendRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `revision_id`: `['nullable', 'uuid', Rule::exists('sds_document_revisions', 'id')->where('tenant_id', $tenantId)]`
    - `language`: `['nullable', 'string', Rule::in((array) config('dangerous_goods.languages'))]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\SdsDeliveryResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `product_id`: `$this->product_id`
  - `sds_document_revision_id`: `$this->sds_document_revision_id`
  - `revision_version`: `$this->relationLoaded('revision') ? $this->revision?->version_number : null`
  - `trigger_type`: `$this->trigger_type->value`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id`
  - `recipient_email`: `$this->recipient_email`
  - `recipient_pec`: `$this->recipient_pec`
  - `dispatch_channel`: `$this->dispatch_channel->value`
  - `language_sent`: `$this->language_sent`
  - `sds_sha256_snapshot`: `$this->sds_sha256_snapshot`
  - `delivery_status`: `$this->delivery_status->value`
  - `provider_message_id`: `$this->provider_message_id`
  - `error_message`: `$this->error_message`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'revision'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sds-revisions/{id}/audience`

- **Route Name**: `adr.sds.audience`
- **Action**: `Modules\DangerousGoods\Http\Controllers\SdsRevisionController@audience`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->audience($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sds-revisions/{id}/publish`

- **Route Name**: `adr.sds.publish`
- **Action**: `Modules\DangerousGoods\Http\Controllers\SdsRevisionController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:dangerous_goods`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DangerousGoods\Http\Requests\PublishSdsRevisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `confirm`: `['required', 'accepted']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DangerousGoods\Http\Resources\SdsRevisionResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `version_number`: `$this->version_number`
  - `revision_date`: `$this->revision_date->toDateString()`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `language`: `$this->language`
  - `file_name`: `$this->file_name`
  - `file_hash_sha256`: `$this->file_hash_sha256`
  - `reach_compliant`: `$this->reach_compliant`
  - `opchim_compliant`: `$this->opchim_compliant`
  - `is_extended_sds`: `$this->is_extended_sds`
  - `change_summary`: `$this->change_summary`
  - `status`: `$this->status->value`
  - `published_by_user_id`: `$this->published_by_user_id`
  - `published_at`: `$this->published_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

