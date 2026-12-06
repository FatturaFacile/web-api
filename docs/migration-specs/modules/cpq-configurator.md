# Modulo: CPQ CONFIGURATOR

Totale endpoint: **40**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `PUT` | `/api/v1/cpq-configurator/characteristics/{id}` | `api.v1.cpq-configurator.characteristics.update` | `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `DELETE` | `/api/v1/cpq-configurator/characteristics/{id}` | `api.v1.cpq-configurator.characteristics.destroy` | `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/characteristics/{id}/options` | `api.v1.cpq-configurator.options.store` | `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@storeOption` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/instances` | `api.v1.cpq-configurator.instances.index` | `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/instances/{id}` | `api.v1.cpq-configurator.instances.show` | `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/instances/{id}/production-orders` | `api.v1.cpq-configurator.instances.production-orders.index` | `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@handOffs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/instances/{id}/production-orders` | `api.v1.cpq-configurator.instances.production-orders.store` | `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@handOff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/instances/{id}/proposal` | `api.v1.cpq-configurator.instances.proposal` | `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@instanceProposal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/instances/{id}/proposal/pdf` | `api.v1.cpq-configurator.instances.proposal-pdf` | `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@instanceProposalPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/models` | `api.v1.cpq-configurator.models.index` | `Modules\CpqConfigurator\Http\Controllers\ModelController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/models` | `api.v1.cpq-configurator.models.store` | `Modules\CpqConfigurator\Http\Controllers\ModelController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/models/{id}` | `api.v1.cpq-configurator.models.show` | `Modules\CpqConfigurator\Http\Controllers\ModelController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `PUT` | `/api/v1/cpq-configurator/models/{id}` | `api.v1.cpq-configurator.models.update` | `Modules\CpqConfigurator\Http\Controllers\ModelController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `DELETE` | `/api/v1/cpq-configurator/models/{id}` | `api.v1.cpq-configurator.models.destroy` | `Modules\CpqConfigurator\Http\Controllers\ModelController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/archive` | `api.v1.cpq-configurator.models.archive` | `Modules\CpqConfigurator\Http\Controllers\ModelController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/characteristics` | `api.v1.cpq-configurator.characteristics.store` | `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/confirm` | `api.v1.cpq-configurator.models.confirm` | `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/models/{id}/diagnostics` | `api.v1.cpq-configurator.models.diagnostics` | `Modules\CpqConfigurator\Http\Controllers\ModelController@diagnostics` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/evaluate` | `api.v1.cpq-configurator.models.evaluate` | `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator,read` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/expression-check` | `api.v1.cpq-configurator.models.expression-check` | `Modules\CpqConfigurator\Http\Controllers\ModelController@checkExpression` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator,read` |
| `GET|HEAD` | `/api/v1/cpq-configurator/models/{id}/pricing-formulas` | `api.v1.cpq-configurator.pricing-formulas.index` | `Modules\CpqConfigurator\Http\Controllers\PricingFormulaController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/pricing-formulas` | `api.v1.cpq-configurator.pricing-formulas.store` | `Modules\CpqConfigurator\Http\Controllers\PricingFormulaController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/proposal` | `api.v1.cpq-configurator.models.proposal` | `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@proposal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator,read` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/publish` | `api.v1.cpq-configurator.models.publish` | `Modules\CpqConfigurator\Http\Controllers\ModelController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/models/{id}/routing-mappings` | `api.v1.cpq-configurator.routing-mappings.index` | `Modules\CpqConfigurator\Http\Controllers\RoutingMappingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/routing-mappings` | `api.v1.cpq-configurator.routing-mappings.store` | `Modules\CpqConfigurator\Http\Controllers\RoutingMappingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/models/{id}/rules` | `api.v1.cpq-configurator.rules.index` | `Modules\CpqConfigurator\Http\Controllers\RuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/rules` | `api.v1.cpq-configurator.rules.store` | `Modules\CpqConfigurator\Http\Controllers\RuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `GET|HEAD` | `/api/v1/cpq-configurator/models/{id}/superbom-mappings` | `api.v1.cpq-configurator.superbom-mappings.index` | `Modules\CpqConfigurator\Http\Controllers\BomMappingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `POST` | `/api/v1/cpq-configurator/models/{id}/superbom-mappings` | `api.v1.cpq-configurator.superbom-mappings.store` | `Modules\CpqConfigurator\Http\Controllers\BomMappingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `PUT` | `/api/v1/cpq-configurator/options/{id}` | `api.v1.cpq-configurator.options.update` | `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@updateOption` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `DELETE` | `/api/v1/cpq-configurator/options/{id}` | `api.v1.cpq-configurator.options.destroy` | `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@destroyOption` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `PUT` | `/api/v1/cpq-configurator/pricing-formulas/{id}` | `api.v1.cpq-configurator.pricing-formulas.update` | `Modules\CpqConfigurator\Http\Controllers\PricingFormulaController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `DELETE` | `/api/v1/cpq-configurator/pricing-formulas/{id}` | `api.v1.cpq-configurator.pricing-formulas.destroy` | `Modules\CpqConfigurator\Http\Controllers\PricingFormulaController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `PUT` | `/api/v1/cpq-configurator/routing-mappings/{id}` | `api.v1.cpq-configurator.routing-mappings.update` | `Modules\CpqConfigurator\Http\Controllers\RoutingMappingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `DELETE` | `/api/v1/cpq-configurator/routing-mappings/{id}` | `api.v1.cpq-configurator.routing-mappings.destroy` | `Modules\CpqConfigurator\Http\Controllers\RoutingMappingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `PUT` | `/api/v1/cpq-configurator/rules/{id}` | `api.v1.cpq-configurator.rules.update` | `Modules\CpqConfigurator\Http\Controllers\RuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `DELETE` | `/api/v1/cpq-configurator/rules/{id}` | `api.v1.cpq-configurator.rules.destroy` | `Modules\CpqConfigurator\Http\Controllers\RuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `PUT` | `/api/v1/cpq-configurator/superbom-mappings/{id}` | `api.v1.cpq-configurator.superbom-mappings.update` | `Modules\CpqConfigurator\Http\Controllers\BomMappingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |
| `DELETE` | `/api/v1/cpq-configurator/superbom-mappings/{id}` | `api.v1.cpq-configurator.superbom-mappings.destroy` | `Modules\CpqConfigurator\Http\Controllers\BomMappingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `PUT /api/v1/cpq-configurator/characteristics/{id}`

- **Route Name**: `api.v1.cpq-configurator.characteristics.update`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\CharacteristicRequest`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[a-z][a-z0-9_]*$/', $this->uniqueInModel(CpqCharacteristic::class, $this->modelIdOf(CpqCharacteristic::class))]`
    - `step_code`: `['nullable', 'string', 'max:40']`
    - `type`: `[$presence, Rule::in(CpqCharacteristic::Types)]`
    - `unit`: `['nullable', 'string', 'max:20']`
    - `range_min`: `['nullable', 'numeric']`
    - `range_max`: `['nullable', 'numeric', 'gte:range_min']`
    - `range_step`: `['nullable', 'numeric', 'gt:0']`
    - `default_value`: `['nullable', 'string', 'max:100']`
    - `is_required`: `['sometimes', 'boolean']`
    - `part_number`: `['nullable', 'array']`
    - `part_number.position`: `['nullable', 'integer', 'min:1', 'max:30']`
    - `part_number.prefix`: `['nullable', 'string', 'max:6']`
    - `part_number.true_code`: `['nullable', 'string', 'max:12']`
    - `part_number.false_code`: `['nullable', 'string', 'max:12']`
    - `visual`: `['nullable', 'array']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->saveCharacteristic()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/cpq-configurator/characteristics/{id}`

