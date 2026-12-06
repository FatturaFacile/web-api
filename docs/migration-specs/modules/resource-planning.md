# Modulo: RESOURCE PLANNING

Totale endpoint: **26**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/resource-planning/allocations` | `resource-planning.allocations.index` | `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `POST` | `/api/v1/resource-planning/allocations` | `resource-planning.allocations.store` | `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `DELETE` | `/api/v1/resource-planning/allocations/{id}` | `resource-planning.allocations.destroy` | `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `GET|HEAD` | `/api/v1/resource-planning/allocations/{id}/actuals` | `resource-planning.allocations.actuals` | `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@actuals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `POST` | `/api/v1/resource-planning/allocations/{id}/convert-to-hard` | `resource-planning.allocations.convert` | `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@convert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `POST` | `/api/v1/resource-planning/allocations/{id}/rebalance` | `resource-planning.allocations.rebalance` | `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@rebalance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `POST` | `/api/v1/resource-planning/candidates/search` | `resource-planning.candidates.search` | `Modules\ResourcePlanning\Presentation\Http\Controllers\CapacityController@candidates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `GET|HEAD` | `/api/v1/resource-planning/capacity/heatmap` | `resource-planning.capacity.heatmap` | `Modules\ResourcePlanning\Presentation\Http\Controllers\CapacityController@heatmap` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `GET|HEAD` | `/api/v1/resource-planning/capacity/snapshots` | `resource-planning.capacity.snapshots` | `Modules\ResourcePlanning\Presentation\Http\Controllers\CapacityController@snapshots` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `POST` | `/api/v1/resource-planning/capacity/snapshots/recalculate` | `resource-planning.capacity.recalculate` | `Modules\ResourcePlanning\Presentation\Http\Controllers\CapacityController@recalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `GET|HEAD` | `/api/v1/resource-planning/employee-skill-profiles` | `resource-planning.profiles.index` | `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@profiles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `POST` | `/api/v1/resource-planning/employee-skill-profiles` | `resource-planning.profiles.store` | `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@storeProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `PUT` | `/api/v1/resource-planning/employee-skill-profiles/{id}` | `resource-planning.profiles.update` | `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@updateProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `DELETE` | `/api/v1/resource-planning/employee-skill-profiles/{id}` | `resource-planning.profiles.destroy` | `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@destroyProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `GET|HEAD` | `/api/v1/resource-planning/holidays` | `resource-planning.holidays.index` | `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@holidays` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `GET|HEAD` | `/api/v1/resource-planning/local-holidays` | `resource-planning.local-holidays.index` | `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@localHolidays` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `POST` | `/api/v1/resource-planning/local-holidays` | `resource-planning.local-holidays.store` | `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@storeLocalHoliday` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `DELETE` | `/api/v1/resource-planning/local-holidays/{id}` | `resource-planning.local-holidays.destroy` | `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@destroyLocalHoliday` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `GET|HEAD` | `/api/v1/resource-planning/reports/billable-utilization` | `resource-planning.reports.utilization` | `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@utilization` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `GET|HEAD` | `/api/v1/resource-planning/resources` | `resource-planning.resources.index` | `Modules\ResourcePlanning\Presentation\Http\Controllers\CapacityController@resources` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `GET|HEAD` | `/api/v1/resource-planning/skills` | `resource-planning.skills.index` | `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@skills` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `POST` | `/api/v1/resource-planning/skills` | `resource-planning.skills.store` | `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@storeSkill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `PUT` | `/api/v1/resource-planning/skills/{id}` | `resource-planning.skills.update` | `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@updateSkill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `DELETE` | `/api/v1/resource-planning/skills/{id}` | `resource-planning.skills.destroy` | `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@destroySkill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `GET|HEAD` | `/api/v1/resource-planning/utilization-targets` | `resource-planning.targets.index` | `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@targets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |
| `PUT` | `/api/v1/resource-planning/utilization-targets` | `resource-planning.targets.set` | `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@setTarget` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/resource-planning/allocations`

