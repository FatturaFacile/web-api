# Modulo: LEAVE MANAGEMENT

Totale endpoint: **33**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/leave-management/approval-chains` | `leave-management.approval-chains.index` | `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@chains` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `POST` | `/api/v1/leave-management/approval-chains` | `leave-management.approval-chains.store` | `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@storeChain` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `PUT` | `/api/v1/leave-management/approval-chains/{id}` | `leave-management.approval-chains.update` | `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@updateChain` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `DELETE` | `/api/v1/leave-management/approval-chains/{id}` | `leave-management.approval-chains.destroy` | `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@destroyChain` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `GET|HEAD` | `/api/v1/leave-management/approval-delegations` | `leave-management.approval-delegations.index` | `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@delegations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `POST` | `/api/v1/leave-management/approval-delegations` | `leave-management.approval-delegations.store` | `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@storeDelegation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `DELETE` | `/api/v1/leave-management/approval-delegations/{id}` | `leave-management.approval-delegations.destroy` | `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@revokeDelegation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `GET|HEAD` | `/api/v1/leave-management/approvals/pending` | `leave-management.approvals.pending` | `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@pending` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `GET|HEAD` | `/api/v1/leave-management/comporto-curtailment` | `leave-management.comporto-curtailment` | `Modules\LeaveManagement\Http\Controllers\LeaveAccrualLedgerController@evaluateComportoOrCurtailment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `GET|HEAD` | `/api/v1/leave-management/department-calendar` | `leave-management.department-calendar` | `Modules\LeaveManagement\Http\Controllers\DepartmentCalendarController@gantt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `GET|HEAD` | `/api/v1/leave-management/holiday-calendars` | `leave-management.holiday-calendars.index` | `Modules\LeaveManagement\Http\Controllers\HolidayCalendarController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `POST` | `/api/v1/leave-management/holiday-calendars` | `leave-management.holiday-calendars.store` | `Modules\LeaveManagement\Http\Controllers\HolidayCalendarController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `PUT` | `/api/v1/leave-management/holiday-calendars/{id}` | `leave-management.holiday-calendars.update` | `Modules\LeaveManagement\Http\Controllers\HolidayCalendarController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `DELETE` | `/api/v1/leave-management/holiday-calendars/{id}` | `leave-management.holiday-calendars.destroy` | `Modules\LeaveManagement\Http\Controllers\HolidayCalendarController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `GET|HEAD` | `/api/v1/leave-management/holidays/catalog` | `leave-management.holidays.catalog` | `Modules\LeaveManagement\Http\Controllers\HolidayCalendarController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `GET|HEAD` | `/api/v1/leave-management/integrations/payroll-summary` | `leave-management.integrations.payroll-summary` | `Modules\LeaveManagement\Http\Controllers\LeaveAccrualLedgerController@payrollSummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `GET|HEAD` | `/api/v1/leave-management/ledgers` | `leave-management.ledgers.index` | `Modules\LeaveManagement\Http\Controllers\LeaveAccrualLedgerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `POST` | `/api/v1/leave-management/ledgers/calculate-monthly` | `leave-management.ledgers.calculate-monthly` | `Modules\LeaveManagement\Http\Controllers\LeaveAccrualLedgerController@calculateMonthly` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `GET|HEAD` | `/api/v1/leave-management/policies` | `leave-management.policies.index` | `Modules\LeaveManagement\Http\Controllers\LeaveEntitlementPolicyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `POST` | `/api/v1/leave-management/policies` | `leave-management.policies.store` | `Modules\LeaveManagement\Http\Controllers\LeaveEntitlementPolicyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `PUT` | `/api/v1/leave-management/policies/{id}` | `leave-management.policies.update` | `Modules\LeaveManagement\Http\Controllers\LeaveEntitlementPolicyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `DELETE` | `/api/v1/leave-management/policies/{id}` | `leave-management.policies.destroy` | `Modules\LeaveManagement\Http\Controllers\LeaveEntitlementPolicyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `GET|HEAD` | `/api/v1/leave-management/requests` | `leave-management.requests.index` | `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `POST` | `/api/v1/leave-management/requests` | `leave-management.requests.store` | `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `POST` | `/api/v1/leave-management/requests/sick-inps` | `leave-management.requests.sick-inps` | `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@registerSickInps` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `GET|HEAD` | `/api/v1/leave-management/requests/{id}` | `leave-management.requests.show` | `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `GET|HEAD` | `/api/v1/leave-management/requests/{id}/approval-steps` | `leave-management.requests.approval-steps` | `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@steps` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `POST` | `/api/v1/leave-management/requests/{id}/approve` | `leave-management.requests.approve` | `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `POST` | `/api/v1/leave-management/requests/{id}/cancel` | `leave-management.requests.cancel` | `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `POST` | `/api/v1/leave-management/requests/{id}/decisions` | `leave-management.requests.decisions` | `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@decide` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `POST` | `/api/v1/leave-management/requests/{id}/reject` | `leave-management.requests.reject` | `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |
| `GET|HEAD` | `/api/v1/leave-management/staffing-thresholds` | `leave-management.staffing-thresholds.index` | `Modules\LeaveManagement\Http\Controllers\DepartmentCalendarController@thresholds` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read` |
| `PUT` | `/api/v1/leave-management/staffing-thresholds/{departmentId}` | `leave-management.staffing-thresholds.upsert` | `Modules\LeaveManagement\Http\Controllers\DepartmentCalendarController@upsertThreshold` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/leave-management/approval-chains`

- **Route Name**: `leave-management.approval-chains.index`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@chains`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveApprovalChainResource`
  - `id`: `$chain->id`
  - `name`: `$chain->name`
  - `leave_type`: `$chain->leave_type`
  - `country`: `$chain->country`
  - `is_active`: `$chain->is_active`
  - `steps`: `$chain->steps->map(static fn($step): array => ['step_order' => $step->step_order, 'label' => $step->label, 'approver_kind' => $step->approver_kind->value, 'approver_role' => $step->approver_role, 'approver_user_id' => $step->approver_user_id])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'steps'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/approval-chains`

- **Route Name**: `leave-management.approval-chains.store`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@storeChain`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\SaveLeaveApprovalChainRequest`
  - `authorize()`: `return Gate::allows('manageConfiguration', LeaveRequest::class);`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `leave_type`: `['required', Rule::enum(LeaveTypeCode::class)]`
    - `country`: `['nullable', Rule::enum(LeaveCountry::class)]`
    - `is_active`: `['sometimes', 'boolean']`
    - `steps`: `['required', 'array', 'min:1', 'max:3']`
    - `steps.*.approver_kind`: `['required', Rule::enum(ApproverKind::class)]`
    - `steps.*.approver_role`: `['required_if:steps.*.approver_kind,role', 'nullable', Rule::in(['owner', 'admin', 'hr', 'payroll', 'department_manager'])]`
    - `steps.*.approver_user_id`: `['required_if:steps.*.approver_kind,user', 'nullable', 'uuid']`
    - `steps.*.label`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveApprovalChainResource`
  - `id`: `$chain->id`
  - `name`: `$chain->name`
  - `leave_type`: `$chain->leave_type`
  - `country`: `$chain->country`
  - `is_active`: `$chain->is_active`
  - `steps`: `$chain->steps->map(static fn($step): array => ['step_order' => $step->step_order, 'label' => $step->label, 'approver_kind' => $step->approver_kind->value, 'approver_role' => $step->approver_role, 'approver_user_id' => $step->approver_user_id])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->manager->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/leave-management/approval-chains/{id}`

