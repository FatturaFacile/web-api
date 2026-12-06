# Modulo: CONFIGURATOR

Totale endpoint: **29**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/configurator/configurations` | `api.v1.configurator.configurations.index` | `Modules\Configurator\Http\Controllers\ConfigurationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/configurations` | `api.v1.configurator.configurations.store` | `Modules\Configurator\Http\Controllers\ConfigurationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `GET|HEAD` | `/api/v1/configurator/configurations/{id}` | `api.v1.configurator.configurations.show` | `Modules\Configurator\Http\Controllers\ConfigurationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `PUT` | `/api/v1/configurator/configurations/{id}` | `api.v1.configurator.configurations.update` | `Modules\Configurator\Http\Controllers\ConfigurationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `DELETE` | `/api/v1/configurator/configurations/{id}` | `api.v1.configurator.configurations.destroy` | `Modules\Configurator\Http\Controllers\ConfigurationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/configurations/{id}/approve` | `api.v1.configurator.configurations.approve` | `Modules\Configurator\Http\Controllers\ConfigurationController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/configurations/{id}/convert-to-quote` | `api.v1.configurator.configurations.convert-to-quote` | `Modules\Configurator\Http\Controllers\ConfigurationController@convertToQuote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/configurations/{id}/reject` | `api.v1.configurator.configurations.reject` | `Modules\Configurator\Http\Controllers\ConfigurationController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/configurations/{id}/request-approval` | `api.v1.configurator.configurations.request-approval` | `Modules\Configurator\Http\Controllers\ConfigurationController@requestApproval` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/configurations/{id}/validate` | `api.v1.configurator.configurations.validate` | `Modules\Configurator\Http\Controllers\ConfigurationController@validateConfiguration` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `PUT` | `/api/v1/configurator/groups/{id}` | `api.v1.configurator.groups.update` | `Modules\Configurator\Http\Controllers\GroupController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `DELETE` | `/api/v1/configurator/groups/{id}` | `api.v1.configurator.groups.destroy` | `Modules\Configurator\Http\Controllers\GroupController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/groups/{id}/options` | `api.v1.configurator.options.store` | `Modules\Configurator\Http\Controllers\OptionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `GET|HEAD` | `/api/v1/configurator/models` | `api.v1.configurator.models.index` | `Modules\Configurator\Http\Controllers\ModelController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/models` | `api.v1.configurator.models.store` | `Modules\Configurator\Http\Controllers\ModelController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `GET|HEAD` | `/api/v1/configurator/models/{id}` | `api.v1.configurator.models.show` | `Modules\Configurator\Http\Controllers\ModelController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `PUT` | `/api/v1/configurator/models/{id}` | `api.v1.configurator.models.update` | `Modules\Configurator\Http\Controllers\ModelController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `DELETE` | `/api/v1/configurator/models/{id}` | `api.v1.configurator.models.destroy` | `Modules\Configurator\Http\Controllers\ModelController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/models/{id}/archive` | `api.v1.configurator.models.archive` | `Modules\Configurator\Http\Controllers\ModelController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/models/{id}/evaluate` | `api.v1.configurator.models.evaluate` | `Modules\Configurator\Http\Controllers\ModelController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/models/{id}/groups` | `api.v1.configurator.groups.store` | `Modules\Configurator\Http\Controllers\GroupController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/models/{id}/publish` | `api.v1.configurator.models.publish` | `Modules\Configurator\Http\Controllers\ModelController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `GET|HEAD` | `/api/v1/configurator/models/{id}/rule-check` | `api.v1.configurator.models.rule-check` | `Modules\Configurator\Http\Controllers\ModelController@ruleCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `GET|HEAD` | `/api/v1/configurator/models/{id}/rules` | `api.v1.configurator.rules.index` | `Modules\Configurator\Http\Controllers\RuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `POST` | `/api/v1/configurator/models/{id}/rules` | `api.v1.configurator.rules.store` | `Modules\Configurator\Http\Controllers\RuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `PUT` | `/api/v1/configurator/options/{id}` | `api.v1.configurator.options.update` | `Modules\Configurator\Http\Controllers\OptionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `DELETE` | `/api/v1/configurator/options/{id}` | `api.v1.configurator.options.destroy` | `Modules\Configurator\Http\Controllers\OptionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `PUT` | `/api/v1/configurator/rules/{id}` | `api.v1.configurator.rules.update` | `Modules\Configurator\Http\Controllers\RuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |
| `DELETE` | `/api/v1/configurator/rules/{id}` | `api.v1.configurator.rules.destroy` | `Modules\Configurator\Http\Controllers\RuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/configurator/configurations`

- **Route Name**: `api.v1.configurator.configurations.index`
- **Action**: `Modules\Configurator\Http\Controllers\ConfigurationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `model_id`
  - `contact_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Configurator\Http\Resources\ProductConfigurationResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model`: `$this->whenLoaded('configurableModel', fn(): array => ['id' => $this->configurableModel->id, 'code' => $this->configurableModel->code, 'name' => $this->configurableModel->name, 'version' => $this->configurableModel->version])`
  - `number`: `$this->number`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): ?array => $this->contact === null ? null : ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `price_list_id`: `$this->price_list_id`
  - `quantity`: `$this->quantity`
  - `discount_percent`: `$this->discount_percent`
  - `currency`: `$this->currency`
  - `selections`: `$this->selections ?? []`
  - `pricing`: `$this->pricing`
  - `total_net`: `$this->total_net`
  - `total_cost`: `$this->total_cost`
  - `margin_percent`: `$this->margin_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `status`: `$this->status`
  - `model_version`: `$this->model_version`
  - `created_by`: `$this->created_by`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `approval_requested_by`: `$this->approval_requested_by`
  - `approval_requested_at`: `$this->approval_requested_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `quote_id`: `$this->quote_id`
  - `quote_number`: `$this->whenLoaded('quote', fn(): ?string => $this->quote?->quote_number)`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `snapshot`: `$this->when($request->routeIs('api.v1.configurator.configurations.show'), $this->snapshot)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ProductConfiguration::class`