- **Route Name**: `resource-planning.allocations.index`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\PlanningWindowRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$employees = $this->input('employee_id');
if (is_string($employees) && $employees !== '') {
    $this->merge(['employee_id' => [$employees]]);
}`
  - **Regole**:
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `granularity`: `['sometimes', Rule::in(['week', 'day'])]`
    - `group_by`: `['sometimes', Rule::in(['resource', 'department', 'cost_center'])]`
    - `department_id`: `['sometimes', 'uuid']`
    - `employee_id`: `['sometimes', 'array']`
    - `employee_id.*`: `['uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `project_id`: `['sometimes', 'uuid']`
    - `booking_type`: `['sometimes', Rule::enum(BookingType::class)]`
    - `skill_id`: `['sometimes', 'uuid']`
    - `category`: `['sometimes', 'string', 'max:60']`
    - `country`: `['sometimes', 'string', 'size:2']`
    - `region`: `['sometimes', 'string', 'max:10']`
    - `municipality`: `['sometimes', 'string', 'max:120']`
    - `year`: `['sometimes', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->presenter->listing($request->validated('from') === null ? null : CarbonImmutable::parse((string) $request->validated('from')), $request->validated('to') === null ? null : CarbonImmutable::parse((string) $request->validated('to')), is_array($employees) && $employees !== [] ? (string) $employees[0] : null, $request->validated('project_id'), is_string($type) ? BookingType::from($type) : null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->presenter->listing()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/resource-planning/allocations`

- **Route Name**: `resource-planning.allocations.store`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\AllocateResourceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `booking_type`: `['required', Rule::enum(BookingType::class)]`
    - `project_id`: `['nullable', 'uuid', 'required_if:booking_type,' . BookingType::HardCommitted->value, Rule::exists('projects', 'id')->where('tenant_id', $tenantId)]`
    - `wbs_node_id`: `['nullable', 'uuid']`
    - `role_id`: `['nullable', 'uuid']`
    - `crm_opportunity_id`: `['nullable', 'uuid', Rule::exists('crm_opportunities', 'id')->where('tenant_id', $tenantId)]`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `allocated_hours_per_day`: `['required', 'numeric', 'gt:0', 'max:24']`
    - `is_billable`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `allow_overload`: `['sometimes', 'boolean']`
    - `required_skill_ids`: `['sometimes', 'array', 'max:20']`
    - `required_skill_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->presenter->outcome($handler->handle(new AllocateResourceToProjectCommand($this->tenantId(), $this->userId(), $data['employee_id'], BookingType::from($data['booking_type']), CarbonImmutable::parse($data['start_date']), CarbonImmutable::parse($data['end_date']), (float) $data['allocated_hours_per_day'], $data['project_id'] ?? null, $data['wbs_node_id'] ?? null, $data['role_id'] ?? null, (bool) ($data['is_billable'] ?? true), $data['crm_opportunity_id'] ?? null, $data['notes'] ?? null, (bool) ($data['allow_overload'] ?? true), array_values($data['required_skill_ids'] ?? []))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->presenter->outcome()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/resource-planning/allocations/{id}`

- **Route Name**: `resource-planning.allocations.destroy`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, Response::HTTP_NO_CONTENT)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/resource-planning/allocations/{id}/actuals`

- **Route Name**: `resource-planning.allocations.actuals`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@actuals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle($id), 'Allocation actuals'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/resource-planning/allocations/{id}/convert-to-hard`

- **Route Name**: `resource-planning.allocations.convert`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@convert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\ConvertSoftToHardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `project_id`: `['nullable', 'uuid', Rule::exists('projects', 'id')->where('tenant_id', $tenantId)]`
    - `wbs_node_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->presenter->outcome($handler->handle(new ConvertSoftToHardBookingCommand($this->tenantId(), $id, $data['project_id'] ?? null, $data['wbs_node_id'] ?? null))), 'Booking committed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->presenter->outcome()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/resource-planning/allocations/{id}/rebalance`