- **Route Name**: `api.v1.cpq-configurator.characteristics.destroy`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', CpqModel::query(`
- **Service / Action Calls**: `$this->models->deleteChild()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/cpq-configurator/characteristics/{id}/options`

- **Route Name**: `api.v1.cpq-configurator.options.store`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@storeOption`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\OptionRequest`
  - **Regole**:
    - `code`: `[$this->presence(), 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('cpq_characteristic_options', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('characteristic_id', $characteristicId)->whereNull('deleted_at')->ignore($this->isMethod('POST') ? null : $this->route('id'))]`
    - `part_number_code`: `['nullable', 'string', 'max:12', 'regex:/^[A-Za-z0-9]+$/']`
    - `is_default`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `properties`: `['nullable', 'array']`
    - `visual`: `['nullable', 'array']`
    - `visual.layer`: `['nullable', 'string', 'max:30']`
    - `visual.shape`: `['nullable', 'string', 'max:30']`
    - `visual.color`: `['nullable', 'string', 'max:20']`
    - `visual.z`: `['nullable', 'integer', 'min:0', 'max:1000']`
    - `visual.slot`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', CpqModel::query(`
- **Service / Action Calls**: `$this->models->saveOption()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq-configurator/instances`

- **Route Name**: `api.v1.cpq-configurator.instances.index`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `model_id`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqInstanceResource`
  - `__raw__`: `$data + ['industrial_cost' => $this->industrial_cost, 'margin_amount' => $this->margin_amount, 'margin_percent' => $this->margin_percent, 'snapshot' => $snapshot]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CpqConfiguredInstance::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq-configurator/instances/{id}`

- **Route Name**: `api.v1.cpq-configurator.instances.show`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqInstanceResource`
  - `__raw__`: `$data + ['industrial_cost' => $this->industrial_cost, 'margin_amount' => $this->margin_amount, 'margin_percent' => $this->margin_percent, 'snapshot' => $snapshot]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $instance`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq-configurator/instances/{id}/production-orders`

- **Route Name**: `api.v1.cpq-configurator.instances.production-orders.index`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@handOffs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqHandoffResource`
  - `id`: `$this->id`
  - `instance_id`: `$this->instance_id`
  - `production_order_id`: `$this->production_order_id`
  - `order_number`: `$order?->order_number`
  - `order_status`: `$order?->status`
  - `sales_order_id`: `$this->sales_order_id`
  - `quote_id`: `$this->quote_id`
  - `quantity`: `$this->quantity`
  - `planned_start_date`: `$this->planned_start_date?->toDateString()`
  - `planned_end_date`: `$this->planned_end_date?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $instance`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq-configurator/instances/{id}/production-orders`

- **Route Name**: `api.v1.cpq-configurator.instances.production-orders.store`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@handOff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\ProductionHandoffRequest`
  - **Regole**:
    - `quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `planned_start_date`: `['nullable', 'date']`
    - `planned_end_date`: `['nullable', 'date', 'after_or_equal:planned_start_date']`
    - `sales_order_id`: `['nullable', 'uuid', $this->tenantOwns('sales_orders')]`
    - `quote_id`: `['nullable', 'uuid', $this->tenantOwns('quotes')]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqHandoffResource`
  - `id`: `$this->id`
  - `instance_id`: `$this->instance_id`
  - `production_order_id`: `$this->production_order_id`
  - `order_number`: `$order?->order_number`
  - `order_status`: `$order?->status`
  - `sales_order_id`: `$this->sales_order_id`
  - `quote_id`: `$this->quote_id`
  - `quantity`: `$this->quantity`
  - `planned_start_date`: `$this->planned_start_date?->toDateString()`
  - `planned_end_date`: `$this->planned_end_date?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'produce', $instance`
- **Service / Action Calls**: `$this->handoffs->handOff()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq-configurator/instances/{id}/proposal`

- **Route Name**: `api.v1.cpq-configurator.instances.proposal`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@instanceProposal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['dossier' => $dossier, 'html' => $this->renderer->html($dossier)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->renderer->html()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq-configurator/instances/{id}/proposal/pdf`

