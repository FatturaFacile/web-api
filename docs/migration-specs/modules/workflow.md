# Modulo: WORKFLOW

Totale endpoint: **56**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/workflows/calendars` | `workflows.calendars.index` | `Modules\Workflow\Http\Controllers\BusinessCalendarController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/calendars` | `workflows.calendars.store` | `Modules\Workflow\Http\Controllers\BusinessCalendarController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `PUT` | `/api/v1/workflows/calendars/{id}` | `workflows.calendars.update` | `Modules\Workflow\Http\Controllers\BusinessCalendarController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `GET|HEAD` | `/api/v1/workflows/calendars/{id}/holidays` | `workflows.calendars.holidays.index` | `Modules\Workflow\Http\Controllers\BusinessCalendarController@holidays` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/calendars/{id}/holidays` | `workflows.calendars.holidays.store` | `Modules\Workflow\Http\Controllers\BusinessCalendarController@storeHoliday` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `DELETE` | `/api/v1/workflows/calendars/{id}/holidays/{holidayId}` | `workflows.calendars.holidays.destroy` | `Modules\Workflow\Http\Controllers\BusinessCalendarController@destroyHoliday` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `POST` | `/api/v1/workflows/calendars/{id}/seed-holidays` | `workflows.calendars.holidays.seed` | `Modules\Workflow\Http\Controllers\BusinessCalendarController@seedHolidays` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `GET|HEAD` | `/api/v1/workflows/definitions` | `workflows.definitions.index` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/definitions` | `workflows.definitions.store` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `GET|HEAD` | `/api/v1/workflows/definitions/{id}` | `workflows.definitions.show` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `PUT` | `/api/v1/workflows/definitions/{id}` | `workflows.definitions.update` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `PATCH` | `/api/v1/workflows/definitions/{id}` | `workflows.definitions.patch` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `DELETE` | `/api/v1/workflows/definitions/{id}` | `workflows.definitions.destroy` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `POST` | `/api/v1/workflows/definitions/{id}/nodes` | `workflows.definitions.nodes.store` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@storeNode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `PUT` | `/api/v1/workflows/definitions/{id}/nodes/{nodeId}` | `workflows.definitions.nodes.update` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@updateNode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `PATCH` | `/api/v1/workflows/definitions/{id}/nodes/{nodeId}` | `workflows.definitions.nodes.patch` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@updateNode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `DELETE` | `/api/v1/workflows/definitions/{id}/nodes/{nodeId}` | `workflows.definitions.nodes.destroy` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@destroyNode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `POST` | `/api/v1/workflows/definitions/{id}/publish` | `workflows.definitions.publish` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `POST` | `/api/v1/workflows/definitions/{id}/transitions` | `workflows.definitions.transitions.store` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@storeTransition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `PUT` | `/api/v1/workflows/definitions/{id}/transitions/{transitionId}` | `workflows.definitions.transitions.update` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@updateTransition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `PATCH` | `/api/v1/workflows/definitions/{id}/transitions/{transitionId}` | `workflows.definitions.transitions.patch` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@updateTransition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `DELETE` | `/api/v1/workflows/definitions/{id}/transitions/{transitionId}` | `workflows.definitions.transitions.destroy` | `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@destroyTransition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `GET|HEAD` | `/api/v1/workflows/delegations` | `workflows.delegations.index` | `Modules\Workflow\Http\Controllers\WorkflowDelegationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/delegations` | `workflows.delegations.store` | `Modules\Workflow\Http\Controllers\WorkflowDelegationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `DELETE` | `/api/v1/workflows/delegations/{id}` | `workflows.delegations.destroy` | `Modules\Workflow\Http\Controllers\WorkflowDelegationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/escalation-rules` | `workflows.escalation-rules.index` | `Modules\Workflow\Http\Controllers\WorkflowEscalationRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/escalation-rules` | `workflows.escalation-rules.store` | `Modules\Workflow\Http\Controllers\WorkflowEscalationRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `PUT` | `/api/v1/workflows/escalation-rules/{id}` | `workflows.escalation-rules.update` | `Modules\Workflow\Http\Controllers\WorkflowEscalationRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `DELETE` | `/api/v1/workflows/escalation-rules/{id}` | `workflows.escalation-rules.destroy` | `Modules\Workflow\Http\Controllers\WorkflowEscalationRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `GET|HEAD` | `/api/v1/workflows/instances` | `workflows.instances.index` | `Modules\Workflow\Http\Controllers\WorkflowInstanceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/instances` | `workflows.instances.store` | `Modules\Workflow\Http\Controllers\WorkflowInstanceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/instances/{id}` | `workflows.instances.show` | `Modules\Workflow\Http\Controllers\WorkflowInstanceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/instances/{id}/audit-trail` | `workflows.instances.audit-trail` | `Modules\Workflow\Http\Controllers\WorkflowInstanceController@auditTrail` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/instances/{id}/audit-trail/verify` | `workflows.instances.audit-trail.verify` | `Modules\Workflow\Http\Controllers\WorkflowInstanceController@verifyAuditTrail` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/instances/{id}/cancel` | `workflows.instances.cancel` | `Modules\Workflow\Http\Controllers\WorkflowInstanceController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/instances/{id}/evidence` | `workflows.instances.evidence` | `Modules\Workflow\Http\Controllers\WorkflowInstanceActionsController@evidence` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/instances/{id}/timeline` | `workflows.instances.timeline` | `Modules\Workflow\Http\Controllers\WorkflowInstanceActionsController@timeline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/instances/{id}/withdraw` | `workflows.instances.withdraw` | `Modules\Workflow\Http\Controllers\WorkflowInstanceActionsController@withdraw` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/matrices` | `workflows.matrices.index` | `Modules\Workflow\Http\Controllers\ApprovalMatrixController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/matrices` | `workflows.matrices.store` | `Modules\Workflow\Http\Controllers\ApprovalMatrixController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `POST` | `/api/v1/workflows/matrices/simulate` | `workflows.matrices.simulate` | `Modules\Workflow\Http\Controllers\ApprovalMatrixController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/matrices/{id}` | `workflows.matrices.show` | `Modules\Workflow\Http\Controllers\ApprovalMatrixController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `PUT` | `/api/v1/workflows/matrices/{id}` | `workflows.matrices.update` | `Modules\Workflow\Http\Controllers\ApprovalMatrixController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `DELETE` | `/api/v1/workflows/matrices/{id}` | `workflows.matrices.destroy` | `Modules\Workflow\Http\Controllers\ApprovalMatrixController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design` |
| `GET|HEAD` | `/api/v1/workflows/my-history` | `workflows.inbox.my-history` | `Modules\Workflow\Http\Controllers\WorkflowInboxController@myHistory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/my-pending` | `workflows.decisions.my-pending` | `Modules\Workflow\Http\Controllers\WorkflowDecisionController@myPending` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/my-requests` | `workflows.inbox.my-requests` | `Modules\Workflow\Http\Controllers\WorkflowInboxController@myRequests` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/my-tasks` | `workflows.inbox.my-tasks` | `Modules\Workflow\Http\Controllers\WorkflowInboxController@myTasks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/pending-count` | `workflows.inbox.pending-count` | `Modules\Workflow\Http\Controllers\WorkflowInsightsController@pendingCount` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/remote-approval` | `workflows.remote-approval` | `Modules\Workflow\Http\Controllers\RemoteApprovalController@consume` | `api, Illuminate\Routing\Middleware\ValidateSignature` |
| `GET|HEAD` | `/api/v1/workflows/remote-approval/{token}` | `workflows.remote-approval.show` | `Modules\Workflow\Http\Controllers\RemoteApprovalController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/workflows/remote-approval/{token}/confirm` | `workflows.remote-approval.confirm` | `Modules\Workflow\Http\Controllers\RemoteApprovalController@confirm` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/workflows/sla-report` | `workflows.inbox.sla-report` | `Modules\Workflow\Http\Controllers\WorkflowInboxController@slaReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/sla-report/export` | `workflows.inbox.sla-report.export` | `Modules\Workflow\Http\Controllers\WorkflowInsightsController@slaExport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/workflows/steps/{stepId}/decide` | `workflows.decisions.decide` | `Modules\Workflow\Http\Controllers\WorkflowDecisionController@decide` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/workflows/subject-types` | `workflows.subject-types` | `Modules\Workflow\Http\Controllers\WorkflowInsightsController@subjectTypes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/workflows/calendars`