- **Eager Loading (`with`/`load`)**: `['configurableModel', 'contact', 'quote']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/configurator/configurations`

- **Route Name**: `api.v1.configurator.configurations.store`
- **Action**: `Modules\Configurator\Http\Controllers\ConfigurationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\ConfigurationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `model_id`: `[$creating ? 'required' : 'prohibited', 'uuid', $this->tenantExists('cfg_models')]`
    - `name`: `['nullable', 'string', 'max:190']`
    - `selections`: `[$changing ? 'sometimes' : 'present', 'array', 'max:200']`
    - `selections.*.group`: `['required', 'string', 'max:40', 'distinct']`
    - `selections.*.options`: `['sometimes', 'array', 'max:200']`
    - `selections.*.options.*`: `['string', 'max:40']`
    - `selections.*.value`: `['nullable', 'numeric']`
    - `quantity`: `['sometimes', 'numeric', 'gt:0', 'max:99999999']`
    - `contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `price_list_id`: `['nullable', 'uuid', $this->tenantExists('price_lists')]`
    - `discount_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `apply_defaults`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ProductConfigurationResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model`: `$this->whenLoaded('configurableModel', fn(): array => ['id' => $this->configurableModel->id, 'code' => $this->configurableModel->code, 'name' => $this->configurableModel->name, 'version' => $this->configurableModel->version])`
  - `number`: `$this->number`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): ?array => $this->contact === null ? null : ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `price_list_id`: `$this->price_list_id`
  - `quantity`: `$this->quantity`
  - `discount_percent`: `$this->discount_percent`
  - `currency`: `$this->currency`
  - `selections`: `$this->selections ?? []`
  - `pricing`: `$this->pricing`
  - `total_net`: `$this->total_net`
  - `total_cost`: `$this->total_cost`
  - `margin_percent`: `$this->margin_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `status`: `$this->status`
  - `model_version`: `$this->model_version`
  - `created_by`: `$this->created_by`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `approval_requested_by`: `$this->approval_requested_by`
  - `approval_requested_at`: `$this->approval_requested_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `quote_id`: `$this->quote_id`
  - `quote_number`: `$this->whenLoaded('quote', fn(): ?string => $this->quote?->quote_number)`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `snapshot`: `$this->when($request->routeIs('api.v1.configurator.configurations.show'), $this->snapshot)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ProductConfiguration::class`
- **Service / Action Calls**: `$this->configurations->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/configurator/configurations/{id}`

