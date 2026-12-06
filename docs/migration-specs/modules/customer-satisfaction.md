# Modulo: CUSTOMER SATISFACTION

Totale endpoint: **32**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/customer-satisfaction/analytics/breakdown` | `customer-satisfaction.analytics.breakdown` | `Modules\CustomerSatisfaction\Http\Controllers\AnalyticsController@breakdown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/analytics/overview` | `customer-satisfaction.analytics.overview` | `Modules\CustomerSatisfaction\Http\Controllers\AnalyticsController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/analytics/sentiment` | `customer-satisfaction.analytics.sentiment` | `Modules\CustomerSatisfaction\Http\Controllers\AnalyticsController@sentiment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/analytics/trend` | `customer-satisfaction.analytics.trend` | `Modules\CustomerSatisfaction\Http\Controllers\AnalyticsController@trend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/dispatches` | `customer-satisfaction.dispatches.index` | `Modules\CustomerSatisfaction\Http\Controllers\DispatchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `POST` | `/api/v1/customer-satisfaction/dispatches/process` | `customer-satisfaction.dispatches.process` | `Modules\CustomerSatisfaction\Http\Controllers\DispatchController@process` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/dispatches/{id}` | `customer-satisfaction.dispatches.show` | `Modules\CustomerSatisfaction\Http\Controllers\DispatchController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/lookups` | `customer-satisfaction.lookups` | `Modules\CustomerSatisfaction\Http\Controllers\LookupController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/recovery-cases` | `customer-satisfaction.recovery-cases.index` | `Modules\CustomerSatisfaction\Http\Controllers\RecoveryCaseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/recovery-cases/{id}` | `customer-satisfaction.recovery-cases.show` | `Modules\CustomerSatisfaction\Http\Controllers\RecoveryCaseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `PUT` | `/api/v1/customer-satisfaction/recovery-cases/{id}/assign` | `customer-satisfaction.recovery-cases.assign` | `Modules\CustomerSatisfaction\Http\Controllers\RecoveryCaseController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `POST` | `/api/v1/customer-satisfaction/recovery-cases/{id}/transition` | `customer-satisfaction.recovery-cases.transition` | `Modules\CustomerSatisfaction\Http\Controllers\RecoveryCaseController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/reports` | `customer-satisfaction.reports.index` | `Modules\CustomerSatisfaction\Http\Controllers\ReportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `POST` | `/api/v1/customer-satisfaction/reports` | `customer-satisfaction.reports.store` | `Modules\CustomerSatisfaction\Http\Controllers\ReportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/reports/{id}` | `customer-satisfaction.reports.show` | `Modules\CustomerSatisfaction\Http\Controllers\ReportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/reports/{id}/export` | `customer-satisfaction.reports.export` | `Modules\CustomerSatisfaction\Http\Controllers\ReportController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/responses` | `customer-satisfaction.responses.index` | `Modules\CustomerSatisfaction\Http\Controllers\ResponseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/responses/{id}` | `customer-satisfaction.responses.show` | `Modules\CustomerSatisfaction\Http\Controllers\ResponseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/responses/{id}/voice` | `customer-satisfaction.responses.voice` | `Modules\CustomerSatisfaction\Http\Controllers\ResponseController@voice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/templates` | `customer-satisfaction.templates.index` | `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `POST` | `/api/v1/customer-satisfaction/templates` | `customer-satisfaction.templates.store` | `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `POST` | `/api/v1/customer-satisfaction/templates/install-defaults` | `customer-satisfaction.templates.install-defaults` | `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@installDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/customer-satisfaction/templates/{id}` | `customer-satisfaction.templates.show` | `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `PUT` | `/api/v1/customer-satisfaction/templates/{id}` | `customer-satisfaction.templates.update` | `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `DELETE` | `/api/v1/customer-satisfaction/templates/{id}` | `customer-satisfaction.templates.destroy` | `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `POST` | `/api/v1/customer-satisfaction/triggers` | `customer-satisfaction.triggers.store` | `Modules\CustomerSatisfaction\Http\Controllers\DispatchController@trigger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction` |
| `GET|HEAD` | `/api/v1/public/surveys/{token}` | `customer-satisfaction.public.show` | `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/public/surveys/{token}/feedback` | `customer-satisfaction.public.feedback` | `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@feedback` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\SetLocale` |
| `GET|POST|HEAD` | `/api/v1/public/surveys/{token}/opt-out` | `customer-satisfaction.public.opt-out` | `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@optOut` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/public/surveys/{token}/rate/{score}` | `customer-satisfaction.public.rate` | `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@rate` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/public/surveys/{token}/respond` | `customer-satisfaction.public.respond` | `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@respond` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/public/surveys/{token}/whatsapp-reply` | `customer-satisfaction.public.whatsapp-reply` | `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@whatsappReply` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\SetLocale` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/customer-satisfaction/analytics/breakdown`

- **Route Name**: `customer-satisfaction.analytics.breakdown`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\AnalyticsController@breakdown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `group_by` (default: `'department'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `survey_type`: `['nullable', Rule::enum(SurveyType::class)]`
    - `trigger_event`: `['nullable', Rule::enum(SurveyTriggerEvent::class)]`
    - `dispatch_status`: `['nullable', Rule::enum(DispatchStatus::class)]`
    - `status`: `['nullable', Rule::enum(RecoveryStatus::class)]`
    - `priority`: `['nullable', Rule::enum(RecoveryPriority::class)]`
    - `is_detractor`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `customer_id`: `['nullable', 'uuid']`
    - `department_code`: `['nullable', 'string', 'max:60']`
    - `technician_id`: `['nullable', 'uuid']`
    - `product_line_code`: `['nullable', 'string', 'max:60']`
    - `branch_code`: `['nullable', 'string', 'max:60']`
    - `group_by`: `['nullable', Rule::enum(ReportGroupBy::class)]`
    - `granularity`: `['nullable', Rule::in(['day', 'week', 'month', 'quarter'])]`
    - `open_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['group_by' => $groupBy->value, 'rows' => $this->analytics->breakdown($groupBy, $request->validated())], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->breakdown()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/analytics/overview`