- **Route Name**: `workflows.calendars.index`
- **Action**: `Modules\Workflow\Http\Controllers\BusinessCalendarController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(fn(BusinessCalendar $calendar): array => $this->shape($calendar), $calendars), 'Calendars retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/calendars`

- **Route Name**: `workflows.calendars.store`
- **Action**: `Modules\Workflow\Http\Controllers\BusinessCalendarController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveBusinessCalendarRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `timezone`: `['nullable', 'timezone:all']`
    - `work_monday`: `['nullable', 'boolean']`
    - `work_tuesday`: `['nullable', 'boolean']`
    - `work_wednesday`: `['nullable', 'boolean']`
    - `work_thursday`: `['nullable', 'boolean']`
    - `work_friday`: `['nullable', 'boolean']`
    - `work_saturday`: `['nullable', 'boolean']`
    - `work_sunday`: `['nullable', 'boolean']`
    - `work_hours_start`: `['nullable', 'date_format:H:i']`
    - `work_hours_end`: `['nullable', 'date_format:H:i', 'after:work_hours_start']`
    - `is_default`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->shape($calendar->refresh()->loadCount('holidays')), 'Calendar created', 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ((bool) ($data['is_default'] ?? false))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/workflows/calendars/{id}`

- **Route Name**: `workflows.calendars.update`
- **Action**: `Modules\Workflow\Http\Controllers\BusinessCalendarController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveBusinessCalendarRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `timezone`: `['nullable', 'timezone:all']`
    - `work_monday`: `['nullable', 'boolean']`
    - `work_tuesday`: `['nullable', 'boolean']`
    - `work_wednesday`: `['nullable', 'boolean']`
    - `work_thursday`: `['nullable', 'boolean']`
    - `work_friday`: `['nullable', 'boolean']`
    - `work_saturday`: `['nullable', 'boolean']`
    - `work_sunday`: `['nullable', 'boolean']`
    - `work_hours_start`: `['nullable', 'date_format:H:i']`
    - `work_hours_end`: `['nullable', 'date_format:H:i', 'after:work_hours_start']`
    - `is_default`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->shape($calendar->loadCount('holidays')), 'Calendar updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ((bool) ($data['is_default'] ?? false))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/calendars/{id}/holidays`