- **Route Name**: `api.v1.configurator.configurations.show`
- **Action**: `Modules\Configurator\Http\Controllers\ConfigurationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Configurator\Http\Resources\ProductConfigurationResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model`: `$this->whenLoaded('configurableModel', fn(): array => ['id' => $this->configurableModel->id, 'code' => $this->configurableModel->code, 'name' => $this->configurableModel->name, 'version' => $this->configurableModel->version])`
  - `number`: `$this->number`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): ?array => $this->contact === null ? null : ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `price_list_id`: `$this->price_list_id`
  - `quantity`: `$this->quantity`
  - `discount_percent`: `$this->discount_percent`
  - `currency`: `$this->currency`
  - `selections`: `$this->selections ?? []`
  - `pricing`: `$this->pricing`
  - `total_net`: `$this->total_net`
  - `total_cost`: `$this->total_cost`
  - `margin_percent`: `$this->margin_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `status`: `$this->status`
  - `model_version`: `$this->model_version`
  - `created_by`: `$this->created_by`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `approval_requested_by`: `$this->approval_requested_by`
  - `approval_requested_at`: `$this->approval_requested_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `quote_id`: `$this->quote_id`
  - `quote_number`: `$this->whenLoaded('quote', fn(): ?string => $this->quote?->quote_number)`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `snapshot`: `$this->when($request->routeIs('api.v1.configurator.configurations.show'), $this->snapshot)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $configuration`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/configurator/configurations/{id}`

- **Route Name**: `api.v1.configurator.configurations.update`
- **Action**: `Modules\Configurator\Http\Controllers\ConfigurationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\ConfigurationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `model_id`: `[$creating ? 'required' : 'prohibited', 'uuid', $this->tenantExists('cfg_models')]`
    - `name`: `['nullable', 'string', 'max:190']`
    - `selections`: `[$changing ? 'sometimes' : 'present', 'array', 'max:200']`
    - `selections.*.group`: `['required', 'string', 'max:40', 'distinct']`
    - `selections.*.options`: `['sometimes', 'array', 'max:200']`
    - `selections.*.options.*`: `['string', 'max:40']`
    - `selections.*.value`: `['nullable', 'numeric']`
    - `quantity`: `['sometimes', 'numeric', 'gt:0', 'max:99999999']`
    - `contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `price_list_id`: `['nullable', 'uuid', $this->tenantExists('price_lists')]`
    - `discount_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `apply_defaults`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ProductConfigurationResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model`: `$this->whenLoaded('configurableModel', fn(): array => ['id' => $this->configurableModel->id, 'code' => $this->configurableModel->code, 'name' => $this->configurableModel->name, 'version' => $this->configurableModel->version])`
  - `number`: `$this->number`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): ?array => $this->contact === null ? null : ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `price_list_id`: `$this->price_list_id`
  - `quantity`: `$this->quantity`
  - `discount_percent`: `$this->discount_percent`
  - `currency`: `$this->currency`
  - `selections`: `$this->selections ?? []`
  - `pricing`: `$this->pricing`
  - `total_net`: `$this->total_net`
  - `total_cost`: `$this->total_cost`
  - `margin_percent`: `$this->margin_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `status`: `$this->status`
  - `model_version`: `$this->model_version`
  - `created_by`: `$this->created_by`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `approval_requested_by`: `$this->approval_requested_by`
  - `approval_requested_at`: `$this->approval_requested_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `quote_id`: `$this->quote_id`
  - `quote_number`: `$this->whenLoaded('quote', fn(): ?string => $this->quote?->quote_number)`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `snapshot`: `$this->when($request->routeIs('api.v1.configurator.configurations.show'), $this->snapshot)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $configuration`
- **Service / Action Calls**: `$this->configurations->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/configurator/configurations/{id}`

- **Route Name**: `api.v1.configurator.configurations.destroy`
- **Action**: `Modules\Configurator\Http\Controllers\ConfigurationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $configuration`
- **Service / Action Calls**: `$this->configurations->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/configurator/configurations/{id}/approve`

- **Route Name**: `api.v1.configurator.configurations.approve`
- **Action**: `Modules\Configurator\Http\Controllers\ConfigurationController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\ConfigurationDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `decision_notes`: `[$this->routeIs('api.v1.configurator.configurations.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ProductConfigurationResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model`: `$this->whenLoaded('configurableModel', fn(): array => ['id' => $this->configurableModel->id, 'code' => $this->configurableModel->code, 'name' => $this->configurableModel->name, 'version' => $this->configurableModel->version])`
  - `number`: `$this->number`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): ?array => $this->contact === null ? null : ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `price_list_id`: `$this->price_list_id`
  - `quantity`: `$this->quantity`
  - `discount_percent`: `$this->discount_percent`
  - `currency`: `$this->currency`
  - `selections`: `$this->selections ?? []`
  - `pricing`: `$this->pricing`
  - `total_net`: `$this->total_net`
  - `total_cost`: `$this->total_cost`
  - `margin_percent`: `$this->margin_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `status`: `$this->status`
  - `model_version`: `$this->model_version`
  - `created_by`: `$this->created_by`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `approval_requested_by`: `$this->approval_requested_by`
  - `approval_requested_at`: `$this->approval_requested_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `quote_id`: `$this->quote_id`
  - `quote_number`: `$this->whenLoaded('quote', fn(): ?string => $this->quote?->quote_number)`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `snapshot`: `$this->when($request->routeIs('api.v1.configurator.configurations.show'), $this->snapshot)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $configuration`
- **Service / Action Calls**: `$this->configurations->decide()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/configurator/configurations/{id}/convert-to-quote`

- **Route Name**: `api.v1.configurator.configurations.convert-to-quote`
- **Action**: `Modules\Configurator\Http\Controllers\ConfigurationController@convertToQuote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\ConfigurationQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `date`: `['nullable', 'date_format:Y-m-d']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ProductConfigurationResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model`: `$this->whenLoaded('configurableModel', fn(): array => ['id' => $this->configurableModel->id, 'code' => $this->configurableModel->code, 'name' => $this->configurableModel->name, 'version' => $this->configurableModel->version])`
  - `number`: `$this->number`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): ?array => $this->contact === null ? null : ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `price_list_id`: `$this->price_list_id`
  - `quantity`: `$this->quantity`
  - `discount_percent`: `$this->discount_percent`
  - `currency`: `$this->currency`
  - `selections`: `$this->selections ?? []`
  - `pricing`: `$this->pricing`
  - `total_net`: `$this->total_net`
  - `total_cost`: `$this->total_cost`
  - `margin_percent`: `$this->margin_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `status`: `$this->status`
  - `model_version`: `$this->model_version`
  - `created_by`: `$this->created_by`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `approval_requested_by`: `$this->approval_requested_by`
  - `approval_requested_at`: `$this->approval_requested_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `quote_id`: `$this->quote_id`
  - `quote_number`: `$this->whenLoaded('quote', fn(): ?string => $this->quote?->quote_number)`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `snapshot`: `$this->when($request->routeIs('api.v1.configurator.configurations.show'), $this->snapshot)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $configuration`; `'create', Quote::class`
- **Service / Action Calls**: `$this->configurations->convertToQuote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/configurator/configurations/{id}/reject`

- **Route Name**: `api.v1.configurator.configurations.reject`
- **Action**: `Modules\Configurator\Http\Controllers\ConfigurationController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\ConfigurationDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `decision_notes`: `[$this->routeIs('api.v1.configurator.configurations.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ProductConfigurationResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model`: `$this->whenLoaded('configurableModel', fn(): array => ['id' => $this->configurableModel->id, 'code' => $this->configurableModel->code, 'name' => $this->configurableModel->name, 'version' => $this->configurableModel->version])`
  - `number`: `$this->number`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): ?array => $this->contact === null ? null : ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `price_list_id`: `$this->price_list_id`
  - `quantity`: `$this->quantity`
  - `discount_percent`: `$this->discount_percent`
  - `currency`: `$this->currency`
  - `selections`: `$this->selections ?? []`
  - `pricing`: `$this->pricing`
  - `total_net`: `$this->total_net`
  - `total_cost`: `$this->total_cost`
  - `margin_percent`: `$this->margin_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `status`: `$this->status`
  - `model_version`: `$this->model_version`
  - `created_by`: `$this->created_by`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `approval_requested_by`: `$this->approval_requested_by`
  - `approval_requested_at`: `$this->approval_requested_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `quote_id`: `$this->quote_id`
  - `quote_number`: `$this->whenLoaded('quote', fn(): ?string => $this->quote?->quote_number)`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `snapshot`: `$this->when($request->routeIs('api.v1.configurator.configurations.show'), $this->snapshot)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $configuration`
