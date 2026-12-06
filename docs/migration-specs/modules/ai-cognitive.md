# Modulo: AI COGNITIVE

Totale endpoint: **16**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/ai/accounting/coding` | `ai.accounting.coding` | `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@coding` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review` |
| `POST` | `/api/v1/ai/accounting/reconciliation` | `ai.accounting.reconciliation` | `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@reconciliation` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review` |
| `POST` | `/api/v1/ai/copilot/drafts` | `ai.copilot.drafts` | `Modules\AiCognitive\Presentation\Http\Controllers\AiCopilotController@draft` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_copilot` |
| `POST` | `/api/v1/ai/copilot/index/rebuild` | `ai.copilot.index.rebuild` | `Modules\AiCognitive\Presentation\Http\Controllers\AiCopilotController@rebuildIndex` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_admin` |
| `POST` | `/api/v1/ai/copilot/query` | `ai.copilot.query` | `Modules\AiCognitive\Presentation\Http\Controllers\AiCopilotController@query` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_copilot` |
| `GET|HEAD` | `/api/v1/ai/insights` | `ai.insights.dashboard` | `Modules\AiCognitive\Presentation\Http\Controllers\AiInsightController@dashboard` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review` |
| `POST` | `/api/v1/ai/insights/generate` | `ai.insights.generate` | `Modules\AiCognitive\Presentation\Http\Controllers\AiInsightController@generate` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review` |
| `GET|HEAD` | `/api/v1/ai/settings` | `ai.settings.show` | `Modules\AiCognitive\Presentation\Http\Controllers\AiSettingsController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_admin` |
| `PUT` | `/api/v1/ai/settings/providers/{provider}` | `ai.settings.providers.update` | `Modules\AiCognitive\Presentation\Http\Controllers\AiSettingsController@updateProvider` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_admin` |
| `PUT` | `/api/v1/ai/settings/rules/{workflow}` | `ai.settings.rules.update` | `Modules\AiCognitive\Presentation\Http\Controllers\AiSettingsController@updateRule` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_admin` |
| `GET|HEAD` | `/api/v1/ai/suggestions` | `ai.suggestions.index` | `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@index` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review` |
| `POST` | `/api/v1/ai/suggestions/extract` | `ai.suggestions.extract` | `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@extract` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review` |
| `GET|HEAD` | `/api/v1/ai/suggestions/{id}` | `ai.suggestions.show` | `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review` |
| `POST` | `/api/v1/ai/suggestions/{id}/approve` | `ai.suggestions.approve` | `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@approve` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review` |
| `POST` | `/api/v1/ai/suggestions/{id}/reject` | `ai.suggestions.reject` | `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@reject` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review` |
| `GET|HEAD` | `/api/v1/ai/usage-audit` | `ai.usage-audit` | `Modules\AiCognitive\Presentation\Http\Controllers\AiAuditController@index` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_admin` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/ai/accounting/coding`

- **Route Name**: `ai.accounting.coding`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@coding`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\SuggestCodingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `description`: `['required', 'string', 'min:3', 'max:2000']`
    - `amount`: `['nullable', 'numeric']`
    - `counterparty`: `['nullable', 'string', 'max:255']`
    - `source_type`: `['required', Rule::in(['bank_transaction', 'expense_receipt', 'document'])]`
    - `source_reference`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AiCognitive\Presentation\Http\Resources\AiSuggestionResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind->value`
  - `workflow`: `$this->workflow`
  - `source_type`: `$this->source_type`
  - `source_reference`: `$this->source_reference`
  - `source_text`: `$this->source_text`
  - `proposed_payload`: `$this->proposed_payload_json`
  - `field_confidences`: `$this->field_confidences_json ?? []`
  - `confidence`: `(float) $this->confidence`
  - `amount`: `$this->amount === null ? null : (float) $this->amount`
  - `reasoning`: `$this->reasoning`
  - `citations`: `$this->citations_json ?? []`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_feedback`: `$this->decision_feedback`
  - `final_payload`: `$this->final_payload_json`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai/accounting/reconciliation`

