# Modulo: AI GOVERNANCE

Totale endpoint: **27**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/ai-governance/audit-logs` | `-` | `Modules\AiGovernance\Http\Controllers\AuditLogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `GET|HEAD` | `/api/v1/ai-governance/audit-logs/export` | `-` | `Modules\AiGovernance\Http\Controllers\AuditLogController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `GET|HEAD` | `/api/v1/ai-governance/audit-logs/verify` | `-` | `Modules\AiGovernance\Http\Controllers\AuditLogController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `GET|HEAD` | `/api/v1/ai-governance/audit-logs/{id}` | `-` | `Modules\AiGovernance\Http\Controllers\AuditLogController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `GET|HEAD` | `/api/v1/ai-governance/budgets` | `-` | `Modules\AiGovernance\Http\Controllers\BudgetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `POST` | `/api/v1/ai-governance/budgets` | `-` | `Modules\AiGovernance\Http\Controllers\BudgetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `PUT` | `/api/v1/ai-governance/budgets/{id}` | `-` | `Modules\AiGovernance\Http\Controllers\BudgetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `DELETE` | `/api/v1/ai-governance/budgets/{id}` | `-` | `Modules\AiGovernance\Http\Controllers\BudgetController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `GET|HEAD` | `/api/v1/ai-governance/finops/summary` | `-` | `Modules\AiGovernance\Http\Controllers\BudgetController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `POST` | `/api/v1/ai-governance/hitl/{auditLogId}/approve` | `-` | `Modules\AiGovernance\Http\Controllers\HitlController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `POST` | `/api/v1/ai-governance/hitl/{auditLogId}/reject` | `-` | `Modules\AiGovernance\Http\Controllers\HitlController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `GET|HEAD` | `/api/v1/ai-governance/me/opt-out` | `-` | `Modules\AiGovernance\Http\Controllers\OptOutController@showSelf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance_self` |
| `PUT` | `/api/v1/ai-governance/me/opt-out` | `-` | `Modules\AiGovernance\Http\Controllers\OptOutController@updateSelf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance_self` |
| `GET|HEAD` | `/api/v1/ai-governance/opt-outs` | `-` | `Modules\AiGovernance\Http\Controllers\OptOutController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `POST` | `/api/v1/ai-governance/opt-outs` | `-` | `Modules\AiGovernance\Http\Controllers\OptOutController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `GET|HEAD` | `/api/v1/ai-governance/opt-outs/status` | `-` | `Modules\AiGovernance\Http\Controllers\OptOutController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance_self` |
| `DELETE` | `/api/v1/ai-governance/opt-outs/{id}` | `-` | `Modules\AiGovernance\Http\Controllers\OptOutController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `GET|HEAD` | `/api/v1/ai-governance/options` | `-` | `Modules\AiGovernance\Http\Controllers\PlaygroundController@options` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance_self` |
| `POST` | `/api/v1/ai-governance/playground/test-redaction` | `-` | `Modules\AiGovernance\Http\Controllers\PlaygroundController@testRedaction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance,read` |
| `GET|HEAD` | `/api/v1/ai-governance/policy` | `-` | `Modules\AiGovernance\Http\Controllers\PolicyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `PUT` | `/api/v1/ai-governance/policy` | `-` | `Modules\AiGovernance\Http\Controllers\PolicyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `GET|HEAD` | `/api/v1/ai-governance/routing-policies` | `-` | `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `POST` | `/api/v1/ai-governance/routing-policies` | `-` | `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `GET|HEAD` | `/api/v1/ai-governance/routing-policies/{id}` | `-` | `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `PUT` | `/api/v1/ai-governance/routing-policies/{id}` | `-` | `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `DELETE` | `/api/v1/ai-governance/routing-policies/{id}` | `-` | `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |
| `POST` | `/api/v1/ai-governance/routing-policies/{id}/test` | `-` | `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@test` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/ai-governance/audit-logs`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\AuditLogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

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