- **Service / Action Calls**: `$this->configurations->decide()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/configurator/configurations/{id}/request-approval`

- **Route Name**: `api.v1.configurator.configurations.request-approval`
- **Action**: `Modules\Configurator\Http\Controllers\ConfigurationController@requestApproval`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Configurator\Http\Resources\ProductConfigurationResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `model`: `$this->whenLoaded('configurableModel', fn(): array => ['id' => $this->configurableModel->id, 'code' => $this->configurableModel->code, 'name' => $this->configurableModel->name, 'version' => $this->configurableModel->version])`
  - `number`: `$this->number`
  - `name`: `$this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): ?array => $this->contact === null ? null : ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `price_list_id`: `$this->price_list_id`
  - `quantity`: `$this->quantity`
  - `discount_percent`: `$this->discount_percent`
  - `currency`: `$this->currency`
  - `selections`: `$this->selections ?? []`
  - `pricing`: `$this->pricing`
  - `total_net`: `$this->total_net`
  - `total_cost`: `$this->total_cost`
  - `margin_percent`: `$this->margin_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `status`: `$this->status`
  - `model_version`: `$this->model_version`
  - `created_by`: `$this->created_by`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `approval_requested_by`: `$this->approval_requested_by`
  - `approval_requested_at`: `$this->approval_requested_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `quote_id`: `$this->quote_id`
  - `quote_number`: `$this->whenLoaded('quote', fn(): ?string => $this->quote?->quote_number)`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `snapshot`: `$this->when($request->routeIs('api.v1.configurator.configurations.show'), $this->snapshot)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $configuration`
- **Service / Action Calls**: `$this->configurations->requestApproval()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/configurator/configurations/{id}/validate`

- **Route Name**: `api.v1.configurator.configurations.validate`
- **Action**: `Modules\Configurator\Http\Controllers\ConfigurationController@validateConfiguration`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->configurations->validate($configuration)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $configuration`
- **Service / Action Calls**: `$this->configurations->validate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/configurator/groups/{id}`