- **Route Name**: `leave-management.approval-chains.update`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@updateChain`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\SaveLeaveApprovalChainRequest`
  - `authorize()`: `return Gate::allows('manageConfiguration', LeaveRequest::class);`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `leave_type`: `['required', Rule::enum(LeaveTypeCode::class)]`
    - `country`: `['nullable', Rule::enum(LeaveCountry::class)]`
    - `is_active`: `['sometimes', 'boolean']`
    - `steps`: `['required', 'array', 'min:1', 'max:3']`
    - `steps.*.approver_kind`: `['required', Rule::enum(ApproverKind::class)]`
    - `steps.*.approver_role`: `['required_if:steps.*.approver_kind,role', 'nullable', Rule::in(['owner', 'admin', 'hr', 'payroll', 'department_manager'])]`
    - `steps.*.approver_user_id`: `['required_if:steps.*.approver_kind,user', 'nullable', 'uuid']`
    - `steps.*.label`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveApprovalChainResource`
  - `id`: `$chain->id`
  - `name`: `$chain->name`
  - `leave_type`: `$chain->leave_type`
  - `country`: `$chain->country`
  - `is_active`: `$chain->is_active`
  - `steps`: `$chain->steps->map(static fn($step): array => ['step_order' => $step->step_order, 'label' => $step->label, 'approver_kind' => $step->approver_kind->value, 'approver_role' => $step->approver_role, 'approver_user_id' => $step->approver_user_id])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->manager->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/leave-management/approval-chains/{id}`

- **Route Name**: `leave-management.approval-chains.destroy`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@destroyChain`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/approval-delegations`

- **Route Name**: `leave-management.approval-delegations.index`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@delegations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveApprovalDelegationResource`
  - `id`: `$delegation->id`
  - `delegator_user_id`: `$delegation->delegator_user_id`
  - `delegate_user_id`: `$delegation->delegate_user_id`
  - `valid_from`: `$delegation->valid_from->toDateString()`
  - `valid_to`: `$delegation->valid_to->toDateString()`
  - `reason`: `$delegation->reason`
  - `revoked_at`: `$delegation->revoked_at?->toIso8601String()`
  - `is_active`: `$delegation->isActiveAt(CarbonImmutable::today())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/approval-delegations`

- **Route Name**: `leave-management.approval-delegations.store`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@storeDelegation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\SaveLeaveApprovalDelegationRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `delegator_user_id`: `['sometimes', 'uuid']`
    - `delegate_user_id`: `['required', 'uuid']`
    - `valid_from`: `['required', 'date_format:Y-m-d']`
    - `valid_to`: `['required', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveApprovalDelegationResource`
  - `id`: `$delegation->id`
  - `delegator_user_id`: `$delegation->delegator_user_id`
  - `delegate_user_id`: `$delegation->delegate_user_id`
  - `valid_from`: `$delegation->valid_from->toDateString()`
  - `valid_to`: `$delegation->valid_to->toDateString()`
  - `reason`: `$delegation->reason`
  - `revoked_at`: `$delegation->revoked_at?->toIso8601String()`
  - `is_active`: `$delegation->isActiveAt(CarbonImmutable::today())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->manager->createDelegation()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($delegator !== $me)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/leave-management/approval-delegations/{id}`