- **Route Name**: `customer-satisfaction.analytics.overview`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\AnalyticsController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `survey_type`: `['nullable', Rule::enum(SurveyType::class)]`
    - `trigger_event`: `['nullable', Rule::enum(SurveyTriggerEvent::class)]`
    - `dispatch_status`: `['nullable', Rule::enum(DispatchStatus::class)]`
    - `status`: `['nullable', Rule::enum(RecoveryStatus::class)]`
    - `priority`: `['nullable', Rule::enum(RecoveryPriority::class)]`
    - `is_detractor`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `customer_id`: `['nullable', 'uuid']`
    - `department_code`: `['nullable', 'string', 'max:60']`
    - `technician_id`: `['nullable', 'uuid']`
    - `product_line_code`: `['nullable', 'string', 'max:60']`
    - `branch_code`: `['nullable', 'string', 'max:60']`
    - `group_by`: `['nullable', Rule::enum(ReportGroupBy::class)]`
    - `granularity`: `['nullable', Rule::in(['day', 'week', 'month', 'quarter'])]`
    - `open_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->analytics->overview($request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/analytics/sentiment`

- **Route Name**: `customer-satisfaction.analytics.sentiment`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\AnalyticsController@sentiment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `survey_type`: `['nullable', Rule::enum(SurveyType::class)]`
    - `trigger_event`: `['nullable', Rule::enum(SurveyTriggerEvent::class)]`
    - `dispatch_status`: `['nullable', Rule::enum(DispatchStatus::class)]`
    - `status`: `['nullable', Rule::enum(RecoveryStatus::class)]`
    - `priority`: `['nullable', Rule::enum(RecoveryPriority::class)]`
    - `is_detractor`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `customer_id`: `['nullable', 'uuid']`
    - `department_code`: `['nullable', 'string', 'max:60']`
    - `technician_id`: `['nullable', 'uuid']`
    - `product_line_code`: `['nullable', 'string', 'max:60']`
    - `branch_code`: `['nullable', 'string', 'max:60']`
    - `group_by`: `['nullable', Rule::enum(ReportGroupBy::class)]`
    - `granularity`: `['nullable', Rule::in(['day', 'week', 'month', 'quarter'])]`
    - `open_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->analytics->sentiment($request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->sentiment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/analytics/trend`