- **Route Name**: `resource-planning.allocations.rebalance`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\AllocationController@rebalance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\RebalanceAllocationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `strategy`: `['required', Rule::enum(RebalanceStrategy::class)]`
    - `employee_id`: `['nullable', 'uuid', 'required_if:strategy,' . RebalanceStrategy::Reassign->value, Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `start_date`: `['nullable', 'date_format:Y-m-d']`
    - `end_date`: `['nullable', 'date_format:Y-m-d']`
    - `split_date`: `['nullable', 'date_format:Y-m-d', 'required_if:strategy,' . RebalanceStrategy::Split->value]`
    - `shift_days`: `['nullable', 'integer', 'between:-3650,3650']`
    - `allocated_hours_per_day`: `['nullable', 'numeric', 'gt:0', 'max:24']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->presenter->outcome($handler->handle(new RebalanceResourceOverloadCommand($this->tenantId(), $id, RebalanceStrategy::from($data['strategy']), $data['employee_id'] ?? null, isset($data['start_date']) ? CarbonImmutable::parse($data['start_date']) : null, isset($data['end_date']) ? CarbonImmutable::parse($data['end_date']) : null, isset($data['split_date']) ? CarbonImmutable::parse($data['split_date']) : null, isset($data['shift_days']) ? (int) $data['shift_days'] : null, isset($data['allocated_hours_per_day']) ? (float) $data['allocated_hours_per_day'] : null))), 'Allocation rebalanced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->presenter->outcome()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/resource-planning/candidates/search`