### `GET|HEAD /api/v1/ai-governance/audit-logs/export`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\AuditLogController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['chain' => $logger->verify($tenantId), 'rows' => $rows], $this->message('exported'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($filters['format'] ?? 'csv') === 'json')`
  - Branch: `if (count($rows) >= 10000)`
  - Branch: `if ($out === false)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/audit-logs/verify`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\AuditLogController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($logger->verify($this->tenantId()), $this->message('chain_verified'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/audit-logs/{id}`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\AuditLogController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\AuditLogResource`
  - `id`: `$this->id`
  - `chain_sequence`: `$this->chain_sequence`
  - `previous_hash`: `$this->previous_hash`
  - `payload_hash`: `$this->payload_hash`
  - `user_id`: `$this->user_id`
  - `correlation_id`: `$this->correlation_id`
  - `feature_code`: `$this->feature_code`
  - `data_sensitivity_class`: `$this->data_sensitivity_class->value`
  - `action_category`: `$this->action_category->value`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `region_code`: `$this->region_code`
  - `is_sovereign_route`: `$this->is_sovereign_route`
  - `pii_entities_detected_count`: `$this->pii_entities_detected_count`
  - `pii_entity_types_summary`: `(object) ($this->pii_entity_types_summary ?? [])`
  - `prompt_sanitized_preview`: `$this->prompt_sanitized_preview`
  - `response_sanitized_preview`: `$this->response_sanitized_preview`
  - `status`: `$this->status->value`
  - `requires_hitl`: `$this->requires_hitl`
  - `hitl_status`: `$this->hitl_status->value`
  - `hitl_reviewed_by`: `$this->hitl_reviewed_by`
  - `hitl_reviewed_at`: `$this->hitl_reviewed_at?->toIso8601String()`
  - `hitl_notes`: `$this->hitl_notes`
  - `latency_ms`: `$this->latency_ms`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `content_intact`: `$this->expectedHash() === $this->payload_hash`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/budgets`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\BudgetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\BudgetResource`
  - `id`: `$budget->id`
  - `level`: `$budget->level()`
  - `user_id`: `$budget->user_id`
  - `department_id`: `$budget->department_id`
  - `feature_code`: `$budget->feature_code`
  - `period_type`: `$budget->period_type`
  - `currency`: `$budget->currency`
  - `monthly_token_limit`: `$budget->monthly_token_limit`
  - `monthly_cost_limit`: `$budget->monthly_cost_limit`
  - `alert_threshold_percent`: `$budget->alert_threshold_percent`
  - `hard_cap_enabled`: `$budget->hard_cap_enabled`
  - `last_alert_sent_at`: `$budget->last_alert_sent_at?->toIso8601String()`
  - `usage`: `$this->resource['usage']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai-governance/budgets`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\BudgetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiGovernance\Http\Requests\SaveBudgetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`
    - `department_id`: `['sometimes', 'nullable', 'uuid']`
    - `feature_code`: `['sometimes', Rule::in(FeatureCode::budgetValues())]`
    - `currency`: `[$this->isMethod('POST') ? 'required' : 'sometimes', Rule::in(['CHF', 'EUR'])]`
    - `monthly_token_limit`: `['sometimes', 'nullable', 'integer', 'min:0', 'max:100000000000']`
    - `monthly_cost_limit`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:100000000']`
    - `alert_threshold_percent`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `hard_cap_enabled`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\BudgetResource`
  - `id`: `$budget->id`
  - `level`: `$budget->level()`
  - `user_id`: `$budget->user_id`
  - `department_id`: `$budget->department_id`
  - `feature_code`: `$budget->feature_code`
  - `period_type`: `$budget->period_type`
  - `currency`: `$budget->currency`
  - `monthly_token_limit`: `$budget->monthly_token_limit`
  - `monthly_cost_limit`: `$budget->monthly_cost_limit`
  - `alert_threshold_percent`: `$budget->alert_threshold_percent`
  - `hard_cap_enabled`: `$budget->hard_cap_enabled`
  - `last_alert_sent_at`: `$budget->last_alert_sent_at?->toIso8601String()`
  - `usage`: `$this->resource['usage']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/ai-governance/budgets/{id}`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\BudgetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiGovernance\Http\Requests\SaveBudgetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`
    - `department_id`: `['sometimes', 'nullable', 'uuid']`
    - `feature_code`: `['sometimes', Rule::in(FeatureCode::budgetValues())]`
    - `currency`: `[$this->isMethod('POST') ? 'required' : 'sometimes', Rule::in(['CHF', 'EUR'])]`
    - `monthly_token_limit`: `['sometimes', 'nullable', 'integer', 'min:0', 'max:100000000000']`
    - `monthly_cost_limit`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:100000000']`
    - `alert_threshold_percent`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `hard_cap_enabled`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\BudgetResource`
  - `id`: `$budget->id`
  - `level`: `$budget->level()`
  - `user_id`: `$budget->user_id`
  - `department_id`: `$budget->department_id`
  - `feature_code`: `$budget->feature_code`
  - `period_type`: `$budget->period_type`
  - `currency`: `$budget->currency`
  - `monthly_token_limit`: `$budget->monthly_token_limit`
  - `monthly_cost_limit`: `$budget->monthly_cost_limit`
  - `alert_threshold_percent`: `$budget->alert_threshold_percent`
  - `hard_cap_enabled`: `$budget->hard_cap_enabled`
  - `last_alert_sent_at`: `$budget->last_alert_sent_at?->toIso8601String()`
  - `usage`: `$this->resource['usage']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ai-governance/budgets/{id}`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\BudgetController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('budget_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/finops/summary`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\BudgetController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->run($this->tenantId(), request()->query('period') ? (string) request()->query('period') : null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai-governance/hitl/{auditLogId}/approve`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\HitlController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: `auditLogId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiGovernance\Http\Requests\ReviewHitlRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\AuditLogResource`
  - `id`: `$this->id`
  - `chain_sequence`: `$this->chain_sequence`
  - `previous_hash`: `$this->previous_hash`
  - `payload_hash`: `$this->payload_hash`
  - `user_id`: `$this->user_id`
  - `correlation_id`: `$this->correlation_id`
  - `feature_code`: `$this->feature_code`
  - `data_sensitivity_class`: `$this->data_sensitivity_class->value`
  - `action_category`: `$this->action_category->value`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `region_code`: `$this->region_code`
  - `is_sovereign_route`: `$this->is_sovereign_route`
  - `pii_entities_detected_count`: `$this->pii_entities_detected_count`
  - `pii_entity_types_summary`: `(object) ($this->pii_entity_types_summary ?? [])`
  - `prompt_sanitized_preview`: `$this->prompt_sanitized_preview`
  - `response_sanitized_preview`: `$this->response_sanitized_preview`
  - `status`: `$this->status->value`
  - `requires_hitl`: `$this->requires_hitl`
  - `hitl_status`: `$this->hitl_status->value`
  - `hitl_reviewed_by`: `$this->hitl_reviewed_by`
  - `hitl_reviewed_at`: `$this->hitl_reviewed_at?->toIso8601String()`
  - `hitl_notes`: `$this->hitl_notes`
  - `latency_ms`: `$this->latency_ms`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `content_intact`: `$this->expectedHash() === $this->payload_hash`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai-governance/hitl/{auditLogId}/reject`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\HitlController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: `auditLogId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiGovernance\Http\Requests\ReviewHitlRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\AuditLogResource`
  - `id`: `$this->id`
  - `chain_sequence`: `$this->chain_sequence`
  - `previous_hash`: `$this->previous_hash`
  - `payload_hash`: `$this->payload_hash`
  - `user_id`: `$this->user_id`
  - `correlation_id`: `$this->correlation_id`
  - `feature_code`: `$this->feature_code`
  - `data_sensitivity_class`: `$this->data_sensitivity_class->value`
  - `action_category`: `$this->action_category->value`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `region_code`: `$this->region_code`
  - `is_sovereign_route`: `$this->is_sovereign_route`
  - `pii_entities_detected_count`: `$this->pii_entities_detected_count`
  - `pii_entity_types_summary`: `(object) ($this->pii_entity_types_summary ?? [])`
  - `prompt_sanitized_preview`: `$this->prompt_sanitized_preview`
  - `response_sanitized_preview`: `$this->response_sanitized_preview`
  - `status`: `$this->status->value`
  - `requires_hitl`: `$this->requires_hitl`
  - `hitl_status`: `$this->hitl_status->value`
  - `hitl_reviewed_by`: `$this->hitl_reviewed_by`
  - `hitl_reviewed_at`: `$this->hitl_reviewed_at?->toIso8601String()`
  - `hitl_notes`: `$this->hitl_notes`
  - `latency_ms`: `$this->latency_ms`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `content_intact`: `$this->expectedHash() === $this->payload_hash`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/me/opt-out`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\OptOutController@showSelf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\OptOutResource`
  - `id`: `$this->id`
  - `subject_type`: `$this->subject_type->value`
  - `subject_id`: `$this->subject_id`
  - `reason`: `$this->reason`
  - `opted_out_by`: `$this->opted_out_by`
  - `opted_out_at`: `$this->opted_out_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `is_active`: `$this->revoked_at === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ai-governance/me/opt-out`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\OptOutController@updateSelf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `opted_out`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiGovernance\Http\Requests\SelfOptOutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `opted_out`: `['required', 'boolean']`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\OptOutResource`
  - `id`: `$this->id`
  - `subject_type`: `$this->subject_type->value`
  - `subject_id`: `$this->subject_id`
  - `reason`: `$this->reason`
  - `opted_out_by`: `$this->opted_out_by`
  - `opted_out_at`: `$this->opted_out_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `is_active`: `$this->revoked_at === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('opted_out'))`
  - Branch: `else (ramo negativo di `$request->boolean('opted_out')`)`
  - Branch: `if ($existing !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/opt-outs`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\OptOutController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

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

### `POST /api/v1/ai-governance/opt-outs`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\OptOutController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiGovernance\Http\Requests\OptOutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject_type`: `['required', Rule::in(OptOutSubjectType::values())]`
    - `subject_id`: `['required', 'uuid']`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\OptOutResource`
  - `id`: `$this->id`
  - `subject_type`: `$this->subject_type->value`
  - `subject_id`: `$this->subject_id`
  - `reason`: `$this->reason`
  - `opted_out_by`: `$this->opted_out_by`
  - `opted_out_at`: `$this->opted_out_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `is_active`: `$this->revoked_at === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/opt-outs/status`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\OptOutController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\OptOutResource`
  - `id`: `$this->id`
  - `subject_type`: `$this->subject_type->value`
  - `subject_id`: `$this->subject_id`
  - `reason`: `$this->reason`
  - `opted_out_by`: `$this->opted_out_by`
  - `opted_out_at`: `$this->opted_out_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `is_active`: `$this->revoked_at === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ai-governance/opt-outs/{id}`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\OptOutController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\OptOutResource`
  - `id`: `$this->id`
  - `subject_type`: `$this->subject_type->value`
  - `subject_id`: `$this->subject_id`
  - `reason`: `$this->reason`
  - `opted_out_by`: `$this->opted_out_by`
  - `opted_out_at`: `$this->opted_out_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `is_active`: `$this->revoked_at === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/options`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\PlaygroundController@options`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['sensitivity_classes' => DataSensitivityClass::values(), 'features' => FeatureCode::values(), 'budget_features' => FeatureCode::budgetValues(), 'action_categories' => ActionCategory::values(), 'redaction_modes' => RedactionMode::values(), 'regions' => RegionCode::values(), 'pii_entity_types' => PiiEntityType::values(), 'providers' => array_map(static fn(LlmProvider $p): array => ['value' => $p->value, 'is_local' => $p->isLocal(), 'default_region' => $p->defaultRegion()->value], LlmProvider::cases())], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai-governance/playground/test-redaction`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\PlaygroundController@testRedaction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiGovernance\Http\Requests\TestRedactionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `text`: `['required', 'string', 'max:20000']`
    - `data_sensitivity_class`: `['nullable', Rule::in(DataSensitivityClass::values())]`
    - `feature_code`: `['nullable', Rule::in(FeatureCode::values())]`
    - `redaction_mode`: `['nullable', Rule::in(RedactionMode::values())]`
    - `action_category`: `['nullable', Rule::in(ActionCategory::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->testRedaction($this->tenantId(), $data['text'], DataSensitivityClass::from($data['data_sensitivity_class'] ?? DataSensitivityClass::INTERNAL->value), FeatureCode::from($data['feature_code'] ?? FeatureCode::COPILOT->value), isset($data['redaction_mode']) ? RedactionMode::from($data['redaction_mode']) : null, isset($data['action_category']) ? ActionCategory::from($data['action_category']) : null), $this->message('redaction_tested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/policy`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\PolicyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `is_ai_enabled`: `$this->is_ai_enabled`
  - `default_redaction_mode`: `$this->default_redaction_mode->value`
  - `vault_ttl_seconds`: `$this->vault_ttl_seconds`
  - `require_hitl_for_accounting`: `$this->require_hitl_for_accounting`
  - `require_hitl_for_tax`: `$this->require_hitl_for_tax`
  - `require_hitl_for_hr`: `$this->require_hitl_for_hr`
  - `zero_data_retention_enforced`: `$this->zero_data_retention_enforced`
  - `allowed_regions`: `$this->allowedRegionList()`
  - `pii_entity_rules`: `$this->pii_entity_rules`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ai-governance/policy`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\PolicyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiGovernance\Http\Requests\UpdatePolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `is_ai_enabled`: `['sometimes', 'boolean']`
    - `default_redaction_mode`: `['sometimes', Rule::in(RedactionMode::values())]`
    - `vault_ttl_seconds`: `['sometimes', 'integer', 'min:30', 'max:3600']`
    - `require_hitl_for_accounting`: `['sometimes', 'boolean']`
    - `require_hitl_for_tax`: `['sometimes', 'boolean']`
    - `require_hitl_for_hr`: `['sometimes', 'boolean']`
    - `zero_data_retention_enforced`: `['sometimes', 'boolean']`
    - `allowed_regions`: `['sometimes', 'array', 'min:1']`
    - `allowed_regions.*`: `['string', Rule::in(['CH', 'EU', 'GLOBAL'])]`
    - `pii_entity_rules`: `['sometimes', 'array']`
    - `pii_entity_rules.*`: `['array']`
    - `pii_entity_rules.*.enabled`: `['sometimes', 'boolean']`
    - `pii_entity_rules.*.patterns`: `['sometimes', 'array', 'max:10']`
    - `pii_entity_rules.*.patterns.*`: `['string', 'max:300', $this->validPattern()]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `is_ai_enabled`: `$this->is_ai_enabled`
  - `default_redaction_mode`: `$this->default_redaction_mode->value`
  - `vault_ttl_seconds`: `$this->vault_ttl_seconds`
  - `require_hitl_for_accounting`: `$this->require_hitl_for_accounting`
  - `require_hitl_for_tax`: `$this->require_hitl_for_tax`
  - `require_hitl_for_hr`: `$this->require_hitl_for_hr`
  - `zero_data_retention_enforced`: `$this->zero_data_retention_enforced`
  - `allowed_regions`: `$this->allowedRegionList()`
  - `pii_entity_rules`: `$this->pii_entity_rules`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/routing-policies`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\RoutingPolicyResource`
  - `id`: `$this->id`
  - `data_sensitivity_class`: `$this->data_sensitivity_class->value`
  - `feature_module`: `$this->feature_module?->value`
  - `primary_provider`: `$this->primary_provider->value`
  - `fallback_provider`: `$this->fallback_provider?->value`
  - `model_name`: `$this->model_name`
  - `endpoint_url`: `$this->endpoint_url`
  - `region_code`: `$this->region_code->value`
  - `is_sovereign_local`: `$this->is_sovereign_local`
  - `zero_data_retention`: `$this->zero_data_retention`
  - `fallback_model_name`: `$this->fallback_model_name`
  - `fallback_endpoint_url`: `$this->fallback_endpoint_url`
  - `fallback_region_code`: `$this->fallback_region_code?->value`
  - `fallback_zero_data_retention`: `$this->fallback_zero_data_retention`
  - `has_api_key`: `($this->getRawOriginal('encrypted_api_key') ?? '') !== ''`
  - `max_tokens_per_request`: `$this->max_tokens_per_request`
  - `temperature_cap`: `(float) $this->temperature_cap`
  - `is_active`: `$this->is_active`
  - `is_sovereign`: `$this->is_sovereign_local || $this->zero_data_retention && in_array($this->region_code->value, ['CH', 'EU'], true)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai-governance/routing-policies`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiGovernance\Http\Requests\SaveRoutingPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `data_sensitivity_class`: `[$required, Rule::in(DataSensitivityClass::values())]`
    - `feature_module`: `['sometimes', 'nullable', Rule::in(FeatureCode::values())]`
    - `primary_provider`: `[$required, Rule::in(LlmProvider::values())]`
    - `fallback_provider`: `['sometimes', 'nullable', Rule::in(LlmProvider::values())]`
    - `model_name`: `[$required, 'string', 'max:120']`
    - `endpoint_url`: `['sometimes', 'nullable', 'string', 'max:500', $this->safeEndpoint('primary_provider')]`
    - `region_code`: `['sometimes', 'nullable', Rule::in(RegionCode::values())]`
    - `is_sovereign_local`: `['sometimes', 'boolean']`
    - `zero_data_retention`: `['sometimes', 'boolean']`
    - `fallback_model_name`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `fallback_endpoint_url`: `['sometimes', 'nullable', 'string', 'max:500', $this->safeEndpoint('fallback_provider')]`
    - `fallback_region_code`: `['sometimes', 'nullable', Rule::in(RegionCode::values())]`
    - `fallback_zero_data_retention`: `['sometimes', 'boolean']`
    - `api_key`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `max_tokens_per_request`: `['sometimes', 'integer', 'min:16', 'max:200000']`
    - `temperature_cap`: `['sometimes', 'numeric', 'min:0', 'max:2']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\RoutingPolicyResource`
  - `id`: `$this->id`
  - `data_sensitivity_class`: `$this->data_sensitivity_class->value`
  - `feature_module`: `$this->feature_module?->value`
  - `primary_provider`: `$this->primary_provider->value`
  - `fallback_provider`: `$this->fallback_provider?->value`
  - `model_name`: `$this->model_name`
  - `endpoint_url`: `$this->endpoint_url`
  - `region_code`: `$this->region_code->value`
  - `is_sovereign_local`: `$this->is_sovereign_local`
  - `zero_data_retention`: `$this->zero_data_retention`
  - `fallback_model_name`: `$this->fallback_model_name`
  - `fallback_endpoint_url`: `$this->fallback_endpoint_url`
  - `fallback_region_code`: `$this->fallback_region_code?->value`
  - `fallback_zero_data_retention`: `$this->fallback_zero_data_retention`
  - `has_api_key`: `($this->getRawOriginal('encrypted_api_key') ?? '') !== ''`
  - `max_tokens_per_request`: `$this->max_tokens_per_request`
  - `temperature_cap`: `(float) $this->temperature_cap`
  - `is_active`: `$this->is_active`
  - `is_sovereign`: `$this->is_sovereign_local || $this->zero_data_retention && in_array($this->region_code->value, ['CH', 'EU'], true)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai-governance/routing-policies/{id}`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\RoutingPolicyResource`
  - `id`: `$this->id`
  - `data_sensitivity_class`: `$this->data_sensitivity_class->value`
  - `feature_module`: `$this->feature_module?->value`
  - `primary_provider`: `$this->primary_provider->value`
  - `fallback_provider`: `$this->fallback_provider?->value`
  - `model_name`: `$this->model_name`
  - `endpoint_url`: `$this->endpoint_url`
  - `region_code`: `$this->region_code->value`
  - `is_sovereign_local`: `$this->is_sovereign_local`
  - `zero_data_retention`: `$this->zero_data_retention`
  - `fallback_model_name`: `$this->fallback_model_name`
  - `fallback_endpoint_url`: `$this->fallback_endpoint_url`
  - `fallback_region_code`: `$this->fallback_region_code?->value`
  - `fallback_zero_data_retention`: `$this->fallback_zero_data_retention`
  - `has_api_key`: `($this->getRawOriginal('encrypted_api_key') ?? '') !== ''`
  - `max_tokens_per_request`: `$this->max_tokens_per_request`
  - `temperature_cap`: `(float) $this->temperature_cap`
  - `is_active`: `$this->is_active`
  - `is_sovereign`: `$this->is_sovereign_local || $this->zero_data_retention && in_array($this->region_code->value, ['CH', 'EU'], true)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ai-governance/routing-policies/{id}`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiGovernance\Http\Requests\SaveRoutingPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `data_sensitivity_class`: `[$required, Rule::in(DataSensitivityClass::values())]`
    - `feature_module`: `['sometimes', 'nullable', Rule::in(FeatureCode::values())]`
    - `primary_provider`: `[$required, Rule::in(LlmProvider::values())]`
    - `fallback_provider`: `['sometimes', 'nullable', Rule::in(LlmProvider::values())]`
    - `model_name`: `[$required, 'string', 'max:120']`
    - `endpoint_url`: `['sometimes', 'nullable', 'string', 'max:500', $this->safeEndpoint('primary_provider')]`
    - `region_code`: `['sometimes', 'nullable', Rule::in(RegionCode::values())]`
    - `is_sovereign_local`: `['sometimes', 'boolean']`
    - `zero_data_retention`: `['sometimes', 'boolean']`
    - `fallback_model_name`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `fallback_endpoint_url`: `['sometimes', 'nullable', 'string', 'max:500', $this->safeEndpoint('fallback_provider')]`
    - `fallback_region_code`: `['sometimes', 'nullable', Rule::in(RegionCode::values())]`
    - `fallback_zero_data_retention`: `['sometimes', 'boolean']`
    - `api_key`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `max_tokens_per_request`: `['sometimes', 'integer', 'min:16', 'max:200000']`
    - `temperature_cap`: `['sometimes', 'numeric', 'min:0', 'max:2']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AiGovernance\Http\Resources\RoutingPolicyResource`
  - `id`: `$this->id`
  - `data_sensitivity_class`: `$this->data_sensitivity_class->value`
  - `feature_module`: `$this->feature_module?->value`
  - `primary_provider`: `$this->primary_provider->value`
  - `fallback_provider`: `$this->fallback_provider?->value`
  - `model_name`: `$this->model_name`
  - `endpoint_url`: `$this->endpoint_url`
  - `region_code`: `$this->region_code->value`
  - `is_sovereign_local`: `$this->is_sovereign_local`
  - `zero_data_retention`: `$this->zero_data_retention`
  - `fallback_model_name`: `$this->fallback_model_name`
  - `fallback_endpoint_url`: `$this->fallback_endpoint_url`
  - `fallback_region_code`: `$this->fallback_region_code?->value`
  - `fallback_zero_data_retention`: `$this->fallback_zero_data_retention`
  - `has_api_key`: `($this->getRawOriginal('encrypted_api_key') ?? '') !== ''`
  - `max_tokens_per_request`: `$this->max_tokens_per_request`
  - `temperature_cap`: `(float) $this->temperature_cap`
  - `is_active`: `$this->is_active`
  - `is_sovereign`: `$this->is_sovereign_local || $this->zero_data_retention && in_array($this->region_code->value, ['CH', 'EU'], true)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ai-governance/routing-policies/{id}`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('routing_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai-governance/routing-policies/{id}/test`

- **Route Name**: `-`
- **Action**: `Modules\AiGovernance\Http\Controllers\RoutingPolicyController@test`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_governance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->test($this->tenantId(), $id), $this->message('routing_tested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

