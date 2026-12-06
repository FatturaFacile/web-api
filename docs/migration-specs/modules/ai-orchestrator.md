# Modulo: AI ORCHESTRATOR

Totale endpoint: **9**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `PUT` | `/api/v1/ai-orchestrator/budget-cap` | `ai-orchestrator.budget-cap` | `Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController@budgetCap` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator` |
| `POST` | `/api/v1/ai-orchestrator/dispatch` | `ai-orchestrator.dispatch` | `Modules\AiOrchestrator\Http\Controllers\DispatchController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator_invoke,read` |
| `POST` | `/api/v1/ai-orchestrator/rag/embeddings/upsert` | `ai-orchestrator.rag.upsert` | `Modules\AiOrchestrator\Http\Controllers\RagController@upsert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator` |
| `POST` | `/api/v1/ai-orchestrator/rag/search` | `ai-orchestrator.rag.search` | `Modules\AiOrchestrator\Http\Controllers\RagController@search` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator_invoke,read` |
| `PUT` | `/api/v1/ai-orchestrator/residency` | `ai-orchestrator.residency` | `Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController@residency` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator` |
| `GET|HEAD` | `/api/v1/ai-orchestrator/routing-policies` | `ai-orchestrator.routing-policies.index` | `Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator` |
| `POST` | `/api/v1/ai-orchestrator/routing-policies/test-connectivity` | `ai-orchestrator.routing-policies.test` | `Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController@testConnectivity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator` |
| `PUT` | `/api/v1/ai-orchestrator/routing-policies/{capability}` | `ai-orchestrator.routing-policies.update` | `Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator` |
| `GET|HEAD` | `/api/v1/ai-orchestrator/telemetry/consumption` | `ai-orchestrator.telemetry.consumption` | `Modules\AiOrchestrator\Http\Controllers\TelemetryController@consumption` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `PUT /api/v1/ai-orchestrator/budget-cap`

- **Route Name**: `ai-orchestrator.budget-cap`
- **Action**: `Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController@budgetCap`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiOrchestrator\Http\Requests\SetBudgetCapRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `monthly_token_budget_cap_amount`: `['present', 'nullable', 'numeric', 'min:0.01', 'max:999999999.99']`
    - `budget_currency`: `['required', Rule::in(BudgetCurrency::values())]`
    - `degrade_to_local_on_budget_exceeded`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AiOrchestrator\Http\Resources\RoutingPolicyResource`
  - `id`: `$this->id`
  - `task_capability`: `$this->task_capability->value`
  - `primary_provider`: `$this->primary_provider->value`
  - `model_identifier`: `$this->model_identifier`
  - `endpoint_base_url`: `$this->endpoint_base_url`
  - `has_api_key`: `$this->hasApiKey()`
  - `api_key_last4`: `$this->apiKeyLastFour()`
  - `fallback_provider`: `$this->fallback_provider?->value`
  - `fallback_model_identifier`: `$this->fallback_model_identifier`
  - `fallback_endpoint_base_url`: `$this->fallback_endpoint_base_url`
  - `has_fallback_api_key`: `$this->hasFallbackApiKey()`
  - `data_residency_mode`: `$this->data_residency_mode->value`
  - `enable_pii_scrubbing_before_cloud_call`: `$this->enable_pii_scrubbing_before_cloud_call`
  - `monthly_token_budget_cap_amount`: `$this->monthly_token_budget_cap_amount`
  - `budget_currency`: `$this->budget_currency->value`
  - `degrade_to_local_on_budget_exceeded`: `$this->degrade_to_local_on_budget_exceeded`
  - `is_active`: `$this->is_active`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai-orchestrator/dispatch`

- **Route Name**: `ai-orchestrator.dispatch`
- **Action**: `Modules\AiOrchestrator\Http\Controllers\DispatchController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator_invoke,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiOrchestrator\Http\Requests\DispatchPromptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `task_capability`: `['required', Rule::in(TaskCapability::values())]`
    - `prompt`: `['nullable', 'string', 'max:100000']`
    - `system`: `['nullable', 'string', 'max:20000']`
    - `history`: `['sometimes', 'array', 'max:50']`
    - `history.*.role`: `['required', Rule::in(['user', 'assistant'])]`
    - `history.*.content`: `['required', 'string', 'max:100000']`
    - `images`: `['sometimes', 'array', 'max:8']`
    - `images.*.mime_type`: `['required', Rule::in(['image/png', 'image/jpeg', 'image/webp', 'image/gif', 'application/pdf'])]`
    - `images.*.base64`: `['required', 'string', 'max:14000000']`
    - `texts`: `['sometimes', 'array', 'max:100']`
    - `texts.*`: `['string', 'max:20000']`
    - `temperature`: `['nullable', 'numeric', 'min:0', 'max:2']`
    - `max_output_tokens`: `['nullable', 'integer', 'min:1', 'max:32000']`
    - `entities`: `['sometimes', 'array', 'max:100']`
    - `entities.*.type`: `['required', Rule::in(['PERSON', 'COMPANY', 'ADDRESS'])]`
    - `entities.*.value`: `['required', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result->toArray(), __('ai_orchestrator.messages.dispatched'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenant->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai-orchestrator/rag/embeddings/upsert`