- **Route Name**: `resource-planning.candidates.search`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\CapacityController@candidates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\CandidateSearchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `allocated_hours_per_day`: `['required', 'numeric', 'gt:0', 'max:24']`
    - `requirements`: `['present', 'array', 'max:20']`
    - `requirements.*.skill_id`: `['required', 'uuid', Rule::exists('rp_skills', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `requirements.*.min_level`: `['required', 'integer', 'between:1,5']`
    - `project_id`: `['nullable', 'uuid']`
    - `wbs_node_id`: `['nullable', 'uuid']`
    - `department_id`: `['nullable', 'uuid']`
    - `require_valid_certificates`: `['sometimes', 'boolean']`
    - `include_ineligible`: `['sometimes', 'boolean']`
    - `limit`: `['sometimes', 'integer', 'between:1,50']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new FindBestMatchingResourcesBySkillQuery((string) $this->tenantContext->getTenantId(), CarbonImmutable::parse($data['start_date']), CarbonImmutable::parse($data['end_date']), (float) $data['allocated_hours_per_day'], array_map(static fn(array $row): array => ['skill_id' => (string) $row['skill_id'], 'min_level' => (int) $row['min_level']], $data['requirements']), $data['department_id'] ?? null, (bool) ($data['require_valid_certificates'] ?? true), (bool) ($data['include_ineligible'] ?? false), (int) ($data['limit'] ?? 10))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/resource-planning/capacity/heatmap`

- **Route Name**: `resource-planning.capacity.heatmap`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\CapacityController@heatmap`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\PlanningWindowRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$employees = $this->input('employee_id');
if (is_string($employees) && $employees !== '') {
    $this->merge(['employee_id' => [$employees]]);
}`
  - **Regole**:
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `granularity`: `['sometimes', Rule::in(['week', 'day'])]`
    - `group_by`: `['sometimes', Rule::in(['resource', 'department', 'cost_center'])]`
    - `department_id`: `['sometimes', 'uuid']`
    - `employee_id`: `['sometimes', 'array']`
    - `employee_id.*`: `['uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `project_id`: `['sometimes', 'uuid']`
    - `booking_type`: `['sometimes', Rule::enum(BookingType::class)]`
    - `skill_id`: `['sometimes', 'uuid']`
    - `category`: `['sometimes', 'string', 'max:60']`
    - `country`: `['sometimes', 'string', 'size:2']`
    - `region`: `['sometimes', 'string', 'max:10']`
    - `municipality`: `['sometimes', 'string', 'max:120']`
    - `year`: `['sometimes', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetResourceCapacityHeatmapQuery((string) $this->tenantContext->getTenantId(), $from, $this->date($request->validated('to'), $from->addWeeks(11)), $request->validated('granularity', 'week') !== 'day', $request->validated('department_id'), is_array($employees) && $employees !== [] ? array_values(array_map('strval', $employees)) : null)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/resource-planning/capacity/snapshots`

- **Route Name**: `resource-planning.capacity.snapshots`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\CapacityController@snapshots`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\PlanningWindowRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$employees = $this->input('employee_id');
if (is_string($employees) && $employees !== '') {
    $this->merge(['employee_id' => [$employees]]);
}`
  - **Regole**:
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `granularity`: `['sometimes', Rule::in(['week', 'day'])]`
    - `group_by`: `['sometimes', Rule::in(['resource', 'department', 'cost_center'])]`
    - `department_id`: `['sometimes', 'uuid']`
    - `employee_id`: `['sometimes', 'array']`
    - `employee_id.*`: `['uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `project_id`: `['sometimes', 'uuid']`
    - `booking_type`: `['sometimes', Rule::enum(BookingType::class)]`
    - `skill_id`: `['sometimes', 'uuid']`
    - `category`: `['sometimes', 'string', 'max:60']`
    - `country`: `['sometimes', 'string', 'size:2']`
    - `region`: `['sometimes', 'string', 'max:10']`
    - `municipality`: `['sometimes', 'string', 'max:120']`
    - `year`: `['sometimes', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ResourcePlanning\Presentation\Http\Resources\CapacitySnapshotResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `week_start_date`: `$this->week_start_date->format('Y-m-d')`
  - `contractual_hours`: `(float) $this->contractual_hours`
  - `leave_and_holiday_hours`: `(float) $this->leave_and_holiday_hours`
  - `net_available_hours`: `(float) $this->net_available_hours`
  - `billable_booked_hours`: `(float) $this->billable_booked_hours`
  - `internal_booked_hours`: `(float) $this->internal_booked_hours`
  - `utilization_rate_percent`: `(float) $this->utilization_rate_percent`
  - `department_id`: `$this->department_id`
  - `cost_center_id`: `$this->cost_center_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/resource-planning/capacity/snapshots/recalculate`

- **Route Name**: `resource-planning.capacity.recalculate`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\CapacityController@recalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\RecalculateSnapshotsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `array_filter(['required', 'date_format:Y-m-d', 'after_or_equal:from', $latest === null ? null : 'before_or_equal:' . $latest])`
    - `employee_id`: `['nullable', 'uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($snapshots->sync(isset($data['employee_id']) ? [(string) $data['employee_id']] : null, CarbonImmutable::parse($data['from']), CarbonImmutable::parse($data['to'])), 'Snapshots recalculated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/resource-planning/employee-skill-profiles`

- **Route Name**: `resource-planning.profiles.index`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@profiles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\PlanningWindowRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$employees = $this->input('employee_id');
if (is_string($employees) && $employees !== '') {
    $this->merge(['employee_id' => [$employees]]);
}`
  - **Regole**:
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `granularity`: `['sometimes', Rule::in(['week', 'day'])]`
    - `group_by`: `['sometimes', Rule::in(['resource', 'department', 'cost_center'])]`
    - `department_id`: `['sometimes', 'uuid']`
    - `employee_id`: `['sometimes', 'array']`
    - `employee_id.*`: `['uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `project_id`: `['sometimes', 'uuid']`
    - `booking_type`: `['sometimes', Rule::enum(BookingType::class)]`
    - `skill_id`: `['sometimes', 'uuid']`
    - `category`: `['sometimes', 'string', 'max:60']`
    - `country`: `['sometimes', 'string', 'size:2']`
    - `region`: `['sometimes', 'string', 'max:10']`
    - `municipality`: `['sometimes', 'string', 'max:120']`
    - `year`: `['sometimes', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->catalog->profiles(is_array($employees) && $employees !== [] ? (string) $employees[0] : null, $request->validated('skill_id')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->profiles()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/resource-planning/employee-skill-profiles`

- **Route Name**: `resource-planning.profiles.store`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@storeProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\EmployeeSkillProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `[$creating ? 'required' : 'prohibited', 'uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `skill_id`: `[$creating ? 'required' : 'prohibited', 'uuid', Rule::exists('rp_skills', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `proficiency_level`: `['required', 'integer', 'between:1,5']`
    - `valid_until_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->catalog->upsertProfile($request->validated()), 'Skill profile saved', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->upsertProfile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/resource-planning/employee-skill-profiles/{id}`

- **Route Name**: `resource-planning.profiles.update`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@updateProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\EmployeeSkillProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `[$creating ? 'required' : 'prohibited', 'uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `skill_id`: `[$creating ? 'required' : 'prohibited', 'uuid', Rule::exists('rp_skills', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `proficiency_level`: `['required', 'integer', 'between:1,5']`
    - `valid_until_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->catalog->updateProfile($id, $request->validated()), 'Skill profile updated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->updateProfile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/resource-planning/employee-skill-profiles/{id}`

- **Route Name**: `resource-planning.profiles.destroy`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@destroyProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, Response::HTTP_NO_CONTENT)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->deleteProfile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/resource-planning/holidays`

- **Route Name**: `resource-planning.holidays.index`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@holidays`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\PlanningWindowRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$employees = $this->input('employee_id');
if (is_string($employees) && $employees !== '') {
    $this->merge(['employee_id' => [$employees]]);
}`
  - **Regole**:
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `granularity`: `['sometimes', Rule::in(['week', 'day'])]`
    - `group_by`: `['sometimes', Rule::in(['resource', 'department', 'cost_center'])]`
    - `department_id`: `['sometimes', 'uuid']`
    - `employee_id`: `['sometimes', 'array']`
    - `employee_id.*`: `['uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `project_id`: `['sometimes', 'uuid']`
    - `booking_type`: `['sometimes', Rule::enum(BookingType::class)]`
    - `skill_id`: `['sometimes', 'uuid']`
    - `category`: `['sometimes', 'string', 'max:60']`
    - `country`: `['sometimes', 'string', 'size:2']`
    - `region`: `['sometimes', 'string', 'max:10']`
    - `municipality`: `['sometimes', 'string', 'max:120']`
    - `year`: `['sometimes', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->settings->resolvedHolidays(strtoupper((string) $request->validated('country', 'CH')), $request->validated('region'), $request->validated('municipality'), $this->settings->resolvedYear($request->validated('year') === null ? null : (int) $request->validated('year'))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->resolvedHolidays()`, `$this->settings->resolvedYear()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/resource-planning/local-holidays`

- **Route Name**: `resource-planning.local-holidays.index`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@localHolidays`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ResourcePlanning\Presentation\Http\Resources\LocalHolidayResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `region_code`: `$this->region_code`
  - `municipality`: `$this->municipality`
  - `month`: `$this->month`
  - `day`: `$this->day`
  - `year`: `$this->year`
  - `name`: `$this->name`
  - `day_fraction`: `(float) $this->day_fraction`
  - `is_generic`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->localHolidays()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/resource-planning/local-holidays`

- **Route Name**: `resource-planning.local-holidays.store`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@storeLocalHoliday`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\LocalHolidayRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['required', 'string', 'size:2']`
    - `region_code`: `['nullable', 'string', 'max:10']`
    - `municipality`: `['nullable', 'string', 'max:120']`
    - `month`: `['required', 'integer', 'between:1,12']`
    - `day`: `['required', 'integer', 'between:1,31']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `name`: `['required', 'string', 'max:150']`
    - `day_fraction`: `['nullable', 'numeric', 'between:0.1,1']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ResourcePlanning\Presentation\Http\Resources\LocalHolidayResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `region_code`: `$this->region_code`
  - `municipality`: `$this->municipality`
  - `month`: `$this->month`
  - `day`: `$this->day`
  - `year`: `$this->year`
  - `name`: `$this->name`
  - `day_fraction`: `(float) $this->day_fraction`
  - `is_generic`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->addLocalHoliday()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/resource-planning/local-holidays/{id}`

- **Route Name**: `resource-planning.local-holidays.destroy`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@destroyLocalHoliday`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, Response::HTTP_NO_CONTENT)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->removeLocalHoliday()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/resource-planning/reports/billable-utilization`

- **Route Name**: `resource-planning.reports.utilization`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@utilization`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\PlanningWindowRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$employees = $this->input('employee_id');
if (is_string($employees) && $employees !== '') {
    $this->merge(['employee_id' => [$employees]]);
}`
  - **Regole**:
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `granularity`: `['sometimes', Rule::in(['week', 'day'])]`
    - `group_by`: `['sometimes', Rule::in(['resource', 'department', 'cost_center'])]`
    - `department_id`: `['sometimes', 'uuid']`
    - `employee_id`: `['sometimes', 'array']`
    - `employee_id.*`: `['uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `project_id`: `['sometimes', 'uuid']`
    - `booking_type`: `['sometimes', Rule::enum(BookingType::class)]`
    - `skill_id`: `['sometimes', 'uuid']`
    - `category`: `['sometimes', 'string', 'max:60']`
    - `country`: `['sometimes', 'string', 'size:2']`
    - `region`: `['sometimes', 'string', 'max:10']`
    - `municipality`: `['sometimes', 'string', 'max:120']`
    - `year`: `['sometimes', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetBillableUtilizationReportQuery((string) $this->tenantContext->getTenantId(), $from, $this->date($request->validated('to'), $from->endOfMonth()->startOfDay()), (string) $request->validated('group_by', GetBillableUtilizationReportQuery::ByResource))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/resource-planning/resources`

- **Route Name**: `resource-planning.resources.index`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\CapacityController@resources`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\PlanningWindowRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$employees = $this->input('employee_id');
if (is_string($employees) && $employees !== '') {
    $this->merge(['employee_id' => [$employees]]);
}`
  - **Regole**:
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `granularity`: `['sometimes', Rule::in(['week', 'day'])]`
    - `group_by`: `['sometimes', Rule::in(['resource', 'department', 'cost_center'])]`
    - `department_id`: `['sometimes', 'uuid']`
    - `employee_id`: `['sometimes', 'array']`
    - `employee_id.*`: `['uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `project_id`: `['sometimes', 'uuid']`
    - `booking_type`: `['sometimes', Rule::enum(BookingType::class)]`
    - `skill_id`: `['sometimes', 'uuid']`
    - `category`: `['sometimes', 'string', 'max:60']`
    - `country`: `['sometimes', 'string', 'size:2']`
    - `region`: `['sometimes', 'string', 'max:10']`
    - `municipality`: `['sometimes', 'string', 'max:120']`
    - `year`: `['sometimes', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(array_map(static fn(ResourceProfile $profile): array => $profile->toLookup(), $directory->resources(null, $request->validated('department_id'), CarbonImmutable::today())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/resource-planning/skills`

- **Route Name**: `resource-planning.skills.index`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@skills`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\PlanningWindowRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$employees = $this->input('employee_id');
if (is_string($employees) && $employees !== '') {
    $this->merge(['employee_id' => [$employees]]);
}`
  - **Regole**:
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `granularity`: `['sometimes', Rule::in(['week', 'day'])]`
    - `group_by`: `['sometimes', Rule::in(['resource', 'department', 'cost_center'])]`
    - `department_id`: `['sometimes', 'uuid']`
    - `employee_id`: `['sometimes', 'array']`
    - `employee_id.*`: `['uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `project_id`: `['sometimes', 'uuid']`
    - `booking_type`: `['sometimes', Rule::enum(BookingType::class)]`
    - `skill_id`: `['sometimes', 'uuid']`
    - `category`: `['sometimes', 'string', 'max:60']`
    - `country`: `['sometimes', 'string', 'size:2']`
    - `region`: `['sometimes', 'string', 'max:10']`
    - `municipality`: `['sometimes', 'string', 'max:120']`
    - `year`: `['sometimes', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ResourcePlanning\Presentation\Http\Resources\SkillResource`
  - `id`: `$this->id`
  - `category`: `$this->category`
  - `skill_name`: `$this->skill_name`
  - `requires_certification`: `$this->requires_certification`
  - `certification_code`: `$this->certification_code`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->skills()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/resource-planning/skills`

- **Route Name**: `resource-planning.skills.store`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@storeSkill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\SkillRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `category`: `['required', 'string', 'max:60']`
    - `skill_name`: `['required', 'string', 'max:150', Rule::unique('rp_skills', 'skill_name')->where('tenant_id', $tenantId)->where('category', $this->input('category'))->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `requires_certification`: `['sometimes', 'boolean']`
    - `certification_code`: `['nullable', 'string', 'max:60', 'required_if:requires_certification,true']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ResourcePlanning\Presentation\Http\Resources\SkillResource`
  - `id`: `$this->id`
  - `category`: `$this->category`
  - `skill_name`: `$this->skill_name`
  - `requires_certification`: `$this->requires_certification`
  - `certification_code`: `$this->certification_code`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->createSkill()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/resource-planning/skills/{id}`

- **Route Name**: `resource-planning.skills.update`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@updateSkill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\SkillRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `category`: `['required', 'string', 'max:60']`
    - `skill_name`: `['required', 'string', 'max:150', Rule::unique('rp_skills', 'skill_name')->where('tenant_id', $tenantId)->where('category', $this->input('category'))->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `requires_certification`: `['sometimes', 'boolean']`
    - `certification_code`: `['nullable', 'string', 'max:60', 'required_if:requires_certification,true']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ResourcePlanning\Presentation\Http\Resources\SkillResource`
  - `id`: `$this->id`
  - `category`: `$this->category`
  - `skill_name`: `$this->skill_name`
  - `requires_certification`: `$this->requires_certification`
  - `certification_code`: `$this->certification_code`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->updateSkill()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/resource-planning/skills/{id}`

- **Route Name**: `resource-planning.skills.destroy`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\SkillMatrixController@destroySkill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, Response::HTTP_NO_CONTENT)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->deleteSkill()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/resource-planning/utilization-targets`

- **Route Name**: `resource-planning.targets.index`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@targets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ResourcePlanning\Presentation\Http\Resources\UtilizationTargetResource`
  - `id`: `$this->id`
  - `department_id`: `$this->department_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `target_percent`: `(float) $this->target_percent`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->targets()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/resource-planning/utilization-targets`

- **Route Name**: `resource-planning.targets.set`
- **Action**: `Modules\ResourcePlanning\Presentation\Http\Controllers\PlanningReportController@setTarget`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:resource_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ResourcePlanning\Presentation\Http\Requests\UtilizationTargetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `department_id`: `['nullable', 'uuid', 'prohibits:cost_center_id', Rule::exists('hr_departments', 'id')->where('tenant_id', $tenantId)]`
    - `cost_center_id`: `['nullable', 'uuid', Rule::exists('hr_cost_centers', 'id')->where('tenant_id', $tenantId)]`
    - `target_percent`: `['required', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ResourcePlanning\Presentation\Http\Resources\UtilizationTargetResource`
  - `id`: `$this->id`
  - `department_id`: `$this->department_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `target_percent`: `(float) $this->target_percent`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->setTarget()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