- **Route Name**: `leave-management.approval-delegations.destroy`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@revokeDelegation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveApprovalDelegationResource`
  - `id`: `$delegation->id`
  - `delegator_user_id`: `$delegation->delegator_user_id`
  - `delegate_user_id`: `$delegation->delegate_user_id`
  - `valid_from`: `$delegation->valid_from->toDateString()`
  - `valid_to`: `$delegation->valid_to->toDateString()`
  - `reason`: `$delegation->reason`
  - `revoked_at`: `$delegation->revoked_at?->toIso8601String()`
  - `is_active`: `$delegation->isActiveAt(CarbonImmutable::today())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->manager->revokeDelegation()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ((string) $delegation->delegator_user_id !== (string) $this->userId($request))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/approvals/pending`

- **Route Name**: `leave-management.approvals.pending`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@pending`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource`
  - `id`: `$step->id`
  - `leave_request_id`: `$step->leave_request_id`
  - `step_order`: `$step->step_order`
  - `label`: `$step->label`
  - `approver_kind`: `$step->approver_kind->value`
  - `approver_role`: `$step->approver_role`
  - `approver_user_id`: `$step->approver_user_id`
  - `decision`: `$step->decision->value`
  - `decided_by_user_id`: `$step->decided_by_user_id`
  - `on_behalf_of_user_id`: `$step->on_behalf_of_user_id`
  - `comment`: `$step->comment`
  - `decided_at`: `$step->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->chains->pendingFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/comporto-curtailment`

- **Route Name**: `leave-management.comporto-curtailment`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveAccrualLedgerController@evaluateComportoOrCurtailment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id` (default: `''`)
  - `fiscal_year` (default: `(string`)
  - `country`
  - `apply_curtailment` (default: `false`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($evaluation->toArray())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->comportoHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employeeId === '')`
  - Branch: `if (!$canManage)`
  - Branch: `if (!$ownsRecord)`
  - Branch: `if ($apply && !$canManage)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/department-calendar`

- **Route Name**: `leave-management.department-calendar`
- **Action**: `Modules\LeaveManagement\Http\Controllers\DepartmentCalendarController@gantt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from` (default: `CarbonImmutable::now(`)
  - `to` (default: `CarbonImmutable::now(`)
  - `department_id`
  - `country` (default: `'CH'`)
  - `canton_or_province_code`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($payload)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ganttHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/holiday-calendars`

- **Route Name**: `leave-management.holiday-calendars.index`
- **Action**: `Modules\LeaveManagement\Http\Controllers\HolidayCalendarController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country`
  - `year`
  - `canton_or_province_code`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\HolidayCalendarResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `canton_or_province_code`: `$this->canton_or_province_code`
  - `municipality_name`: `$this->municipality_name`
  - `municipality_patron_saint_date`: `$this->municipality_patron_saint_date`
  - `municipality_patron_saint_name`: `$this->municipality_patron_saint_name`
  - `year`: `$this->year`
  - `sunday_holiday_rule`: `$this->sunday_holiday_rule`
  - `holidays`: `$this->holidays ?? []`
  - `working_days`: `$this->working_days ?? ['MON', 'TUE', 'WED', 'THU', 'FRI']`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/holiday-calendars`

- **Route Name**: `leave-management.holiday-calendars.store`
- **Action**: `Modules\LeaveManagement\Http\Controllers\HolidayCalendarController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\SaveHolidayCalendarRequest`
  - `authorize()`: `return Gate::allows('manageConfiguration', HolidayCalendar::class);`
  - **Regole**:
    - `code`: `['required', 'string', 'max:60']`
    - `name`: `['required', 'string', 'max:160']`
    - `country`: `['required', Rule::enum(LeaveCountry::class)]`
    - `canton_or_province_code`: `['nullable', 'string', 'max:20']`
    - `municipality_name`: `['nullable', 'string', 'max:120']`
    - `municipality_patron_saint_date`: `['nullable', 'regex:/^(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01])$/']`
    - `municipality_patron_saint_name`: `['nullable', 'string', 'max:120']`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `sunday_holiday_rule`: `['nullable', Rule::enum(SundayHolidayRule::class)]`
    - `holidays`: `['nullable', 'array']`
    - `working_days`: `['nullable', 'array']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\HolidayCalendarResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `canton_or_province_code`: `$this->canton_or_province_code`
  - `municipality_name`: `$this->municipality_name`
  - `municipality_patron_saint_date`: `$this->municipality_patron_saint_date`
  - `municipality_patron_saint_name`: `$this->municipality_patron_saint_name`
  - `year`: `$this->year`
  - `sunday_holiday_rule`: `$this->sunday_holiday_rule`
  - `holidays`: `$this->holidays ?? []`
  - `working_days`: `$this->working_days ?? ['MON', 'TUE', 'WED', 'THU', 'FRI']`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogService->generateForJurisdiction()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/leave-management/holiday-calendars/{id}`

- **Route Name**: `leave-management.holiday-calendars.update`
- **Action**: `Modules\LeaveManagement\Http\Controllers\HolidayCalendarController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\SaveHolidayCalendarRequest`
  - `authorize()`: `return Gate::allows('manageConfiguration', HolidayCalendar::class);`
  - **Regole**:
    - `code`: `['required', 'string', 'max:60']`
    - `name`: `['required', 'string', 'max:160']`
    - `country`: `['required', Rule::enum(LeaveCountry::class)]`
    - `canton_or_province_code`: `['nullable', 'string', 'max:20']`
    - `municipality_name`: `['nullable', 'string', 'max:120']`
    - `municipality_patron_saint_date`: `['nullable', 'regex:/^(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01])$/']`
    - `municipality_patron_saint_name`: `['nullable', 'string', 'max:120']`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `sunday_holiday_rule`: `['nullable', Rule::enum(SundayHolidayRule::class)]`
    - `holidays`: `['nullable', 'array']`
    - `working_days`: `['nullable', 'array']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\HolidayCalendarResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `canton_or_province_code`: `$this->canton_or_province_code`
  - `municipality_name`: `$this->municipality_name`
  - `municipality_patron_saint_date`: `$this->municipality_patron_saint_date`
  - `municipality_patron_saint_name`: `$this->municipality_patron_saint_name`
  - `year`: `$this->year`
  - `sunday_holiday_rule`: `$this->sunday_holiday_rule`
  - `holidays`: `$this->holidays ?? []`
  - `working_days`: `$this->working_days ?? ['MON', 'TUE', 'WED', 'THU', 'FRI']`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/leave-management/holiday-calendars/{id}`

- **Route Name**: `leave-management.holiday-calendars.destroy`
- **Action**: `Modules\LeaveManagement\Http\Controllers\HolidayCalendarController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('leave_management.messages.calendar_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/holidays/catalog`

- **Route Name**: `leave-management.holidays.catalog`
- **Action**: `Modules\LeaveManagement\Http\Controllers\HolidayCalendarController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country` (default: `'CH'`)
  - `year` (default: `(string`)
  - `canton_or_province_code`
  - `municipality_name`
  - `municipality_patron_saint_date`
  - `municipality_patron_saint_name`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['country' => $country, 'year' => $year, 'cantons' => HolidayCatalogService::SWISS_CANTONS, 'italian_patron_saints' => HolidayCatalogService::ITALIAN_PATRON_SAINTS, 'holidays' => array_map(static fn($entry): array => $entry->toArray(), $entries)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogService->generateForJurisdiction()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/integrations/payroll-summary`

- **Route Name**: `leave-management.integrations.payroll-summary`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveAccrualLedgerController@payrollSummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year` (default: `(string`)
  - `month` (default: `(string`)
  - `country`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($summary)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->payrollFeed->getMonthlyPayrollSummary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/ledgers`

- **Route Name**: `leave-management.ledgers.index`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveAccrualLedgerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`
  - `fiscal_year`
  - `country`
  - `leave_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\EmployeeLeaveAccrualLedgerResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `employee_number`: `$this->whenLoaded('employee', fn() => $this->employee?->employee_number)`
  - `policy_id`: `$this->policy_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `unit_mode`: `$this->unit_mode`
  - `prior_year_carry_over`: `(float) $this->prior_year_carry_over`
  - `accrued_ytd`: `(float) $this->accrued_ytd`
  - `curtailment_reduction_ytd`: `(float) $this->curtailment_reduction_ytd`
  - `taken_ytd`: `(float) $this->taken_ytd`
  - `planned_approved_future`: `(float) $this->planned_approved_future`
  - `pending_approval_amount`: `(float) $this->pending_approval_amount`
  - `projected_year_end_balance`: `(float) $this->projected_year_end_balance`
  - `annual_entitlement_target`: `(float) $this->annual_entitlement_target`
  - `expiration_deadline_date`: `$this->expiration_deadline_date?->format('Y-m-d')`
  - `expiring_carry_over_amount`: `(float) $this->expiring_carry_over_amount`
  - `deadline_alert_level`: `$this->deadline_alert_level`
  - `last_accrued_period`: `$this->last_accrued_period`
  - `accrual_journal`: `$this->accrual_journal ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee:id,full_name,employee_number'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($canManage)`
  - Branch: `else (ramo negativo di `$canManage`)`
  - Branch: `if (is_string($employeeId) && $employeeId !== '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/ledgers/calculate-monthly`

- **Route Name**: `leave-management.ledgers.calculate-monthly`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveAccrualLedgerController@calculateMonthly`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\CalculateMonthlyAccrualsRequest`
  - `authorize()`: `return Gate::allows('manageConfiguration', EmployeeLeaveAccrualLedger::class);`
  - **Regole**:
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `month`: `['required', 'integer', 'min:1', 'max:12']`
    - `employee_id`: `['nullable', 'uuid']`
    - `country`: `['nullable', Rule::enum(LeaveCountry::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\EmployeeLeaveAccrualLedgerResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `employee_number`: `$this->whenLoaded('employee', fn() => $this->employee?->employee_number)`
  - `policy_id`: `$this->policy_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `unit_mode`: `$this->unit_mode`
  - `prior_year_carry_over`: `(float) $this->prior_year_carry_over`
  - `accrued_ytd`: `(float) $this->accrued_ytd`
  - `curtailment_reduction_ytd`: `(float) $this->curtailment_reduction_ytd`
  - `taken_ytd`: `(float) $this->taken_ytd`
  - `planned_approved_future`: `(float) $this->planned_approved_future`
  - `pending_approval_amount`: `(float) $this->pending_approval_amount`
  - `projected_year_end_balance`: `(float) $this->projected_year_end_balance`
  - `annual_entitlement_target`: `(float) $this->annual_entitlement_target`
  - `expiration_deadline_date`: `$this->expiration_deadline_date?->format('Y-m-d')`
  - `expiring_carry_over_amount`: `(float) $this->expiring_carry_over_amount`
  - `deadline_alert_level`: `$this->deadline_alert_level`
  - `last_accrued_period`: `$this->last_accrued_period`
  - `accrual_journal`: `$this->accrual_journal ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->calculateHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/policies`

- **Route Name**: `leave-management.policies.index`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveEntitlementPolicyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country`
  - `leave_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveEntitlementPolicyResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `ccnl_or_contract_ref`: `$this->ccnl_or_contract_ref`
  - `unit_mode`: `$this->unit_mode`
  - `annual_entitlement`: `(float) $this->annual_entitlement`
  - `annual_entitlement_under_20`: `$this->annual_entitlement_under_20 !== null ? (float) $this->annual_entitlement_under_20 : null`
  - `annual_entitlement_over_50`: `$this->annual_entitlement_over_50 !== null ? (float) $this->annual_entitlement_over_50 : null`
  - `hours_per_workday`: `(float) $this->hours_per_workday`
  - `accrual_frequency`: `$this->accrual_frequency`
  - `prorate_by_fte`: `(bool) $this->prorate_by_fte`
  - `prorate_hire_termination`: `(bool) $this->prorate_hire_termination`
  - `min_days_worked_in_month_for_accrual`: `$this->min_days_worked_in_month_for_accrual`
  - `max_carry_over`: `$this->max_carry_over !== null ? (float) $this->max_carry_over : null`
  - `expiration_months`: `$this->expiration_months`
  - `inps_18_month_alert_enabled`: `(bool) $this->inps_18_month_alert_enabled`
  - `requires_approval`: `(bool) $this->requires_approval`
  - `requires_medical_certificate`: `(bool) $this->requires_medical_certificate`
  - `requires_inps_puc`: `(bool) $this->requires_inps_puc`
  - `waiting_period_days`: `$this->waiting_period_days`
  - `employer_indemnity_percent`: `(float) $this->employer_indemnity_percent`
  - `insurer_indemnity_percent`: `(float) $this->insurer_indemnity_percent`
  - `insurer_indemnity_percent_tier2`: `$this->insurer_indemnity_percent_tier2 !== null ? (float) $this->insurer_indemnity_percent_tier2 : null`
  - `comporto_max_days`: `$this->comporto_max_days`
  - `comporto_window_months`: `$this->comporto_window_months`
  - `ch_curtailment_grace_months`: `$this->ch_curtailment_grace_months`
  - `ch_curtailment_enabled`: `(bool) $this->ch_curtailment_enabled`
  - `legge_104_monthly_days_limit`: `$this->legge_104_monthly_days_limit !== null ? (float) $this->legge_104_monthly_days_limit : null`
  - `is_paid`: `(bool) $this->is_paid`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/policies`

- **Route Name**: `leave-management.policies.store`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveEntitlementPolicyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\SaveLeaveEntitlementPolicyRequest`
  - `authorize()`: `return Gate::allows('manageConfiguration', LeaveEntitlementPolicy::class);`
  - **Regole**:
    - `code`: `['required', 'string', 'max:60']`
    - `name`: `['required', 'string', 'max:160']`
    - `country`: `['required', Rule::enum(LeaveCountry::class)]`
    - `leave_type`: `['required', Rule::enum(LeaveTypeCode::class)]`
    - `ccnl_or_contract_ref`: `['nullable', 'string', 'max:120']`
    - `unit_mode`: `['required', Rule::enum(LeaveUnitMode::class)]`
    - `annual_entitlement`: `['required', 'numeric', 'min:0', 'max:3000']`
    - `annual_entitlement_under_20`: `['nullable', 'numeric', 'min:0', 'max:3000']`
    - `annual_entitlement_over_50`: `['nullable', 'numeric', 'min:0', 'max:3000']`
    - `hours_per_workday`: `['nullable', 'numeric', 'min:1', 'max:24']`
    - `accrual_frequency`: `['required', Rule::in(['monthly', 'yearly', 'none'])]`
    - `prorate_by_fte`: `['nullable', 'boolean']`
    - `prorate_hire_termination`: `['nullable', 'boolean']`
    - `min_days_worked_in_month_for_accrual`: `['nullable', 'integer', 'min:0', 'max:31']`
    - `max_carry_over`: `['nullable', 'numeric', 'min:0', 'max:3000']`
    - `expiration_months`: `['nullable', 'integer', 'min:1', 'max:60']`
    - `inps_18_month_alert_enabled`: `['nullable', 'boolean']`
    - `requires_approval`: `['nullable', 'boolean']`
    - `requires_medical_certificate`: `['nullable', 'boolean']`
    - `requires_inps_puc`: `['nullable', 'boolean']`
    - `waiting_period_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `employer_indemnity_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `insurer_indemnity_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `insurer_indemnity_percent_tier2`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `comporto_max_days`: `['nullable', 'integer', 'min:1', 'max:1095']`
    - `comporto_window_months`: `['nullable', 'integer', 'min:1', 'max:60']`
    - `ch_curtailment_grace_months`: `['nullable', 'integer', 'min:0', 'max:12']`
    - `ch_curtailment_enabled`: `['nullable', 'boolean']`
    - `legge_104_monthly_days_limit`: `['nullable', 'numeric', 'min:0', 'max:31']`
    - `is_paid`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveEntitlementPolicyResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `ccnl_or_contract_ref`: `$this->ccnl_or_contract_ref`
  - `unit_mode`: `$this->unit_mode`
  - `annual_entitlement`: `(float) $this->annual_entitlement`
  - `annual_entitlement_under_20`: `$this->annual_entitlement_under_20 !== null ? (float) $this->annual_entitlement_under_20 : null`
  - `annual_entitlement_over_50`: `$this->annual_entitlement_over_50 !== null ? (float) $this->annual_entitlement_over_50 : null`
  - `hours_per_workday`: `(float) $this->hours_per_workday`
  - `accrual_frequency`: `$this->accrual_frequency`
  - `prorate_by_fte`: `(bool) $this->prorate_by_fte`
  - `prorate_hire_termination`: `(bool) $this->prorate_hire_termination`
  - `min_days_worked_in_month_for_accrual`: `$this->min_days_worked_in_month_for_accrual`
  - `max_carry_over`: `$this->max_carry_over !== null ? (float) $this->max_carry_over : null`
  - `expiration_months`: `$this->expiration_months`
  - `inps_18_month_alert_enabled`: `(bool) $this->inps_18_month_alert_enabled`
  - `requires_approval`: `(bool) $this->requires_approval`
  - `requires_medical_certificate`: `(bool) $this->requires_medical_certificate`
  - `requires_inps_puc`: `(bool) $this->requires_inps_puc`
  - `waiting_period_days`: `$this->waiting_period_days`
  - `employer_indemnity_percent`: `(float) $this->employer_indemnity_percent`
  - `insurer_indemnity_percent`: `(float) $this->insurer_indemnity_percent`
  - `insurer_indemnity_percent_tier2`: `$this->insurer_indemnity_percent_tier2 !== null ? (float) $this->insurer_indemnity_percent_tier2 : null`
  - `comporto_max_days`: `$this->comporto_max_days`
  - `comporto_window_months`: `$this->comporto_window_months`
  - `ch_curtailment_grace_months`: `$this->ch_curtailment_grace_months`
  - `ch_curtailment_enabled`: `(bool) $this->ch_curtailment_enabled`
  - `legge_104_monthly_days_limit`: `$this->legge_104_monthly_days_limit !== null ? (float) $this->legge_104_monthly_days_limit : null`
  - `is_paid`: `(bool) $this->is_paid`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/leave-management/policies/{id}`

- **Route Name**: `leave-management.policies.update`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveEntitlementPolicyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\SaveLeaveEntitlementPolicyRequest`
  - `authorize()`: `return Gate::allows('manageConfiguration', LeaveEntitlementPolicy::class);`
  - **Regole**:
    - `code`: `['required', 'string', 'max:60']`
    - `name`: `['required', 'string', 'max:160']`
    - `country`: `['required', Rule::enum(LeaveCountry::class)]`
    - `leave_type`: `['required', Rule::enum(LeaveTypeCode::class)]`
    - `ccnl_or_contract_ref`: `['nullable', 'string', 'max:120']`
    - `unit_mode`: `['required', Rule::enum(LeaveUnitMode::class)]`
    - `annual_entitlement`: `['required', 'numeric', 'min:0', 'max:3000']`
    - `annual_entitlement_under_20`: `['nullable', 'numeric', 'min:0', 'max:3000']`
    - `annual_entitlement_over_50`: `['nullable', 'numeric', 'min:0', 'max:3000']`
    - `hours_per_workday`: `['nullable', 'numeric', 'min:1', 'max:24']`
    - `accrual_frequency`: `['required', Rule::in(['monthly', 'yearly', 'none'])]`
    - `prorate_by_fte`: `['nullable', 'boolean']`
    - `prorate_hire_termination`: `['nullable', 'boolean']`
    - `min_days_worked_in_month_for_accrual`: `['nullable', 'integer', 'min:0', 'max:31']`
    - `max_carry_over`: `['nullable', 'numeric', 'min:0', 'max:3000']`
    - `expiration_months`: `['nullable', 'integer', 'min:1', 'max:60']`
    - `inps_18_month_alert_enabled`: `['nullable', 'boolean']`
    - `requires_approval`: `['nullable', 'boolean']`
    - `requires_medical_certificate`: `['nullable', 'boolean']`
    - `requires_inps_puc`: `['nullable', 'boolean']`
    - `waiting_period_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `employer_indemnity_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `insurer_indemnity_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `insurer_indemnity_percent_tier2`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `comporto_max_days`: `['nullable', 'integer', 'min:1', 'max:1095']`
    - `comporto_window_months`: `['nullable', 'integer', 'min:1', 'max:60']`
    - `ch_curtailment_grace_months`: `['nullable', 'integer', 'min:0', 'max:12']`
    - `ch_curtailment_enabled`: `['nullable', 'boolean']`
    - `legge_104_monthly_days_limit`: `['nullable', 'numeric', 'min:0', 'max:31']`
    - `is_paid`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveEntitlementPolicyResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `ccnl_or_contract_ref`: `$this->ccnl_or_contract_ref`
  - `unit_mode`: `$this->unit_mode`
  - `annual_entitlement`: `(float) $this->annual_entitlement`
  - `annual_entitlement_under_20`: `$this->annual_entitlement_under_20 !== null ? (float) $this->annual_entitlement_under_20 : null`
  - `annual_entitlement_over_50`: `$this->annual_entitlement_over_50 !== null ? (float) $this->annual_entitlement_over_50 : null`
  - `hours_per_workday`: `(float) $this->hours_per_workday`
  - `accrual_frequency`: `$this->accrual_frequency`
  - `prorate_by_fte`: `(bool) $this->prorate_by_fte`
  - `prorate_hire_termination`: `(bool) $this->prorate_hire_termination`
  - `min_days_worked_in_month_for_accrual`: `$this->min_days_worked_in_month_for_accrual`
  - `max_carry_over`: `$this->max_carry_over !== null ? (float) $this->max_carry_over : null`
  - `expiration_months`: `$this->expiration_months`
  - `inps_18_month_alert_enabled`: `(bool) $this->inps_18_month_alert_enabled`
  - `requires_approval`: `(bool) $this->requires_approval`
  - `requires_medical_certificate`: `(bool) $this->requires_medical_certificate`
  - `requires_inps_puc`: `(bool) $this->requires_inps_puc`
  - `waiting_period_days`: `$this->waiting_period_days`
  - `employer_indemnity_percent`: `(float) $this->employer_indemnity_percent`
  - `insurer_indemnity_percent`: `(float) $this->insurer_indemnity_percent`
  - `insurer_indemnity_percent_tier2`: `$this->insurer_indemnity_percent_tier2 !== null ? (float) $this->insurer_indemnity_percent_tier2 : null`
  - `comporto_max_days`: `$this->comporto_max_days`
  - `comporto_window_months`: `$this->comporto_window_months`
  - `ch_curtailment_grace_months`: `$this->ch_curtailment_grace_months`
  - `ch_curtailment_enabled`: `(bool) $this->ch_curtailment_enabled`
  - `legge_104_monthly_days_limit`: `$this->legge_104_monthly_days_limit !== null ? (float) $this->legge_104_monthly_days_limit : null`
  - `is_paid`: `(bool) $this->is_paid`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/leave-management/policies/{id}`

- **Route Name**: `leave-management.policies.destroy`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveEntitlementPolicyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('leave_management.messages.policy_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/requests`

- **Route Name**: `leave-management.requests.index`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country`
  - `leave_type`
  - `status`
  - `employee_id`
  - `department_id`
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `employee_number`: `$this->whenLoaded('employee', fn() => $this->employee?->employee_number)`
  - `department_id`: `$this->department_id`
  - `department_name`: `$this->whenLoaded('department', fn() => $this->department?->name)`
  - `policy_id`: `$this->policy_id`
  - `ledger_id`: `$this->ledger_id`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `half_day_or_hourly_duration`: `$this->half_day_or_hourly_duration`
  - `duration_unit`: `$this->duration_unit`
  - `requested_days`: `(float) $this->requested_days`
  - `requested_hours`: `(float) $this->requested_hours`
  - `status`: `$this->status`
  - `inps_medical_certificate_protocol_number`: `$this->inps_medical_certificate_protocol_number`
  - `suva_claim_number`: `$this->suva_claim_number`
  - `inail_claim_number`: `$this->inail_claim_number`
  - `medical_certificate_doc_id`: `$this->medical_certificate_doc_id`
  - `certificate_issue_date`: `$this->certificate_issue_date?->format('Y-m-d')`
  - `is_accident_occupational`: `$this->is_accident_occupational`
  - `is_fault_absence`: `(bool) $this->is_fault_absence`
  - `is_pregnancy_related`: `(bool) $this->is_pregnancy_related`
  - `ijm_ktg_waiting_days`: `$this->ijm_ktg_waiting_days`
  - `ipg_eo_allowance_code`: `$this->ipg_eo_allowance_code`
  - `legge_104_beneficiary_ref`: `$this->legge_104_beneficiary_ref`
  - `indemnity_breakdown`: `$this->indemnity_breakdown`
  - `staffing_check_result`: `$this->staffing_check_result`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approval_steps`: `LeaveApprovalStepResource::collection($this->whenLoaded('approvalSteps'))`
  - **Nested Resource `Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource`**:
    - `id`: `$step->id`
    - `leave_request_id`: `$step->leave_request_id`
    - `step_order`: `$step->step_order`
    - `label`: `$step->label`
    - `approver_kind`: `$step->approver_kind->value`
    - `approver_role`: `$step->approver_role`
    - `approver_user_id`: `$step->approver_user_id`
    - `decision`: `$step->decision->value`
    - `decided_by_user_id`: `$step->decided_by_user_id`
    - `on_behalf_of_user_id`: `$step->on_behalf_of_user_id`
    - `comment`: `$step->comment`
    - `decided_at`: `$step->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['employee:id,full_name,employee_number', 'department:id,name', 'approvalSteps']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($canManage)`
  - Branch: `else (ramo negativo di `$canManage`)`
  - Branch: `if (is_string($employeeId) && $employeeId !== '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/requests`

- **Route Name**: `leave-management.requests.store`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\SubmitLeaveRequestFormRequest`
  - `authorize()`: `$employeeId = (string) $this->input('employee_id', '');
return $employeeId !== '' && Gate::allows('submitForEmployee', [LeaveRequest::class, $employeeId]);`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `policy_id`: `['nullable', 'uuid']`
    - `country`: `['nullable', Rule::enum(LeaveCountry::class)]`
    - `leave_type`: `['required', Rule::enum(LeaveTypeCode::class)]`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `half_day_or_hourly_duration`: `['nullable', 'string', 'max:40']`
    - `duration_unit`: `['nullable', Rule::enum(LeaveUnitMode::class)]`
    - `requested_days`: `['nullable', 'numeric', 'min:0.05', 'max:366']`
    - `requested_hours`: `['nullable', 'numeric', 'min:0.25', 'max:3000']`
    - `legge_104_beneficiary_ref`: `['nullable', 'string', 'max:80']`
    - `notes`: `['nullable', 'string', 'max:1000']`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `employee_number`: `$this->whenLoaded('employee', fn() => $this->employee?->employee_number)`
  - `department_id`: `$this->department_id`
  - `department_name`: `$this->whenLoaded('department', fn() => $this->department?->name)`
  - `policy_id`: `$this->policy_id`
  - `ledger_id`: `$this->ledger_id`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `half_day_or_hourly_duration`: `$this->half_day_or_hourly_duration`
  - `duration_unit`: `$this->duration_unit`
  - `requested_days`: `(float) $this->requested_days`
  - `requested_hours`: `(float) $this->requested_hours`
  - `status`: `$this->status`
  - `inps_medical_certificate_protocol_number`: `$this->inps_medical_certificate_protocol_number`
  - `suva_claim_number`: `$this->suva_claim_number`
  - `inail_claim_number`: `$this->inail_claim_number`
  - `medical_certificate_doc_id`: `$this->medical_certificate_doc_id`
  - `certificate_issue_date`: `$this->certificate_issue_date?->format('Y-m-d')`
  - `is_accident_occupational`: `$this->is_accident_occupational`
  - `is_fault_absence`: `(bool) $this->is_fault_absence`
  - `is_pregnancy_related`: `(bool) $this->is_pregnancy_related`
  - `ijm_ktg_waiting_days`: `$this->ijm_ktg_waiting_days`
  - `ipg_eo_allowance_code`: `$this->ipg_eo_allowance_code`
  - `legge_104_beneficiary_ref`: `$this->legge_104_beneficiary_ref`
  - `indemnity_breakdown`: `$this->indemnity_breakdown`
  - `staffing_check_result`: `$this->staffing_check_result`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approval_steps`: `LeaveApprovalStepResource::collection($this->whenLoaded('approvalSteps'))`
  - **Nested Resource `Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource`**:
    - `id`: `$step->id`
    - `leave_request_id`: `$step->leave_request_id`
    - `step_order`: `$step->step_order`
    - `label`: `$step->label`
    - `approver_kind`: `$step->approver_kind->value`
    - `approver_role`: `$step->approver_role`
    - `approver_user_id`: `$step->approver_user_id`
    - `decision`: `$step->decision->value`
    - `decided_by_user_id`: `$step->decided_by_user_id`
    - `on_behalf_of_user_id`: `$step->on_behalf_of_user_id`
    - `comment`: `$step->comment`
    - `decided_at`: `$step->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->submitHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/requests/sick-inps`

- **Route Name**: `leave-management.requests.sick-inps`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@registerSickInps`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\RegisterSickLeaveInpsRequest`
  - `authorize()`: `$employeeId = (string) $this->input('employee_id', '');
return $employeeId !== '' && Gate::allows('submitForEmployee', [LeaveRequest::class, $employeeId]);`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `policy_id`: `['nullable', 'uuid']`
    - `country`: `['nullable', Rule::enum(LeaveCountry::class)]`
    - `leave_type`: `['nullable', Rule::enum(LeaveTypeCode::class)]`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `half_day_or_hourly_duration`: `['nullable', 'string', 'max:40']`
    - `requested_days`: `['nullable', 'numeric', 'min:0.05', 'max:366']`
    - `requested_hours`: `['nullable', 'numeric', 'min:0.25', 'max:3000']`
    - `inps_medical_certificate_protocol_number`: `['nullable', 'string', 'regex:/^[A-Za-z0-9]{9}$/']`
    - `suva_claim_number`: `['nullable', 'string', 'max:60']`
    - `inail_claim_number`: `['nullable', 'string', 'max:60']`
    - `medical_certificate_doc_id`: `['nullable', 'uuid']`
    - `certificate_issue_date`: `['nullable', 'date_format:Y-m-d']`
    - `is_accident_occupational`: `['nullable', 'boolean']`
    - `is_fault_absence`: `['nullable', 'boolean']`
    - `is_pregnancy_related`: `['nullable', 'boolean']`
    - `ijm_ktg_waiting_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `ipg_eo_allowance_code`: `['nullable', 'string', 'max:40']`
    - `auto_approve`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `employee_number`: `$this->whenLoaded('employee', fn() => $this->employee?->employee_number)`
  - `department_id`: `$this->department_id`
  - `department_name`: `$this->whenLoaded('department', fn() => $this->department?->name)`
  - `policy_id`: `$this->policy_id`
  - `ledger_id`: `$this->ledger_id`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `half_day_or_hourly_duration`: `$this->half_day_or_hourly_duration`
  - `duration_unit`: `$this->duration_unit`
  - `requested_days`: `(float) $this->requested_days`
  - `requested_hours`: `(float) $this->requested_hours`
  - `status`: `$this->status`
  - `inps_medical_certificate_protocol_number`: `$this->inps_medical_certificate_protocol_number`
  - `suva_claim_number`: `$this->suva_claim_number`
  - `inail_claim_number`: `$this->inail_claim_number`
  - `medical_certificate_doc_id`: `$this->medical_certificate_doc_id`
  - `certificate_issue_date`: `$this->certificate_issue_date?->format('Y-m-d')`
  - `is_accident_occupational`: `$this->is_accident_occupational`
  - `is_fault_absence`: `(bool) $this->is_fault_absence`
  - `is_pregnancy_related`: `(bool) $this->is_pregnancy_related`
  - `ijm_ktg_waiting_days`: `$this->ijm_ktg_waiting_days`
  - `ipg_eo_allowance_code`: `$this->ipg_eo_allowance_code`
  - `legge_104_beneficiary_ref`: `$this->legge_104_beneficiary_ref`
  - `indemnity_breakdown`: `$this->indemnity_breakdown`
  - `staffing_check_result`: `$this->staffing_check_result`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approval_steps`: `LeaveApprovalStepResource::collection($this->whenLoaded('approvalSteps'))`
  - **Nested Resource `Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource`**:
    - `id`: `$step->id`
    - `leave_request_id`: `$step->leave_request_id`
    - `step_order`: `$step->step_order`
    - `label`: `$step->label`
    - `approver_kind`: `$step->approver_kind->value`
    - `approver_role`: `$step->approver_role`
    - `approver_user_id`: `$step->approver_user_id`
    - `decision`: `$step->decision->value`
    - `decided_by_user_id`: `$step->decided_by_user_id`
    - `on_behalf_of_user_id`: `$step->on_behalf_of_user_id`
    - `comment`: `$step->comment`
    - `decided_at`: `$step->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sickInpsHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/requests/{id}`

- **Route Name**: `leave-management.requests.show`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `employee_number`: `$this->whenLoaded('employee', fn() => $this->employee?->employee_number)`
  - `department_id`: `$this->department_id`
  - `department_name`: `$this->whenLoaded('department', fn() => $this->department?->name)`
  - `policy_id`: `$this->policy_id`
  - `ledger_id`: `$this->ledger_id`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `half_day_or_hourly_duration`: `$this->half_day_or_hourly_duration`
  - `duration_unit`: `$this->duration_unit`
  - `requested_days`: `(float) $this->requested_days`
  - `requested_hours`: `(float) $this->requested_hours`
  - `status`: `$this->status`
  - `inps_medical_certificate_protocol_number`: `$this->inps_medical_certificate_protocol_number`
  - `suva_claim_number`: `$this->suva_claim_number`
  - `inail_claim_number`: `$this->inail_claim_number`
  - `medical_certificate_doc_id`: `$this->medical_certificate_doc_id`
  - `certificate_issue_date`: `$this->certificate_issue_date?->format('Y-m-d')`
  - `is_accident_occupational`: `$this->is_accident_occupational`
  - `is_fault_absence`: `(bool) $this->is_fault_absence`
  - `is_pregnancy_related`: `(bool) $this->is_pregnancy_related`
  - `ijm_ktg_waiting_days`: `$this->ijm_ktg_waiting_days`
  - `ipg_eo_allowance_code`: `$this->ipg_eo_allowance_code`
  - `legge_104_beneficiary_ref`: `$this->legge_104_beneficiary_ref`
  - `indemnity_breakdown`: `$this->indemnity_breakdown`
  - `staffing_check_result`: `$this->staffing_check_result`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approval_steps`: `LeaveApprovalStepResource::collection($this->whenLoaded('approvalSteps'))`
  - **Nested Resource `Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource`**:
    - `id`: `$step->id`
    - `leave_request_id`: `$step->leave_request_id`
    - `step_order`: `$step->step_order`
    - `label`: `$step->label`
    - `approver_kind`: `$step->approver_kind->value`
    - `approver_role`: `$step->approver_role`
    - `approver_user_id`: `$step->approver_user_id`
    - `decision`: `$step->decision->value`
    - `decided_by_user_id`: `$step->decided_by_user_id`
    - `on_behalf_of_user_id`: `$step->on_behalf_of_user_id`
    - `comment`: `$step->comment`
    - `decided_at`: `$step->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['employee:id,full_name,employee_number,user_id', 'department:id,name', 'approvalSteps']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!Gate::allows('manageConfiguration', LeaveRequest::class) && $leaveRequest->employee?->user_id !== $request->user()?->id)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/requests/{id}/approval-steps`

- **Route Name**: `leave-management.requests.approval-steps`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@steps`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource`
  - `id`: `$step->id`
  - `leave_request_id`: `$step->leave_request_id`
  - `step_order`: `$step->step_order`
  - `label`: `$step->label`
  - `approver_kind`: `$step->approver_kind->value`
  - `approver_role`: `$step->approver_role`
  - `approver_user_id`: `$step->approver_user_id`
  - `decision`: `$step->decision->value`
  - `decided_by_user_id`: `$step->decided_by_user_id`
  - `on_behalf_of_user_id`: `$step->on_behalf_of_user_id`
  - `comment`: `$step->comment`
  - `decided_at`: `$step->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['employee:id,user_id', 'approvalSteps']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!Gate::allows('manageConfiguration', LeaveRequest::class) && !$isApprover && $leave->employee?->user_id !== $request->user()?->id)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/requests/{id}/approve`

- **Route Name**: `leave-management.requests.approve`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\DecideLeaveRequestFormRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `employee_number`: `$this->whenLoaded('employee', fn() => $this->employee?->employee_number)`
  - `department_id`: `$this->department_id`
  - `department_name`: `$this->whenLoaded('department', fn() => $this->department?->name)`
  - `policy_id`: `$this->policy_id`
  - `ledger_id`: `$this->ledger_id`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `half_day_or_hourly_duration`: `$this->half_day_or_hourly_duration`
  - `duration_unit`: `$this->duration_unit`
  - `requested_days`: `(float) $this->requested_days`
  - `requested_hours`: `(float) $this->requested_hours`
  - `status`: `$this->status`
  - `inps_medical_certificate_protocol_number`: `$this->inps_medical_certificate_protocol_number`
  - `suva_claim_number`: `$this->suva_claim_number`
  - `inail_claim_number`: `$this->inail_claim_number`
  - `medical_certificate_doc_id`: `$this->medical_certificate_doc_id`
  - `certificate_issue_date`: `$this->certificate_issue_date?->format('Y-m-d')`
  - `is_accident_occupational`: `$this->is_accident_occupational`
  - `is_fault_absence`: `(bool) $this->is_fault_absence`
  - `is_pregnancy_related`: `(bool) $this->is_pregnancy_related`
  - `ijm_ktg_waiting_days`: `$this->ijm_ktg_waiting_days`
  - `ipg_eo_allowance_code`: `$this->ipg_eo_allowance_code`
  - `legge_104_beneficiary_ref`: `$this->legge_104_beneficiary_ref`
  - `indemnity_breakdown`: `$this->indemnity_breakdown`
  - `staffing_check_result`: `$this->staffing_check_result`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approval_steps`: `LeaveApprovalStepResource::collection($this->whenLoaded('approvalSteps'))`
  - **Nested Resource `Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource`**:
    - `id`: `$step->id`
    - `leave_request_id`: `$step->leave_request_id`
    - `step_order`: `$step->step_order`
    - `label`: `$step->label`
    - `approver_kind`: `$step->approver_kind->value`
    - `approver_role`: `$step->approver_role`
    - `approver_user_id`: `$step->approver_user_id`
    - `decision`: `$step->decision->value`
    - `decided_by_user_id`: `$step->decided_by_user_id`
    - `on_behalf_of_user_id`: `$step->on_behalf_of_user_id`
    - `comment`: `$step->comment`
    - `decided_at`: `$step->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->decideHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/requests/{id}/cancel`

- **Route Name**: `leave-management.requests.cancel`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\DecideLeaveRequestFormRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `employee_number`: `$this->whenLoaded('employee', fn() => $this->employee?->employee_number)`
  - `department_id`: `$this->department_id`
  - `department_name`: `$this->whenLoaded('department', fn() => $this->department?->name)`
  - `policy_id`: `$this->policy_id`
  - `ledger_id`: `$this->ledger_id`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `half_day_or_hourly_duration`: `$this->half_day_or_hourly_duration`
  - `duration_unit`: `$this->duration_unit`
  - `requested_days`: `(float) $this->requested_days`
  - `requested_hours`: `(float) $this->requested_hours`
  - `status`: `$this->status`
  - `inps_medical_certificate_protocol_number`: `$this->inps_medical_certificate_protocol_number`
  - `suva_claim_number`: `$this->suva_claim_number`
  - `inail_claim_number`: `$this->inail_claim_number`
  - `medical_certificate_doc_id`: `$this->medical_certificate_doc_id`
  - `certificate_issue_date`: `$this->certificate_issue_date?->format('Y-m-d')`
  - `is_accident_occupational`: `$this->is_accident_occupational`
  - `is_fault_absence`: `(bool) $this->is_fault_absence`
  - `is_pregnancy_related`: `(bool) $this->is_pregnancy_related`
  - `ijm_ktg_waiting_days`: `$this->ijm_ktg_waiting_days`
  - `ipg_eo_allowance_code`: `$this->ipg_eo_allowance_code`
  - `legge_104_beneficiary_ref`: `$this->legge_104_beneficiary_ref`
  - `indemnity_breakdown`: `$this->indemnity_breakdown`
  - `staffing_check_result`: `$this->staffing_check_result`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approval_steps`: `LeaveApprovalStepResource::collection($this->whenLoaded('approvalSteps'))`
  - **Nested Resource `Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource`**:
    - `id`: `$step->id`
    - `leave_request_id`: `$step->leave_request_id`
    - `step_order`: `$step->step_order`
    - `label`: `$step->label`
    - `approver_kind`: `$step->approver_kind->value`
    - `approver_role`: `$step->approver_role`
    - `approver_user_id`: `$step->approver_user_id`
    - `decision`: `$step->decision->value`
    - `decided_by_user_id`: `$step->decided_by_user_id`
    - `on_behalf_of_user_id`: `$step->on_behalf_of_user_id`
    - `comment`: `$step->comment`
    - `decided_at`: `$step->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->decideHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/requests/{id}/decisions`

- **Route Name**: `leave-management.requests.decisions`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveApprovalController@decide`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\DecideApprovalStepRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `decision`: `['required', Rule::in(['approve', 'reject'])]`
    - `comment`: `['required_if:decision,reject', 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `employee_number`: `$this->whenLoaded('employee', fn() => $this->employee?->employee_number)`
  - `department_id`: `$this->department_id`
  - `department_name`: `$this->whenLoaded('department', fn() => $this->department?->name)`
  - `policy_id`: `$this->policy_id`
  - `ledger_id`: `$this->ledger_id`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `half_day_or_hourly_duration`: `$this->half_day_or_hourly_duration`
  - `duration_unit`: `$this->duration_unit`
  - `requested_days`: `(float) $this->requested_days`
  - `requested_hours`: `(float) $this->requested_hours`
  - `status`: `$this->status`
  - `inps_medical_certificate_protocol_number`: `$this->inps_medical_certificate_protocol_number`
  - `suva_claim_number`: `$this->suva_claim_number`
  - `inail_claim_number`: `$this->inail_claim_number`
  - `medical_certificate_doc_id`: `$this->medical_certificate_doc_id`
  - `certificate_issue_date`: `$this->certificate_issue_date?->format('Y-m-d')`
  - `is_accident_occupational`: `$this->is_accident_occupational`
  - `is_fault_absence`: `(bool) $this->is_fault_absence`
  - `is_pregnancy_related`: `(bool) $this->is_pregnancy_related`
  - `ijm_ktg_waiting_days`: `$this->ijm_ktg_waiting_days`
  - `ipg_eo_allowance_code`: `$this->ipg_eo_allowance_code`
  - `legge_104_beneficiary_ref`: `$this->legge_104_beneficiary_ref`
  - `indemnity_breakdown`: `$this->indemnity_breakdown`
  - `staffing_check_result`: `$this->staffing_check_result`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approval_steps`: `LeaveApprovalStepResource::collection($this->whenLoaded('approvalSteps'))`
  - **Nested Resource `Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource`**:
    - `id`: `$step->id`
    - `leave_request_id`: `$step->leave_request_id`
    - `step_order`: `$step->step_order`
    - `label`: `$step->label`
    - `approver_kind`: `$step->approver_kind->value`
    - `approver_role`: `$step->approver_role`
    - `approver_user_id`: `$step->approver_user_id`
    - `decision`: `$step->decision->value`
    - `decided_by_user_id`: `$step->decided_by_user_id`
    - `on_behalf_of_user_id`: `$step->on_behalf_of_user_id`
    - `comment`: `$step->comment`
    - `decided_at`: `$step->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'approvalSteps'`
- **Service / Action Calls**: `$this->chains->decide()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leave-management/requests/{id}/reject`

- **Route Name**: `leave-management.requests.reject`
- **Action**: `Modules\LeaveManagement\Http\Controllers\LeaveRequestController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\DecideLeaveRequestFormRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `employee_number`: `$this->whenLoaded('employee', fn() => $this->employee?->employee_number)`
  - `department_id`: `$this->department_id`
  - `department_name`: `$this->whenLoaded('department', fn() => $this->department?->name)`
  - `policy_id`: `$this->policy_id`
  - `ledger_id`: `$this->ledger_id`
  - `country`: `$this->country`
  - `leave_type`: `$this->leave_type`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `half_day_or_hourly_duration`: `$this->half_day_or_hourly_duration`
  - `duration_unit`: `$this->duration_unit`
  - `requested_days`: `(float) $this->requested_days`
  - `requested_hours`: `(float) $this->requested_hours`
  - `status`: `$this->status`
  - `inps_medical_certificate_protocol_number`: `$this->inps_medical_certificate_protocol_number`
  - `suva_claim_number`: `$this->suva_claim_number`
  - `inail_claim_number`: `$this->inail_claim_number`
  - `medical_certificate_doc_id`: `$this->medical_certificate_doc_id`
  - `certificate_issue_date`: `$this->certificate_issue_date?->format('Y-m-d')`
  - `is_accident_occupational`: `$this->is_accident_occupational`
  - `is_fault_absence`: `(bool) $this->is_fault_absence`
  - `is_pregnancy_related`: `(bool) $this->is_pregnancy_related`
  - `ijm_ktg_waiting_days`: `$this->ijm_ktg_waiting_days`
  - `ipg_eo_allowance_code`: `$this->ipg_eo_allowance_code`
  - `legge_104_beneficiary_ref`: `$this->legge_104_beneficiary_ref`
  - `indemnity_breakdown`: `$this->indemnity_breakdown`
  - `staffing_check_result`: `$this->staffing_check_result`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `notes`: `$this->notes`
  - `approval_steps`: `LeaveApprovalStepResource::collection($this->whenLoaded('approvalSteps'))`
  - **Nested Resource `Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource`**:
    - `id`: `$step->id`
    - `leave_request_id`: `$step->leave_request_id`
    - `step_order`: `$step->step_order`
    - `label`: `$step->label`
    - `approver_kind`: `$step->approver_kind->value`
    - `approver_role`: `$step->approver_role`
    - `approver_user_id`: `$step->approver_user_id`
    - `decision`: `$step->decision->value`
    - `decided_by_user_id`: `$step->decided_by_user_id`
    - `on_behalf_of_user_id`: `$step->on_behalf_of_user_id`
    - `comment`: `$step->comment`
    - `decided_at`: `$step->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->decideHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leave-management/staffing-thresholds`

- **Route Name**: `leave-management.staffing-thresholds.index`
- **Action**: `Modules\LeaveManagement\Http\Controllers\DepartmentCalendarController@thresholds`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\DepartmentStaffingThresholdResource`
  - `id`: `$this->id`
  - `department_id`: `$this->department_id`
  - `department_name`: `$this->whenLoaded('department', fn() => $this->department?->name)`
  - `min_present_count`: `$this->min_present_count`
  - `min_present_percent`: `(float) $this->min_present_percent`
  - `enforce_hard_block`: `(bool) $this->enforce_hard_block`
  - `effective_from`: `$this->effective_from?->format('Y-m-d')`
  - `effective_to`: `$this->effective_to?->format('Y-m-d')`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'department:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/leave-management/staffing-thresholds/{departmentId}`

- **Route Name**: `leave-management.staffing-thresholds.upsert`
- **Action**: `Modules\LeaveManagement\Http\Controllers\DepartmentCalendarController@upsertThreshold`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leave_management`

#### Parametri di Route e Query String
- **Route Params**: `departmentId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaveManagement\Http\Requests\UpsertStaffingThresholdRequest`
  - `authorize()`: `return Gate::allows('manageConfiguration', DepartmentStaffingThreshold::class);`
  - **Regole**:
    - `min_present_count`: `['required', 'integer', 'min:0', 'max:10000']`
    - `min_present_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `enforce_hard_block`: `['nullable', 'boolean']`
    - `effective_from`: `['nullable', 'date_format:Y-m-d']`
    - `effective_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:effective_from']`
    - `notes`: `['nullable', 'string', 'max:500']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaveManagement\Http\Resources\DepartmentStaffingThresholdResource`
  - `id`: `$this->id`
  - `department_id`: `$this->department_id`
  - `department_name`: `$this->whenLoaded('department', fn() => $this->department?->name)`
  - `min_present_count`: `$this->min_present_count`
  - `min_present_percent`: `(float) $this->min_present_percent`
  - `enforce_hard_block`: `(bool) $this->enforce_hard_block`
  - `effective_from`: `$this->effective_from?->format('Y-m-d')`
  - `effective_to`: `$this->effective_to?->format('Y-m-d')`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'department:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