- **Route Name**: `api.v1.cpq-configurator.instances.proposal-pdf`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@instanceProposalPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->renderer->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq-configurator/models`

- **Route Name**: `api.v1.cpq-configurator.models.index`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ModelController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CpqModel::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq-configurator/models`

- **Route Name**: `api.v1.cpq-configurator.models.store`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ModelController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\CpqModelRequest`
  - `prepareForValidation()`: `$this->merge(array_filter(['code' => is_string($this->input('code')) ? strtoupper(trim($this->input('code'))) : null, 'part_number_prefix' => is_string($this->input('part_number_prefix')) ? strtoupper(trim($this->input('part_number_prefix'))) : null], static fn(?string $value): bool => $value !== null));`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('cpq_models', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `base_price`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `base_cost`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `base_lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `target_margin_percent`: `['nullable', 'numeric', 'min:0', 'max:99.99']`
    - `max_discount_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `part_number_prefix`: `[$presence, 'string', 'max:12', 'regex:/^[A-Za-z0-9]+$/']`
    - `steps`: `['sometimes', 'nullable', 'array', 'max:30']`
    - `steps.*.code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', 'distinct']`
    - `steps.*.title`: `['required', 'array']`
    - `steps.*.description`: `['nullable', 'array']`
    - `visual_base`: `['sometimes', 'nullable', 'array']`
    - `proposal_texts`: `['sometimes', 'nullable', 'array']`
    - `proposal_texts.validity_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `proposal_texts.title`: `['nullable', 'array']`
    - `proposal_texts.intro`: `['nullable', 'array']`
    - `proposal_texts.warranty`: `['nullable', 'array']`
    - `proposal_texts.terms`: `['nullable', 'array']`
    - `proposal_texts.delivery`: `['nullable', 'array']`
    - `proposal_texts.installation`: `['nullable', 'array']`
    - `proposal_texts.dimensional_notes`: `['nullable', 'array', 'max:30']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', CpqModel::class`