- **Route Name**: `ai.accounting.reconciliation`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@reconciliation`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\RunAiJobRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `with_anomaly_scan`: `['nullable', 'boolean']`
    - `limit`: `['nullable', 'integer', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AiCognitive\Presentation\Http\Resources\AiSuggestionResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind->value`
  - `workflow`: `$this->workflow`
  - `source_type`: `$this->source_type`
  - `source_reference`: `$this->source_reference`
  - `source_text`: `$this->source_text`
  - `proposed_payload`: `$this->proposed_payload_json`
  - `field_confidences`: `$this->field_confidences_json ?? []`
  - `confidence`: `(float) $this->confidence`
  - `amount`: `$this->amount === null ? null : (float) $this->amount`
  - `reasoning`: `$this->reasoning`
  - `citations`: `$this->citations_json ?? []`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_feedback`: `$this->decision_feedback`
  - `final_payload`: `$this->final_payload_json`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai/copilot/drafts`

- **Route Name**: `ai.copilot.drafts`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiCopilotController@draft`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_copilot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\GenerateDraftRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purpose`: `['required', Rule::in(DraftGenerationService::Purposes)]`
    - `language`: `['required', Rule::in(DraftGenerationService::Locales)]`
    - `facts`: `['required', 'array', 'min:1', 'max:30']`
    - `facts.*`: `['nullable', 'string', 'max:500']`
    - `instructions`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($runner->run($this->tenantId(), fn(): array => $service->draft($this->tenantId(), $this->userId(), $data['purpose'], $data['language'], (array) $data['facts'], $data['instructions'] ?? null))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai/copilot/index/rebuild`

- **Route Name**: `ai.copilot.index.rebuild`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiCopilotController@rebuildIndex`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\RunAiJobRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `with_anomaly_scan`: `['nullable', 'boolean']`
    - `limit`: `['nullable', 'integer', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new RebuildTenantVectorIndexCommand($this->tenantId(), $this->userId())), 'Index rebuild queued', Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai/copilot/query`

- **Route Name**: `ai.copilot.query`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiCopilotController@query`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_copilot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\CopilotQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `question`: `['required', 'string', 'min:3', 'max:2000']`
    - `mode`: `['nullable', Rule::in(['auto', 'analytics', 'knowledge'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new QueryErpCopilotQuery($user, $this->tenantId(), $data['question'], $data['mode'] ?? 'auto', app()->getLocale()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai/insights`

- **Route Name**: `ai.insights.dashboard`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiInsightController@dashboard`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\AiListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::enum(SuggestionStatus::class)]`
    - `kind`: `['nullable', Rule::enum(SuggestionKind::class)]`
    - `priority`: `['nullable', Rule::in(['low', 'normal', 'high'])]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `event_type`: `['nullable', 'string', 'max:40']`
    - `verify_chain`: `['nullable', 'boolean']`
    - `horizon_days`: `['nullable', 'integer', 'min:1', 'max:400']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AiCognitive\Presentation\Http\Resources\AiSuggestionResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind->value`
  - `workflow`: `$this->workflow`
  - `source_type`: `$this->source_type`
  - `source_reference`: `$this->source_reference`
  - `source_text`: `$this->source_text`
  - `proposed_payload`: `$this->proposed_payload_json`
  - `field_confidences`: `$this->field_confidences_json ?? []`
  - `confidence`: `(float) $this->confidence`
  - `amount`: `$this->amount === null ? null : (float) $this->amount`
  - `reasoning`: `$this->reasoning`
  - `citations`: `$this->citations_json ?? []`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_feedback`: `$this->decision_feedback`
  - `final_payload`: `$this->final_payload_json`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai/insights/generate`

- **Route Name**: `ai.insights.generate`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiInsightController@generate`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\RunAiJobRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `with_anomaly_scan`: `['nullable', 'boolean']`
    - `limit`: `['nullable', 'integer', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GeneratePredictiveInsightsCommand($this->tenantId(), $this->userId(), (bool) ($data['with_anomaly_scan'] ?? true))), 'Insights generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai/settings`

- **Route Name**: `ai.settings.show`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiSettingsController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AiCognitive\Presentation\Http\Resources\AiProviderConfigResource`
  - `id`: `$this->id`
  - `provider`: `$this->provider->value`
  - `label`: `$this->label`
  - `is_enabled`: `$this->is_enabled`
  - `is_default`: `$this->is_default`
  - `is_local`: `$this->provider->isLocal()`
  - `endpoint`: `$this->endpoint`
  - `model`: `$this->model`
  - `light_model`: `$this->light_model`
  - `embedding_model`: `$this->embedding_model`
  - `has_api_key`: `$this->apiKey() !== null`
  - `extra`: `$this->extra()`
  - `max_data_classification`: `$this->max_data_classification->value`
  - `pii_masking_enabled`: `$this->pii_masking_enabled`
  - `latency_sla_ms`: `$this->latency_sla_ms`
  - `monthly_token_budget`: `$this->monthly_token_budget`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ai/settings/providers/{provider}`

- **Route Name**: `ai.settings.providers.update`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiSettingsController@updateProvider`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_admin`

#### Parametri di Route e Query String
- **Route Params**: `provider`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\ConfigureAiProviderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `is_enabled`: `['required', 'boolean']`
    - `is_default`: `['nullable', 'boolean']`
    - `label`: `['nullable', 'string', 'max:120']`
    - `endpoint`: `['nullable', 'url:http,https', 'max:255']`
    - `model`: `['nullable', 'string', 'max:100']`
    - `light_model`: `['nullable', 'string', 'max:100']`
    - `embedding_model`: `['nullable', 'string', 'max:100']`
    - `api_key`: `['nullable', 'string', 'max:500']`
    - `extra`: `['nullable', 'array']`
    - `extra.deployment`: `['nullable', 'string', 'max:100']`
    - `extra.embedding_deployment`: `['nullable', 'string', 'max:100']`
    - `extra.api_version`: `['nullable', 'string', 'max:30', 'regex:/^[0-9a-z.-]+$/i']`
    - `max_data_classification`: `['required', Rule::enum(DataClassification::class)]`
    - `pii_masking_enabled`: `['required', 'boolean']`
    - `latency_sla_ms`: `['nullable', 'integer', 'min:100', 'max:120000']`
    - `monthly_token_budget`: `['nullable', 'integer', 'min:0']`
    - `rate_limit_per_minute`: `['nullable', 'integer', 'min:1', 'max:10000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AiCognitive\Presentation\Http\Resources\AiProviderConfigResource`
  - `id`: `$this->id`
  - `provider`: `$this->provider->value`
  - `label`: `$this->label`
  - `is_enabled`: `$this->is_enabled`
  - `is_default`: `$this->is_default`
  - `is_local`: `$this->provider->isLocal()`
  - `endpoint`: `$this->endpoint`
  - `model`: `$this->model`
  - `light_model`: `$this->light_model`
  - `embedding_model`: `$this->embedding_model`
  - `has_api_key`: `$this->apiKey() !== null`
  - `extra`: `$this->extra()`
  - `max_data_classification`: `$this->max_data_classification->value`
  - `pii_masking_enabled`: `$this->pii_masking_enabled`
  - `latency_sla_ms`: `$this->latency_sla_ms`
  - `monthly_token_budget`: `$this->monthly_token_budget`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ai/settings/rules/{workflow}`

- **Route Name**: `ai.settings.rules.update`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiSettingsController@updateRule`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_admin`

#### Parametri di Route e Query String
- **Route Params**: `workflow`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\ConfigureAutomationRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `is_enabled`: `['required', 'boolean']`
    - `auto_approve_enabled`: `['required', 'boolean']`
    - `auto_approve_min_confidence`: `['required', 'numeric', 'min:0.5', 'max:1']`
    - `max_auto_amount`: `['nullable', 'numeric', 'min:0']`
    - `data_classification`: `['required', Rule::enum(DataClassification::class)]`
    - `preferred_provider`: `['nullable', Rule::enum(AiProviderType::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['workflow' => $rule->workflow, 'is_enabled' => $rule->is_enabled, 'auto_approve_enabled' => $rule->auto_approve_enabled, 'auto_approve_min_confidence' => (float) $rule->auto_approve_min_confidence, 'max_auto_amount' => $rule->max_auto_amount === null ? null : (float) $rule->max_auto_amount, 'data_classification' => $rule->data_classification->value, 'preferred_provider' => $rule->preferred_provider], 'Automation rule saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($workflow, ConfigureAutomationRuleRequest::workflows(), true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai/suggestions`

- **Route Name**: `ai.suggestions.index`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@index`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\AiListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::enum(SuggestionStatus::class)]`
    - `kind`: `['nullable', Rule::enum(SuggestionKind::class)]`
    - `priority`: `['nullable', Rule::in(['low', 'normal', 'high'])]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `event_type`: `['nullable', 'string', 'max:40']`
    - `verify_chain`: `['nullable', 'boolean']`
    - `horizon_days`: `['nullable', 'integer', 'min:1', 'max:400']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AiCognitive\Presentation\Http\Resources\AiSuggestionResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind->value`
  - `workflow`: `$this->workflow`
  - `source_type`: `$this->source_type`
  - `source_reference`: `$this->source_reference`
  - `source_text`: `$this->source_text`
  - `proposed_payload`: `$this->proposed_payload_json`
  - `field_confidences`: `$this->field_confidences_json ?? []`
  - `confidence`: `(float) $this->confidence`
  - `amount`: `$this->amount === null ? null : (float) $this->amount`
  - `reasoning`: `$this->reasoning`
  - `citations`: `$this->citations_json ?? []`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_feedback`: `$this->decision_feedback`
  - `final_payload`: `$this->final_payload_json`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai/suggestions/extract`

- **Route Name**: `ai.suggestions.extract`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@extract`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\ExtractCognitiveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['required', Rule::in(array_map(static fn(SuggestionKind $kind): string => $kind->value, array_filter(SuggestionKind::cases(), static fn(SuggestionKind $kind): bool => $kind->isDraftEntity())))]`
    - `source_type`: `['required', Rule::in(['email', 'rfq', 'delivery_note', 'support_ticket', 'document'])]`
    - `text`: `['required', 'string', 'min:10', 'max:20000']`
    - `source_reference`: `['nullable', 'string', 'max:120']`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AiCognitive\Presentation\Http\Resources\AiSuggestionResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind->value`
  - `workflow`: `$this->workflow`
  - `source_type`: `$this->source_type`
  - `source_reference`: `$this->source_reference`
  - `source_text`: `$this->source_text`
  - `proposed_payload`: `$this->proposed_payload_json`
  - `field_confidences`: `$this->field_confidences_json ?? []`
  - `confidence`: `(float) $this->confidence`
  - `amount`: `$this->amount === null ? null : (float) $this->amount`
  - `reasoning`: `$this->reasoning`
  - `citations`: `$this->citations_json ?? []`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_feedback`: `$this->decision_feedback`
  - `final_payload`: `$this->final_payload_json`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai/suggestions/{id}`

- **Route Name**: `ai.suggestions.show`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AiCognitive\Presentation\Http\Resources\AiSuggestionResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind->value`
  - `workflow`: `$this->workflow`
  - `source_type`: `$this->source_type`
  - `source_reference`: `$this->source_reference`
  - `source_text`: `$this->source_text`
  - `proposed_payload`: `$this->proposed_payload_json`
  - `field_confidences`: `$this->field_confidences_json ?? []`
  - `confidence`: `(float) $this->confidence`
  - `amount`: `$this->amount === null ? null : (float) $this->amount`
  - `reasoning`: `$this->reasoning`
  - `citations`: `$this->citations_json ?? []`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_feedback`: `$this->decision_feedback`
  - `final_payload`: `$this->final_payload_json`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai/suggestions/{id}/approve`

- **Route Name**: `ai.suggestions.approve`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@approve`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\ApproveAiSuggestionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `edited_payload`: `['nullable', 'array']`
    - `feedback`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AiCognitive\Presentation\Http\Resources\AiSuggestionResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind->value`
  - `workflow`: `$this->workflow`
  - `source_type`: `$this->source_type`
  - `source_reference`: `$this->source_reference`
  - `source_text`: `$this->source_text`
  - `proposed_payload`: `$this->proposed_payload_json`
  - `field_confidences`: `$this->field_confidences_json ?? []`
  - `confidence`: `(float) $this->confidence`
  - `amount`: `$this->amount === null ? null : (float) $this->amount`
  - `reasoning`: `$this->reasoning`
  - `citations`: `$this->citations_json ?? []`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_feedback`: `$this->decision_feedback`
  - `final_payload`: `$this->final_payload_json`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ai/suggestions/{id}/reject`

- **Route Name**: `ai.suggestions.reject`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiSuggestionController@reject`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_review`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\RejectAiSuggestionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AiCognitive\Presentation\Http\Resources\AiSuggestionResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind->value`
  - `workflow`: `$this->workflow`
  - `source_type`: `$this->source_type`
  - `source_reference`: `$this->source_reference`
  - `source_text`: `$this->source_text`
  - `proposed_payload`: `$this->proposed_payload_json`
  - `field_confidences`: `$this->field_confidences_json ?? []`
  - `confidence`: `(float) $this->confidence`
  - `amount`: `$this->amount === null ? null : (float) $this->amount`
  - `reasoning`: `$this->reasoning`
  - `citations`: `$this->citations_json ?? []`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority`
  - `provider_used`: `$this->provider_used`
  - `model_used`: `$this->model_used`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_feedback`: `$this->decision_feedback`
  - `final_payload`: `$this->final_payload_json`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ai/usage-audit`

- **Route Name**: `ai.usage-audit`
- **Action**: `Modules\AiCognitive\Presentation\Http\Controllers\AiAuditController@index`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ai_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AiCognitive\Presentation\Http\Requests\AiListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::enum(SuggestionStatus::class)]`
    - `kind`: `['nullable', Rule::enum(SuggestionKind::class)]`
    - `priority`: `['nullable', Rule::in(['low', 'normal', 'high'])]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `event_type`: `['nullable', 'string', 'max:40']`
    - `verify_chain`: `['nullable', 'boolean']`
    - `horizon_days`: `['nullable', 'integer', 'min:1', 'max:400']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['period' => $result['period'], 'usage' => $result['usage'], 'chain' => $result['chain'], 'audit' => array_map(static fn($row): array => ['sequence' => $row->sequence, 'event_type' => $row->event_type, 'actor_user_id' => $row->actor_user_id, 'subject_type' => $row->subject_type, 'subject_id' => $row->subject_id, 'provider' => $row->provider, 'model' => $row->model, 'confidence' => $row->confidence === null ? null : (float) $row->confidence, 'payload' => $row->payload_json, 'hash' => $row->hash, 'created_at' => $row->created_at?->toIso8601String()], $result['audit']->items())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