- **Route Name**: `workflows.calendars.holidays.index`
- **Action**: `Modules\Workflow\Http\Controllers\BusinessCalendarController@holidays`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(array_map(fn(BusinessCalendarHoliday $holiday): array => $this->shapeHoliday($holiday), $holidays), 'Holidays retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/calendars/{id}/holidays`

- **Route Name**: `workflows.calendars.holidays.store`
- **Action**: `Modules\Workflow\Http\Controllers\BusinessCalendarController@storeHoliday`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\StoreCalendarHolidayRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `holiday_date`: `['required', 'date_format:Y-m-d']`
    - `name`: `['required', 'string', 'max:150']`
    - `holiday_type`: `['nullable', 'string', Rule::in(['national', 'cantonal', 'patron_saint', 'company'])]`
    - `region`: `['nullable', 'string', 'max:10']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->shapeHoliday($holiday), 'Holiday saved', 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/workflows/calendars/{id}/holidays/{holidayId}`

- **Route Name**: `workflows.calendars.holidays.destroy`
- **Action**: `Modules\Workflow\Http\Controllers\BusinessCalendarController@destroyHoliday`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`, `holidayId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/workflows/calendars/{id}/seed-holidays`

- **Route Name**: `workflows.calendars.holidays.seed`
- **Action**: `Modules\Workflow\Http\Controllers\BusinessCalendarController@seedHolidays`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `country`
  - `year`
  - `canton`
  - `patron_saint`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SeedCalendarHolidaysRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['required', 'string', Rule::in(['CH', 'IT', 'ch', 'it'])]`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `canton`: `['nullable', 'string', 'size:2', 'alpha']`
    - `patron_saint`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['written' => count($holidays)], 'Holidays written')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/definitions`

- **Route Name**: `workflows.definitions.index`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `target_entity_type`
  - `is_active`
  - `search`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowDefinitionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `target_entity_type`: `$this->target_entity_type`
  - `version`: `$this->version`
  - `lock_version`: `(int) $this->lock_version`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `configuration`: `$this->configuration`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `nodes`: `WorkflowNodeResource::collection($this->whenLoaded('nodes'))`
  - `transitions`: `WorkflowTransitionResource::collection($this->whenLoaded('transitions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowNodeResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `node_key`: `$this->node_key`
    - `name`: `$this->name`
    - `node_type`: `$this->node_type`
    - `approval_type`: `$this->approval_type`
    - `assignee_type`: `$this->assignee_type`
    - `assignee_id`: `$this->assignee_id`
    - `timeout_hours`: `$this->timeout_hours`
    - `escalation_rule_id`: `$this->escalation_rule_id`
    - `ui_metadata`: `$this->ui_metadata`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowTransitionResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `from_node_id`: `$this->from_node_id`
    - `to_node_id`: `$this->to_node_id`
    - `action_trigger`: `$this->action_trigger`
    - `priority`: `$this->priority`
    - `condition_rules`: `$this->condition_rules`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/definitions`

- **Route Name**: `workflows.definitions.store`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveWorkflowDefinitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$isCreate ? 'required' : 'prohibited', 'string', 'max:100', 'regex:/^[A-Z][A-Z0-9_]*$/']`
    - `name`: `[$presence, 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `target_entity_type`: `[$presence, 'string', 'max:255']`
    - `configuration`: `['sometimes', 'array']`
    - `is_active`: `[$isCreate ? 'prohibited' : 'sometimes', 'boolean']`
    - `nodes`: `[$isCreate ? 'sometimes' : 'prohibited', 'array', 'max:100']`
    - `nodes.*.node_key`: `['required', 'string', 'max:100', 'distinct']`
    - `nodes.*.name`: `['required', 'string', 'max:255']`
    - `nodes.*.node_type`: `['required', Rule::in(WorkflowGraphValidator::NodeTypes)]`
    - `nodes.*.approval_type`: `['nullable', Rule::in(WorkflowGraphValidator::ApprovalTypes)]`
    - `nodes.*.assignee_type`: `['nullable', Rule::in(WorkflowGraphValidator::AssigneeTypes)]`
    - `nodes.*.assignee_id`: `['nullable', 'string', 'max:255']`
    - `nodes.*.timeout_hours`: `['nullable', 'integer', 'min:1', 'max:8760']`
    - `nodes.*.escalation_rule_id`: `['nullable', 'uuid', TenantRule::exists('workflow_escalation_rules')]`
    - `transitions`: `[$isCreate ? 'sometimes' : 'prohibited', 'array', 'max:300']`
    - `transitions.*.from`: `['required', 'string', 'max:100']`
    - `transitions.*.to`: `['required', 'string', 'max:100']`
    - `transitions.*.action_trigger`: `['required', Rule::in(WorkflowGraphValidator::ActionTriggers)]`
    - `transitions.*.priority`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `transitions.*.condition_rules`: `['sometimes', 'array']`
    - `publish`: `[$isCreate ? 'sometimes' : 'prohibited', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowDefinitionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `target_entity_type`: `$this->target_entity_type`
  - `version`: `$this->version`
  - `lock_version`: `(int) $this->lock_version`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `configuration`: `$this->configuration`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `nodes`: `WorkflowNodeResource::collection($this->whenLoaded('nodes'))`
  - `transitions`: `WorkflowTransitionResource::collection($this->whenLoaded('transitions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowNodeResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `node_key`: `$this->node_key`
    - `name`: `$this->name`
    - `node_type`: `$this->node_type`
    - `approval_type`: `$this->approval_type`
    - `assignee_type`: `$this->assignee_type`
    - `assignee_id`: `$this->assignee_id`
    - `timeout_hours`: `$this->timeout_hours`
    - `escalation_rule_id`: `$this->escalation_rule_id`
    - `ui_metadata`: `$this->ui_metadata`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowTransitionResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `from_node_id`: `$this->from_node_id`
    - `to_node_id`: `$this->to_node_id`
    - `action_trigger`: `$this->action_trigger`
    - `priority`: `$this->priority`
    - `condition_rules`: `$this->condition_rules`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['nodes', 'transitions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/definitions/{id}`

- **Route Name**: `workflows.definitions.show`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowDefinitionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `target_entity_type`: `$this->target_entity_type`
  - `version`: `$this->version`
  - `lock_version`: `(int) $this->lock_version`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `configuration`: `$this->configuration`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `nodes`: `WorkflowNodeResource::collection($this->whenLoaded('nodes'))`
  - `transitions`: `WorkflowTransitionResource::collection($this->whenLoaded('transitions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowNodeResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `node_key`: `$this->node_key`
    - `name`: `$this->name`
    - `node_type`: `$this->node_type`
    - `approval_type`: `$this->approval_type`
    - `assignee_type`: `$this->assignee_type`
    - `assignee_id`: `$this->assignee_id`
    - `timeout_hours`: `$this->timeout_hours`
    - `escalation_rule_id`: `$this->escalation_rule_id`
    - `ui_metadata`: `$this->ui_metadata`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowTransitionResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `from_node_id`: `$this->from_node_id`
    - `to_node_id`: `$this->to_node_id`
    - `action_trigger`: `$this->action_trigger`
    - `priority`: `$this->priority`
    - `condition_rules`: `$this->condition_rules`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/workflows/definitions/{id}`

- **Route Name**: `workflows.definitions.update`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveWorkflowDefinitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$isCreate ? 'required' : 'prohibited', 'string', 'max:100', 'regex:/^[A-Z][A-Z0-9_]*$/']`
    - `name`: `[$presence, 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `target_entity_type`: `[$presence, 'string', 'max:255']`
    - `configuration`: `['sometimes', 'array']`
    - `is_active`: `[$isCreate ? 'prohibited' : 'sometimes', 'boolean']`
    - `nodes`: `[$isCreate ? 'sometimes' : 'prohibited', 'array', 'max:100']`
    - `nodes.*.node_key`: `['required', 'string', 'max:100', 'distinct']`
    - `nodes.*.name`: `['required', 'string', 'max:255']`
    - `nodes.*.node_type`: `['required', Rule::in(WorkflowGraphValidator::NodeTypes)]`
    - `nodes.*.approval_type`: `['nullable', Rule::in(WorkflowGraphValidator::ApprovalTypes)]`
    - `nodes.*.assignee_type`: `['nullable', Rule::in(WorkflowGraphValidator::AssigneeTypes)]`
    - `nodes.*.assignee_id`: `['nullable', 'string', 'max:255']`
    - `nodes.*.timeout_hours`: `['nullable', 'integer', 'min:1', 'max:8760']`
    - `nodes.*.escalation_rule_id`: `['nullable', 'uuid', TenantRule::exists('workflow_escalation_rules')]`
    - `transitions`: `[$isCreate ? 'sometimes' : 'prohibited', 'array', 'max:300']`
    - `transitions.*.from`: `['required', 'string', 'max:100']`
    - `transitions.*.to`: `['required', 'string', 'max:100']`
    - `transitions.*.action_trigger`: `['required', Rule::in(WorkflowGraphValidator::ActionTriggers)]`
    - `transitions.*.priority`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `transitions.*.condition_rules`: `['sometimes', 'array']`
    - `publish`: `[$isCreate ? 'sometimes' : 'prohibited', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowDefinitionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `target_entity_type`: `$this->target_entity_type`
  - `version`: `$this->version`
  - `lock_version`: `(int) $this->lock_version`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `configuration`: `$this->configuration`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `nodes`: `WorkflowNodeResource::collection($this->whenLoaded('nodes'))`
  - `transitions`: `WorkflowTransitionResource::collection($this->whenLoaded('transitions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowNodeResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `node_key`: `$this->node_key`
    - `name`: `$this->name`
    - `node_type`: `$this->node_type`
    - `approval_type`: `$this->approval_type`
    - `assignee_type`: `$this->assignee_type`
    - `assignee_id`: `$this->assignee_id`
    - `timeout_hours`: `$this->timeout_hours`
    - `escalation_rule_id`: `$this->escalation_rule_id`
    - `ui_metadata`: `$this->ui_metadata`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowTransitionResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `from_node_id`: `$this->from_node_id`
    - `to_node_id`: `$this->to_node_id`
    - `action_trigger`: `$this->action_trigger`
    - `priority`: `$this->priority`
    - `condition_rules`: `$this->condition_rules`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['nodes', 'transitions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/workflows/definitions/{id}`

- **Route Name**: `workflows.definitions.patch`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveWorkflowDefinitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$isCreate ? 'required' : 'prohibited', 'string', 'max:100', 'regex:/^[A-Z][A-Z0-9_]*$/']`
    - `name`: `[$presence, 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `target_entity_type`: `[$presence, 'string', 'max:255']`
    - `configuration`: `['sometimes', 'array']`
    - `is_active`: `[$isCreate ? 'prohibited' : 'sometimes', 'boolean']`
    - `nodes`: `[$isCreate ? 'sometimes' : 'prohibited', 'array', 'max:100']`
    - `nodes.*.node_key`: `['required', 'string', 'max:100', 'distinct']`
    - `nodes.*.name`: `['required', 'string', 'max:255']`
    - `nodes.*.node_type`: `['required', Rule::in(WorkflowGraphValidator::NodeTypes)]`
    - `nodes.*.approval_type`: `['nullable', Rule::in(WorkflowGraphValidator::ApprovalTypes)]`
    - `nodes.*.assignee_type`: `['nullable', Rule::in(WorkflowGraphValidator::AssigneeTypes)]`
    - `nodes.*.assignee_id`: `['nullable', 'string', 'max:255']`
    - `nodes.*.timeout_hours`: `['nullable', 'integer', 'min:1', 'max:8760']`
    - `nodes.*.escalation_rule_id`: `['nullable', 'uuid', TenantRule::exists('workflow_escalation_rules')]`
    - `transitions`: `[$isCreate ? 'sometimes' : 'prohibited', 'array', 'max:300']`
    - `transitions.*.from`: `['required', 'string', 'max:100']`
    - `transitions.*.to`: `['required', 'string', 'max:100']`
    - `transitions.*.action_trigger`: `['required', Rule::in(WorkflowGraphValidator::ActionTriggers)]`
    - `transitions.*.priority`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `transitions.*.condition_rules`: `['sometimes', 'array']`
    - `publish`: `[$isCreate ? 'sometimes' : 'prohibited', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowDefinitionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `target_entity_type`: `$this->target_entity_type`
  - `version`: `$this->version`
  - `lock_version`: `(int) $this->lock_version`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `configuration`: `$this->configuration`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `nodes`: `WorkflowNodeResource::collection($this->whenLoaded('nodes'))`
  - `transitions`: `WorkflowTransitionResource::collection($this->whenLoaded('transitions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowNodeResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `node_key`: `$this->node_key`
    - `name`: `$this->name`
    - `node_type`: `$this->node_type`
    - `approval_type`: `$this->approval_type`
    - `assignee_type`: `$this->assignee_type`
    - `assignee_id`: `$this->assignee_id`
    - `timeout_hours`: `$this->timeout_hours`
    - `escalation_rule_id`: `$this->escalation_rule_id`
    - `ui_metadata`: `$this->ui_metadata`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowTransitionResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `from_node_id`: `$this->from_node_id`
    - `to_node_id`: `$this->to_node_id`
    - `action_trigger`: `$this->action_trigger`
    - `priority`: `$this->priority`
    - `condition_rules`: `$this->condition_rules`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['nodes', 'transitions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/workflows/definitions/{id}`

- **Route Name**: `workflows.definitions.destroy`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/workflows/definitions/{id}/nodes`

- **Route Name**: `workflows.definitions.nodes.store`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@storeNode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveWorkflowNodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `node_key`: `[$presence, 'string', 'max:100', 'regex:/^[a-z0-9_]+$/', Rule::unique('workflow_nodes', 'node_key')->where('workflow_definition_id', (string) $this->route('id'))->ignore($this->route('nodeId'))]`
    - `name`: `[$presence, 'string', 'max:255']`
    - `node_type`: `[$presence, Rule::in(WorkflowGraphValidator::NodeTypes)]`
    - `approval_type`: `['sometimes', 'nullable', Rule::in(WorkflowGraphValidator::ApprovalTypes)]`
    - `assignee_type`: `['sometimes', 'nullable', Rule::in(WorkflowGraphValidator::AssigneeTypes)]`
    - `assignee_id`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `timeout_hours`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:8760']`
    - `escalation_rule_id`: `['sometimes', 'nullable', 'uuid', TenantRule::exists('workflow_escalation_rules')]`
    - `ui_metadata`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowNodeResource`
  - `id`: `$this->id`
  - `workflow_definition_id`: `$this->workflow_definition_id`
  - `node_key`: `$this->node_key`
  - `name`: `$this->name`
  - `node_type`: `$this->node_type`
  - `approval_type`: `$this->approval_type`
  - `assignee_type`: `$this->assignee_type`
  - `assignee_id`: `$this->assignee_id`
  - `timeout_hours`: `$this->timeout_hours`
  - `escalation_rule_id`: `$this->escalation_rule_id`
  - `ui_metadata`: `$this->ui_metadata`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->definitions->createNode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/workflows/definitions/{id}/nodes/{nodeId}`

- **Route Name**: `workflows.definitions.nodes.update`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@updateNode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`, `nodeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveWorkflowNodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `node_key`: `[$presence, 'string', 'max:100', 'regex:/^[a-z0-9_]+$/', Rule::unique('workflow_nodes', 'node_key')->where('workflow_definition_id', (string) $this->route('id'))->ignore($this->route('nodeId'))]`
    - `name`: `[$presence, 'string', 'max:255']`
    - `node_type`: `[$presence, Rule::in(WorkflowGraphValidator::NodeTypes)]`
    - `approval_type`: `['sometimes', 'nullable', Rule::in(WorkflowGraphValidator::ApprovalTypes)]`
    - `assignee_type`: `['sometimes', 'nullable', Rule::in(WorkflowGraphValidator::AssigneeTypes)]`
    - `assignee_id`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `timeout_hours`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:8760']`
    - `escalation_rule_id`: `['sometimes', 'nullable', 'uuid', TenantRule::exists('workflow_escalation_rules')]`
    - `ui_metadata`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowNodeResource`
  - `id`: `$this->id`
  - `workflow_definition_id`: `$this->workflow_definition_id`
  - `node_key`: `$this->node_key`
  - `name`: `$this->name`
  - `node_type`: `$this->node_type`
  - `approval_type`: `$this->approval_type`
  - `assignee_type`: `$this->assignee_type`
  - `assignee_id`: `$this->assignee_id`
  - `timeout_hours`: `$this->timeout_hours`
  - `escalation_rule_id`: `$this->escalation_rule_id`
  - `ui_metadata`: `$this->ui_metadata`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->definitions->updateNode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/workflows/definitions/{id}/nodes/{nodeId}`

- **Route Name**: `workflows.definitions.nodes.patch`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@updateNode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`, `nodeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveWorkflowNodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `node_key`: `[$presence, 'string', 'max:100', 'regex:/^[a-z0-9_]+$/', Rule::unique('workflow_nodes', 'node_key')->where('workflow_definition_id', (string) $this->route('id'))->ignore($this->route('nodeId'))]`
    - `name`: `[$presence, 'string', 'max:255']`
    - `node_type`: `[$presence, Rule::in(WorkflowGraphValidator::NodeTypes)]`
    - `approval_type`: `['sometimes', 'nullable', Rule::in(WorkflowGraphValidator::ApprovalTypes)]`
    - `assignee_type`: `['sometimes', 'nullable', Rule::in(WorkflowGraphValidator::AssigneeTypes)]`
    - `assignee_id`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `timeout_hours`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:8760']`
    - `escalation_rule_id`: `['sometimes', 'nullable', 'uuid', TenantRule::exists('workflow_escalation_rules')]`
    - `ui_metadata`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowNodeResource`
  - `id`: `$this->id`
  - `workflow_definition_id`: `$this->workflow_definition_id`
  - `node_key`: `$this->node_key`
  - `name`: `$this->name`
  - `node_type`: `$this->node_type`
  - `approval_type`: `$this->approval_type`
  - `assignee_type`: `$this->assignee_type`
  - `assignee_id`: `$this->assignee_id`
  - `timeout_hours`: `$this->timeout_hours`
  - `escalation_rule_id`: `$this->escalation_rule_id`
  - `ui_metadata`: `$this->ui_metadata`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->definitions->updateNode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/workflows/definitions/{id}/nodes/{nodeId}`

- **Route Name**: `workflows.definitions.nodes.destroy`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@destroyNode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`, `nodeId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->definitions->deleteNode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/workflows/definitions/{id}/publish`

- **Route Name**: `workflows.definitions.publish`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowDefinitionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `target_entity_type`: `$this->target_entity_type`
  - `version`: `$this->version`
  - `lock_version`: `(int) $this->lock_version`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `configuration`: `$this->configuration`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `nodes`: `WorkflowNodeResource::collection($this->whenLoaded('nodes'))`
  - `transitions`: `WorkflowTransitionResource::collection($this->whenLoaded('transitions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowNodeResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `node_key`: `$this->node_key`
    - `name`: `$this->name`
    - `node_type`: `$this->node_type`
    - `approval_type`: `$this->approval_type`
    - `assignee_type`: `$this->assignee_type`
    - `assignee_id`: `$this->assignee_id`
    - `timeout_hours`: `$this->timeout_hours`
    - `escalation_rule_id`: `$this->escalation_rule_id`
    - `ui_metadata`: `$this->ui_metadata`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowTransitionResource`**:
    - `id`: `$this->id`
    - `workflow_definition_id`: `$this->workflow_definition_id`
    - `from_node_id`: `$this->from_node_id`
    - `to_node_id`: `$this->to_node_id`
    - `action_trigger`: `$this->action_trigger`
    - `priority`: `$this->priority`
    - `condition_rules`: `$this->condition_rules`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['nodes', 'transitions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/definitions/{id}/transitions`

- **Route Name**: `workflows.definitions.transitions.store`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@storeTransition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveWorkflowTransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from_node_id`: `[$presence, 'uuid', $ofDefinition]`
    - `to_node_id`: `[$presence, 'uuid', $ofDefinition, 'different:from_node_id']`
    - `action_trigger`: `[$presence, Rule::in(WorkflowGraphValidator::ActionTriggers)]`
    - `priority`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `condition_rules`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowTransitionResource`
  - `id`: `$this->id`
  - `workflow_definition_id`: `$this->workflow_definition_id`
  - `from_node_id`: `$this->from_node_id`
  - `to_node_id`: `$this->to_node_id`
  - `action_trigger`: `$this->action_trigger`
  - `priority`: `$this->priority`
  - `condition_rules`: `$this->condition_rules`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->definitions->createTransition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/workflows/definitions/{id}/transitions/{transitionId}`

- **Route Name**: `workflows.definitions.transitions.update`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@updateTransition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`, `transitionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveWorkflowTransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from_node_id`: `[$presence, 'uuid', $ofDefinition]`
    - `to_node_id`: `[$presence, 'uuid', $ofDefinition, 'different:from_node_id']`
    - `action_trigger`: `[$presence, Rule::in(WorkflowGraphValidator::ActionTriggers)]`
    - `priority`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `condition_rules`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowTransitionResource`
  - `id`: `$this->id`
  - `workflow_definition_id`: `$this->workflow_definition_id`
  - `from_node_id`: `$this->from_node_id`
  - `to_node_id`: `$this->to_node_id`
  - `action_trigger`: `$this->action_trigger`
  - `priority`: `$this->priority`
  - `condition_rules`: `$this->condition_rules`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->definitions->updateTransition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/workflows/definitions/{id}/transitions/{transitionId}`

- **Route Name**: `workflows.definitions.transitions.patch`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@updateTransition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`, `transitionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveWorkflowTransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from_node_id`: `[$presence, 'uuid', $ofDefinition]`
    - `to_node_id`: `[$presence, 'uuid', $ofDefinition, 'different:from_node_id']`
    - `action_trigger`: `[$presence, Rule::in(WorkflowGraphValidator::ActionTriggers)]`
    - `priority`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `condition_rules`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowTransitionResource`
  - `id`: `$this->id`
  - `workflow_definition_id`: `$this->workflow_definition_id`
  - `from_node_id`: `$this->from_node_id`
  - `to_node_id`: `$this->to_node_id`
  - `action_trigger`: `$this->action_trigger`
  - `priority`: `$this->priority`
  - `condition_rules`: `$this->condition_rules`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->definitions->updateTransition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/workflows/definitions/{id}/transitions/{transitionId}`

- **Route Name**: `workflows.definitions.transitions.destroy`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDefinitionGraphController@destroyTransition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`, `transitionId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->definitions->deleteTransition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/delegations`

- **Route Name**: `workflows.delegations.index`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDelegationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `100`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($delegations->getCollection()->map(static fn(WorkflowDelegation $delegation): array => [...$delegation->toArray(), 'delegate_user_name' => $delegation->delegate?->name, 'delegator_user_name' => $delegation->delegator?->name])->all(), 'Delegations retrieved', meta: ['current_page' => $delegations->currentPage(), 'last_page' => $delegations->lastPage(), 'per_page' => $delegations->perPage(), 'total' => $delegations->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['delegator', 'delegate']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/delegations`

- **Route Name**: `workflows.delegations.store`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDelegationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `delegate_user_id`
  - `starts_at`
  - `ends_at`
  - `scope` (default: `'all'`)
  - `reason`
  - `document_types`
  - `amount_cap`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\CreateDelegationRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `// A plain date (Y-m-d) covers the whole day: from 00:00 of the first day to 23:59:59 of the last.
$merge = [];
if (is_string($this->input('starts_at')) && preg_match('/^\d{4}-\d{2}-\d{2}$/', $this->input('starts_at')) === 1) {
    $merge['starts_at'] = $this->input('starts_at') . ' 00:00:00';
}
if (is_string($this->input('ends_at')) && preg_match('/^\d{4}-\d{2}-\d{2}$/', $this->input('ends_at')) === 1) {
    $merge['ends_at'] = $this->input('ends_at') . ' 23:59:59';
}
$this->merge($merge);`
  - **Regole**:
    - `delegate_user_id`: `['required', 'uuid', 'not_in:' . $this->user()?->id, TenantRule::member()]`
    - `scope`: `['required', 'string', 'in:all,procurement,expenses,invoicing,hr,custom']`
    - `starts_at`: `['required', 'date']`
    - `ends_at`: `['required', 'date', 'after_or_equal:starts_at', 'after:now']`
    - `document_types`: `['nullable', 'array', 'max:20']`
    - `document_types.*`: `['string', 'max:100']`
    - `amount_cap`: `['nullable', 'numeric', 'min:0']`
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($delegation, 'Delegation created', 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/workflows/delegations/{id}`

- **Route Name**: `workflows.delegations.destroy`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDelegationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Delegation successfully revoked.'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/escalation-rules`

- **Route Name**: `workflows.escalation-rules.index`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowEscalationRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `100`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($rules->getCollection()->map(fn(WorkflowEscalationRule $rule): array => $this->present($rule))->all(), 'Escalation rules retrieved', meta: ['current_page' => $rules->currentPage(), 'last_page' => $rules->lastPage(), 'per_page' => $rules->perPage(), 'total' => $rules->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/escalation-rules`

- **Route Name**: `workflows.escalation-rules.store`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowEscalationRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveEscalationRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:255']`
    - `reminder_hours`: `['required', 'integer', 'min:1', 'max:8760']`
    - `escalation_hours`: `['required', 'integer', 'min:1', 'max:8760', 'gt:reminder_hours']`
    - `escalate_to_type`: `['required', Rule::in(['reporting_manager', 'specific_role', 'specific_user'])]`
    - `escalate_to_id`: `['nullable', 'string', 'max:255']`
    - `auto_action`: `['nullable', Rule::in(['none', 'auto_approve', 'auto_reject'])]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->present($rule), 'Escalation rule created', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/workflows/escalation-rules/{id}`

- **Route Name**: `workflows.escalation-rules.update`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowEscalationRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SaveEscalationRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:255']`
    - `reminder_hours`: `['required', 'integer', 'min:1', 'max:8760']`
    - `escalation_hours`: `['required', 'integer', 'min:1', 'max:8760', 'gt:reminder_hours']`
    - `escalate_to_type`: `['required', Rule::in(['reporting_manager', 'specific_role', 'specific_user'])]`
    - `escalate_to_id`: `['nullable', 'string', 'max:255']`
    - `auto_action`: `['nullable', Rule::in(['none', 'auto_approve', 'auto_reject'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($rule), 'Escalation rule updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/workflows/escalation-rules/{id}`

- **Route Name**: `workflows.escalation-rules.destroy`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowEscalationRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Escalation rule deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (WorkflowNode::query()->where('escalation_rule_id', $rule->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/instances`

- **Route Name**: `workflows.instances.index`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInstanceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `approvable_type`
  - `approvable_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowInstanceResource`
  - `id`: `$this->id`
  - `workflow_definition_id`: `$this->workflow_definition_id`
  - `workflow_definition_version`: `$this->workflow_definition_version`
  - `approvable_type`: `$this->approvable_type`
  - `approvable_id`: `$this->approvable_id`
  - `current_node_id`: `$this->current_node_id`
  - `status`: `$this->status`
  - `locked_fiscal_document`: `$this->locked_fiscal_document`
  - `context_snapshot`: `$this->context_snapshot`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `definition`: `$this->whenLoaded('definition', fn(): WorkflowDefinitionResource => new WorkflowDefinitionResource($this->definition))`
  - `initiator_name`: `$this->whenLoaded('creator', fn(): ?string => $this->creator?->name)`
  - `steps`: `WorkflowInstanceStepResource::collection($this->whenLoaded('steps'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowDefinitionResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `target_entity_type`: `$this->target_entity_type`
    - `version`: `$this->version`
    - `lock_version`: `(int) $this->lock_version`
    - `status`: `$this->status`
    - `is_active`: `$this->is_active`
    - `configuration`: `$this->configuration`
    - `published_at`: `$this->published_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `nodes`: `WorkflowNodeResource::collection($this->whenLoaded('nodes'))`
    - `transitions`: `WorkflowTransitionResource::collection($this->whenLoaded('transitions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowInstanceStepResource`**:
    - `id`: `$this->id`
    - `workflow_instance_id`: `$this->workflow_instance_id`
    - `workflow_node_id`: `$this->workflow_node_id`
    - `assigned_user_id`: `$this->assigned_user_id`
    - `assigned_role`: `$this->assigned_role`
    - `status`: `$this->status`
    - `tier_level`: `$this->tier_level`
    - `due_at`: `$this->due_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `decisions`: `ApprovalDecisionResource::collection($this->whenLoaded('decisions'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['definition', 'creator']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/instances`

- **Route Name**: `workflows.instances.store`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInstanceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `approvable_id`
  - `workflow_code`
  - `context_snapshot` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\StartWorkflowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `workflow_code`: `['required', 'string', 'max:100']`
    - `approvable_type`: `['required', 'string', Rule::in($this->acceptedApprovableTypes())]`
    - `approvable_id`: `['required', 'uuid']`
    - `context_snapshot`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowInstanceResource`
  - `id`: `$this->id`
  - `workflow_definition_id`: `$this->workflow_definition_id`
  - `workflow_definition_version`: `$this->workflow_definition_version`
  - `approvable_type`: `$this->approvable_type`
  - `approvable_id`: `$this->approvable_id`
  - `current_node_id`: `$this->current_node_id`
  - `status`: `$this->status`
  - `locked_fiscal_document`: `$this->locked_fiscal_document`
  - `context_snapshot`: `$this->context_snapshot`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `definition`: `$this->whenLoaded('definition', fn(): WorkflowDefinitionResource => new WorkflowDefinitionResource($this->definition))`
  - `initiator_name`: `$this->whenLoaded('creator', fn(): ?string => $this->creator?->name)`
  - `steps`: `WorkflowInstanceStepResource::collection($this->whenLoaded('steps'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowDefinitionResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `target_entity_type`: `$this->target_entity_type`
    - `version`: `$this->version`
    - `lock_version`: `(int) $this->lock_version`
    - `status`: `$this->status`
    - `is_active`: `$this->is_active`
    - `configuration`: `$this->configuration`
    - `published_at`: `$this->published_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `nodes`: `WorkflowNodeResource::collection($this->whenLoaded('nodes'))`
    - `transitions`: `WorkflowTransitionResource::collection($this->whenLoaded('transitions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowInstanceStepResource`**:
    - `id`: `$this->id`
    - `workflow_instance_id`: `$this->workflow_instance_id`
    - `workflow_node_id`: `$this->workflow_node_id`
    - `assigned_user_id`: `$this->assigned_user_id`
    - `assigned_role`: `$this->assigned_role`
    - `status`: `$this->status`
    - `tier_level`: `$this->tier_level`
    - `due_at`: `$this->due_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `decisions`: `ApprovalDecisionResource::collection($this->whenLoaded('decisions'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `$ability, $approvable`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($policy !== null)`
  - Branch: `if ($ability !== null)`
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/instances/{id}`

- **Route Name**: `workflows.instances.show`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInstanceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowInstanceResource`
  - `id`: `$this->id`
  - `workflow_definition_id`: `$this->workflow_definition_id`
  - `workflow_definition_version`: `$this->workflow_definition_version`
  - `approvable_type`: `$this->approvable_type`
  - `approvable_id`: `$this->approvable_id`
  - `current_node_id`: `$this->current_node_id`
  - `status`: `$this->status`
  - `locked_fiscal_document`: `$this->locked_fiscal_document`
  - `context_snapshot`: `$this->context_snapshot`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `definition`: `$this->whenLoaded('definition', fn(): WorkflowDefinitionResource => new WorkflowDefinitionResource($this->definition))`
  - `initiator_name`: `$this->whenLoaded('creator', fn(): ?string => $this->creator?->name)`
  - `steps`: `WorkflowInstanceStepResource::collection($this->whenLoaded('steps'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowDefinitionResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `target_entity_type`: `$this->target_entity_type`
    - `version`: `$this->version`
    - `lock_version`: `(int) $this->lock_version`
    - `status`: `$this->status`
    - `is_active`: `$this->is_active`
    - `configuration`: `$this->configuration`
    - `published_at`: `$this->published_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `nodes`: `WorkflowNodeResource::collection($this->whenLoaded('nodes'))`
    - `transitions`: `WorkflowTransitionResource::collection($this->whenLoaded('transitions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowInstanceStepResource`**:
    - `id`: `$this->id`
    - `workflow_instance_id`: `$this->workflow_instance_id`
    - `workflow_node_id`: `$this->workflow_node_id`
    - `assigned_user_id`: `$this->assigned_user_id`
    - `assigned_role`: `$this->assigned_role`
    - `status`: `$this->status`
    - `tier_level`: `$this->tier_level`
    - `due_at`: `$this->due_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `decisions`: `ApprovalDecisionResource::collection($this->whenLoaded('decisions'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/instances/{id}/audit-trail`

- **Route Name**: `workflows.instances.audit-trail`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInstanceController@auditTrail`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowAuditEntryResource`
  - `id`: `$this->id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `workflow_instance_step_id`: `$this->workflow_instance_step_id`
  - `event_type`: `$this->event_type`
  - `event_payload`: `$this->event_payload`
  - `actor_user_id`: `$this->actor_user_id`
  - `hmac_signature`: `$this->hmac_signature`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAuditTrail', $instance`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/instances/{id}/audit-trail/verify`

- **Route Name**: `workflows.instances.audit-trail.verify`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInstanceController@verifyAuditTrail`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Audit trail verified', 'data' => $ledger->verify($instance)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAuditTrail', $instance`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/instances/{id}/cancel`

- **Route Name**: `workflows.instances.cancel`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInstanceController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Workflow instance successfully cancelled.'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'cancel', $instance`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ((string) $instance->created_by === (string) $request->user()?->id)`
  - Branch: `else (ramo negativo di `(string) $instance->created_by === (string) $request->user()?->id`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/instances/{id}/evidence`

- **Route Name**: `workflows.instances.evidence`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInstanceActionsController@evidence`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAuditTrail', $instance`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/instances/{id}/timeline`

- **Route Name**: `workflows.instances.timeline`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInstanceActionsController@timeline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($timeline->timeline($instance), 'Timeline retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $instance`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/instances/{id}/withdraw`

- **Route Name**: `workflows.instances.withdraw`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInstanceActionsController@withdraw`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['id' => $instance->id, 'status' => $instance->status], 'Workflow instance withdrawn')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'withdraw', $instance`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/matrices`

- **Route Name**: `workflows.matrices.index`
- **Action**: `Modules\Workflow\Http\Controllers\ApprovalMatrixController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `subject_type`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Workflow\Http\Resources\ApprovalMatrixResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `subject_type`: `$registry->resolve((string) $this->target_entity_type) ?? $this->target_entity_type`
  - `currency`: `$this->currency`
  - `priority`: `(int) $this->priority`
  - `is_active`: `(bool) $this->is_active`
  - `is_default`: `(bool) $this->is_default`
  - `auto_approve_below`: `$this->auto_approve_below`
  - `fallback_approver`: `$this->fallback_approver_type === null ? null : ['approver_type' => $this->fallback_approver_type, 'approver_value' => $this->fallback_approver_value]`
  - `conditions`: `$this->whenLoaded('rules', fn(): array => $this->rules->map(static fn(ApprovalMatrixRule $rule): array => ['id' => $rule->id, 'field' => $rule->field_name, 'operator' => self::OperatorNames[$rule->operator] ?? $rule->operator, 'value' => is_array($rule->value_json) ? $rule->value_json : ($rule->value_numeric !== null && in_array($rule->operator, ['>', '>=', '<', '<='], true) ? $rule->value_numeric : $rule->value_string ?? $rule->value_numeric)])->values()->all())`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn(ApprovalMatrixTier $tier): array => ['id' => $tier->id, 'tier_level' => (int) $tier->tier_level, 'approver_type' => $tier->approver_type, 'approver_value' => $tier->approver_value, 'approval_type' => $tier->approval_type, 'threshold_min' => $tier->threshold_min, 'threshold_max' => $tier->threshold_max, 'threshold_min_inclusive' => (bool) $tier->threshold_min_inclusive, 'currency' => $tier->currency])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/matrices`

- **Route Name**: `workflows.matrices.store`
- **Action**: `Modules\Workflow\Http\Controllers\ApprovalMatrixController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\UpsertApprovalMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:100', Rule::unique('approval_matrixes', 'code')->where('tenant_id', $tenantId)->ignore($matrixId)]`
    - `name`: `['required', 'string', 'max:255']`
    - `subject_type`: `['required', 'string', 'max:255']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `priority`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `is_active`: `['nullable', 'boolean']`
    - `is_default`: `['nullable', 'boolean']`
    - `auto_approve_below`: `['nullable', 'numeric', 'min:0']`
    - `fallback_approver`: `['nullable', 'array']`
    - `fallback_approver.approver_type`: `['required_with:fallback_approver', 'string', Rule::in(['role', 'user', 'reporting_manager'])]`
    - `fallback_approver.approver_value`: `['required_with:fallback_approver', 'string', 'max:255']`
    - `conditions`: `['nullable', 'array', 'max:50']`
    - `conditions.*.field`: `['required', 'string', 'max:100', 'regex:/^[a-z][a-z0-9_]*$/']`
    - `conditions.*.operator`: `['required', 'string', Rule::in(['eq', 'neq', 'gt', 'gte', 'lt', 'lte', 'in', 'not_in', 'between', '=', '!=', '>', '>=', '<', '<='])]`
    - `conditions.*.value`: `['present']`
    - `tiers`: `['nullable', 'array', 'max:50']`
    - `tiers.*.tier_level`: `['required', 'integer', 'min:1', 'max:50']`
    - `tiers.*.approver_type`: `['required', 'string', Rule::in(['role', 'user', 'reporting_manager', 'matrix_approver'])]`
    - `tiers.*.approver_value`: `['required_unless:tiers.*.approver_type,reporting_manager', 'nullable', 'string', 'max:255']`
    - `tiers.*.approval_type`: `['nullable', 'string', Rule::in(['single', 'and_parallel', 'or_parallel', 'majority', 'supermajority', 'unanimous'])]`
    - `tiers.*.threshold_min`: `['nullable', 'numeric', 'min:0']`
    - `tiers.*.threshold_max`: `['nullable', 'numeric', 'min:0']`
    - `tiers.*.threshold_min_inclusive`: `['nullable', 'boolean']`
    - `tiers.*.currency`: `['nullable', 'string', 'size:3', 'alpha']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\ApprovalMatrixResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `subject_type`: `$registry->resolve((string) $this->target_entity_type) ?? $this->target_entity_type`
  - `currency`: `$this->currency`
  - `priority`: `(int) $this->priority`
  - `is_active`: `(bool) $this->is_active`
  - `is_default`: `(bool) $this->is_default`
  - `auto_approve_below`: `$this->auto_approve_below`
  - `fallback_approver`: `$this->fallback_approver_type === null ? null : ['approver_type' => $this->fallback_approver_type, 'approver_value' => $this->fallback_approver_value]`
  - `conditions`: `$this->whenLoaded('rules', fn(): array => $this->rules->map(static fn(ApprovalMatrixRule $rule): array => ['id' => $rule->id, 'field' => $rule->field_name, 'operator' => self::OperatorNames[$rule->operator] ?? $rule->operator, 'value' => is_array($rule->value_json) ? $rule->value_json : ($rule->value_numeric !== null && in_array($rule->operator, ['>', '>=', '<', '<='], true) ? $rule->value_numeric : $rule->value_string ?? $rule->value_numeric)])->values()->all())`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn(ApprovalMatrixTier $tier): array => ['id' => $tier->id, 'tier_level' => (int) $tier->tier_level, 'approver_type' => $tier->approver_type, 'approver_value' => $tier->approver_value, 'approval_type' => $tier->approval_type, 'threshold_min' => $tier->threshold_min, 'threshold_max' => $tier->threshold_max, 'threshold_min_inclusive' => (bool) $tier->threshold_min_inclusive, 'currency' => $tier->currency])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/matrices/simulate`

- **Route Name**: `workflows.matrices.simulate`
- **Action**: `Modules\Workflow\Http\Controllers\ApprovalMatrixController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `subject_type`
  - `attributes` (default: `[]`)
  - `matrix_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\SimulateMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject_type`: `['required', 'string', 'max:255']`
    - `matrix_id`: `['nullable', 'uuid', Rule::exists('approval_matrixes', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `attributes`: `['required', 'array']`
    - `attributes.amount`: `['nullable', 'numeric']`
    - `attributes.amount_functional`: `['nullable', 'numeric']`
    - `attributes.currency`: `['nullable', 'string', 'size:3']`
    - `attributes.cost_center_id`: `['nullable', 'string', 'max:64']`
    - `attributes.category`: `['nullable', 'string', 'max:100']`
    - `attributes.discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `attributes.company_id`: `['nullable', 'string', 'max:64']`
    - `attributes.new_supplier`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['matrix' => $matrix === null ? null : ['id' => $matrix->id, 'code' => $matrix->code, 'name' => $matrix->name], 'used_default' => $result['used_default'], 'used_fallback' => $result['used_fallback'], 'auto_approved' => $result['auto_approved'], 'blocked' => $result['blocked'], 'tiers' => $result['tiers']], 'Simulation completed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/matrices/{id}`

- **Route Name**: `workflows.matrices.show`
- **Action**: `Modules\Workflow\Http\Controllers\ApprovalMatrixController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Workflow\Http\Resources\ApprovalMatrixResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `subject_type`: `$registry->resolve((string) $this->target_entity_type) ?? $this->target_entity_type`
  - `currency`: `$this->currency`
  - `priority`: `(int) $this->priority`
  - `is_active`: `(bool) $this->is_active`
  - `is_default`: `(bool) $this->is_default`
  - `auto_approve_below`: `$this->auto_approve_below`
  - `fallback_approver`: `$this->fallback_approver_type === null ? null : ['approver_type' => $this->fallback_approver_type, 'approver_value' => $this->fallback_approver_value]`
  - `conditions`: `$this->whenLoaded('rules', fn(): array => $this->rules->map(static fn(ApprovalMatrixRule $rule): array => ['id' => $rule->id, 'field' => $rule->field_name, 'operator' => self::OperatorNames[$rule->operator] ?? $rule->operator, 'value' => is_array($rule->value_json) ? $rule->value_json : ($rule->value_numeric !== null && in_array($rule->operator, ['>', '>=', '<', '<='], true) ? $rule->value_numeric : $rule->value_string ?? $rule->value_numeric)])->values()->all())`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn(ApprovalMatrixTier $tier): array => ['id' => $tier->id, 'tier_level' => (int) $tier->tier_level, 'approver_type' => $tier->approver_type, 'approver_value' => $tier->approver_value, 'approval_type' => $tier->approval_type, 'threshold_min' => $tier->threshold_min, 'threshold_max' => $tier->threshold_max, 'threshold_min_inclusive' => (bool) $tier->threshold_min_inclusive, 'currency' => $tier->currency])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['rules', 'tiers']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/workflows/matrices/{id}`

- **Route Name**: `workflows.matrices.update`
- **Action**: `Modules\Workflow\Http\Controllers\ApprovalMatrixController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\UpsertApprovalMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:100', Rule::unique('approval_matrixes', 'code')->where('tenant_id', $tenantId)->ignore($matrixId)]`
    - `name`: `['required', 'string', 'max:255']`
    - `subject_type`: `['required', 'string', 'max:255']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `priority`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `is_active`: `['nullable', 'boolean']`
    - `is_default`: `['nullable', 'boolean']`
    - `auto_approve_below`: `['nullable', 'numeric', 'min:0']`
    - `fallback_approver`: `['nullable', 'array']`
    - `fallback_approver.approver_type`: `['required_with:fallback_approver', 'string', Rule::in(['role', 'user', 'reporting_manager'])]`
    - `fallback_approver.approver_value`: `['required_with:fallback_approver', 'string', 'max:255']`
    - `conditions`: `['nullable', 'array', 'max:50']`
    - `conditions.*.field`: `['required', 'string', 'max:100', 'regex:/^[a-z][a-z0-9_]*$/']`
    - `conditions.*.operator`: `['required', 'string', Rule::in(['eq', 'neq', 'gt', 'gte', 'lt', 'lte', 'in', 'not_in', 'between', '=', '!=', '>', '>=', '<', '<='])]`
    - `conditions.*.value`: `['present']`
    - `tiers`: `['nullable', 'array', 'max:50']`
    - `tiers.*.tier_level`: `['required', 'integer', 'min:1', 'max:50']`
    - `tiers.*.approver_type`: `['required', 'string', Rule::in(['role', 'user', 'reporting_manager', 'matrix_approver'])]`
    - `tiers.*.approver_value`: `['required_unless:tiers.*.approver_type,reporting_manager', 'nullable', 'string', 'max:255']`
    - `tiers.*.approval_type`: `['nullable', 'string', Rule::in(['single', 'and_parallel', 'or_parallel', 'majority', 'supermajority', 'unanimous'])]`
    - `tiers.*.threshold_min`: `['nullable', 'numeric', 'min:0']`
    - `tiers.*.threshold_max`: `['nullable', 'numeric', 'min:0']`
    - `tiers.*.threshold_min_inclusive`: `['nullable', 'boolean']`
    - `tiers.*.currency`: `['nullable', 'string', 'size:3', 'alpha']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\ApprovalMatrixResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `subject_type`: `$registry->resolve((string) $this->target_entity_type) ?? $this->target_entity_type`
  - `currency`: `$this->currency`
  - `priority`: `(int) $this->priority`
  - `is_active`: `(bool) $this->is_active`
  - `is_default`: `(bool) $this->is_default`
  - `auto_approve_below`: `$this->auto_approve_below`
  - `fallback_approver`: `$this->fallback_approver_type === null ? null : ['approver_type' => $this->fallback_approver_type, 'approver_value' => $this->fallback_approver_value]`
  - `conditions`: `$this->whenLoaded('rules', fn(): array => $this->rules->map(static fn(ApprovalMatrixRule $rule): array => ['id' => $rule->id, 'field' => $rule->field_name, 'operator' => self::OperatorNames[$rule->operator] ?? $rule->operator, 'value' => is_array($rule->value_json) ? $rule->value_json : ($rule->value_numeric !== null && in_array($rule->operator, ['>', '>=', '<', '<='], true) ? $rule->value_numeric : $rule->value_string ?? $rule->value_numeric)])->values()->all())`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->map(static fn(ApprovalMatrixTier $tier): array => ['id' => $tier->id, 'tier_level' => (int) $tier->tier_level, 'approver_type' => $tier->approver_type, 'approver_value' => $tier->approver_value, 'approval_type' => $tier->approval_type, 'threshold_min' => $tier->threshold_min, 'threshold_max' => $tier->threshold_max, 'threshold_min_inclusive' => (bool) $tier->threshold_min_inclusive, 'currency' => $tier->currency])->values()->all())`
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

### `DELETE /api/v1/workflows/matrices/{id}`

- **Route Name**: `workflows.matrices.destroy`
- **Action**: `Modules\Workflow\Http\Controllers\ApprovalMatrixController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow_design`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/my-history`

- **Route Name**: `workflows.inbox.my-history`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInboxController@myHistory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `decision`: `['nullable', 'in:approved,rejected']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($history->getCollection()->map(static fn(ApprovalDecision $decision): array => ['decision_id' => $decision->id, 'decision' => $decision->decision, 'comment' => $decision->comment, 'decided_at' => $decision->decided_at?->toIso8601String(), 'on_behalf_of' => (string)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inbox->history()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/my-pending`

- **Route Name**: `workflows.decisions.my-pending`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDecisionController@myPending`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowInstanceStepResource`
  - `id`: `$this->id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `workflow_node_id`: `$this->workflow_node_id`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_role`: `$this->assigned_role`
  - `status`: `$this->status`
  - `tier_level`: `$this->tier_level`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `decisions`: `ApprovalDecisionResource::collection($this->whenLoaded('decisions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\ApprovalDecisionResource`**:
    - `id`: `$this->id`
    - `workflow_instance_step_id`: `$this->workflow_instance_step_id`
    - `user_id`: `$this->user_id`
    - `effective_user_id`: `$this->effective_user_id`
    - `decision`: `$this->decision`
    - `comment`: `$this->comment`
    - `decided_at`: `$this->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/my-requests`

- **Route Name**: `workflows.inbox.my-requests`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInboxController@myRequests`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'in:pending,in_progress,approved,rejected,cancelled,expired']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowInstanceResource`
  - `id`: `$this->id`
  - `workflow_definition_id`: `$this->workflow_definition_id`
  - `workflow_definition_version`: `$this->workflow_definition_version`
  - `approvable_type`: `$this->approvable_type`
  - `approvable_id`: `$this->approvable_id`
  - `current_node_id`: `$this->current_node_id`
  - `status`: `$this->status`
  - `locked_fiscal_document`: `$this->locked_fiscal_document`
  - `context_snapshot`: `$this->context_snapshot`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `definition`: `$this->whenLoaded('definition', fn(): WorkflowDefinitionResource => new WorkflowDefinitionResource($this->definition))`
  - `initiator_name`: `$this->whenLoaded('creator', fn(): ?string => $this->creator?->name)`
  - `steps`: `WorkflowInstanceStepResource::collection($this->whenLoaded('steps'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowDefinitionResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `target_entity_type`: `$this->target_entity_type`
    - `version`: `$this->version`
    - `lock_version`: `(int) $this->lock_version`
    - `status`: `$this->status`
    - `is_active`: `$this->is_active`
    - `configuration`: `$this->configuration`
    - `published_at`: `$this->published_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `nodes`: `WorkflowNodeResource::collection($this->whenLoaded('nodes'))`
    - `transitions`: `WorkflowTransitionResource::collection($this->whenLoaded('transitions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\WorkflowInstanceStepResource`**:
    - `id`: `$this->id`
    - `workflow_instance_id`: `$this->workflow_instance_id`
    - `workflow_node_id`: `$this->workflow_node_id`
    - `assigned_user_id`: `$this->assigned_user_id`
    - `assigned_role`: `$this->assigned_role`
    - `status`: `$this->status`
    - `tier_level`: `$this->tier_level`
    - `due_at`: `$this->due_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `decisions`: `ApprovalDecisionResource::collection($this->whenLoaded('decisions'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inbox->requests()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/my-tasks`

- **Route Name**: `workflows.inbox.my-tasks`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInboxController@myTasks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `state`: `['nullable', 'in:overdue,delegated,escalated']`
  - `definition_code`: `['nullable', 'string', 'max:100']`
  - `approvable_type`: `['nullable', 'string', 'max:255']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowTaskResource`
  - `step_id`: `$this->id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `workflow_code`: `$instance?->definition?->code`
  - `workflow_name`: `$instance?->definition?->name`
  - `node_name`: `$this->node?->name`
  - `approvable_type`: `$instance?->approvable_type`
  - `approvable_id`: `$instance?->approvable_id`
  - `approvable_label`: `$this->labelOf($approvable)`
  - `initiated_by`: `$instance?->created_by`
  - `initiator_name`: `$instance?->creator?->name`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_role`: `$this->assigned_role`
  - `via_delegation_from`: `$isDelegated ? $this->assigned_user_id : null`
  - `tier_level`: `$this->tier_level`
  - `due_at`: `$dueAt?->toIso8601String()`
  - `is_overdue`: `$dueAt !== null && $dueAt->isPast()`
  - `hours_remaining`: `$dueAt === null ? null : (string) round(now()->diffInMinutes($dueAt, false) / 60, 1)`
  - `escalation_level`: `(int) $this->escalation_level`
  - `escalated_at`: `$this->escalated_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inbox->tasks()`, `$this->inbox->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/pending-count`

- **Route Name**: `workflows.inbox.pending-count`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInsightsController@pendingCount`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['pending_count' => $inbox->tasks($user)->count(), 'overdue_count' => $inbox->tasks($user, ['state' => 'overdue'])->count()], 'Pending approvals counted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/remote-approval`

- **Route Name**: `workflows.remote-approval`
- **Action**: `Modules\Workflow\Http\Controllers\RemoteApprovalController@consume`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ValidateSignature`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `token`
  - `action`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\ConsumeRemoteTokenRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `token`: `['required', 'string', 'min:32']`
    - `action`: `['required', 'string', 'in:approve,reject']`
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `confirm`: `['required', 'accepted']`
    - `password`: `['nullable', 'string', 'max:255']`
    - `otp`: `['nullable', 'string', 'max:32']`

#### Response Schema (Status: 200, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/remote-approval/{token}`

- **Route Name**: `workflows.remote-approval.show`
- **Action**: `Modules\Workflow\Http\Controllers\RemoteApprovalController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **Query/Input Estratti**:
  - `action`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse(['requires_reauth' => (bool) $record->requires_reauth, 'subject_label' => $registry->labelOf($approvable), 'subject_type' => $registry->resolve((string) $instance->approvable_type), 'amount' => $guard->amountOf($instance), 'currency' => $attributes['currency'] ?? null, 'requester_name' => $requesterId === null ? null : User::query()->whereKey($requesterId)->value('name'), 'approver_name' => User::query()->whereKey($record->authorized_user_id)->value('name'), 'action' => (string) $record->action_type, 'expires_at' => $record->expires_at->toIso8601String()], 'Remote approval token read')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['instance.approvable']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/remote-approval/{token}/confirm`

- **Route Name**: `workflows.remote-approval.confirm`
- **Action**: `Modules\Workflow\Http\Controllers\RemoteApprovalController@confirm`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **Query/Input Estratti**:
  - `action`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\ConfirmRemoteApprovalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', 'string', 'in:approve,reject']`
    - `confirm`: `['required', 'accepted']`
    - `comment`: `['nullable', 'string', 'max:1000', 'required_if:action,reject']`
    - `password`: `['nullable', 'string', 'max:255']`
    - `otp`: `['nullable', 'string', 'max:32']`

#### Response Schema (Status: 200, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/sla-report`

- **Route Name**: `workflows.inbox.sla-report`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInboxController@slaReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($report->report($from, $to), 'SLA report retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewSla', WorkflowInstance::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($from->diffInDays($to) > 366)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/sla-report/export`

- **Route Name**: `workflows.inbox.sla-report.export`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInsightsController@slaExport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `format`: `['required', 'in:xlsx,pdf']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewSla', WorkflowInstance::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($from->diffInDays($to) > 366)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workflows/steps/{stepId}/decide`

- **Route Name**: `workflows.decisions.decide`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowDecisionController@decide`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `stepId`
- **Query/Input Estratti**:
  - `decision`
  - `comment`
  - `idempotency_key`
  - `signature_payload`
  - `reassign_to_user_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Workflow\Http\Requests\RecordDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `decision`: `['required', 'string', Rule::in(['approve', 'approved', 'reject', 'rejected', 'abstained', 'request_changes', 'reassign'])]`
    - `comment`: `[$needsReason ? 'required' : 'nullable', 'string', 'max:2000']`
    - `reassign_to_user_id`: `['required_if:decision,reassign', 'nullable', 'uuid', TenantRule::member()]`
    - `idempotency_key`: `['nullable', 'string', 'max:64']`
    - `signature_payload`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 409, 422)
- **JsonResource**: `Modules\Workflow\Http\Resources\WorkflowInstanceStepResource`
  - `id`: `$this->id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `workflow_node_id`: `$this->workflow_node_id`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_role`: `$this->assigned_role`
  - `status`: `$this->status`
  - `tier_level`: `$this->tier_level`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `decisions`: `ApprovalDecisionResource::collection($this->whenLoaded('decisions'))`
  - **Nested Resource `Modules\Workflow\Http\Resources\ApprovalDecisionResource`**:
    - `id`: `$this->id`
    - `workflow_instance_step_id`: `$this->workflow_instance_step_id`
    - `user_id`: `$this->user_id`
    - `effective_user_id`: `$this->effective_user_id`
    - `decision`: `$this->decision`
    - `comment`: `$this->comment`
    - `decided_at`: `$this->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decide', $step`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (StepAlreadyDecidedException)`
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workflows/subject-types`

- **Route Name**: `workflows.subject-types`
- **Action**: `Modules\Workflow\Http\Controllers\WorkflowInsightsController@subjectTypes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(static fn(array $subject): array => ['code' => $subject['code'], 'module' => $subject['module'], 'registered' => $subject['registered']], $registry->subjectTypes()), 'Subject types retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

