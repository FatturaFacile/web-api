# Modulo: SHIFT PLANNING

Totale endpoint: **20**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/shift-planning/assignments` | `shift-planning.assignments.store` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@createAssignment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `PATCH` | `/api/v1/shift-planning/assignments/{id}` | `shift-planning.assignments.move` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@moveAssignment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `GET|HEAD` | `/api/v1/shift-planning/my/open-shifts` | `shift-planning.my.open-shifts` | `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@openShifts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self` |
| `POST` | `/api/v1/shift-planning/my/open-shifts/{id}/claim` | `shift-planning.my.claim` | `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@claim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self` |
| `GET|HEAD` | `/api/v1/shift-planning/my/shifts` | `shift-planning.my.shifts` | `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@myShifts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self` |
| `GET|HEAD` | `/api/v1/shift-planning/my/shifts/{id}/eligible-peers` | `shift-planning.my.eligible-peers` | `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@eligiblePeers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self` |
| `GET|HEAD` | `/api/v1/shift-planning/my/swaps` | `shift-planning.my.swaps` | `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@mySwaps` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self` |
| `POST` | `/api/v1/shift-planning/my/swaps` | `shift-planning.my.swaps.store` | `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@requestSwap` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self` |
| `POST` | `/api/v1/shift-planning/my/swaps/{id}/respond` | `shift-planning.my.swaps.respond` | `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@respond` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self` |
| `GET|HEAD` | `/api/v1/shift-planning/my/team-shifts` | `shift-planning.my.team-shifts` | `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@teamShifts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self` |
| `GET|HEAD` | `/api/v1/shift-planning/periods` | `shift-planning.periods.index` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@periods` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `POST` | `/api/v1/shift-planning/periods/generate` | `shift-planning.periods.generate` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `POST` | `/api/v1/shift-planning/periods/{id}/lock` | `shift-planning.periods.lock` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@lock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `GET|HEAD` | `/api/v1/shift-planning/periods/{id}/matrix` | `shift-planning.periods.matrix` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `POST` | `/api/v1/shift-planning/periods/{id}/publish` | `shift-planning.periods.publish` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `GET|HEAD` | `/api/v1/shift-planning/swaps` | `shift-planning.swaps.index` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@swaps` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `POST` | `/api/v1/shift-planning/swaps/{id}/decision` | `shift-planning.swaps.decision` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@decideSwap` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `GET|HEAD` | `/api/v1/shift-planning/templates` | `shift-planning.templates.index` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@templates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `POST` | `/api/v1/shift-planning/templates` | `shift-planning.templates.store` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@storeTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |
| `PUT` | `/api/v1/shift-planning/templates/{id}` | `shift-planning.templates.update` | `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@updateTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/shift-planning/assignments`

- **Route Name**: `shift-planning.assignments.store`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@createAssignment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\AssignShiftRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `roster_schedule_period_id`: `[$this->route('id') === null ? 'required' : 'nullable', 'uuid', Rule::exists('roster_schedule_periods', 'id')->where('tenant_id', $tenantId)]`
    - `shift_date`: `['required', 'date_format:Y-m-d']`
    - `shift_template_id`: `['required', 'uuid', Rule::exists('roster_shift_templates', 'id')->where('tenant_id', $tenantId)]`
    - `employee_id`: `['nullable', 'uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `required_role_or_skill_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PATCH /api/v1/shift-planning/assignments/{id}`

- **Route Name**: `shift-planning.assignments.move`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@moveAssignment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\AssignShiftRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `roster_schedule_period_id`: `[$this->route('id') === null ? 'required' : 'nullable', 'uuid', Rule::exists('roster_schedule_periods', 'id')->where('tenant_id', $tenantId)]`
    - `shift_date`: `['required', 'date_format:Y-m-d']`
    - `shift_template_id`: `['required', 'uuid', Rule::exists('roster_shift_templates', 'id')->where('tenant_id', $tenantId)]`
    - `employee_id`: `['nullable', 'uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `required_role_or_skill_id`: `['nullable', 'uuid']`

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

### `GET|HEAD /api/v1/shift-planning/my/open-shifts`

- **Route Name**: `shift-planning.my.open-shifts`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@openShifts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\ShiftQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `group_by`: `['nullable', Rule::in(['employee', 'role'])]`
    - `period_type`: `['nullable', Rule::enum(PeriodType::class)]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `status`: `['nullable', Rule::enum(SwapStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($this->shiftsQuery($request, true))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/shift-planning/my/open-shifts/{id}/claim`

- **Route Name**: `shift-planning.my.claim`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@claim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\ShiftActionRequest`
  - `authorize()`: `return true;`
- **FormRequest**: `Modules\ShiftPlanning\Application\Handlers\ClaimOpenShiftOrRequestPeerSwapHandler`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\ShiftAssignmentResource`
  - `id`: `$this->id`
  - `roster_schedule_period_id`: `$this->roster_schedule_period_id`
  - `employee_id`: `$this->employee_id`
  - `is_open`: `$this->isOpen()`
  - `shift_date`: `$this->shift_date->format('Y-m-d')`
  - `shift_template_id`: `$this->shift_template_id`
  - `template`: `$this->whenLoaded('template', fn(): array => ['code' => $this->template->code, 'name' => $this->template->name, 'color_hex' => $this->template->color_hex, 'is_on_call' => $this->template->is_on_call])`
  - `start_at`: `$this->start_at->toIso8601String()`
  - `end_at`: `$this->end_at->toIso8601String()`
  - `required_role_or_skill_id`: `$this->required_role_or_skill_id`
  - `estimated_labor_cost`: `$this->estimated_labor_cost`
  - `surcharge_breakdown`: `$this->surcharge_breakdown`
  - `compliance_warnings`: `$this->compliance_warnings ?? []`
  - `has_blocking_issue`: `$this->hasBlockingIssue()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'template'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/shift-planning/my/shifts`

- **Route Name**: `shift-planning.my.shifts`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@myShifts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\ShiftQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `group_by`: `['nullable', Rule::in(['employee', 'role'])]`
    - `period_type`: `['nullable', Rule::enum(PeriodType::class)]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `status`: `['nullable', Rule::enum(SwapStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($this->shiftsQuery($request, false))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/shift-planning/my/shifts/{id}/eligible-peers`

- **Route Name**: `shift-planning.my.eligible-peers`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@eligiblePeers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new ListEligibleSwapPeersQuery($this->tenantId(), $this->employeeId(), $id))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/shift-planning/my/swaps`

- **Route Name**: `shift-planning.my.swaps`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@mySwaps`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\ShiftQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `group_by`: `['nullable', Rule::in(['employee', 'role'])]`
    - `period_type`: `['nullable', Rule::enum(PeriodType::class)]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `status`: `['nullable', Rule::enum(SwapStatus::class)]`
- **FormRequest**: `Modules\ShiftPlanning\Application\Handlers\ListShiftSwapRequestsHandler`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new ListShiftSwapRequestsQuery($this->tenantId(), $request->filled('status') ? SwapStatus::from((string) $request->input('status')) : null, $this->employeeId()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/shift-planning/my/swaps`

- **Route Name**: `shift-planning.my.swaps.store`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@requestSwap`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\RequestShiftSwapRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `shift_assignment_id`: `['required', 'uuid', Rule::exists('roster_shift_assignments', 'id')->where('tenant_id', $tenantId)]`
    - `target_peer_employee_id`: `['nullable', 'uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `target_shift_assignment_id`: `['nullable', 'uuid', Rule::exists('roster_shift_assignments', 'id')->where('tenant_id', $tenantId)]`
- **FormRequest**: `Modules\ShiftPlanning\Application\Handlers\ClaimOpenShiftOrRequestPeerSwapHandler`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\ShiftSwapRequestResource`
  - `id`: `$this->id`
  - `requester_employee_id`: `$this->requester_employee_id`
  - `target_peer_employee_id`: `$this->target_peer_employee_id`
  - `is_broadcast`: `$this->isBroadcast()`
  - `shift_assignment_id`: `$this->shift_assignment_id`
  - `target_shift_assignment_id`: `$this->target_shift_assignment_id`
  - `status`: `$this->status->value`
  - `peer_responded_at`: `$this->peer_responded_at?->toIso8601String()`
  - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `assignment`: `$this->whenLoaded('assignment', fn(): array => ShiftAssignmentResource::make($this->assignment)->resolve($request))`
  - `target_assignment`: `$this->whenLoaded('targetAssignment', fn(): ?array => $this->targetAssignment === null ? null : ShiftAssignmentResource::make($this->targetAssignment)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ShiftPlanning\Presentation\Http\Resources\ShiftAssignmentResource`**:
    - `id`: `$this->id`
    - `roster_schedule_period_id`: `$this->roster_schedule_period_id`
    - `employee_id`: `$this->employee_id`
    - `is_open`: `$this->isOpen()`
    - `shift_date`: `$this->shift_date->format('Y-m-d')`
    - `shift_template_id`: `$this->shift_template_id`
    - `template`: `$this->whenLoaded('template', fn(): array => ['code' => $this->template->code, 'name' => $this->template->name, 'color_hex' => $this->template->color_hex, 'is_on_call' => $this->template->is_on_call])`
    - `start_at`: `$this->start_at->toIso8601String()`
    - `end_at`: `$this->end_at->toIso8601String()`
    - `required_role_or_skill_id`: `$this->required_role_or_skill_id`
    - `estimated_labor_cost`: `$this->estimated_labor_cost`
    - `surcharge_breakdown`: `$this->surcharge_breakdown`
    - `compliance_warnings`: `$this->compliance_warnings ?? []`
    - `has_blocking_issue`: `$this->hasBlockingIssue()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/shift-planning/my/swaps/{id}/respond`

- **Route Name**: `shift-planning.my.swaps.respond`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@respond`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\PeerSwapResponseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `decision`: `['required', Rule::in(['approve', 'reject'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\ShiftSwapRequestResource`
  - `id`: `$this->id`
  - `requester_employee_id`: `$this->requester_employee_id`
  - `target_peer_employee_id`: `$this->target_peer_employee_id`
  - `is_broadcast`: `$this->isBroadcast()`
  - `shift_assignment_id`: `$this->shift_assignment_id`
  - `target_shift_assignment_id`: `$this->target_shift_assignment_id`
  - `status`: `$this->status->value`
  - `peer_responded_at`: `$this->peer_responded_at?->toIso8601String()`
  - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `assignment`: `$this->whenLoaded('assignment', fn(): array => ShiftAssignmentResource::make($this->assignment)->resolve($request))`
  - `target_assignment`: `$this->whenLoaded('targetAssignment', fn(): ?array => $this->targetAssignment === null ? null : ShiftAssignmentResource::make($this->targetAssignment)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ShiftPlanning\Presentation\Http\Resources\ShiftAssignmentResource`**:
    - `id`: `$this->id`
    - `roster_schedule_period_id`: `$this->roster_schedule_period_id`
    - `employee_id`: `$this->employee_id`
    - `is_open`: `$this->isOpen()`
    - `shift_date`: `$this->shift_date->format('Y-m-d')`
    - `shift_template_id`: `$this->shift_template_id`
    - `template`: `$this->whenLoaded('template', fn(): array => ['code' => $this->template->code, 'name' => $this->template->name, 'color_hex' => $this->template->color_hex, 'is_on_call' => $this->template->is_on_call])`
    - `start_at`: `$this->start_at->toIso8601String()`
    - `end_at`: `$this->end_at->toIso8601String()`
    - `required_role_or_skill_id`: `$this->required_role_or_skill_id`
    - `estimated_labor_cost`: `$this->estimated_labor_cost`
    - `surcharge_breakdown`: `$this->surcharge_breakdown`
    - `compliance_warnings`: `$this->compliance_warnings ?? []`
    - `has_blocking_issue`: `$this->hasBlockingIssue()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/shift-planning/my/team-shifts`

- **Route Name**: `shift-planning.my.team-shifts`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\EmployeeShiftController@teamShifts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\ShiftQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `group_by`: `['nullable', Rule::in(['employee', 'role'])]`
    - `period_type`: `['nullable', Rule::enum(PeriodType::class)]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `status`: `['nullable', Rule::enum(SwapStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetTeamShiftsQuery($this->tenantId(), $this->employeeId(), $from, $to)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/shift-planning/periods`

- **Route Name**: `shift-planning.periods.index`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@periods`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `period_type`
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\ShiftQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `group_by`: `['nullable', Rule::in(['employee', 'role'])]`
    - `period_type`: `['nullable', Rule::enum(PeriodType::class)]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `status`: `['nullable', Rule::enum(SwapStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\RosterPeriodResource`
  - `id`: `$this->id`
  - `location_or_department_id`: `$this->location_or_department_id`
  - `production_line_id`: `$this->production_line_id`
  - `period_type`: `$this->period_type->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/shift-planning/periods/generate`

- **Route Name**: `shift-planning.periods.generate`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\GenerateRosterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `location_or_department_id`: `['nullable', 'uuid']`
    - `production_line_id`: `['nullable', 'uuid']`
    - `period_type`: `['required', Rule::enum(PeriodType::class)]`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `jurisdiction`: `['nullable', Rule::enum(Jurisdiction::class)]`
    - `pattern`: `['nullable', 'required_without:source_period_id', Rule::enum(RotationPattern::class)]`
    - `source_period_id`: `['nullable', 'uuid', Rule::exists('roster_schedule_periods', 'id')->where('tenant_id', $tenantId)]`
    - `employee_ids`: `['nullable', 'required_with:pattern', 'array', 'min:1']`
    - `employee_ids.*`: `['uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)]`
    - `shift_template_ids`: `['nullable', 'required_with:pattern', 'array', 'min:1']`
    - `shift_template_ids.*`: `['uuid', Rule::exists('roster_shift_templates', 'id')->where('tenant_id', $tenantId)]`
    - `open_slots`: `['nullable', 'array']`
    - `open_slots.*`: `['integer', 'min:1', 'max:50']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\RosterPeriodResource`
  - `id`: `$this->id`
  - `location_or_department_id`: `$this->location_or_department_id`
  - `production_line_id`: `$this->production_line_id`
  - `period_type`: `$this->period_type->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/shift-planning/periods/{id}/lock`

- **Route Name**: `shift-planning.periods.lock`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@lock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\ShiftActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\RosterPeriodResource`
  - `id`: `$this->id`
  - `location_or_department_id`: `$this->location_or_department_id`
  - `production_line_id`: `$this->production_line_id`
  - `period_type`: `$this->period_type->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/shift-planning/periods/{id}/matrix`

- **Route Name**: `shift-planning.periods.matrix`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `group_by` (default: `GetRosterMatrixQuery::GroupByEmployee`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\ShiftQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `group_by`: `['nullable', Rule::in(['employee', 'role'])]`
    - `period_type`: `['nullable', Rule::enum(PeriodType::class)]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `status`: `['nullable', Rule::enum(SwapStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new GetRosterMatrixQuery($this->tenantId(), $id, (string) $request->input('group_by', GetRosterMatrixQuery::GroupByEmployee)))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/shift-planning/periods/{id}/publish`

- **Route Name**: `shift-planning.periods.publish`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\ShiftActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\RosterPeriodResource`
  - `id`: `$this->id`
  - `location_or_department_id`: `$this->location_or_department_id`
  - `production_line_id`: `$this->production_line_id`
  - `period_type`: `$this->period_type->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `status`: `$this->status->value`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/shift-planning/swaps`

- **Route Name**: `shift-planning.swaps.index`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@swaps`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\ShiftQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `group_by`: `['nullable', Rule::in(['employee', 'role'])]`
    - `period_type`: `['nullable', Rule::enum(PeriodType::class)]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `status`: `['nullable', Rule::enum(SwapStatus::class)]`
- **FormRequest**: `Modules\ShiftPlanning\Application\Handlers\ListShiftSwapRequestsHandler`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new ListShiftSwapRequestsQuery($this->tenantId(), $request->filled('status') ? SwapStatus::from((string) $request->input('status')) : null, null, true)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/shift-planning/swaps/{id}/decision`

- **Route Name**: `shift-planning.swaps.decision`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@decideSwap`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\SwapDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `decision`: `['required', Rule::in(['approve', 'reject'])]`
    - `rejection_reason`: `['nullable', 'string', 'max:1000', 'required_if:decision,reject']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\ShiftSwapRequestResource`
  - `id`: `$this->id`
  - `requester_employee_id`: `$this->requester_employee_id`
  - `target_peer_employee_id`: `$this->target_peer_employee_id`
  - `is_broadcast`: `$this->isBroadcast()`
  - `shift_assignment_id`: `$this->shift_assignment_id`
  - `target_shift_assignment_id`: `$this->target_shift_assignment_id`
  - `status`: `$this->status->value`
  - `peer_responded_at`: `$this->peer_responded_at?->toIso8601String()`
  - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `assignment`: `$this->whenLoaded('assignment', fn(): array => ShiftAssignmentResource::make($this->assignment)->resolve($request))`
  - `target_assignment`: `$this->whenLoaded('targetAssignment', fn(): ?array => $this->targetAssignment === null ? null : ShiftAssignmentResource::make($this->targetAssignment)->resolve($request))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ShiftPlanning\Presentation\Http\Resources\ShiftAssignmentResource`**:
    - `id`: `$this->id`
    - `roster_schedule_period_id`: `$this->roster_schedule_period_id`
    - `employee_id`: `$this->employee_id`
    - `is_open`: `$this->isOpen()`
    - `shift_date`: `$this->shift_date->format('Y-m-d')`
    - `shift_template_id`: `$this->shift_template_id`
    - `template`: `$this->whenLoaded('template', fn(): array => ['code' => $this->template->code, 'name' => $this->template->name, 'color_hex' => $this->template->color_hex, 'is_on_call' => $this->template->is_on_call])`
    - `start_at`: `$this->start_at->toIso8601String()`
    - `end_at`: `$this->end_at->toIso8601String()`
    - `required_role_or_skill_id`: `$this->required_role_or_skill_id`
    - `estimated_labor_cost`: `$this->estimated_labor_cost`
    - `surcharge_breakdown`: `$this->surcharge_breakdown`
    - `compliance_warnings`: `$this->compliance_warnings ?? []`
    - `has_blocking_issue`: `$this->hasBlockingIssue()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/shift-planning/templates`

- **Route Name**: `shift-planning.templates.index`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@templates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\ShiftTemplateResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `start_time`: `substr($this->start_time, 0, 5)`
  - `end_time`: `substr($this->end_time, 0, 5)`
  - `break_minutes`: `$this->break_minutes`
  - `color_hex`: `$this->color_hex`
  - `night_surcharge_applicable`: `$this->night_surcharge_applicable`
  - `is_on_call`: `$this->is_on_call`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/shift-planning/templates`

- **Route Name**: `shift-planning.templates.store`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@storeTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\StoreShiftTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:32', Rule::unique('roster_shift_templates', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore)]`
    - `name`: `['required', 'array']`
    - `name.it`: `['required', 'string', 'max:120']`
    - `name.de`: `['required', 'string', 'max:120']`
    - `name.fr`: `['required', 'string', 'max:120']`
    - `name.en`: `['required', 'string', 'max:120']`
    - `start_time`: `['required', 'date_format:H:i']`
    - `end_time`: `['required', 'date_format:H:i', 'different:start_time']`
    - `break_minutes`: `['nullable', 'integer', 'min:0', 'max:240']`
    - `color_hex`: `['nullable', 'regex:/^#[0-9A-Fa-f]{6}$/']`
    - `night_surcharge_applicable`: `['nullable', 'boolean']`
    - `is_on_call`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\ShiftTemplateResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `start_time`: `substr($this->start_time, 0, 5)`
  - `end_time`: `substr($this->end_time, 0, 5)`
  - `break_minutes`: `$this->break_minutes`
  - `color_hex`: `$this->color_hex`
  - `night_surcharge_applicable`: `$this->night_surcharge_applicable`
  - `is_on_call`: `$this->is_on_call`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/shift-planning/templates/{id}`

- **Route Name**: `shift-planning.templates.update`
- **Action**: `Modules\ShiftPlanning\Presentation\Http\Controllers\RosterController@updateTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:shift_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ShiftPlanning\Presentation\Http\Requests\StoreShiftTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:32', Rule::unique('roster_shift_templates', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore)]`
    - `name`: `['required', 'array']`
    - `name.it`: `['required', 'string', 'max:120']`
    - `name.de`: `['required', 'string', 'max:120']`
    - `name.fr`: `['required', 'string', 'max:120']`
    - `name.en`: `['required', 'string', 'max:120']`
    - `start_time`: `['required', 'date_format:H:i']`
    - `end_time`: `['required', 'date_format:H:i', 'different:start_time']`
    - `break_minutes`: `['nullable', 'integer', 'min:0', 'max:240']`
    - `color_hex`: `['nullable', 'regex:/^#[0-9A-Fa-f]{6}$/']`
    - `night_surcharge_applicable`: `['nullable', 'boolean']`
    - `is_on_call`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ShiftPlanning\Presentation\Http\Resources\ShiftTemplateResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `start_time`: `substr($this->start_time, 0, 5)`
  - `end_time`: `substr($this->end_time, 0, 5)`
  - `break_minutes`: `$this->break_minutes`
  - `color_hex`: `$this->color_hex`
  - `night_surcharge_applicable`: `$this->night_surcharge_applicable`
  - `is_on_call`: `$this->is_on_call`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