- **Route Name**: `customer-satisfaction.analytics.trend`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\AnalyticsController@trend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `granularity` (default: `'month'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `survey_type`: `['nullable', Rule::enum(SurveyType::class)]`
    - `trigger_event`: `['nullable', Rule::enum(SurveyTriggerEvent::class)]`
    - `dispatch_status`: `['nullable', Rule::enum(DispatchStatus::class)]`
    - `status`: `['nullable', Rule::enum(RecoveryStatus::class)]`
    - `priority`: `['nullable', Rule::enum(RecoveryPriority::class)]`
    - `is_detractor`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `customer_id`: `['nullable', 'uuid']`
    - `department_code`: `['nullable', 'string', 'max:60']`
    - `technician_id`: `['nullable', 'uuid']`
    - `product_line_code`: `['nullable', 'string', 'max:60']`
    - `branch_code`: `['nullable', 'string', 'max:60']`
    - `group_by`: `['nullable', Rule::enum(ReportGroupBy::class)]`
    - `granularity`: `['nullable', Rule::in(['day', 'week', 'month', 'quarter'])]`
    - `open_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['granularity' => $granularity, 'rows' => $this->analytics->trend($granularity, $request->validated())], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->trend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/dispatches`

- **Route Name**: `customer-satisfaction.dispatches.index`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\DispatchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `dispatch_status`
  - `trigger_event`
  - `customer_id`
  - `survey_type`
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `survey_type`: `['nullable', Rule::enum(SurveyType::class)]`
    - `trigger_event`: `['nullable', Rule::enum(SurveyTriggerEvent::class)]`
    - `dispatch_status`: `['nullable', Rule::enum(DispatchStatus::class)]`
    - `status`: `['nullable', Rule::enum(RecoveryStatus::class)]`
    - `priority`: `['nullable', Rule::enum(RecoveryPriority::class)]`
    - `is_detractor`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `customer_id`: `['nullable', 'uuid']`
    - `department_code`: `['nullable', 'string', 'max:60']`
    - `technician_id`: `['nullable', 'uuid']`
    - `product_line_code`: `['nullable', 'string', 'max:60']`
    - `branch_code`: `['nullable', 'string', 'max:60']`
    - `group_by`: `['nullable', Rule::enum(ReportGroupBy::class)]`
    - `granularity`: `['nullable', Rule::in(['day', 'week', 'month', 'quarter'])]`
    - `open_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['template', 'customer']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customer-satisfaction/dispatches/process`

- **Route Name**: `customer-satisfaction.dispatches.process`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\DispatchController@process`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($processor->processDue(), $this->message('dispatches_processed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/dispatches/{id}`

- **Route Name**: `customer-satisfaction.dispatches.show`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\DispatchController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\SurveyDispatchResource`
  - `id`: `$this->id`
  - `survey_template_id`: `$this->survey_template_id`
  - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
  - `survey_type`: `$this->whenLoaded('template', fn() => $this->template?->survey_type->value)`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
  - `trigger_event`: `$this->trigger_event->value`
  - `source_entity_type`: `$this->source_entity_type`
  - `source_entity_id`: `$this->source_entity_id`
  - `channel`: `$this->channel->value`
  - `locale`: `$this->locale`
  - `status`: `$this->status->value`
  - `throttle_reason`: `$this->throttle_reason?->value`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `metadata`: `$this->metadata ?? []`
  - `response`: `$this->whenLoaded('response', fn() => $this->response === null ? null : new SurveyResponseResource($this->response))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CustomerSatisfaction\Http\Resources\SurveyResponseResource`**:
    - `id`: `$this->id`
    - `survey_dispatch_id`: `$this->survey_dispatch_id`
    - `survey_template_id`: `$this->survey_template_id`
    - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
    - `survey_type`: `$this->survey_type->value`
    - `score`: `$this->score`
    - `normalized_band`: `$this->normalized_band->value`
    - `is_detractor`: `$this->is_detractor`
    - `comment_text`: `$this->comment_text`
    - `has_voice`: `$this->voice_attachment_path !== null`
    - `voice_duration_seconds`: `$this->voice_duration_seconds`
    - `voice_transcript`: `$this->voice_transcript`
    - `sentiment_score`: `$this->sentiment_score === null ? null : (float) $this->sentiment_score`
    - `sentiment_label`: `$this->sentiment_label`
    - `sentiment_topics`: `$this->sentiment_topics ?? []`
    - `department_code`: `$this->department_code`
    - `technician_id`: `$this->technician_id`
    - `product_line_code`: `$this->product_line_code`
    - `branch_code`: `$this->branch_code`
    - `submitted_via`: `$this->submitted_via->value`
    - `locale`: `$this->locale`
    - `initial_clicked_at`: `$this->initial_clicked_at->toIso8601String()`
    - `comment_updated_at`: `$this->comment_updated_at?->toIso8601String()`
    - `recovery_case_id`: `$this->whenLoaded('recoveryCase', fn() => $this->recoveryCase?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['template', 'customer', 'response']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/lookups`

- **Route Name**: `customer-satisfaction.lookups`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\LookupController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['survey_types' => SurveyType::values(), 'scales' => $scales, 'trigger_events' => SurveyTriggerEvent::values(), 'channels' => SurveyChannel::values(), 'dispatch_statuses' => DispatchStatus::values(), 'throttle_reasons' => ThrottleReason::values(), 'bands' => ResponseBand::values(), 'recovery_statuses' => RecoveryStatus::values(), 'recovery_priorities' => RecoveryPriority::values(), 'group_by' => ReportGroupBy::values(), 'submitted_via' => SubmittedVia::values(), 'locales' => SurveyLocale::Supported, 'root_causes' => config('customer_satisfaction.root_causes')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/recovery-cases`

- **Route Name**: `customer-satisfaction.recovery-cases.index`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\RecoveryCaseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `open_only`
  - `priority`
  - `customer_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `survey_type`: `['nullable', Rule::enum(SurveyType::class)]`
    - `trigger_event`: `['nullable', Rule::enum(SurveyTriggerEvent::class)]`
    - `dispatch_status`: `['nullable', Rule::enum(DispatchStatus::class)]`
    - `status`: `['nullable', Rule::enum(RecoveryStatus::class)]`
    - `priority`: `['nullable', Rule::enum(RecoveryPriority::class)]`
    - `is_detractor`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `customer_id`: `['nullable', 'uuid']`
    - `department_code`: `['nullable', 'string', 'max:60']`
    - `technician_id`: `['nullable', 'uuid']`
    - `product_line_code`: `['nullable', 'string', 'max:60']`
    - `branch_code`: `['nullable', 'string', 'max:60']`
    - `group_by`: `['nullable', Rule::enum(ReportGroupBy::class)]`
    - `granularity`: `['nullable', Rule::in(['day', 'week', 'month', 'quarter'])]`
    - `open_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/recovery-cases/{id}`

- **Route Name**: `customer-satisfaction.recovery-cases.show`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\RecoveryCaseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\RecoveryCaseResource`
  - `id`: `$this->id`
  - `survey_response_id`: `$this->survey_response_id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
  - `account_manager_name`: `$this->whenLoaded('accountManager', fn() => $this->accountManager?->name)`
  - `support_lead_name`: `$this->whenLoaded('supportLead', fn() => $this->supportLead?->name)`
  - `assigned_account_manager_id`: `$this->assigned_account_manager_id`
  - `assigned_support_lead_id`: `$this->assigned_support_lead_id`
  - `crm_task_id`: `$this->crm_task_id`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `next_statuses`: `array_map(static fn($status): string => $status->value, $this->status->next())`
  - `sla_due_at`: `$this->sla_due_at->toIso8601String()`
  - `sla_breached`: `$this->isSlaBreached()`
  - `first_contacted_at`: `$this->first_contacted_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `churn_risk_updated`: `$this->churn_risk_updated`
  - `previous_churn_risk`: `$this->previous_churn_risk`
  - `new_churn_risk`: `$this->new_churn_risk`
  - `resolution_summary`: `$this->resolution_summary`
  - `root_cause_code`: `$this->root_cause_code`
  - `response`: `$this->whenLoaded('response', fn() => new SurveyResponseResource($this->response))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CustomerSatisfaction\Http\Resources\SurveyResponseResource`**:
    - `id`: `$this->id`
    - `survey_dispatch_id`: `$this->survey_dispatch_id`
    - `survey_template_id`: `$this->survey_template_id`
    - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
    - `survey_type`: `$this->survey_type->value`
    - `score`: `$this->score`
    - `normalized_band`: `$this->normalized_band->value`
    - `is_detractor`: `$this->is_detractor`
    - `comment_text`: `$this->comment_text`
    - `has_voice`: `$this->voice_attachment_path !== null`
    - `voice_duration_seconds`: `$this->voice_duration_seconds`
    - `voice_transcript`: `$this->voice_transcript`
    - `sentiment_score`: `$this->sentiment_score === null ? null : (float) $this->sentiment_score`
    - `sentiment_label`: `$this->sentiment_label`
    - `sentiment_topics`: `$this->sentiment_topics ?? []`
    - `department_code`: `$this->department_code`
    - `technician_id`: `$this->technician_id`
    - `product_line_code`: `$this->product_line_code`
    - `branch_code`: `$this->branch_code`
    - `submitted_via`: `$this->submitted_via->value`
    - `locale`: `$this->locale`
    - `initial_clicked_at`: `$this->initial_clicked_at->toIso8601String()`
    - `comment_updated_at`: `$this->comment_updated_at?->toIso8601String()`
    - `recovery_case_id`: `$this->whenLoaded('recoveryCase', fn() => $this->recoveryCase?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/customer-satisfaction/recovery-cases/{id}/assign`

- **Route Name**: `customer-satisfaction.recovery-cases.assign`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\RecoveryCaseController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\AssignCaseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assigned_account_manager_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `assigned_support_lead_id`: `['nullable', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\RecoveryCaseResource`
  - `id`: `$this->id`
  - `survey_response_id`: `$this->survey_response_id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
  - `account_manager_name`: `$this->whenLoaded('accountManager', fn() => $this->accountManager?->name)`
  - `support_lead_name`: `$this->whenLoaded('supportLead', fn() => $this->supportLead?->name)`
  - `assigned_account_manager_id`: `$this->assigned_account_manager_id`
  - `assigned_support_lead_id`: `$this->assigned_support_lead_id`
  - `crm_task_id`: `$this->crm_task_id`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `next_statuses`: `array_map(static fn($status): string => $status->value, $this->status->next())`
  - `sla_due_at`: `$this->sla_due_at->toIso8601String()`
  - `sla_breached`: `$this->isSlaBreached()`
  - `first_contacted_at`: `$this->first_contacted_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `churn_risk_updated`: `$this->churn_risk_updated`
  - `previous_churn_risk`: `$this->previous_churn_risk`
  - `new_churn_risk`: `$this->new_churn_risk`
  - `resolution_summary`: `$this->resolution_summary`
  - `root_cause_code`: `$this->root_cause_code`
  - `response`: `$this->whenLoaded('response', fn() => new SurveyResponseResource($this->response))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CustomerSatisfaction\Http\Resources\SurveyResponseResource`**:
    - `id`: `$this->id`
    - `survey_dispatch_id`: `$this->survey_dispatch_id`
    - `survey_template_id`: `$this->survey_template_id`
    - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
    - `survey_type`: `$this->survey_type->value`
    - `score`: `$this->score`
    - `normalized_band`: `$this->normalized_band->value`
    - `is_detractor`: `$this->is_detractor`
    - `comment_text`: `$this->comment_text`
    - `has_voice`: `$this->voice_attachment_path !== null`
    - `voice_duration_seconds`: `$this->voice_duration_seconds`
    - `voice_transcript`: `$this->voice_transcript`
    - `sentiment_score`: `$this->sentiment_score === null ? null : (float) $this->sentiment_score`
    - `sentiment_label`: `$this->sentiment_label`
    - `sentiment_topics`: `$this->sentiment_topics ?? []`
    - `department_code`: `$this->department_code`
    - `technician_id`: `$this->technician_id`
    - `product_line_code`: `$this->product_line_code`
    - `branch_code`: `$this->branch_code`
    - `submitted_via`: `$this->submitted_via->value`
    - `locale`: `$this->locale`
    - `initial_clicked_at`: `$this->initial_clicked_at->toIso8601String()`
    - `comment_updated_at`: `$this->comment_updated_at?->toIso8601String()`
    - `recovery_case_id`: `$this->whenLoaded('recoveryCase', fn() => $this->recoveryCase?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customer-satisfaction/recovery-cases/{id}/transition`

- **Route Name**: `customer-satisfaction.recovery-cases.transition`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\RecoveryCaseController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\TransitionCaseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::enum(RecoveryStatus::class)]`
    - `root_cause_code`: `['nullable', 'string', 'max:60']`
    - `resolution_summary`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\RecoveryCaseResource`
  - `id`: `$this->id`
  - `survey_response_id`: `$this->survey_response_id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
  - `account_manager_name`: `$this->whenLoaded('accountManager', fn() => $this->accountManager?->name)`
  - `support_lead_name`: `$this->whenLoaded('supportLead', fn() => $this->supportLead?->name)`
  - `assigned_account_manager_id`: `$this->assigned_account_manager_id`
  - `assigned_support_lead_id`: `$this->assigned_support_lead_id`
  - `crm_task_id`: `$this->crm_task_id`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `next_statuses`: `array_map(static fn($status): string => $status->value, $this->status->next())`
  - `sla_due_at`: `$this->sla_due_at->toIso8601String()`
  - `sla_breached`: `$this->isSlaBreached()`
  - `first_contacted_at`: `$this->first_contacted_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `churn_risk_updated`: `$this->churn_risk_updated`
  - `previous_churn_risk`: `$this->previous_churn_risk`
  - `new_churn_risk`: `$this->new_churn_risk`
  - `resolution_summary`: `$this->resolution_summary`
  - `root_cause_code`: `$this->root_cause_code`
  - `response`: `$this->whenLoaded('response', fn() => new SurveyResponseResource($this->response))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CustomerSatisfaction\Http\Resources\SurveyResponseResource`**:
    - `id`: `$this->id`
    - `survey_dispatch_id`: `$this->survey_dispatch_id`
    - `survey_template_id`: `$this->survey_template_id`
    - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
    - `survey_type`: `$this->survey_type->value`
    - `score`: `$this->score`
    - `normalized_band`: `$this->normalized_band->value`
    - `is_detractor`: `$this->is_detractor`
    - `comment_text`: `$this->comment_text`
    - `has_voice`: `$this->voice_attachment_path !== null`
    - `voice_duration_seconds`: `$this->voice_duration_seconds`
    - `voice_transcript`: `$this->voice_transcript`
    - `sentiment_score`: `$this->sentiment_score === null ? null : (float) $this->sentiment_score`
    - `sentiment_label`: `$this->sentiment_label`
    - `sentiment_topics`: `$this->sentiment_topics ?? []`
    - `department_code`: `$this->department_code`
    - `technician_id`: `$this->technician_id`
    - `product_line_code`: `$this->product_line_code`
    - `branch_code`: `$this->branch_code`
    - `submitted_via`: `$this->submitted_via->value`
    - `locale`: `$this->locale`
    - `initial_clicked_at`: `$this->initial_clicked_at->toIso8601String()`
    - `comment_updated_at`: `$this->comment_updated_at?->toIso8601String()`
    - `recovery_case_id`: `$this->whenLoaded('recoveryCase', fn() => $this->recoveryCase?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/reports`

- **Route Name**: `customer-satisfaction.reports.index`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\ReportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `survey_type`: `['nullable', Rule::enum(SurveyType::class)]`
    - `trigger_event`: `['nullable', Rule::enum(SurveyTriggerEvent::class)]`
    - `dispatch_status`: `['nullable', Rule::enum(DispatchStatus::class)]`
    - `status`: `['nullable', Rule::enum(RecoveryStatus::class)]`
    - `priority`: `['nullable', Rule::enum(RecoveryPriority::class)]`
    - `is_detractor`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `customer_id`: `['nullable', 'uuid']`
    - `department_code`: `['nullable', 'string', 'max:60']`
    - `technician_id`: `['nullable', 'uuid']`
    - `product_line_code`: `['nullable', 'string', 'max:60']`
    - `branch_code`: `['nullable', 'string', 'max:60']`
    - `group_by`: `['nullable', Rule::enum(ReportGroupBy::class)]`
    - `granularity`: `['nullable', Rule::in(['day', 'week', 'month', 'quarter'])]`
    - `open_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customer-satisfaction/reports`

- **Route Name**: `customer-satisfaction.reports.store`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\ReportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\GenerateReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['nullable', 'string', 'max:200']`
    - `group_by`: `['sometimes', Rule::enum(ReportGroupBy::class)]`
    - `filters`: `['nullable', 'array']`
    - `filters.from`: `['nullable', 'date']`
    - `filters.to`: `['nullable', 'date', 'after_or_equal:filters.from']`
    - `filters.survey_type`: `['nullable', Rule::enum(SurveyType::class)]`
    - `filters.department_code`: `['nullable', 'string', 'max:60']`
    - `filters.technician_id`: `['nullable', 'uuid']`
    - `filters.product_line_code`: `['nullable', 'string', 'max:60']`
    - `filters.branch_code`: `['nullable', 'string', 'max:60']`
    - `management_review_notes`: `['nullable', 'string', 'max:8000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\Iso9001ReportResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `group_by`: `$this->group_by->value`
  - `filters`: `$this->filters ?? []`
  - `metrics_snapshot`: `$this->when($request->routeIs('customer-satisfaction.reports.show'), $this->metrics_snapshot)`
  - `headline`: `['nps' => $this->metrics_snapshot['overview']['kpis']['nps']['score'] ?? null, 'csat_pct' => $this->metrics_snapshot['overview']['kpis']['csat']['positive_pct'] ?? null, 'ces_average' => $this->metrics_snapshot['overview']['kpis']['ces']['average'] ?? null, 'sla_compliance' => $this->metrics_snapshot['overview']['closed_loop']['sla_compliance'] ?? null]`
  - `management_review_notes`: `$this->management_review_notes`
  - `generated_by_user_id`: `$this->generated_by_user_id`
  - `exported_format`: `$this->exported_format`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/reports/{id}`

- **Route Name**: `customer-satisfaction.reports.show`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\ReportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\Iso9001ReportResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `group_by`: `$this->group_by->value`
  - `filters`: `$this->filters ?? []`
  - `metrics_snapshot`: `$this->when($request->routeIs('customer-satisfaction.reports.show'), $this->metrics_snapshot)`
  - `headline`: `['nps' => $this->metrics_snapshot['overview']['kpis']['nps']['score'] ?? null, 'csat_pct' => $this->metrics_snapshot['overview']['kpis']['csat']['positive_pct'] ?? null, 'ces_average' => $this->metrics_snapshot['overview']['kpis']['ces']['average'] ?? null, 'sla_compliance' => $this->metrics_snapshot['overview']['closed_loop']['sla_compliance'] ?? null]`
  - `management_review_notes`: `$this->management_review_notes`
  - `generated_by_user_id`: `$this->generated_by_user_id`
  - `exported_format`: `$this->exported_format`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/reports/{id}/export`

- **Route Name**: `customer-satisfaction.reports.export`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\ReportController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format` (default: `'html'`)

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

### `GET|HEAD /api/v1/customer-satisfaction/responses`

- **Route Name**: `customer-satisfaction.responses.index`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\ResponseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `q`
  - `survey_type`
  - `is_detractor`
  - `customer_id`
  - `department_code`
  - `technician_id`
  - `product_line_code`
  - `branch_code`
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `survey_type`: `['nullable', Rule::enum(SurveyType::class)]`
    - `trigger_event`: `['nullable', Rule::enum(SurveyTriggerEvent::class)]`
    - `dispatch_status`: `['nullable', Rule::enum(DispatchStatus::class)]`
    - `status`: `['nullable', Rule::enum(RecoveryStatus::class)]`
    - `priority`: `['nullable', Rule::enum(RecoveryPriority::class)]`
    - `is_detractor`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `customer_id`: `['nullable', 'uuid']`
    - `department_code`: `['nullable', 'string', 'max:60']`
    - `technician_id`: `['nullable', 'uuid']`
    - `product_line_code`: `['nullable', 'string', 'max:60']`
    - `branch_code`: `['nullable', 'string', 'max:60']`
    - `group_by`: `['nullable', Rule::enum(ReportGroupBy::class)]`
    - `granularity`: `['nullable', Rule::in(['day', 'week', 'month', 'quarter'])]`
    - `open_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['template', 'customer', 'recoveryCase']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/responses/{id}`

- **Route Name**: `customer-satisfaction.responses.show`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\ResponseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\SurveyResponseResource`
  - `id`: `$this->id`
  - `survey_dispatch_id`: `$this->survey_dispatch_id`
  - `survey_template_id`: `$this->survey_template_id`
  - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
  - `survey_type`: `$this->survey_type->value`
  - `score`: `$this->score`
  - `normalized_band`: `$this->normalized_band->value`
  - `is_detractor`: `$this->is_detractor`
  - `comment_text`: `$this->comment_text`
  - `has_voice`: `$this->voice_attachment_path !== null`
  - `voice_duration_seconds`: `$this->voice_duration_seconds`
  - `voice_transcript`: `$this->voice_transcript`
  - `sentiment_score`: `$this->sentiment_score === null ? null : (float) $this->sentiment_score`
  - `sentiment_label`: `$this->sentiment_label`
  - `sentiment_topics`: `$this->sentiment_topics ?? []`
  - `department_code`: `$this->department_code`
  - `technician_id`: `$this->technician_id`
  - `product_line_code`: `$this->product_line_code`
  - `branch_code`: `$this->branch_code`
  - `submitted_via`: `$this->submitted_via->value`
  - `locale`: `$this->locale`
  - `initial_clicked_at`: `$this->initial_clicked_at->toIso8601String()`
  - `comment_updated_at`: `$this->comment_updated_at?->toIso8601String()`
  - `recovery_case_id`: `$this->whenLoaded('recoveryCase', fn() => $this->recoveryCase?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['template', 'customer', 'recoveryCase']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/responses/{id}/voice`

- **Route Name**: `customer-satisfaction.responses.voice`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\ResponseController@voice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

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

### `GET|HEAD /api/v1/customer-satisfaction/templates`

- **Route Name**: `customer-satisfaction.templates.index`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `q`
  - `survey_type`
  - `trigger_event`
  - `is_active`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `survey_type`: `['nullable', Rule::enum(SurveyType::class)]`
    - `trigger_event`: `['nullable', Rule::enum(SurveyTriggerEvent::class)]`
    - `dispatch_status`: `['nullable', Rule::enum(DispatchStatus::class)]`
    - `status`: `['nullable', Rule::enum(RecoveryStatus::class)]`
    - `priority`: `['nullable', Rule::enum(RecoveryPriority::class)]`
    - `is_detractor`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `customer_id`: `['nullable', 'uuid']`
    - `department_code`: `['nullable', 'string', 'max:60']`
    - `technician_id`: `['nullable', 'uuid']`
    - `product_line_code`: `['nullable', 'string', 'max:60']`
    - `branch_code`: `['nullable', 'string', 'max:60']`
    - `group_by`: `['nullable', Rule::enum(ReportGroupBy::class)]`
    - `granularity`: `['nullable', Rule::in(['day', 'week', 'month', 'quarter'])]`
    - `open_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customer-satisfaction/templates`

- **Route Name**: `customer-satisfaction.templates.store`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', 'regex:/^[A-Z0-9_-]+$/', $this->tenantUnique('survey_templates', 'code', $this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `survey_type`: `[$required, Rule::enum(SurveyType::class)]`
    - `trigger_event`: `[$required, Rule::enum(SurveyTriggerEvent::class)]`
    - `trigger_filters`: `['nullable', 'array']`
    - `trigger_filters.department_code`: `['nullable', 'array']`
    - `trigger_filters.department_code.*`: `['string', 'max:60']`
    - `trigger_filters.branch_code`: `['nullable', 'array']`
    - `trigger_filters.branch_code.*`: `['string', 'max:60']`
    - `trigger_filters.product_line_code`: `['nullable', 'array']`
    - `trigger_filters.product_line_code.*`: `['string', 'max:60']`
    - `trigger_filters.customer_tier`: `['nullable', 'array']`
    - `trigger_filters.customer_tier.*`: `['string', 'max:30']`
    - `trigger_filters.min_amount`: `['nullable', 'numeric', 'min:0']`
    - `priority`: `['sometimes', 'integer', 'min:0', 'max:1000']`
    - `channels`: `[$required, 'array', 'min:1']`
    - `channels.*`: `['distinct', Rule::enum(SurveyChannel::class)]`
    - `delay_hours`: `['sometimes', 'integer', 'min:0', 'max:720']`
    - `cooldown_days`: `['sometimes', 'integer', 'min:0', 'max:730']`
    - `detractor_threshold`: `['nullable', 'integer', 'min:0', 'max:10']`
    - `sla_hours`: `['sometimes', 'integer', 'min:1', 'max:720']`
    - `allow_voice_comment`: `['sometimes', 'boolean']`
    - `messages`: `['nullable', 'array']`
    - `messages.*`: `['array']`
    - `messages.*.subject`: `['required', 'string', 'max:200']`
    - `messages.*.body`: `['required', 'string', 'max:4000']`
    - `messages.*.one_click_label`: `['nullable', 'string', 'max:200']`
    - `follow_up_config`: `['nullable', 'array']`
    - `follow_up_config.low`: `['nullable', 'array']`
    - `follow_up_config.mid`: `['nullable', 'array']`
    - `follow_up_config.high`: `['nullable', 'array']`
    - `follow_up_config.*.*`: `['string', 'max:500']`
    - `dimensions`: `['nullable', 'array']`
    - `dimensions.department_code`: `['nullable', 'string', 'max:60']`
    - `dimensions.product_line_code`: `['nullable', 'string', 'max:60']`
    - `dimensions.branch_code`: `['nullable', 'string', 'max:60']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\SurveyTemplateResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `survey_type`: `$this->survey_type->value`
  - `scale`: `['min' => $this->survey_type->min(), 'max' => $this->survey_type->max()]`
  - `trigger_event`: `$this->trigger_event->value`
  - `trigger_filters`: `$this->trigger_filters ?? []`
  - `priority`: `$this->priority`
  - `channels`: `$this->channels`
  - `delay_hours`: `$this->delay_hours`
  - `cooldown_days`: `$this->cooldown_days`
  - `detractor_threshold`: `$this->detractor_threshold`
  - `effective_detractor_threshold`: `$this->effectiveDetractorThreshold()`
  - `sla_hours`: `$this->sla_hours`
  - `allow_voice_comment`: `$this->allow_voice_comment`
  - `messages`: `$this->messages ?? []`
  - `follow_up_config`: `$this->follow_up_config ?? []`
  - `dimensions`: `$this->dimensions ?? []`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customer-satisfaction/templates/install-defaults`

- **Route Name**: `customer-satisfaction.templates.install-defaults`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@installDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['created' => SurveyTemplateDefaults::install()], $this->message('defaults_installed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customer-satisfaction/templates/{id}`

- **Route Name**: `customer-satisfaction.templates.show`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\SurveyTemplateResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `survey_type`: `$this->survey_type->value`
  - `scale`: `['min' => $this->survey_type->min(), 'max' => $this->survey_type->max()]`
  - `trigger_event`: `$this->trigger_event->value`
  - `trigger_filters`: `$this->trigger_filters ?? []`
  - `priority`: `$this->priority`
  - `channels`: `$this->channels`
  - `delay_hours`: `$this->delay_hours`
  - `cooldown_days`: `$this->cooldown_days`
  - `detractor_threshold`: `$this->detractor_threshold`
  - `effective_detractor_threshold`: `$this->effectiveDetractorThreshold()`
  - `sla_hours`: `$this->sla_hours`
  - `allow_voice_comment`: `$this->allow_voice_comment`
  - `messages`: `$this->messages ?? []`
  - `follow_up_config`: `$this->follow_up_config ?? []`
  - `dimensions`: `$this->dimensions ?? []`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/customer-satisfaction/templates/{id}`

- **Route Name**: `customer-satisfaction.templates.update`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', 'regex:/^[A-Z0-9_-]+$/', $this->tenantUnique('survey_templates', 'code', $this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `survey_type`: `[$required, Rule::enum(SurveyType::class)]`
    - `trigger_event`: `[$required, Rule::enum(SurveyTriggerEvent::class)]`
    - `trigger_filters`: `['nullable', 'array']`
    - `trigger_filters.department_code`: `['nullable', 'array']`
    - `trigger_filters.department_code.*`: `['string', 'max:60']`
    - `trigger_filters.branch_code`: `['nullable', 'array']`
    - `trigger_filters.branch_code.*`: `['string', 'max:60']`
    - `trigger_filters.product_line_code`: `['nullable', 'array']`
    - `trigger_filters.product_line_code.*`: `['string', 'max:60']`
    - `trigger_filters.customer_tier`: `['nullable', 'array']`
    - `trigger_filters.customer_tier.*`: `['string', 'max:30']`
    - `trigger_filters.min_amount`: `['nullable', 'numeric', 'min:0']`
    - `priority`: `['sometimes', 'integer', 'min:0', 'max:1000']`
    - `channels`: `[$required, 'array', 'min:1']`
    - `channels.*`: `['distinct', Rule::enum(SurveyChannel::class)]`
    - `delay_hours`: `['sometimes', 'integer', 'min:0', 'max:720']`
    - `cooldown_days`: `['sometimes', 'integer', 'min:0', 'max:730']`
    - `detractor_threshold`: `['nullable', 'integer', 'min:0', 'max:10']`
    - `sla_hours`: `['sometimes', 'integer', 'min:1', 'max:720']`
    - `allow_voice_comment`: `['sometimes', 'boolean']`
    - `messages`: `['nullable', 'array']`
    - `messages.*`: `['array']`
    - `messages.*.subject`: `['required', 'string', 'max:200']`
    - `messages.*.body`: `['required', 'string', 'max:4000']`
    - `messages.*.one_click_label`: `['nullable', 'string', 'max:200']`
    - `follow_up_config`: `['nullable', 'array']`
    - `follow_up_config.low`: `['nullable', 'array']`
    - `follow_up_config.mid`: `['nullable', 'array']`
    - `follow_up_config.high`: `['nullable', 'array']`
    - `follow_up_config.*.*`: `['string', 'max:500']`
    - `dimensions`: `['nullable', 'array']`
    - `dimensions.department_code`: `['nullable', 'string', 'max:60']`
    - `dimensions.product_line_code`: `['nullable', 'string', 'max:60']`
    - `dimensions.branch_code`: `['nullable', 'string', 'max:60']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\SurveyTemplateResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `survey_type`: `$this->survey_type->value`
  - `scale`: `['min' => $this->survey_type->min(), 'max' => $this->survey_type->max()]`
  - `trigger_event`: `$this->trigger_event->value`
  - `trigger_filters`: `$this->trigger_filters ?? []`
  - `priority`: `$this->priority`
  - `channels`: `$this->channels`
  - `delay_hours`: `$this->delay_hours`
  - `cooldown_days`: `$this->cooldown_days`
  - `detractor_threshold`: `$this->detractor_threshold`
  - `effective_detractor_threshold`: `$this->effectiveDetractorThreshold()`
  - `sla_hours`: `$this->sla_hours`
  - `allow_voice_comment`: `$this->allow_voice_comment`
  - `messages`: `$this->messages ?? []`
  - `follow_up_config`: `$this->follow_up_config ?? []`
  - `dimensions`: `$this->dimensions ?? []`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/customer-satisfaction/templates/{id}`

- **Route Name**: `customer-satisfaction.templates.destroy`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\TemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customer-satisfaction/triggers`

- **Route Name**: `customer-satisfaction.triggers.store`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\DispatchController@trigger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customer_satisfaction`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\TriggerSurveyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `event`: `['required', Rule::enum(SurveyTriggerEvent::class)]`
    - `customer_id`: `['required', 'uuid', $this->tenantExists('contacts')]`
    - `source_entity_type`: `['nullable', 'string', 'max:60']`
    - `source_entity_id`: `['nullable', 'uuid']`
    - `locale`: `['nullable', Rule::in(SurveyLocale::Supported)]`
    - `dimensions`: `['nullable', 'array']`
    - `dimensions.department_code`: `['nullable', 'string', 'max:60']`
    - `dimensions.technician_id`: `['nullable', 'uuid']`
    - `dimensions.product_line_code`: `['nullable', 'string', 'max:60']`
    - `dimensions.branch_code`: `['nullable', 'string', 'max:60']`
    - `dimensions.customer_tier`: `['nullable', 'string', 'max:30']`
    - `dimensions.amount`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\SurveyDispatchResource`
  - `id`: `$this->id`
  - `survey_template_id`: `$this->survey_template_id`
  - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
  - `survey_type`: `$this->whenLoaded('template', fn() => $this->template?->survey_type->value)`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
  - `trigger_event`: `$this->trigger_event->value`
  - `source_entity_type`: `$this->source_entity_type`
  - `source_entity_id`: `$this->source_entity_id`
  - `channel`: `$this->channel->value`
  - `locale`: `$this->locale`
  - `status`: `$this->status->value`
  - `throttle_reason`: `$this->throttle_reason?->value`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `metadata`: `$this->metadata ?? []`
  - `response`: `$this->whenLoaded('response', fn() => $this->response === null ? null : new SurveyResponseResource($this->response))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CustomerSatisfaction\Http\Resources\SurveyResponseResource`**:
    - `id`: `$this->id`
    - `survey_dispatch_id`: `$this->survey_dispatch_id`
    - `survey_template_id`: `$this->survey_template_id`
    - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
    - `survey_type`: `$this->survey_type->value`
    - `score`: `$this->score`
    - `normalized_band`: `$this->normalized_band->value`
    - `is_detractor`: `$this->is_detractor`
    - `comment_text`: `$this->comment_text`
    - `has_voice`: `$this->voice_attachment_path !== null`
    - `voice_duration_seconds`: `$this->voice_duration_seconds`
    - `voice_transcript`: `$this->voice_transcript`
    - `sentiment_score`: `$this->sentiment_score === null ? null : (float) $this->sentiment_score`
    - `sentiment_label`: `$this->sentiment_label`
    - `sentiment_topics`: `$this->sentiment_topics ?? []`
    - `department_code`: `$this->department_code`
    - `technician_id`: `$this->technician_id`
    - `product_line_code`: `$this->product_line_code`
    - `branch_code`: `$this->branch_code`
    - `submitted_via`: `$this->submitted_via->value`
    - `locale`: `$this->locale`
    - `initial_clicked_at`: `$this->initial_clicked_at->toIso8601String()`
    - `comment_updated_at`: `$this->comment_updated_at?->toIso8601String()`
    - `recovery_case_id`: `$this->whenLoaded('recoveryCase', fn() => $this->recoveryCase?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['template', 'customer']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/surveys/{token}`

- **Route Name**: `customer-satisfaction.public.show`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse(['survey_type' => $template->survey_type->value, 'scale' => ['min' => $template->survey_type->min(), 'max' => $template->survey_type->max()], 'locale' => $dispatch->locale, 'answered' => $response !== null, 'score' => $response?->score, 'band' => $response?->normalized_band->value, 'prompt' => $response === null ? null : $prompts[$response->normalized_band->promptKey()], 'prompts' => $prompts, 'allow_voice_comment' => $template->allow_voice_comment, 'has_comment' => $response !== null && ($response->comment_text !== null || $response->voice_attachment_path !== null), 'voice_max_kb' => (int)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->surveys->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/surveys/{token}/feedback`

- **Route Name**: `customer-satisfaction.public.feedback`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@feedback`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\SubmitFeedbackRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `comment_text`: `['nullable', 'string', 'max:4000']`
    - `voice`: `['nullable', 'file', 'mimetypes:audio/webm,audio/ogg,audio/mpeg,audio/mp4,audio/x-m4a,audio/wav,audio/x-wav,video/webm', 'max:' . (int) config('customer_satisfaction.voice_max_kb')]`
    - `voice_duration_seconds`: `['nullable', 'integer', 'min:1', 'max:900']`
    - `voice_transcript`: `['nullable', 'string', 'max:8000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\SurveyResponseResource`
  - `id`: `$this->id`
  - `survey_dispatch_id`: `$this->survey_dispatch_id`
  - `survey_template_id`: `$this->survey_template_id`
  - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
  - `survey_type`: `$this->survey_type->value`
  - `score`: `$this->score`
  - `normalized_band`: `$this->normalized_band->value`
  - `is_detractor`: `$this->is_detractor`
  - `comment_text`: `$this->comment_text`
  - `has_voice`: `$this->voice_attachment_path !== null`
  - `voice_duration_seconds`: `$this->voice_duration_seconds`
  - `voice_transcript`: `$this->voice_transcript`
  - `sentiment_score`: `$this->sentiment_score === null ? null : (float) $this->sentiment_score`
  - `sentiment_label`: `$this->sentiment_label`
  - `sentiment_topics`: `$this->sentiment_topics ?? []`
  - `department_code`: `$this->department_code`
  - `technician_id`: `$this->technician_id`
  - `product_line_code`: `$this->product_line_code`
  - `branch_code`: `$this->branch_code`
  - `submitted_via`: `$this->submitted_via->value`
  - `locale`: `$this->locale`
  - `initial_clicked_at`: `$this->initial_clicked_at->toIso8601String()`
  - `comment_updated_at`: `$this->comment_updated_at?->toIso8601String()`
  - `recovery_case_id`: `$this->whenLoaded('recoveryCase', fn() => $this->recoveryCase?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->surveys->enrich()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|POST|HEAD /api/v1/public/surveys/{token}/opt-out`

- **Route Name**: `customer-satisfaction.public.opt-out`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@optOut`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse(null, __('customer_satisfaction.messages.opted_out'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->surveys->optOut()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/surveys/{token}/rate/{score}`

- **Route Name**: `customer-satisfaction.public.rate`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@rate`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `token`, `score`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\SurveyResponseResource`
  - `id`: `$this->id`
  - `survey_dispatch_id`: `$this->survey_dispatch_id`
  - `survey_template_id`: `$this->survey_template_id`
  - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
  - `survey_type`: `$this->survey_type->value`
  - `score`: `$this->score`
  - `normalized_band`: `$this->normalized_band->value`
  - `is_detractor`: `$this->is_detractor`
  - `comment_text`: `$this->comment_text`
  - `has_voice`: `$this->voice_attachment_path !== null`
  - `voice_duration_seconds`: `$this->voice_duration_seconds`
  - `voice_transcript`: `$this->voice_transcript`
  - `sentiment_score`: `$this->sentiment_score === null ? null : (float) $this->sentiment_score`
  - `sentiment_label`: `$this->sentiment_label`
  - `sentiment_topics`: `$this->sentiment_topics ?? []`
  - `department_code`: `$this->department_code`
  - `technician_id`: `$this->technician_id`
  - `product_line_code`: `$this->product_line_code`
  - `branch_code`: `$this->branch_code`
  - `submitted_via`: `$this->submitted_via->value`
  - `locale`: `$this->locale`
  - `initial_clicked_at`: `$this->initial_clicked_at->toIso8601String()`
  - `comment_updated_at`: `$this->comment_updated_at?->toIso8601String()`
  - `recovery_case_id`: `$this->whenLoaded('recoveryCase', fn() => $this->recoveryCase?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->surveys->capture()`, `$this->links->landingUrl()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->expectsJson())`
  - Branch: `if ($request->expectsJson())`
  - Branch: `catch (SatisfactionException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/surveys/{token}/respond`

- **Route Name**: `customer-satisfaction.public.respond`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@respond`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\SubmitScoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `score`: `['required', 'integer', 'min:0', 'max:10']`
    - `submitted_via`: `['nullable', Rule::in([SubmittedVia::LandingPage->value, SubmittedVia::WhatsappReply->value])]`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\SurveyResponseResource`
  - `id`: `$this->id`
  - `survey_dispatch_id`: `$this->survey_dispatch_id`
  - `survey_template_id`: `$this->survey_template_id`
  - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
  - `survey_type`: `$this->survey_type->value`
  - `score`: `$this->score`
  - `normalized_band`: `$this->normalized_band->value`
  - `is_detractor`: `$this->is_detractor`
  - `comment_text`: `$this->comment_text`
  - `has_voice`: `$this->voice_attachment_path !== null`
  - `voice_duration_seconds`: `$this->voice_duration_seconds`
  - `voice_transcript`: `$this->voice_transcript`
  - `sentiment_score`: `$this->sentiment_score === null ? null : (float) $this->sentiment_score`
  - `sentiment_label`: `$this->sentiment_label`
  - `sentiment_topics`: `$this->sentiment_topics ?? []`
  - `department_code`: `$this->department_code`
  - `technician_id`: `$this->technician_id`
  - `product_line_code`: `$this->product_line_code`
  - `branch_code`: `$this->branch_code`
  - `submitted_via`: `$this->submitted_via->value`
  - `locale`: `$this->locale`
  - `initial_clicked_at`: `$this->initial_clicked_at->toIso8601String()`
  - `comment_updated_at`: `$this->comment_updated_at?->toIso8601String()`
  - `recovery_case_id`: `$this->whenLoaded('recoveryCase', fn() => $this->recoveryCase?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->surveys->capture()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/surveys/{token}/whatsapp-reply`

- **Route Name**: `customer-satisfaction.public.whatsapp-reply`
- **Action**: `Modules\CustomerSatisfaction\Http\Controllers\PublicSurveyController@whatsappReply`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CustomerSatisfaction\Http\Requests\SubmitScoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `score`: `['required', 'integer', 'min:0', 'max:10']`
    - `submitted_via`: `['nullable', Rule::in([SubmittedVia::LandingPage->value, SubmittedVia::WhatsappReply->value])]`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\CustomerSatisfaction\Http\Resources\SurveyResponseResource`
  - `id`: `$this->id`
  - `survey_dispatch_id`: `$this->survey_dispatch_id`
  - `survey_template_id`: `$this->survey_template_id`
  - `template_code`: `$this->whenLoaded('template', fn() => $this->template?->code)`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer?->company_name ?: trim((string) $this->customer?->first_name . ' ' . (string) $this->customer?->last_name))`
  - `survey_type`: `$this->survey_type->value`
  - `score`: `$this->score`
  - `normalized_band`: `$this->normalized_band->value`
  - `is_detractor`: `$this->is_detractor`
  - `comment_text`: `$this->comment_text`
  - `has_voice`: `$this->voice_attachment_path !== null`
  - `voice_duration_seconds`: `$this->voice_duration_seconds`
  - `voice_transcript`: `$this->voice_transcript`
  - `sentiment_score`: `$this->sentiment_score === null ? null : (float) $this->sentiment_score`
  - `sentiment_label`: `$this->sentiment_label`
  - `sentiment_topics`: `$this->sentiment_topics ?? []`
  - `department_code`: `$this->department_code`
  - `technician_id`: `$this->technician_id`
  - `product_line_code`: `$this->product_line_code`
  - `branch_code`: `$this->branch_code`
  - `submitted_via`: `$this->submitted_via->value`
  - `locale`: `$this->locale`
  - `initial_clicked_at`: `$this->initial_clicked_at->toIso8601String()`
  - `comment_updated_at`: `$this->comment_updated_at?->toIso8601String()`
  - `recovery_case_id`: `$this->whenLoaded('recoveryCase', fn() => $this->recoveryCase?->id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->surveys->capture()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