- **Route Name**: `api.v1.configurator.groups.update`
- **Action**: `Modules\Configurator\Http\Controllers\GroupController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\OptionGroupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('cfg_option_groups', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('model_id', $modelId)->whereNull('deleted_at')->ignore($creating ? null : $this->route('id'))]`
    - `name`: `[$presence, 'string', 'max:190']`
    - `type`: `[$presence, Rule::in(ConfiguratorOptionGroup::Types)]`
    - `is_required`: `['sometimes', 'boolean']`
    - `min_select`: `['nullable', 'integer', 'min:0', 'max:1000']`
    - `max_select`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `range_min`: `['nullable', 'numeric', 'min:0', 'max:99999999999']`
    - `range_max`: `['nullable', 'numeric', 'min:0', 'max:99999999999']`
    - `range_step`: `['nullable', 'numeric', 'gt:0', 'max:99999999999']`
    - `default_value`: `['nullable', 'numeric', 'min:0', 'max:99999999999']`
    - `unit`: `['nullable', 'string', 'max:20']`
    - `unit_price_delta`: `['sometimes', 'numeric', 'min:-99999999999', 'max:99999999999']`
    - `unit_cost`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfiguratorOptionGroupResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->type`
  - `is_required`: `$this->is_required`
  - `min_select`: `$this->min_select`
  - `max_select`: `$this->max_select`
  - `range_min`: `$this->range_min`
  - `range_max`: `$this->range_max`
  - `range_step`: `$this->range_step`
  - `default_value`: `$this->default_value`
  - `unit`: `$this->unit`
  - `unit_price_delta`: `$this->unit_price_delta`
  - `unit_cost`: `$this->unit_cost`
  - `product_id`: `$this->product_id`
  - `sort_order`: `$this->sort_order`
  - `options`: `ConfiguratorOptionResource::collection($this->whenLoaded('options'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorOptionResource`**:
    - `id`: `$this->id`
    - `group_id`: `$this->group_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `price_delta`: `$this->price_delta`
    - `price_multiplier`: `$this->price_multiplier`
    - `cost`: `$this->cost`
    - `product_id`: `$this->product_id`
    - `price_from_product`: `$this->price_from_product`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `sort_order`: `$this->sort_order`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Eager Loading (`with`/`load`)**: `'options'`
- **Service / Action Calls**: `$this->models->saveGroup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/configurator/groups/{id}`

- **Route Name**: `api.v1.configurator.groups.destroy`
- **Action**: `Modules\Configurator\Http\Controllers\GroupController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->deleteGroup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/configurator/groups/{id}/options`

- **Route Name**: `api.v1.configurator.options.store`
- **Action**: `Modules\Configurator\Http\Controllers\OptionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\OptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('cfg_options', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('model_id', $modelId)->whereNull('deleted_at')->ignore($creating ? null : $this->route('id'))]`
    - `name`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `price_delta`: `['sometimes', 'numeric', 'min:-99999999999', 'max:99999999999']`
    - `price_multiplier`: `['sometimes', 'numeric', 'gt:0', 'max:1000']`
    - `cost`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `price_from_product`: `['sometimes', 'boolean']`
    - `is_default`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfiguratorOptionResource`
  - `id`: `$this->id`
  - `group_id`: `$this->group_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `price_delta`: `$this->price_delta`
  - `price_multiplier`: `$this->price_multiplier`
  - `cost`: `$this->cost`
  - `product_id`: `$this->product_id`
  - `price_from_product`: `$this->price_from_product`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->saveOption()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/configurator/models`

- **Route Name**: `api.v1.configurator.models.index`
- **Action**: `Modules\Configurator\Http\Controllers\ModelController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfigurableModelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `base_product_id`: `$this->base_product_id`
  - `base_price_from_product`: `$this->base_price_from_product`
  - `base_price`: `$this->base_price`
  - `base_cost`: `$this->base_cost`
  - `currency`: `$this->currency`
  - `tax_rate`: `$this->tax_rate`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `volume_breaks`: `$this->volume_breaks ?? []`
  - `status`: `$this->status`
  - `version`: `$this->version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `groups`: `ConfiguratorOptionGroupResource::collection($this->whenLoaded('groups'))`
  - `rules`: `ConfiguratorRuleResource::collection($this->whenLoaded('rules'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorOptionGroupResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `is_required`: `$this->is_required`
    - `min_select`: `$this->min_select`
    - `max_select`: `$this->max_select`
    - `range_min`: `$this->range_min`
    - `range_max`: `$this->range_max`
    - `range_step`: `$this->range_step`
    - `default_value`: `$this->default_value`
    - `unit`: `$this->unit`
    - `unit_price_delta`: `$this->unit_price_delta`
    - `unit_cost`: `$this->unit_cost`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `options`: `ConfiguratorOptionResource::collection($this->whenLoaded('options'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorRuleResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `match`: `$this->match`
    - `conditions`: `$this->conditions ?? []`
    - `target_options`: `$this->target_options ?? []`
    - `price_effect_type`: `$this->price_effect_type`
    - `price_effect_value`: `$this->price_effect_value`
    - `message`: `$this->message`
    - `priority`: `$this->priority`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ConfigurableModel::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/configurator/models`

- **Route Name**: `api.v1.configurator.models.store`
- **Action**: `Modules\Configurator\Http\Controllers\ModelController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\ModelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('cfg_models', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `base_product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `base_price_from_product`: `['sometimes', 'boolean']`
    - `base_price`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `base_cost`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `tax_rate`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `min_margin_percent`: `['nullable', 'numeric', 'min:0', 'max:99.99']`
    - `volume_breaks`: `['nullable', 'array', 'max:20']`
    - `volume_breaks.*.min_quantity`: `['required', 'numeric', 'gt:0', 'distinct']`
    - `volume_breaks.*.discount_percent`: `['required', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfigurableModelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `base_product_id`: `$this->base_product_id`
  - `base_price_from_product`: `$this->base_price_from_product`
  - `base_price`: `$this->base_price`
  - `base_cost`: `$this->base_cost`
  - `currency`: `$this->currency`
  - `tax_rate`: `$this->tax_rate`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `volume_breaks`: `$this->volume_breaks ?? []`
  - `status`: `$this->status`
  - `version`: `$this->version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `groups`: `ConfiguratorOptionGroupResource::collection($this->whenLoaded('groups'))`
  - `rules`: `ConfiguratorRuleResource::collection($this->whenLoaded('rules'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorOptionGroupResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `is_required`: `$this->is_required`
    - `min_select`: `$this->min_select`
    - `max_select`: `$this->max_select`
    - `range_min`: `$this->range_min`
    - `range_max`: `$this->range_max`
    - `range_step`: `$this->range_step`
    - `default_value`: `$this->default_value`
    - `unit`: `$this->unit`
    - `unit_price_delta`: `$this->unit_price_delta`
    - `unit_cost`: `$this->unit_cost`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `options`: `ConfiguratorOptionResource::collection($this->whenLoaded('options'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorRuleResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `match`: `$this->match`
    - `conditions`: `$this->conditions ?? []`
    - `target_options`: `$this->target_options ?? []`
    - `price_effect_type`: `$this->price_effect_type`
    - `price_effect_value`: `$this->price_effect_value`
    - `message`: `$this->message`
    - `priority`: `$this->priority`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', ConfigurableModel::class`
- **Service / Action Calls**: `$this->models->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/configurator/models/{id}`

- **Route Name**: `api.v1.configurator.models.show`
- **Action**: `Modules\Configurator\Http\Controllers\ModelController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfigurableModelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `base_product_id`: `$this->base_product_id`
  - `base_price_from_product`: `$this->base_price_from_product`
  - `base_price`: `$this->base_price`
  - `base_cost`: `$this->base_cost`
  - `currency`: `$this->currency`
  - `tax_rate`: `$this->tax_rate`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `volume_breaks`: `$this->volume_breaks ?? []`
  - `status`: `$this->status`
  - `version`: `$this->version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `groups`: `ConfiguratorOptionGroupResource::collection($this->whenLoaded('groups'))`
  - `rules`: `ConfiguratorRuleResource::collection($this->whenLoaded('rules'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorOptionGroupResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `is_required`: `$this->is_required`
    - `min_select`: `$this->min_select`
    - `max_select`: `$this->max_select`
    - `range_min`: `$this->range_min`
    - `range_max`: `$this->range_max`
    - `range_step`: `$this->range_step`
    - `default_value`: `$this->default_value`
    - `unit`: `$this->unit`
    - `unit_price_delta`: `$this->unit_price_delta`
    - `unit_cost`: `$this->unit_cost`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `options`: `ConfiguratorOptionResource::collection($this->whenLoaded('options'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorRuleResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `match`: `$this->match`
    - `conditions`: `$this->conditions ?? []`
    - `target_options`: `$this->target_options ?? []`
    - `price_effect_type`: `$this->price_effect_type`
    - `price_effect_value`: `$this->price_effect_value`
    - `message`: `$this->message`
    - `priority`: `$this->priority`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $model`
- **Eager Loading (`with`/`load`)**: `['groups.options', 'rules']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/configurator/models/{id}`

- **Route Name**: `api.v1.configurator.models.update`
- **Action**: `Modules\Configurator\Http\Controllers\ModelController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\ModelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('cfg_models', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `base_product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `base_price_from_product`: `['sometimes', 'boolean']`
    - `base_price`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `base_cost`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `tax_rate`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `min_margin_percent`: `['nullable', 'numeric', 'min:0', 'max:99.99']`
    - `volume_breaks`: `['nullable', 'array', 'max:20']`
    - `volume_breaks.*.min_quantity`: `['required', 'numeric', 'gt:0', 'distinct']`
    - `volume_breaks.*.discount_percent`: `['required', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfigurableModelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `base_product_id`: `$this->base_product_id`
  - `base_price_from_product`: `$this->base_price_from_product`
  - `base_price`: `$this->base_price`
  - `base_cost`: `$this->base_cost`
  - `currency`: `$this->currency`
  - `tax_rate`: `$this->tax_rate`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `volume_breaks`: `$this->volume_breaks ?? []`
  - `status`: `$this->status`
  - `version`: `$this->version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `groups`: `ConfiguratorOptionGroupResource::collection($this->whenLoaded('groups'))`
  - `rules`: `ConfiguratorRuleResource::collection($this->whenLoaded('rules'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorOptionGroupResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `is_required`: `$this->is_required`
    - `min_select`: `$this->min_select`
    - `max_select`: `$this->max_select`
    - `range_min`: `$this->range_min`
    - `range_max`: `$this->range_max`
    - `range_step`: `$this->range_step`
    - `default_value`: `$this->default_value`
    - `unit`: `$this->unit`
    - `unit_price_delta`: `$this->unit_price_delta`
    - `unit_cost`: `$this->unit_cost`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `options`: `ConfiguratorOptionResource::collection($this->whenLoaded('options'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorRuleResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `match`: `$this->match`
    - `conditions`: `$this->conditions ?? []`
    - `target_options`: `$this->target_options ?? []`
    - `price_effect_type`: `$this->price_effect_type`
    - `price_effect_value`: `$this->price_effect_value`
    - `message`: `$this->message`
    - `priority`: `$this->priority`
    - `is_active`: `$this->is_active`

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

### `DELETE /api/v1/configurator/models/{id}`

- **Route Name**: `api.v1.configurator.models.destroy`
- **Action**: `Modules\Configurator\Http\Controllers\ModelController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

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

### `POST /api/v1/configurator/models/{id}/archive`

- **Route Name**: `api.v1.configurator.models.archive`
- **Action**: `Modules\Configurator\Http\Controllers\ModelController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfigurableModelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `base_product_id`: `$this->base_product_id`
  - `base_price_from_product`: `$this->base_price_from_product`
  - `base_price`: `$this->base_price`
  - `base_cost`: `$this->base_cost`
  - `currency`: `$this->currency`
  - `tax_rate`: `$this->tax_rate`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `volume_breaks`: `$this->volume_breaks ?? []`
  - `status`: `$this->status`
  - `version`: `$this->version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `groups`: `ConfiguratorOptionGroupResource::collection($this->whenLoaded('groups'))`
  - `rules`: `ConfiguratorRuleResource::collection($this->whenLoaded('rules'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorOptionGroupResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `is_required`: `$this->is_required`
    - `min_select`: `$this->min_select`
    - `max_select`: `$this->max_select`
    - `range_min`: `$this->range_min`
    - `range_max`: `$this->range_max`
    - `range_step`: `$this->range_step`
    - `default_value`: `$this->default_value`
    - `unit`: `$this->unit`
    - `unit_price_delta`: `$this->unit_price_delta`
    - `unit_cost`: `$this->unit_cost`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `options`: `ConfiguratorOptionResource::collection($this->whenLoaded('options'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorRuleResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `match`: `$this->match`
    - `conditions`: `$this->conditions ?? []`
    - `target_options`: `$this->target_options ?? []`
    - `price_effect_type`: `$this->price_effect_type`
    - `price_effect_value`: `$this->price_effect_value`
    - `message`: `$this->message`
    - `priority`: `$this->priority`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->archive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/configurator/models/{id}/evaluate`

- **Route Name**: `api.v1.configurator.models.evaluate`
- **Action**: `Modules\Configurator\Http\Controllers\ModelController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\ConfigurationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `model_id`: `[$creating ? 'required' : 'prohibited', 'uuid', $this->tenantExists('cfg_models')]`
    - `name`: `['nullable', 'string', 'max:190']`
    - `selections`: `[$changing ? 'sometimes' : 'present', 'array', 'max:200']`
    - `selections.*.group`: `['required', 'string', 'max:40', 'distinct']`
    - `selections.*.options`: `['sometimes', 'array', 'max:200']`
    - `selections.*.options.*`: `['string', 'max:40']`
    - `selections.*.value`: `['nullable', 'numeric']`
    - `quantity`: `['sometimes', 'numeric', 'gt:0', 'max:99999999']`
    - `contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `price_list_id`: `['nullable', 'uuid', $this->tenantExists('price_lists')]`
    - `discount_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `apply_defaults`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->configurations->evaluate($model, $request->payload())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $model`
- **Service / Action Calls**: `$this->configurations->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/configurator/models/{id}/groups`

- **Route Name**: `api.v1.configurator.groups.store`
- **Action**: `Modules\Configurator\Http\Controllers\GroupController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\OptionGroupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('cfg_option_groups', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('model_id', $modelId)->whereNull('deleted_at')->ignore($creating ? null : $this->route('id'))]`
    - `name`: `[$presence, 'string', 'max:190']`
    - `type`: `[$presence, Rule::in(ConfiguratorOptionGroup::Types)]`
    - `is_required`: `['sometimes', 'boolean']`
    - `min_select`: `['nullable', 'integer', 'min:0', 'max:1000']`
    - `max_select`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `range_min`: `['nullable', 'numeric', 'min:0', 'max:99999999999']`
    - `range_max`: `['nullable', 'numeric', 'min:0', 'max:99999999999']`
    - `range_step`: `['nullable', 'numeric', 'gt:0', 'max:99999999999']`
    - `default_value`: `['nullable', 'numeric', 'min:0', 'max:99999999999']`
    - `unit`: `['nullable', 'string', 'max:20']`
    - `unit_price_delta`: `['sometimes', 'numeric', 'min:-99999999999', 'max:99999999999']`
    - `unit_cost`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfiguratorOptionGroupResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->type`
  - `is_required`: `$this->is_required`
  - `min_select`: `$this->min_select`
  - `max_select`: `$this->max_select`
  - `range_min`: `$this->range_min`
  - `range_max`: `$this->range_max`
  - `range_step`: `$this->range_step`
  - `default_value`: `$this->default_value`
  - `unit`: `$this->unit`
  - `unit_price_delta`: `$this->unit_price_delta`
  - `unit_cost`: `$this->unit_cost`
  - `product_id`: `$this->product_id`
  - `sort_order`: `$this->sort_order`
  - `options`: `ConfiguratorOptionResource::collection($this->whenLoaded('options'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorOptionResource`**:
    - `id`: `$this->id`
    - `group_id`: `$this->group_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `price_delta`: `$this->price_delta`
    - `price_multiplier`: `$this->price_multiplier`
    - `cost`: `$this->cost`
    - `product_id`: `$this->product_id`
    - `price_from_product`: `$this->price_from_product`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `sort_order`: `$this->sort_order`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Eager Loading (`with`/`load`)**: `'options'`
- **Service / Action Calls**: `$this->models->saveGroup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/configurator/models/{id}/publish`

- **Route Name**: `api.v1.configurator.models.publish`
- **Action**: `Modules\Configurator\Http\Controllers\ModelController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfigurableModelResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `base_product_id`: `$this->base_product_id`
  - `base_price_from_product`: `$this->base_price_from_product`
  - `base_price`: `$this->base_price`
  - `base_cost`: `$this->base_cost`
  - `currency`: `$this->currency`
  - `tax_rate`: `$this->tax_rate`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `volume_breaks`: `$this->volume_breaks ?? []`
  - `status`: `$this->status`
  - `version`: `$this->version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `groups`: `ConfiguratorOptionGroupResource::collection($this->whenLoaded('groups'))`
  - `rules`: `ConfiguratorRuleResource::collection($this->whenLoaded('rules'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorOptionGroupResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `is_required`: `$this->is_required`
    - `min_select`: `$this->min_select`
    - `max_select`: `$this->max_select`
    - `range_min`: `$this->range_min`
    - `range_max`: `$this->range_max`
    - `range_step`: `$this->range_step`
    - `default_value`: `$this->default_value`
    - `unit`: `$this->unit`
    - `unit_price_delta`: `$this->unit_price_delta`
    - `unit_cost`: `$this->unit_cost`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `options`: `ConfiguratorOptionResource::collection($this->whenLoaded('options'))`
  - **Nested Resource `Modules\Configurator\Http\Resources\ConfiguratorRuleResource`**:
    - `id`: `$this->id`
    - `model_id`: `$this->model_id`
    - `name`: `$this->name`
    - `type`: `$this->type`
    - `match`: `$this->match`
    - `conditions`: `$this->conditions ?? []`
    - `target_options`: `$this->target_options ?? []`
    - `price_effect_type`: `$this->price_effect_type`
    - `price_effect_value`: `$this->price_effect_value`
    - `message`: `$this->message`
    - `priority`: `$this->priority`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Eager Loading (`with`/`load`)**: `['groups.options', 'rules']`
- **Service / Action Calls**: `$this->models->publish()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/configurator/models/{id}/rule-check`

- **Route Name**: `api.v1.configurator.models.rule-check`
- **Action**: `Modules\Configurator\Http\Controllers\ModelController@ruleCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['valid' => $problems === [], 'problems' => $problems]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $model`
- **Service / Action Calls**: `$this->models->ruleProblems()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/configurator/models/{id}/rules`

- **Route Name**: `api.v1.configurator.rules.index`
- **Action**: `Modules\Configurator\Http\Controllers\RuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfiguratorRuleResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `name`: `$this->name`
  - `type`: `$this->type`
  - `match`: `$this->match`
  - `conditions`: `$this->conditions ?? []`
  - `target_options`: `$this->target_options ?? []`
  - `price_effect_type`: `$this->price_effect_type`
  - `price_effect_value`: `$this->price_effect_value`
  - `message`: `$this->message`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $model`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/configurator/models/{id}/rules`

- **Route Name**: `api.v1.configurator.rules.store`
- **Action**: `Modules\Configurator\Http\Controllers\RuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\RuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:190']`
    - `type`: `[$presence, Rule::in(ConfiguratorRule::Types)]`
    - `match`: `['sometimes', Rule::in(['all', 'any'])]`
    - `conditions`: `['nullable', 'array', 'max:20']`
    - `conditions.*.type`: `['required', Rule::in(['option', 'range'])]`
    - `conditions.*.option`: `['required_if:conditions.*.type,option', 'nullable', 'string', 'max:40']`
    - `conditions.*.negate`: `['sometimes', 'boolean']`
    - `conditions.*.group`: `['required_if:conditions.*.type,range', 'nullable', 'string', 'max:40']`
    - `conditions.*.operator`: `['required_if:conditions.*.type,range', 'nullable', Rule::in(ConfiguratorRule::Operators)]`
    - `conditions.*.value`: `['required_if:conditions.*.type,range', 'nullable', 'numeric']`
    - `target_options`: `[$targeted, 'nullable', 'array', 'max:50']`
    - `target_options.*`: `['string', 'max:40', 'distinct']`
    - `price_effect_type`: `['required_if:type,price_rule', 'nullable', Rule::in(ConfiguratorRule::PriceEffects)]`
    - `price_effect_value`: `['required_if:type,price_rule', 'nullable', 'numeric', 'min:-99999999999', 'max:99999999999']`
    - `message`: `['nullable', 'string', 'max:255']`
    - `priority`: `['sometimes', 'integer', 'min:-100000', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfiguratorRuleResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `name`: `$this->name`
  - `type`: `$this->type`
  - `match`: `$this->match`
  - `conditions`: `$this->conditions ?? []`
  - `target_options`: `$this->target_options ?? []`
  - `price_effect_type`: `$this->price_effect_type`
  - `price_effect_value`: `$this->price_effect_value`
  - `message`: `$this->message`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->saveRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/configurator/options/{id}`

- **Route Name**: `api.v1.configurator.options.update`
- **Action**: `Modules\Configurator\Http\Controllers\OptionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\OptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('cfg_options', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('model_id', $modelId)->whereNull('deleted_at')->ignore($creating ? null : $this->route('id'))]`
    - `name`: `[$presence, 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `price_delta`: `['sometimes', 'numeric', 'min:-99999999999', 'max:99999999999']`
    - `price_multiplier`: `['sometimes', 'numeric', 'gt:0', 'max:1000']`
    - `cost`: `['sometimes', 'numeric', 'min:0', 'max:99999999999']`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `price_from_product`: `['sometimes', 'boolean']`
    - `is_default`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfiguratorOptionResource`
  - `id`: `$this->id`
  - `group_id`: `$this->group_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `price_delta`: `$this->price_delta`
  - `price_multiplier`: `$this->price_multiplier`
  - `cost`: `$this->cost`
  - `product_id`: `$this->product_id`
  - `price_from_product`: `$this->price_from_product`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->saveOption()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/configurator/options/{id}`

- **Route Name**: `api.v1.configurator.options.destroy`
- **Action**: `Modules\Configurator\Http\Controllers\OptionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->deleteOption()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `PUT /api/v1/configurator/rules/{id}`

- **Route Name**: `api.v1.configurator.rules.update`
- **Action**: `Modules\Configurator\Http\Controllers\RuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Configurator\Http\Requests\RuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:190']`
    - `type`: `[$presence, Rule::in(ConfiguratorRule::Types)]`
    - `match`: `['sometimes', Rule::in(['all', 'any'])]`
    - `conditions`: `['nullable', 'array', 'max:20']`
    - `conditions.*.type`: `['required', Rule::in(['option', 'range'])]`
    - `conditions.*.option`: `['required_if:conditions.*.type,option', 'nullable', 'string', 'max:40']`
    - `conditions.*.negate`: `['sometimes', 'boolean']`
    - `conditions.*.group`: `['required_if:conditions.*.type,range', 'nullable', 'string', 'max:40']`
    - `conditions.*.operator`: `['required_if:conditions.*.type,range', 'nullable', Rule::in(ConfiguratorRule::Operators)]`
    - `conditions.*.value`: `['required_if:conditions.*.type,range', 'nullable', 'numeric']`
    - `target_options`: `[$targeted, 'nullable', 'array', 'max:50']`
    - `target_options.*`: `['string', 'max:40', 'distinct']`
    - `price_effect_type`: `['required_if:type,price_rule', 'nullable', Rule::in(ConfiguratorRule::PriceEffects)]`
    - `price_effect_value`: `['required_if:type,price_rule', 'nullable', 'numeric', 'min:-99999999999', 'max:99999999999']`
    - `message`: `['nullable', 'string', 'max:255']`
    - `priority`: `['sometimes', 'integer', 'min:-100000', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Configurator\Http\Resources\ConfiguratorRuleResource`
  - `id`: `$this->id`
  - `model_id`: `$this->model_id`
  - `name`: `$this->name`
  - `type`: `$this->type`
  - `match`: `$this->match`
  - `conditions`: `$this->conditions ?? []`
  - `target_options`: `$this->target_options ?? []`
  - `price_effect_type`: `$this->price_effect_type`
  - `price_effect_value`: `$this->price_effect_value`
  - `message`: `$this->message`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->saveRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/configurator/rules/{id}`

- **Route Name**: `api.v1.configurator.rules.destroy`
- **Action**: `Modules\Configurator\Http\Controllers\RuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:configurator`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $model`
- **Service / Action Calls**: `$this->models->deleteRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