- **Service / Action Calls**: `$this->models->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq-configurator/models/{id}`

- **Route Name**: `api.v1.cpq-configurator.models.show`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ModelController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $model`
- **Eager Loading (`with`/`load`)**: `['characteristics.options', 'rules', 'bomMappings', 'routingMappings', 'pricingFormulas']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/cpq-configurator/models/{id}`

- **Route Name**: `api.v1.cpq-configurator.models.update`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ModelController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\CpqModelRequest`
  - `prepareForValidation()`: `$this->merge(array_filter(['code' => is_string($this->input('code')) ? strtoupper(trim($this->input('code'))) : null, 'part_number_prefix' => is_string($this->input('part_number_prefix')) ? strtoupper(trim($this->input('part_number_prefix'))) : null], static fn(?string $value): bool => $value !== null));`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('cpq_models', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `base_price`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `base_cost`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `base_lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `target_margin_percent`: `['nullable', 'numeric', 'min:0', 'max:99.99']`
    - `max_discount_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `part_number_prefix`: `[$presence, 'string', 'max:12', 'regex:/^[A-Za-z0-9]+$/']`
    - `steps`: `['sometimes', 'nullable', 'array', 'max:30']`
    - `steps.*.code`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', 'distinct']`
    - `steps.*.title`: `['required', 'array']`
    - `steps.*.description`: `['nullable', 'array']`
    - `visual_base`: `['sometimes', 'nullable', 'array']`
    - `proposal_texts`: `['sometimes', 'nullable', 'array']`
    - `proposal_texts.validity_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `proposal_texts.title`: `['nullable', 'array']`
    - `proposal_texts.intro`: `['nullable', 'array']`
    - `proposal_texts.warranty`: `['nullable', 'array']`
    - `proposal_texts.terms`: `['nullable', 'array']`
    - `proposal_texts.delivery`: `['nullable', 'array']`
    - `proposal_texts.installation`: `['nullable', 'array']`
    - `proposal_texts.dimensional_notes`: `['nullable', 'array', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/cpq-configurator/models/{id}`

- **Route Name**: `api.v1.cpq-configurator.models.destroy`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ModelController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/cpq-configurator/models/{id}/archive`

- **Route Name**: `api.v1.cpq-configurator.models.archive`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ModelController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->archive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq-configurator/models/{id}/characteristics`

- **Route Name**: `api.v1.cpq-configurator.characteristics.store`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\CharacteristicRequest`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[a-z][a-z0-9_]*$/', $this->uniqueInModel(CpqCharacteristic::class, $this->modelIdOf(CpqCharacteristic::class))]`
    - `step_code`: `['nullable', 'string', 'max:40']`
    - `type`: `[$presence, Rule::in(CpqCharacteristic::Types)]`
    - `unit`: `['nullable', 'string', 'max:20']`
    - `range_min`: `['nullable', 'numeric']`
    - `range_max`: `['nullable', 'numeric', 'gte:range_min']`
    - `range_step`: `['nullable', 'numeric', 'gt:0']`
    - `default_value`: `['nullable', 'string', 'max:100']`
    - `is_required`: `['sometimes', 'boolean']`
    - `part_number`: `['nullable', 'array']`
    - `part_number.position`: `['nullable', 'integer', 'min:1', 'max:30']`
    - `part_number.prefix`: `['nullable', 'string', 'max:6']`
    - `part_number.true_code`: `['nullable', 'string', 'max:12']`
    - `part_number.false_code`: `['nullable', 'string', 'max:12']`
    - `visual`: `['nullable', 'array']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->saveCharacteristic()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/cpq-configurator/models/{id}/confirm`

- **Route Name**: `api.v1.cpq-configurator.models.confirm`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\EvaluateRequest`
  - **Regole**:
    - `selections`: `['present', 'array', 'max:200']`
    - `quantity`: `['sometimes', 'numeric', 'gt:0', 'max:1000000']`
    - `discount_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `customer_reference`: `['nullable', 'string', 'max:190']`
    - `include_breakdown`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqInstanceResource`
  - `__raw__`: `$data + ['industrial_cost' => $this->industrial_cost, 'margin_amount' => $this->margin_amount, 'margin_percent' => $this->margin_percent, 'snapshot' => $snapshot]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->confirmation->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq-configurator/models/{id}/diagnostics`

- **Route Name**: `api.v1.cpq-configurator.models.diagnostics`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ModelController@diagnostics`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['ok' => array_filter($issues, static fn(array $issue): bool => $issue['severity'] === 'error') === [], 'issues' => $issues]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->diagnostics()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq-configurator/models/{id}/evaluate`

- **Route Name**: `api.v1.cpq-configurator.models.evaluate`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\EvaluateRequest`
  - **Regole**:
    - `selections`: `['present', 'array', 'max:200']`
    - `quantity`: `['sometimes', 'numeric', 'gt:0', 'max:1000000']`
    - `discount_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `customer_reference`: `['nullable', 'string', 'max:190']`
    - `include_breakdown`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->visible($request, $result)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->evaluator->evaluateModel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq-configurator/models/{id}/expression-check`

- **Route Name**: `api.v1.cpq-configurator.models.expression-check`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ModelController@checkExpression`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\ExpressionCheckRequest`
  - **Regole**:
    - `expression`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->diagnostics->inspect((string) $request->validated('expression'), $known, $definition['characteristics'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->loader->load()`, `$this->diagnostics->derivedNames()`, `$this->diagnostics->inspect()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq-configurator/models/{id}/pricing-formulas`

- **Route Name**: `api.v1.cpq-configurator.pricing-formulas.index`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\PricingFormulaController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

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

### `POST /api/v1/cpq-configurator/models/{id}/pricing-formulas`

- **Route Name**: `api.v1.cpq-configurator.pricing-formulas.store`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\PricingFormulaController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\PricingFormulaRequest`
  - **Regole**:
    - `code`: `[$this->presence(), 'string', 'max:60', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueInModel(CpqPricingFormula::class, $this->modelIdOf(CpqPricingFormula::class))]`
    - `effect`: `[$this->presence(), Rule::in(CpqPricingFormula::Effects)]`
    - `condition_expression`: `['nullable', 'string', 'max:2000']`
    - `formula`: `[$this->presence(), 'string', 'max:2000']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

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

### `POST /api/v1/cpq-configurator/models/{id}/proposal`

- **Route Name**: `api.v1.cpq-configurator.models.proposal`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ConfigurationController@proposal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\EvaluateRequest`
  - **Regole**:
    - `selections`: `['present', 'array', 'max:200']`
    - `quantity`: `['sometimes', 'numeric', 'gt:0', 'max:1000000']`
    - `discount_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `customer_reference`: `['nullable', 'string', 'max:190']`
    - `include_breakdown`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['dossier' => $dossier, 'html' => $this->renderer->html($dossier)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->forSelections()`, `$this->renderer->html()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq-configurator/models/{id}/publish`

- **Route Name**: `api.v1.cpq-configurator.models.publish`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\ModelController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->publish()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq-configurator/models/{id}/routing-mappings`

- **Route Name**: `api.v1.cpq-configurator.routing-mappings.index`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\RoutingMappingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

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

### `POST /api/v1/cpq-configurator/models/{id}/routing-mappings`

- **Route Name**: `api.v1.cpq-configurator.routing-mappings.store`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\RoutingMappingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\RoutingMappingRequest`
  - **Regole**:
    - `code`: `[$this->presence(), 'string', 'max:60', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueInModel(CpqRoutingMapping::class, $this->modelIdOf(CpqRoutingMapping::class))]`
    - `work_center`: `[$this->presence(), 'string', 'max:50']`
    - `condition_expression`: `['nullable', 'string', 'max:2000']`
    - `setup_hours_formula`: `['sometimes', 'string', 'max:2000']`
    - `run_hours_formula`: `['sometimes', 'string', 'max:2000']`
    - `hourly_rate`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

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

### `GET|HEAD /api/v1/cpq-configurator/models/{id}/rules`

- **Route Name**: `api.v1.cpq-configurator.rules.index`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\RuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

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

### `POST /api/v1/cpq-configurator/models/{id}/rules`

- **Route Name**: `api.v1.cpq-configurator.rules.store`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\RuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\RuleRequest`
  - **Regole**:
    - `code`: `[$this->presence(), 'string', 'max:60', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueInModel(CpqConstraintRule::class, $this->modelIdOf(CpqConstraintRule::class))]`
    - `rule_type`: `[$this->presence(), Rule::in(CpqConstraintRule::Types)]`
    - `condition_expression`: `['nullable', 'string', 'max:2000']`
    - `target_characteristic`: `['nullable', 'string', 'max:40']`
    - `target_options`: `['nullable', 'array', 'max:100']`
    - `target_options.*`: `['string', 'max:40']`
    - `forced_value`: `['nullable']`
    - `params`: `['nullable', 'array']`
    - `severity`: `['sometimes', Rule::in(CpqConstraintRule::Severities)]`
    - `priority`: `['sometimes', 'integer', 'min:0', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`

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

### `GET|HEAD /api/v1/cpq-configurator/models/{id}/superbom-mappings`

- **Route Name**: `api.v1.cpq-configurator.superbom-mappings.index`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\BomMappingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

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

### `POST /api/v1/cpq-configurator/models/{id}/superbom-mappings`

- **Route Name**: `api.v1.cpq-configurator.superbom-mappings.store`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\BomMappingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\BomMappingRequest`
  - **Regole**:
    - `code`: `[$this->presence(), 'string', 'max:60', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueInModel(CpqSuperBomMapping::class, $this->modelIdOf(CpqSuperBomMapping::class))]`
    - `item_code`: `[$this->presence(), 'string', 'max:50']`
    - `uom`: `['sometimes', 'string', 'max:20']`
    - `condition_expression`: `['nullable', 'string', 'max:2000']`
    - `quantity_formula`: `['sometimes', 'string', 'max:2000']`
    - `unit_cost`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `unit_cost_formula`: `['nullable', 'string', 'max:2000']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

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

### `PUT /api/v1/cpq-configurator/options/{id}`

- **Route Name**: `api.v1.cpq-configurator.options.update`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@updateOption`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\OptionRequest`
  - **Regole**:
    - `code`: `[$this->presence(), 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('cpq_characteristic_options', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('characteristic_id', $characteristicId)->whereNull('deleted_at')->ignore($this->isMethod('POST') ? null : $this->route('id'))]`
    - `part_number_code`: `['nullable', 'string', 'max:12', 'regex:/^[A-Za-z0-9]+$/']`
    - `is_default`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `properties`: `['nullable', 'array']`
    - `visual`: `['nullable', 'array']`
    - `visual.layer`: `['nullable', 'string', 'max:30']`
    - `visual.shape`: `['nullable', 'string', 'max:30']`
    - `visual.color`: `['nullable', 'string', 'max:20']`
    - `visual.z`: `['nullable', 'integer', 'min:0', 'max:1000']`
    - `visual.slot`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CpqConfigurator\Http\Resources\CpqRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', CpqModel::query(`
- **Service / Action Calls**: `$this->models->saveOption()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/cpq-configurator/options/{id}`

- **Route Name**: `api.v1.cpq-configurator.options.destroy`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\CharacteristicController@destroyOption`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', CpqModel::query(`
- **Service / Action Calls**: `$this->models->deleteChild()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `PUT /api/v1/cpq-configurator/pricing-formulas/{id}`

- **Route Name**: `api.v1.cpq-configurator.pricing-formulas.update`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\PricingFormulaController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\PricingFormulaRequest`
  - **Regole**:
    - `code`: `[$this->presence(), 'string', 'max:60', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueInModel(CpqPricingFormula::class, $this->modelIdOf(CpqPricingFormula::class))]`
    - `effect`: `[$this->presence(), Rule::in(CpqPricingFormula::Effects)]`
    - `condition_expression`: `['nullable', 'string', 'max:2000']`
    - `formula`: `[$this->presence(), 'string', 'max:2000']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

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

### `DELETE /api/v1/cpq-configurator/pricing-formulas/{id}`

- **Route Name**: `api.v1.cpq-configurator.pricing-formulas.destroy`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\PricingFormulaController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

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

### `PUT /api/v1/cpq-configurator/routing-mappings/{id}`

- **Route Name**: `api.v1.cpq-configurator.routing-mappings.update`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\RoutingMappingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\RoutingMappingRequest`
  - **Regole**:
    - `code`: `[$this->presence(), 'string', 'max:60', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueInModel(CpqRoutingMapping::class, $this->modelIdOf(CpqRoutingMapping::class))]`
    - `work_center`: `[$this->presence(), 'string', 'max:50']`
    - `condition_expression`: `['nullable', 'string', 'max:2000']`
    - `setup_hours_formula`: `['sometimes', 'string', 'max:2000']`
    - `run_hours_formula`: `['sometimes', 'string', 'max:2000']`
    - `hourly_rate`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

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

### `DELETE /api/v1/cpq-configurator/routing-mappings/{id}`

- **Route Name**: `api.v1.cpq-configurator.routing-mappings.destroy`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\RoutingMappingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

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

### `PUT /api/v1/cpq-configurator/rules/{id}`

- **Route Name**: `api.v1.cpq-configurator.rules.update`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\RuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\RuleRequest`
  - **Regole**:
    - `code`: `[$this->presence(), 'string', 'max:60', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueInModel(CpqConstraintRule::class, $this->modelIdOf(CpqConstraintRule::class))]`
    - `rule_type`: `[$this->presence(), Rule::in(CpqConstraintRule::Types)]`
    - `condition_expression`: `['nullable', 'string', 'max:2000']`
    - `target_characteristic`: `['nullable', 'string', 'max:40']`
    - `target_options`: `['nullable', 'array', 'max:100']`
    - `target_options.*`: `['string', 'max:40']`
    - `forced_value`: `['nullable']`
    - `params`: `['nullable', 'array']`
    - `severity`: `['sometimes', Rule::in(CpqConstraintRule::Severities)]`
    - `priority`: `['sometimes', 'integer', 'min:0', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`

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

### `DELETE /api/v1/cpq-configurator/rules/{id}`

- **Route Name**: `api.v1.cpq-configurator.rules.destroy`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\RuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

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

### `PUT /api/v1/cpq-configurator/superbom-mappings/{id}`

- **Route Name**: `api.v1.cpq-configurator.superbom-mappings.update`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\BomMappingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CpqConfigurator\Http\Requests\BomMappingRequest`
  - **Regole**:
    - `code`: `[$this->presence(), 'string', 'max:60', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueInModel(CpqSuperBomMapping::class, $this->modelIdOf(CpqSuperBomMapping::class))]`
    - `item_code`: `[$this->presence(), 'string', 'max:50']`
    - `uom`: `['sometimes', 'string', 'max:20']`
    - `condition_expression`: `['nullable', 'string', 'max:2000']`
    - `quantity_formula`: `['sometimes', 'string', 'max:2000']`
    - `unit_cost`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `unit_cost_formula`: `['nullable', 'string', 'max:2000']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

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

### `DELETE /api/v1/cpq-configurator/superbom-mappings/{id}`

- **Route Name**: `api.v1.cpq-configurator.superbom-mappings.destroy`
- **Action**: `Modules\CpqConfigurator\Http\Controllers\BomMappingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_configurator`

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