- **Route Name**: `ai-orchestrator.rag.upsert`
- **Action**: `Modules\AiOrchestrator\Http\Controllers\RagController@upsert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiOrchestrator\Http\Requests\UpsertRagEmbeddingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_entity_type`: `['required', 'string', 'max:80']`
    - `source_entity_id`: `['required', 'string', 'max:64']`
    - `text`: `['present', 'nullable', 'string', 'max:500000']`
    - `required_rbac_permission`: `['nullable', 'string', 'max:120']`
    - `metadata`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($request->toCommand($this->tenantId(), $this->userId())), __('ai_orchestrator.messages.rag_indexed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai-orchestrator/rag/search`

- **Route Name**: `ai-orchestrator.rag.search`
- **Action**: `Modules\AiOrchestrator\Http\Controllers\RagController@search`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator_invoke,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiOrchestrator\Http\Requests\SearchRagRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `query`: `['required', 'string', 'max:20000']`
    - `entity_types`: `['sometimes', 'array', 'max:20']`
    - `entity_types.*`: `['string', 'max:80']`
    - `limit`: `['nullable', 'integer', 'min:1', 'max:50']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($request->toQuery($this->tenantId())), __('ai_orchestrator.messages.rag_searched'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ai-orchestrator/residency`

- **Route Name**: `ai-orchestrator.residency`
- **Action**: `Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController@residency`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiOrchestrator\Http\Requests\SetResidencyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `data_residency_mode`: `['required', Rule::in(DataResidencyMode::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AiOrchestrator\Http\Resources\RoutingPolicyResource`
  - `id`: `$this->id`
  - `task_capability`: `$this->task_capability->value`
  - `primary_provider`: `$this->primary_provider->value`
  - `model_identifier`: `$this->model_identifier`
  - `endpoint_base_url`: `$this->endpoint_base_url`
  - `has_api_key`: `$this->hasApiKey()`
  - `api_key_last4`: `$this->apiKeyLastFour()`
  - `fallback_provider`: `$this->fallback_provider?->value`
  - `fallback_model_identifier`: `$this->fallback_model_identifier`
  - `fallback_endpoint_base_url`: `$this->fallback_endpoint_base_url`
  - `has_fallback_api_key`: `$this->hasFallbackApiKey()`
  - `data_residency_mode`: `$this->data_residency_mode->value`
  - `enable_pii_scrubbing_before_cloud_call`: `$this->enable_pii_scrubbing_before_cloud_call`
  - `monthly_token_budget_cap_amount`: `$this->monthly_token_budget_cap_amount`
  - `budget_currency`: `$this->budget_currency->value`
  - `degrade_to_local_on_budget_exceeded`: `$this->degrade_to_local_on_budget_exceeded`
  - `is_active`: `$this->is_active`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-orchestrator/routing-policies`

- **Route Name**: `ai-orchestrator.routing-policies.index`
- **Action**: `Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AiOrchestrator\Http\Resources\RoutingPolicyResource`
  - `id`: `$this->id`
  - `task_capability`: `$this->task_capability->value`
  - `primary_provider`: `$this->primary_provider->value`
  - `model_identifier`: `$this->model_identifier`
  - `endpoint_base_url`: `$this->endpoint_base_url`
  - `has_api_key`: `$this->hasApiKey()`
  - `api_key_last4`: `$this->apiKeyLastFour()`
  - `fallback_provider`: `$this->fallback_provider?->value`
  - `fallback_model_identifier`: `$this->fallback_model_identifier`
  - `fallback_endpoint_base_url`: `$this->fallback_endpoint_base_url`
  - `has_fallback_api_key`: `$this->hasFallbackApiKey()`
  - `data_residency_mode`: `$this->data_residency_mode->value`
  - `enable_pii_scrubbing_before_cloud_call`: `$this->enable_pii_scrubbing_before_cloud_call`
  - `monthly_token_budget_cap_amount`: `$this->monthly_token_budget_cap_amount`
  - `budget_currency`: `$this->budget_currency->value`
  - `degrade_to_local_on_budget_exceeded`: `$this->degrade_to_local_on_budget_exceeded`
  - `is_active`: `$this->is_active`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai-orchestrator/routing-policies/test-connectivity`

- **Route Name**: `ai-orchestrator.routing-policies.test`
- **Action**: `Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController@testConnectivity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiOrchestrator\Http\Requests\TestConnectivityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `task_capability`: `['required', Rule::in(TaskCapability::values())]`
    - `target`: `['sometimes', Rule::in(['primary', 'fallback'])]`
    - `provider`: `['nullable', Rule::in(AiProvider::values())]`
    - `model`: `['nullable', 'string', 'max:160']`
    - `endpoint_base_url`: `['nullable', 'string', 'max:500']`
    - `api_key`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($request->toQuery($this->tenantId())), __('ai_orchestrator.messages.connectivity_tested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ai-orchestrator/routing-policies/{capability}`

- **Route Name**: `ai-orchestrator.routing-policies.update`
- **Action**: `Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator`

#### Parametri di Route e Query String
- **Route Params**: `capability`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiOrchestrator\Http\Requests\ConfigureRoutingPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `primary_provider`: `['required', Rule::in(AiProvider::values())]`
    - `model_identifier`: `['required', 'string', 'max:160']`
    - `fallback_provider`: `['nullable', Rule::in(AiProvider::values())]`
    - `fallback_model_identifier`: `['nullable', 'string', 'max:160']`
    - `endpoint_base_url`: `['nullable', 'string', 'max:500']`
    - `api_key`: `['nullable', 'string', 'max:500']`
    - `remove_api_key`: `['sometimes', 'boolean']`
    - `fallback_endpoint_base_url`: `['nullable', 'string', 'max:500']`
    - `fallback_api_key`: `['nullable', 'string', 'max:500']`
    - `remove_fallback_api_key`: `['sometimes', 'boolean']`
    - `data_residency_mode`: `['required', Rule::in(DataResidencyMode::values())]`
    - `enable_pii_scrubbing_before_cloud_call`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AiOrchestrator\Http\Resources\RoutingPolicyResource`
  - `id`: `$this->id`
  - `task_capability`: `$this->task_capability->value`
  - `primary_provider`: `$this->primary_provider->value`
  - `model_identifier`: `$this->model_identifier`
  - `endpoint_base_url`: `$this->endpoint_base_url`
  - `has_api_key`: `$this->hasApiKey()`
  - `api_key_last4`: `$this->apiKeyLastFour()`
  - `fallback_provider`: `$this->fallback_provider?->value`
  - `fallback_model_identifier`: `$this->fallback_model_identifier`
  - `fallback_endpoint_base_url`: `$this->fallback_endpoint_base_url`
  - `has_fallback_api_key`: `$this->hasFallbackApiKey()`
  - `data_residency_mode`: `$this->data_residency_mode->value`
  - `enable_pii_scrubbing_before_cloud_call`: `$this->enable_pii_scrubbing_before_cloud_call`
  - `monthly_token_budget_cap_amount`: `$this->monthly_token_budget_cap_amount`
  - `budget_currency`: `$this->budget_currency->value`
  - `degrade_to_local_on_budget_exceeded`: `$this->degrade_to_local_on_budget_exceeded`
  - `is_active`: `$this->is_active`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-orchestrator/telemetry/consumption`

- **Route Name**: `ai-orchestrator.telemetry.consumption`
- **Action**: `Modules\AiOrchestrator\Http\Controllers\TelemetryController@consumption`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_orchestrator`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiOrchestrator\Http\Requests\ConsumptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($request->toQuery((string) $this->tenant->getTenantId())), __('ai_orchestrator.messages.consumption'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenant->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

