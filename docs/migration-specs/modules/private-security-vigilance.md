# Modulo: PRIVATE SECURITY VIGILANCE

Totale endpoint: **48**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/private-security/alarm-interventions` | `private-security.alarms.index` | `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `POST` | `/api/v1/private-security/alarm-interventions` | `private-security.alarms.store` | `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch` |
| `GET|HEAD` | `/api/v1/private-security/alarm-interventions/{id}` | `private-security.alarms.show` | `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `PUT` | `/api/v1/private-security/alarm-interventions/{id}` | `private-security.alarms.update` | `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch` |
| `POST` | `/api/v1/private-security/alarm-interventions/{id}/arrive` | `private-security.alarms.arrive` | `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@arrive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field` |
| `POST` | `/api/v1/private-security/alarm-interventions/{id}/close` | `private-security.alarms.close` | `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field` |
| `POST` | `/api/v1/private-security/alarm-interventions/{id}/dispatch` | `private-security.alarms.dispatch` | `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch` |
| `POST` | `/api/v1/private-security/alarm-interventions/{id}/sign` | `private-security.alarms.sign` | `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@sign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field` |
| `GET|HEAD` | `/api/v1/private-security/alerts` | `private-security.alerts.index` | `Modules\PrivateSecurityVigilance\Http\Controllers\AlertController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `POST` | `/api/v1/private-security/alerts/{id}/acknowledge` | `private-security.alerts.acknowledge` | `Modules\PrivateSecurityVigilance\Http\Controllers\AlertController@acknowledge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch` |
| `POST` | `/api/v1/private-security/billing/generate` | `private-security.billing.generate` | `Modules\PrivateSecurityVigilance\Http\Controllers\BillingController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_billing` |
| `POST` | `/api/v1/private-security/billing/preview` | `private-security.billing.preview` | `Modules\PrivateSecurityVigilance\Http\Controllers\BillingController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_billing,read` |
| `GET|HEAD` | `/api/v1/private-security/compliance-matrix` | `private-security.compliance-matrix` | `Modules\PrivateSecurityVigilance\Http\Controllers\DashboardController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `GET|HEAD` | `/api/v1/private-security/dashboard` | `private-security.dashboard` | `Modules\PrivateSecurityVigilance\Http\Controllers\DashboardController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `GET|HEAD` | `/api/v1/private-security/guard-shifts` | `private-security.shifts.index` | `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `POST` | `/api/v1/private-security/guard-shifts` | `private-security.shifts.store` | `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts` |
| `GET|HEAD` | `/api/v1/private-security/guard-shifts/{id}` | `private-security.shifts.show` | `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `PUT` | `/api/v1/private-security/guard-shifts/{id}` | `private-security.shifts.update` | `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts` |
| `DELETE` | `/api/v1/private-security/guard-shifts/{id}` | `private-security.shifts.destroy` | `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts` |
| `POST` | `/api/v1/private-security/guard-shifts/{id}/man-down` | `private-security.shifts.man-down` | `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@manDown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field` |
| `POST` | `/api/v1/private-security/guard-shifts/{id}/man-down/acknowledge` | `private-security.shifts.man-down.acknowledge` | `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@acknowledgeManDown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch` |
| `GET|HEAD` | `/api/v1/private-security/guard-shifts/{id}/patrol-progress` | `private-security.shifts.patrol-progress` | `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@patrolProgress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `POST` | `/api/v1/private-security/guard-shifts/{id}/status` | `private-security.shifts.status` | `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field` |
| `GET|HEAD` | `/api/v1/private-security/patrol-scans` | `private-security.scans.index` | `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@scans` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `POST` | `/api/v1/private-security/patrol-scans` | `private-security.scans.store` | `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@recordScans` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field` |
| `GET|HEAD` | `/api/v1/private-security/patrol-tours` | `private-security.tours.index` | `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `POST` | `/api/v1/private-security/patrol-tours` | `private-security.tours.store` | `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts` |
| `POST` | `/api/v1/private-security/patrol-tours/evaluate-missed` | `private-security.tours.evaluate-missed` | `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@evaluateMissed` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch` |
| `GET|HEAD` | `/api/v1/private-security/patrol-tours/{id}` | `private-security.tours.show` | `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `PUT` | `/api/v1/private-security/patrol-tours/{id}` | `private-security.tours.update` | `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts` |
| `DELETE` | `/api/v1/private-security/patrol-tours/{id}` | `private-security.tours.destroy` | `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts` |
| `GET|HEAD` | `/api/v1/private-security/security-guards` | `private-security.guards.index` | `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `POST` | `/api/v1/private-security/security-guards` | `private-security.guards.store` | `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_guards` |
| `GET|HEAD` | `/api/v1/private-security/security-guards/{id}` | `private-security.guards.show` | `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `PUT` | `/api/v1/private-security/security-guards/{id}` | `private-security.guards.update` | `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_guards` |
| `DELETE` | `/api/v1/private-security/security-guards/{id}` | `private-security.guards.destroy` | `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_guards` |
| `GET|HEAD` | `/api/v1/private-security/security-guards/{id}/eligibility` | `private-security.guards.eligibility` | `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@eligibility` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `POST` | `/api/v1/private-security/security-guards/{id}/firearm-licenses` | `private-security.licenses.store` | `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@storeLicense` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_licenses` |
| `PUT` | `/api/v1/private-security/security-guards/{id}/firearm-licenses/{licenseId}` | `private-security.licenses.update` | `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@updateLicense` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_licenses` |
| `DELETE` | `/api/v1/private-security/security-guards/{id}/firearm-licenses/{licenseId}` | `private-security.licenses.destroy` | `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@destroyLicense` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_licenses` |
| `GET|HEAD` | `/api/v1/private-security/sites` | `private-security.sites.index` | `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@sites` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `POST` | `/api/v1/private-security/sites` | `private-security.sites.store` | `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@storeSite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_guards` |
| `PUT` | `/api/v1/private-security/sites/{id}` | `private-security.sites.update` | `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@updateSite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_guards` |
| `GET|HEAD` | `/api/v1/private-security/vigilance-contracts` | `private-security.contracts.index` | `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `POST` | `/api/v1/private-security/vigilance-contracts` | `private-security.contracts.store` | `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_billing` |
| `GET|HEAD` | `/api/v1/private-security/vigilance-contracts/{id}` | `private-security.contracts.show` | `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance` |
| `PUT` | `/api/v1/private-security/vigilance-contracts/{id}` | `private-security.contracts.update` | `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_billing` |
| `DELETE` | `/api/v1/private-security/vigilance-contracts/{id}` | `private-security.contracts.destroy` | `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_billing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/private-security/alarm-interventions`

- **Route Name**: `private-security.alarms.index`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/private-security/alarm-interventions`

- **Route Name**: `private-security.alarms.store`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveAlarmRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->contactInTenant(), 'required_without:site_id']`
    - `site_id`: `['nullable', 'uuid', $this->inTenant('psv_sites')]`
    - `vigilance_contract_id`: `['nullable', 'uuid', $this->inTenant('psv_vigilance_contracts')]`
    - `guard_shift_schedule_id`: `['nullable', 'uuid', $this->inTenant('psv_guard_shift_schedules')]`
    - `assigned_guard_id`: `['nullable', 'uuid', $this->inTenant('psv_security_guards')]`
    - `alarm_zone`: `['nullable', 'string', 'max:80']`
    - `alarm_type`: `[$this->requiredOnCreate(), Rule::enum(AlarmType::class)]`
    - `alarm_received_at`: `[$this->requiredOnCreate(), 'date']`
    - `guard_dispatched_at`: `['nullable', 'date', 'after_or_equal:alarm_received_at']`
    - `outcome`: `['nullable', Rule::enum(AlarmOutcome::class)]`
    - `police_notified`: `['sometimes', 'boolean']`
    - `police_case_number`: `['nullable', 'string', 'max:60']`
    - `findings_summary`: `['nullable', 'string', 'max:8000']`
    - `photo_attachments`: `['nullable', 'array', 'max:20']`
    - `photo_attachments.*.path`: `['required', 'string', 'max:255']`
    - `photo_attachments.*.caption`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\AlarmResource`
  - `id`: `(string) $this->id`
  - `report_number`: `$this->report_number`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `vigilance_contract_id`: `$this->vigilance_contract_id`
  - `guard_shift_schedule_id`: `$this->guard_shift_schedule_id`
  - `assigned_guard_id`: `$this->assigned_guard_id`
  - `dispatched_by_operator_id`: `$this->dispatched_by_operator_id`
  - `alarm_zone`: `$this->alarm_zone`
  - `alarm_type`: `$this->alarm_type->value`
  - `alarm_received_at`: `$this->alarm_received_at->toIso8601String()`
  - `guard_dispatched_at`: `$this->guard_dispatched_at?->toIso8601String()`
  - `guard_arrived_at`: `$this->guard_arrived_at?->toIso8601String()`
  - `intervention_closed_at`: `$this->intervention_closed_at?->toIso8601String()`
  - `dispatch_reaction_seconds`: `$this->dispatch_reaction_seconds === null ? null : (int) $this->dispatch_reaction_seconds`
  - `travel_seconds`: `$this->travel_seconds === null ? null : (int) $this->travel_seconds`
  - `total_response_minutes`: `$this->total_response_minutes === null ? null : (float) $this->total_response_minutes`
  - `sla_target_minutes`: `$this->sla_target_minutes === null ? null : (int) $this->sla_target_minutes`
  - `sla_met`: `$this->sla_met`
  - `outcome`: `$this->outcome?->value`
  - `police_notified`: `$this->police_notified`
  - `police_case_number`: `$this->police_case_number`
  - `findings_summary`: `$this->findings_summary`
  - `photo_attachments`: `$this->photo_attachments`
  - `customer_signer_name`: `$this->customer_signer_name`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `billable_extra_callout`: `$this->billable_extra_callout`
  - `billed_invoice_id`: `$this->billed_invoice_id`
  - `is_signed`: `$this->signed_at !== null`
  - `customer_signature_data`: `$this->when($request->route('id') !== null, $this->customer_signature_data)`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number])`
  - `contract`: `$this->whenLoaded('contract', fn(): ?array => $this->contract === null ? null : ['id' => (string) $this->contract->id, 'contract_code' => $this->contract->contract_code, 'sla_target_minutes' => $this->contract->sla_target_minutes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/alarm-interventions/{id}`

- **Route Name**: `private-security.alarms.show`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\AlarmResource`
  - `id`: `(string) $this->id`
  - `report_number`: `$this->report_number`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `vigilance_contract_id`: `$this->vigilance_contract_id`
  - `guard_shift_schedule_id`: `$this->guard_shift_schedule_id`
  - `assigned_guard_id`: `$this->assigned_guard_id`
  - `dispatched_by_operator_id`: `$this->dispatched_by_operator_id`
  - `alarm_zone`: `$this->alarm_zone`
  - `alarm_type`: `$this->alarm_type->value`
  - `alarm_received_at`: `$this->alarm_received_at->toIso8601String()`
  - `guard_dispatched_at`: `$this->guard_dispatched_at?->toIso8601String()`
  - `guard_arrived_at`: `$this->guard_arrived_at?->toIso8601String()`
  - `intervention_closed_at`: `$this->intervention_closed_at?->toIso8601String()`
  - `dispatch_reaction_seconds`: `$this->dispatch_reaction_seconds === null ? null : (int) $this->dispatch_reaction_seconds`
  - `travel_seconds`: `$this->travel_seconds === null ? null : (int) $this->travel_seconds`
  - `total_response_minutes`: `$this->total_response_minutes === null ? null : (float) $this->total_response_minutes`
  - `sla_target_minutes`: `$this->sla_target_minutes === null ? null : (int) $this->sla_target_minutes`
  - `sla_met`: `$this->sla_met`
  - `outcome`: `$this->outcome?->value`
  - `police_notified`: `$this->police_notified`
  - `police_case_number`: `$this->police_case_number`
  - `findings_summary`: `$this->findings_summary`
  - `photo_attachments`: `$this->photo_attachments`
  - `customer_signer_name`: `$this->customer_signer_name`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `billable_extra_callout`: `$this->billable_extra_callout`
  - `billed_invoice_id`: `$this->billed_invoice_id`
  - `is_signed`: `$this->signed_at !== null`
  - `customer_signature_data`: `$this->when($request->route('id') !== null, $this->customer_signature_data)`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number])`
  - `contract`: `$this->whenLoaded('contract', fn(): ?array => $this->contract === null ? null : ['id' => (string) $this->contract->id, 'contract_code' => $this->contract->contract_code, 'sla_target_minutes' => $this->contract->sla_target_minutes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/private-security/alarm-interventions/{id}`

- **Route Name**: `private-security.alarms.update`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveAlarmRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->contactInTenant(), 'required_without:site_id']`
    - `site_id`: `['nullable', 'uuid', $this->inTenant('psv_sites')]`
    - `vigilance_contract_id`: `['nullable', 'uuid', $this->inTenant('psv_vigilance_contracts')]`
    - `guard_shift_schedule_id`: `['nullable', 'uuid', $this->inTenant('psv_guard_shift_schedules')]`
    - `assigned_guard_id`: `['nullable', 'uuid', $this->inTenant('psv_security_guards')]`
    - `alarm_zone`: `['nullable', 'string', 'max:80']`
    - `alarm_type`: `[$this->requiredOnCreate(), Rule::enum(AlarmType::class)]`
    - `alarm_received_at`: `[$this->requiredOnCreate(), 'date']`
    - `guard_dispatched_at`: `['nullable', 'date', 'after_or_equal:alarm_received_at']`
    - `outcome`: `['nullable', Rule::enum(AlarmOutcome::class)]`
    - `police_notified`: `['sometimes', 'boolean']`
    - `police_case_number`: `['nullable', 'string', 'max:60']`
    - `findings_summary`: `['nullable', 'string', 'max:8000']`
    - `photo_attachments`: `['nullable', 'array', 'max:20']`
    - `photo_attachments.*.path`: `['required', 'string', 'max:255']`
    - `photo_attachments.*.caption`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\AlarmResource`
  - `id`: `(string) $this->id`
  - `report_number`: `$this->report_number`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `vigilance_contract_id`: `$this->vigilance_contract_id`
  - `guard_shift_schedule_id`: `$this->guard_shift_schedule_id`
  - `assigned_guard_id`: `$this->assigned_guard_id`
  - `dispatched_by_operator_id`: `$this->dispatched_by_operator_id`
  - `alarm_zone`: `$this->alarm_zone`
  - `alarm_type`: `$this->alarm_type->value`
  - `alarm_received_at`: `$this->alarm_received_at->toIso8601String()`
  - `guard_dispatched_at`: `$this->guard_dispatched_at?->toIso8601String()`
  - `guard_arrived_at`: `$this->guard_arrived_at?->toIso8601String()`
  - `intervention_closed_at`: `$this->intervention_closed_at?->toIso8601String()`
  - `dispatch_reaction_seconds`: `$this->dispatch_reaction_seconds === null ? null : (int) $this->dispatch_reaction_seconds`
  - `travel_seconds`: `$this->travel_seconds === null ? null : (int) $this->travel_seconds`
  - `total_response_minutes`: `$this->total_response_minutes === null ? null : (float) $this->total_response_minutes`
  - `sla_target_minutes`: `$this->sla_target_minutes === null ? null : (int) $this->sla_target_minutes`
  - `sla_met`: `$this->sla_met`
  - `outcome`: `$this->outcome?->value`
  - `police_notified`: `$this->police_notified`
  - `police_case_number`: `$this->police_case_number`
  - `findings_summary`: `$this->findings_summary`
  - `photo_attachments`: `$this->photo_attachments`
  - `customer_signer_name`: `$this->customer_signer_name`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `billable_extra_callout`: `$this->billable_extra_callout`
  - `billed_invoice_id`: `$this->billed_invoice_id`
  - `is_signed`: `$this->signed_at !== null`
  - `customer_signature_data`: `$this->when($request->route('id') !== null, $this->customer_signature_data)`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number])`
  - `contract`: `$this->whenLoaded('contract', fn(): ?array => $this->contract === null ? null : ['id' => (string) $this->contract->id, 'contract_code' => $this->contract->contract_code, 'sla_target_minutes' => $this->contract->sla_target_minutes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-security/alarm-interventions/{id}/arrive`

- **Route Name**: `private-security.alarms.arrive`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@arrive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\ArriveAlarmRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `guard_arrived_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\AlarmResource`
  - `id`: `(string) $this->id`
  - `report_number`: `$this->report_number`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `vigilance_contract_id`: `$this->vigilance_contract_id`
  - `guard_shift_schedule_id`: `$this->guard_shift_schedule_id`
  - `assigned_guard_id`: `$this->assigned_guard_id`
  - `dispatched_by_operator_id`: `$this->dispatched_by_operator_id`
  - `alarm_zone`: `$this->alarm_zone`
  - `alarm_type`: `$this->alarm_type->value`
  - `alarm_received_at`: `$this->alarm_received_at->toIso8601String()`
  - `guard_dispatched_at`: `$this->guard_dispatched_at?->toIso8601String()`
  - `guard_arrived_at`: `$this->guard_arrived_at?->toIso8601String()`
  - `intervention_closed_at`: `$this->intervention_closed_at?->toIso8601String()`
  - `dispatch_reaction_seconds`: `$this->dispatch_reaction_seconds === null ? null : (int) $this->dispatch_reaction_seconds`
  - `travel_seconds`: `$this->travel_seconds === null ? null : (int) $this->travel_seconds`
  - `total_response_minutes`: `$this->total_response_minutes === null ? null : (float) $this->total_response_minutes`
  - `sla_target_minutes`: `$this->sla_target_minutes === null ? null : (int) $this->sla_target_minutes`
  - `sla_met`: `$this->sla_met`
  - `outcome`: `$this->outcome?->value`
  - `police_notified`: `$this->police_notified`
  - `police_case_number`: `$this->police_case_number`
  - `findings_summary`: `$this->findings_summary`
  - `photo_attachments`: `$this->photo_attachments`
  - `customer_signer_name`: `$this->customer_signer_name`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `billable_extra_callout`: `$this->billable_extra_callout`
  - `billed_invoice_id`: `$this->billed_invoice_id`
  - `is_signed`: `$this->signed_at !== null`
  - `customer_signature_data`: `$this->when($request->route('id') !== null, $this->customer_signature_data)`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number])`
  - `contract`: `$this->whenLoaded('contract', fn(): ?array => $this->contract === null ? null : ['id' => (string) $this->contract->id, 'contract_code' => $this->contract->contract_code, 'sla_target_minutes' => $this->contract->sla_target_minutes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-security/alarm-interventions/{id}/close`

- **Route Name**: `private-security.alarms.close`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\CloseAlarmRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `outcome`: `['required', Rule::enum(AlarmOutcome::class)]`
    - `intervention_closed_at`: `['nullable', 'date']`
    - `police_notified`: `['sometimes', 'boolean']`
    - `police_case_number`: `['nullable', 'string', 'max:60', 'required_if:police_notified,true']`
    - `findings_summary`: `['required', 'string', 'max:8000']`
    - `photo_attachments`: `['nullable', 'array', 'max:20']`
    - `photo_attachments.*.path`: `['required', 'string', 'max:255']`
    - `photo_attachments.*.caption`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\AlarmResource`
  - `id`: `(string) $this->id`
  - `report_number`: `$this->report_number`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `vigilance_contract_id`: `$this->vigilance_contract_id`
  - `guard_shift_schedule_id`: `$this->guard_shift_schedule_id`
  - `assigned_guard_id`: `$this->assigned_guard_id`
  - `dispatched_by_operator_id`: `$this->dispatched_by_operator_id`
  - `alarm_zone`: `$this->alarm_zone`
  - `alarm_type`: `$this->alarm_type->value`
  - `alarm_received_at`: `$this->alarm_received_at->toIso8601String()`
  - `guard_dispatched_at`: `$this->guard_dispatched_at?->toIso8601String()`
  - `guard_arrived_at`: `$this->guard_arrived_at?->toIso8601String()`
  - `intervention_closed_at`: `$this->intervention_closed_at?->toIso8601String()`
  - `dispatch_reaction_seconds`: `$this->dispatch_reaction_seconds === null ? null : (int) $this->dispatch_reaction_seconds`
  - `travel_seconds`: `$this->travel_seconds === null ? null : (int) $this->travel_seconds`
  - `total_response_minutes`: `$this->total_response_minutes === null ? null : (float) $this->total_response_minutes`
  - `sla_target_minutes`: `$this->sla_target_minutes === null ? null : (int) $this->sla_target_minutes`
  - `sla_met`: `$this->sla_met`
  - `outcome`: `$this->outcome?->value`
  - `police_notified`: `$this->police_notified`
  - `police_case_number`: `$this->police_case_number`
  - `findings_summary`: `$this->findings_summary`
  - `photo_attachments`: `$this->photo_attachments`
  - `customer_signer_name`: `$this->customer_signer_name`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `billable_extra_callout`: `$this->billable_extra_callout`
  - `billed_invoice_id`: `$this->billed_invoice_id`
  - `is_signed`: `$this->signed_at !== null`
  - `customer_signature_data`: `$this->when($request->route('id') !== null, $this->customer_signature_data)`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number])`
  - `contract`: `$this->whenLoaded('contract', fn(): ?array => $this->contract === null ? null : ['id' => (string) $this->contract->id, 'contract_code' => $this->contract->contract_code, 'sla_target_minutes' => $this->contract->sla_target_minutes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-security/alarm-interventions/{id}/dispatch`

- **Route Name**: `private-security.alarms.dispatch`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\DispatchAlarmRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assigned_guard_id`: `['required', 'uuid', $this->inTenant('psv_security_guards')]`
    - `guard_dispatched_at`: `['nullable', 'date']`
    - `guard_shift_schedule_id`: `['nullable', 'uuid', $this->inTenant('psv_guard_shift_schedules')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\AlarmResource`
  - `id`: `(string) $this->id`
  - `report_number`: `$this->report_number`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `vigilance_contract_id`: `$this->vigilance_contract_id`
  - `guard_shift_schedule_id`: `$this->guard_shift_schedule_id`
  - `assigned_guard_id`: `$this->assigned_guard_id`
  - `dispatched_by_operator_id`: `$this->dispatched_by_operator_id`
  - `alarm_zone`: `$this->alarm_zone`
  - `alarm_type`: `$this->alarm_type->value`
  - `alarm_received_at`: `$this->alarm_received_at->toIso8601String()`
  - `guard_dispatched_at`: `$this->guard_dispatched_at?->toIso8601String()`
  - `guard_arrived_at`: `$this->guard_arrived_at?->toIso8601String()`
  - `intervention_closed_at`: `$this->intervention_closed_at?->toIso8601String()`
  - `dispatch_reaction_seconds`: `$this->dispatch_reaction_seconds === null ? null : (int) $this->dispatch_reaction_seconds`
  - `travel_seconds`: `$this->travel_seconds === null ? null : (int) $this->travel_seconds`
  - `total_response_minutes`: `$this->total_response_minutes === null ? null : (float) $this->total_response_minutes`
  - `sla_target_minutes`: `$this->sla_target_minutes === null ? null : (int) $this->sla_target_minutes`
  - `sla_met`: `$this->sla_met`
  - `outcome`: `$this->outcome?->value`
  - `police_notified`: `$this->police_notified`
  - `police_case_number`: `$this->police_case_number`
  - `findings_summary`: `$this->findings_summary`
  - `photo_attachments`: `$this->photo_attachments`
  - `customer_signer_name`: `$this->customer_signer_name`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `billable_extra_callout`: `$this->billable_extra_callout`
  - `billed_invoice_id`: `$this->billed_invoice_id`
  - `is_signed`: `$this->signed_at !== null`
  - `customer_signature_data`: `$this->when($request->route('id') !== null, $this->customer_signature_data)`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number])`
  - `contract`: `$this->whenLoaded('contract', fn(): ?array => $this->contract === null ? null : ['id' => (string) $this->contract->id, 'contract_code' => $this->contract->contract_code, 'sla_target_minutes' => $this->contract->sla_target_minutes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-security/alarm-interventions/{id}/sign`

- **Route Name**: `private-security.alarms.sign`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\AlarmController@sign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SignAlarmRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_signature_data`: `['required', 'string', 'max:1000000']`
    - `customer_signer_name`: `['required', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\AlarmResource`
  - `id`: `(string) $this->id`
  - `report_number`: `$this->report_number`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `vigilance_contract_id`: `$this->vigilance_contract_id`
  - `guard_shift_schedule_id`: `$this->guard_shift_schedule_id`
  - `assigned_guard_id`: `$this->assigned_guard_id`
  - `dispatched_by_operator_id`: `$this->dispatched_by_operator_id`
  - `alarm_zone`: `$this->alarm_zone`
  - `alarm_type`: `$this->alarm_type->value`
  - `alarm_received_at`: `$this->alarm_received_at->toIso8601String()`
  - `guard_dispatched_at`: `$this->guard_dispatched_at?->toIso8601String()`
  - `guard_arrived_at`: `$this->guard_arrived_at?->toIso8601String()`
  - `intervention_closed_at`: `$this->intervention_closed_at?->toIso8601String()`
  - `dispatch_reaction_seconds`: `$this->dispatch_reaction_seconds === null ? null : (int) $this->dispatch_reaction_seconds`
  - `travel_seconds`: `$this->travel_seconds === null ? null : (int) $this->travel_seconds`
  - `total_response_minutes`: `$this->total_response_minutes === null ? null : (float) $this->total_response_minutes`
  - `sla_target_minutes`: `$this->sla_target_minutes === null ? null : (int) $this->sla_target_minutes`
  - `sla_met`: `$this->sla_met`
  - `outcome`: `$this->outcome?->value`
  - `police_notified`: `$this->police_notified`
  - `police_case_number`: `$this->police_case_number`
  - `findings_summary`: `$this->findings_summary`
  - `photo_attachments`: `$this->photo_attachments`
  - `customer_signer_name`: `$this->customer_signer_name`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `billable_extra_callout`: `$this->billable_extra_callout`
  - `billed_invoice_id`: `$this->billed_invoice_id`
  - `is_signed`: `$this->signed_at !== null`
  - `customer_signature_data`: `$this->when($request->route('id') !== null, $this->customer_signature_data)`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number])`
  - `contract`: `$this->whenLoaded('contract', fn(): ?array => $this->contract === null ? null : ['id' => (string) $this->contract->id, 'contract_code' => $this->contract->contract_code, 'sla_target_minutes' => $this->contract->sla_target_minutes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/alerts`

- **Route Name**: `private-security.alerts.index`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\AlertController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/private-security/alerts/{id}/acknowledge`

- **Route Name**: `private-security.alerts.acknowledge`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\AlertController@acknowledge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\AcknowledgeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolution_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\AlertResource`
  - `id`: `(string) $this->id`
  - `alert_type`: `$this->alert_type->value`
  - `severity`: `$this->severity->value`
  - `title_key`: `$this->title_key`
  - `message`: `$this->message`
  - `context`: `$this->context`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `acknowledged_by`: `$this->acknowledged_by`
  - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`
  - `resolution_notes`: `$this->resolution_notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-security/billing/generate`

- **Route Name**: `private-security.billing.generate`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\BillingController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_billing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\BillingPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`
    - `customer_id`: `['nullable', 'uuid', $this->contactInTenant()]`
    - `contract_id`: `['nullable', 'uuid', $this->inTenant('psv_vigilance_contracts')]`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($billing->generate((int) $data['year'], (int) $data['month'], $data['customer_id'] ?? null, $data['contract_id'] ?? null, $this->userId()), $this->message('invoices_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/private-security/billing/preview`

- **Route Name**: `private-security.billing.preview`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\BillingController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_billing,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\BillingPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`
    - `customer_id`: `['nullable', 'uuid', $this->contactInTenant()]`
    - `contract_id`: `['nullable', 'uuid', $this->inTenant('psv_vigilance_contracts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($billing->preview((int) $data['year'], (int) $data['month'], $data['customer_id'] ?? null, $data['contract_id'] ?? null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/compliance-matrix`

- **Route Name**: `private-security.compliance-matrix`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\DashboardController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($compliance->matrix(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/dashboard`

- **Route Name**: `private-security.dashboard`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\DashboardController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dashboard(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/guard-shifts`

- **Route Name**: `private-security.shifts.index`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/private-security/guard-shifts`

- **Route Name**: `private-security.shifts.store`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveShiftRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `security_guard_id`: `[$this->requiredOnCreate(), 'uuid', $this->inTenant('psv_security_guards')]`
    - `site_id`: `['nullable', 'uuid', $this->inTenant('psv_sites')]`
    - `patrol_tour_id`: `['nullable', 'uuid', $this->inTenant('psv_patrol_tours')]`
    - `vehicle_code`: `['nullable', 'string', 'max:40']`
    - `service_type`: `[$this->requiredOnCreate(), Rule::enum(ServiceType::class)]`
    - `scheduled_start_at`: `[$this->requiredOnCreate(), 'date']`
    - `scheduled_end_at`: `[$this->requiredOnCreate(), 'date', 'after:scheduled_start_at']`
    - `requires_armed_guard`: `['sometimes', 'boolean']`
    - `handover_notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ShiftResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `security_guard_id`: `$this->security_guard_id`
  - `vehicle_code`: `$this->vehicle_code`
  - `patrol_tour_id`: `$this->patrol_tour_id`
  - `service_type`: `$this->service_type->value`
  - `scheduled_start_at`: `$this->scheduled_start_at->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `requires_armed_guard`: `$this->requires_armed_guard`
  - `shift_status`: `$this->shift_status->value`
  - `man_down_alert_active`: `$this->man_down_alert_active`
  - `man_down_triggered_at`: `$this->man_down_triggered_at?->toIso8601String()`
  - `man_down_acknowledged_by`: `$this->man_down_acknowledged_by`
  - `man_down_acknowledged_at`: `$this->man_down_acknowledged_at?->toIso8601String()`
  - `handover_notes`: `$this->handover_notes`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): array => ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number, 'qualification' => $this->securityGuard->qualification->value])`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `tour`: `$this->whenLoaded('tour', fn(): ?array => $this->tour === null ? null : ['id' => (string) $this->tour->id, 'tour_code' => $this->tour->tour_code, 'name' => $this->tour->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['securityGuard', 'site', 'tour']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/guard-shifts/{id}`

- **Route Name**: `private-security.shifts.show`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ShiftResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `security_guard_id`: `$this->security_guard_id`
  - `vehicle_code`: `$this->vehicle_code`
  - `patrol_tour_id`: `$this->patrol_tour_id`
  - `service_type`: `$this->service_type->value`
  - `scheduled_start_at`: `$this->scheduled_start_at->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `requires_armed_guard`: `$this->requires_armed_guard`
  - `shift_status`: `$this->shift_status->value`
  - `man_down_alert_active`: `$this->man_down_alert_active`
  - `man_down_triggered_at`: `$this->man_down_triggered_at?->toIso8601String()`
  - `man_down_acknowledged_by`: `$this->man_down_acknowledged_by`
  - `man_down_acknowledged_at`: `$this->man_down_acknowledged_at?->toIso8601String()`
  - `handover_notes`: `$this->handover_notes`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): array => ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number, 'qualification' => $this->securityGuard->qualification->value])`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `tour`: `$this->whenLoaded('tour', fn(): ?array => $this->tour === null ? null : ['id' => (string) $this->tour->id, 'tour_code' => $this->tour->tour_code, 'name' => $this->tour->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/private-security/guard-shifts/{id}`

- **Route Name**: `private-security.shifts.update`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveShiftRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `security_guard_id`: `[$this->requiredOnCreate(), 'uuid', $this->inTenant('psv_security_guards')]`
    - `site_id`: `['nullable', 'uuid', $this->inTenant('psv_sites')]`
    - `patrol_tour_id`: `['nullable', 'uuid', $this->inTenant('psv_patrol_tours')]`
    - `vehicle_code`: `['nullable', 'string', 'max:40']`
    - `service_type`: `[$this->requiredOnCreate(), Rule::enum(ServiceType::class)]`
    - `scheduled_start_at`: `[$this->requiredOnCreate(), 'date']`
    - `scheduled_end_at`: `[$this->requiredOnCreate(), 'date', 'after:scheduled_start_at']`
    - `requires_armed_guard`: `['sometimes', 'boolean']`
    - `handover_notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ShiftResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `security_guard_id`: `$this->security_guard_id`
  - `vehicle_code`: `$this->vehicle_code`
  - `patrol_tour_id`: `$this->patrol_tour_id`
  - `service_type`: `$this->service_type->value`
  - `scheduled_start_at`: `$this->scheduled_start_at->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `requires_armed_guard`: `$this->requires_armed_guard`
  - `shift_status`: `$this->shift_status->value`
  - `man_down_alert_active`: `$this->man_down_alert_active`
  - `man_down_triggered_at`: `$this->man_down_triggered_at?->toIso8601String()`
  - `man_down_acknowledged_by`: `$this->man_down_acknowledged_by`
  - `man_down_acknowledged_at`: `$this->man_down_acknowledged_at?->toIso8601String()`
  - `handover_notes`: `$this->handover_notes`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): array => ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number, 'qualification' => $this->securityGuard->qualification->value])`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `tour`: `$this->whenLoaded('tour', fn(): ?array => $this->tour === null ? null : ['id' => (string) $this->tour->id, 'tour_code' => $this->tour->tour_code, 'name' => $this->tour->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/private-security/guard-shifts/{id}`

- **Route Name**: `private-security.shifts.destroy`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('shift_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-security/guard-shifts/{id}/man-down`

- **Route Name**: `private-security.shifts.man-down`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@manDown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ShiftResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `security_guard_id`: `$this->security_guard_id`
  - `vehicle_code`: `$this->vehicle_code`
  - `patrol_tour_id`: `$this->patrol_tour_id`
  - `service_type`: `$this->service_type->value`
  - `scheduled_start_at`: `$this->scheduled_start_at->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `requires_armed_guard`: `$this->requires_armed_guard`
  - `shift_status`: `$this->shift_status->value`
  - `man_down_alert_active`: `$this->man_down_alert_active`
  - `man_down_triggered_at`: `$this->man_down_triggered_at?->toIso8601String()`
  - `man_down_acknowledged_by`: `$this->man_down_acknowledged_by`
  - `man_down_acknowledged_at`: `$this->man_down_acknowledged_at?->toIso8601String()`
  - `handover_notes`: `$this->handover_notes`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): array => ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number, 'qualification' => $this->securityGuard->qualification->value])`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `tour`: `$this->whenLoaded('tour', fn(): ?array => $this->tour === null ? null : ['id' => (string) $this->tour->id, 'tour_code' => $this->tour->tour_code, 'name' => $this->tour->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-security/guard-shifts/{id}/man-down/acknowledge`

- **Route Name**: `private-security.shifts.man-down.acknowledge`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@acknowledgeManDown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\AcknowledgeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolution_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ShiftResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `security_guard_id`: `$this->security_guard_id`
  - `vehicle_code`: `$this->vehicle_code`
  - `patrol_tour_id`: `$this->patrol_tour_id`
  - `service_type`: `$this->service_type->value`
  - `scheduled_start_at`: `$this->scheduled_start_at->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `requires_armed_guard`: `$this->requires_armed_guard`
  - `shift_status`: `$this->shift_status->value`
  - `man_down_alert_active`: `$this->man_down_alert_active`
  - `man_down_triggered_at`: `$this->man_down_triggered_at?->toIso8601String()`
  - `man_down_acknowledged_by`: `$this->man_down_acknowledged_by`
  - `man_down_acknowledged_at`: `$this->man_down_acknowledged_at?->toIso8601String()`
  - `handover_notes`: `$this->handover_notes`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): array => ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number, 'qualification' => $this->securityGuard->qualification->value])`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `tour`: `$this->whenLoaded('tour', fn(): ?array => $this->tour === null ? null : ['id' => (string) $this->tour->id, 'tour_code' => $this->tour->tour_code, 'name' => $this->tour->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/guard-shifts/{id}/patrol-progress`

- **Route Name**: `private-security.shifts.patrol-progress`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@patrolProgress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($patrols->progress($shift), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-security/guard-shifts/{id}/status`

- **Route Name**: `private-security.shifts.status`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ShiftController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\ShiftStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::enum(ShiftStatus::class)]`
    - `handover_notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ShiftResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `security_guard_id`: `$this->security_guard_id`
  - `vehicle_code`: `$this->vehicle_code`
  - `patrol_tour_id`: `$this->patrol_tour_id`
  - `service_type`: `$this->service_type->value`
  - `scheduled_start_at`: `$this->scheduled_start_at->toIso8601String()`
  - `scheduled_end_at`: `$this->scheduled_end_at->toIso8601String()`
  - `actual_start_at`: `$this->actual_start_at?->toIso8601String()`
  - `actual_end_at`: `$this->actual_end_at?->toIso8601String()`
  - `requires_armed_guard`: `$this->requires_armed_guard`
  - `shift_status`: `$this->shift_status->value`
  - `man_down_alert_active`: `$this->man_down_alert_active`
  - `man_down_triggered_at`: `$this->man_down_triggered_at?->toIso8601String()`
  - `man_down_acknowledged_by`: `$this->man_down_acknowledged_by`
  - `man_down_acknowledged_at`: `$this->man_down_acknowledged_at?->toIso8601String()`
  - `handover_notes`: `$this->handover_notes`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): array => ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name, 'badge_number' => $this->securityGuard->badge_number, 'qualification' => $this->securityGuard->qualification->value])`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name, 'site_code' => $this->site->site_code])`
  - `tour`: `$this->whenLoaded('tour', fn(): ?array => $this->tour === null ? null : ['id' => (string) $this->tour->id, 'tour_code' => $this->tour->tour_code, 'name' => $this->tour->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/patrol-scans`

- **Route Name**: `private-security.scans.index`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@scans`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/private-security/patrol-scans`

- **Route Name**: `private-security.scans.store`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@recordScans`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_field`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\RecordScansRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (!$this->has('scans') && $this->has('guard_shift_schedule_id')) {
    $this->merge(['scans' => [$this->only(['guard_shift_schedule_id', 'scanned_nfc_uid', 'qr_code', 'scanned_at', 'latitude', 'longitude', 'client_reference', 'anomaly_notes', 'photo_evidence_path'])]]);
}`
  - **Regole**:
    - `scans`: `['required', 'array', 'min:1', 'max:500']`
    - `scans.*.guard_shift_schedule_id`: `['required', 'uuid', $this->inTenant('psv_guard_shift_schedules')]`
    - `scans.*.scanned_nfc_uid`: `['required_without:scans.*.qr_code', 'nullable', 'string', 'max:60']`
    - `scans.*.qr_code`: `['nullable', 'string', 'max:60']`
    - `scans.*.scanned_at`: `['required', 'date']`
    - `scans.*.latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `scans.*.longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `scans.*.client_reference`: `['nullable', 'string', 'max:80']`
    - `scans.*.anomaly_notes`: `['nullable', 'string', 'max:2000']`
    - `scans.*.photo_evidence_path`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ScanResource`
  - `id`: `(string) $this->id`
  - `patrol_tour_id`: `$this->patrol_tour_id`
  - `guard_shift_schedule_id`: `$this->guard_shift_schedule_id`
  - `patrol_tour_checkpoint_id`: `$this->patrol_tour_checkpoint_id`
  - `security_guard_id`: `$this->security_guard_id`
  - `client_reference`: `$this->client_reference`
  - `scanned_nfc_uid`: `$this->scanned_nfc_uid`
  - `scanned_at`: `$this->scanned_at?->toIso8601String()`
  - `synced_at`: `$this->synced_at?->toIso8601String()`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `gps_distance_meters`: `$this->gps_distance_meters === null ? null : (float) $this->gps_distance_meters`
  - `sequence_valid`: `$this->sequence_valid`
  - `within_time_window`: `$this->within_time_window`
  - `scan_status`: `$this->scan_status->value`
  - `anomaly_notes`: `$this->anomaly_notes`
  - `photo_evidence_path`: `$this->photo_evidence_path`
  - `checkpoint`: `$this->whenLoaded('checkpoint', fn(): ?array => $this->checkpoint === null ? null : ['id' => (string) $this->checkpoint->id, 'checkpoint_name' => $this->checkpoint->checkpoint_name, 'sequence_order' => $this->checkpoint->sequence_order])`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/patrol-tours`

- **Route Name**: `private-security.tours.index`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/private-security/patrol-tours`

- **Route Name**: `private-security.tours.store`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SavePatrolTourRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `site_id`: `['nullable', 'uuid', $this->inTenant('psv_sites')]`
    - `tour_code`: `[$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_patrol_tours', 'tour_code')]`
    - `name`: `[$this->requiredOnCreate(), 'string', 'max:160']`
    - `route_description`: `['nullable', 'string', 'max:4000']`
    - `scheduled_start_time`: `[$this->requiredOnCreate(), 'date_format:H:i']`
    - `expected_duration_minutes`: `['sometimes', 'integer', 'between:1,1440']`
    - `recurrence`: `['sometimes', Rule::enum(PatrolRecurrence::class)]`
    - `tolerance_minutes`: `['sometimes', 'integer', 'between:0,240']`
    - `is_active`: `['sometimes', 'boolean']`
    - `checkpoints`: `['sometimes', 'array', 'max:200']`
    - `checkpoints.*.id`: `['nullable', 'uuid']`
    - `checkpoints.*.sequence_order`: `['required', 'integer', 'min:1', 'distinct']`
    - `checkpoints.*.checkpoint_name`: `['required', 'string', 'max:160']`
    - `checkpoints.*.nfc_tag_uid`: `['required', 'string', 'max:60', 'distinct:ignore_case']`
    - `checkpoints.*.qr_fallback_code`: `['nullable', 'string', 'max:60']`
    - `checkpoints.*.latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `checkpoints.*.longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `checkpoints.*.geofence_radius_meters`: `['sometimes', 'integer', 'between:1,5000']`
    - `checkpoints.*.expected_offset_minutes`: `['sometimes', 'integer', 'between:0,1440']`
    - `checkpoints.*.mandatory_photo`: `['sometimes', 'boolean']`
    - `checkpoints.*.instructions`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\TourResource`
  - `id`: `(string) $this->id`
  - `site_id`: `$this->site_id`
  - `tour_code`: `$this->tour_code`
  - `name`: `$this->name`
  - `route_description`: `$this->route_description`
  - `scheduled_start_time`: `$this->scheduled_start_time`
  - `expected_duration_minutes`: `(int) $this->expected_duration_minutes`
  - `recurrence`: `$this->recurrence->value`
  - `tolerance_minutes`: `(int) $this->tolerance_minutes`
  - `is_active`: `$this->is_active`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name])`
  - `checkpoints`: `CheckpointResource::collection($this->whenLoaded('checkpoints'))`
  - **Nested Resource `Modules\PrivateSecurityVigilance\Http\Resources\CheckpointResource`**:
    - `id`: `(string) $this->id`
    - `patrol_tour_id`: `$this->patrol_tour_id`
    - `sequence_order`: `(int) $this->sequence_order`
    - `checkpoint_name`: `$this->checkpoint_name`
    - `nfc_tag_uid`: `$this->nfc_tag_uid`
    - `qr_fallback_code`: `$this->qr_fallback_code`
    - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
    - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
    - `geofence_radius_meters`: `(int) $this->geofence_radius_meters`
    - `expected_offset_minutes`: `(int) $this->expected_offset_minutes`
    - `mandatory_photo`: `$this->mandatory_photo`
    - `instructions`: `$this->instructions`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/private-security/patrol-tours/evaluate-missed`

- **Route Name**: `private-security.tours.evaluate-missed`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@evaluateMissed`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_dispatch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ScanResource`
  - `id`: `(string) $this->id`
  - `patrol_tour_id`: `$this->patrol_tour_id`
  - `guard_shift_schedule_id`: `$this->guard_shift_schedule_id`
  - `patrol_tour_checkpoint_id`: `$this->patrol_tour_checkpoint_id`
  - `security_guard_id`: `$this->security_guard_id`
  - `client_reference`: `$this->client_reference`
  - `scanned_nfc_uid`: `$this->scanned_nfc_uid`
  - `scanned_at`: `$this->scanned_at?->toIso8601String()`
  - `synced_at`: `$this->synced_at?->toIso8601String()`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `gps_distance_meters`: `$this->gps_distance_meters === null ? null : (float) $this->gps_distance_meters`
  - `sequence_valid`: `$this->sequence_valid`
  - `within_time_window`: `$this->within_time_window`
  - `scan_status`: `$this->scan_status->value`
  - `anomaly_notes`: `$this->anomaly_notes`
  - `photo_evidence_path`: `$this->photo_evidence_path`
  - `checkpoint`: `$this->whenLoaded('checkpoint', fn(): ?array => $this->checkpoint === null ? null : ['id' => (string) $this->checkpoint->id, 'checkpoint_name' => $this->checkpoint->checkpoint_name, 'sequence_order' => $this->checkpoint->sequence_order])`
  - `guard`: `$this->whenLoaded('securityGuard', fn(): ?array => $this->securityGuard === null ? null : ['id' => (string) $this->securityGuard->id, 'full_name' => $this->securityGuard->full_name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/patrol-tours/{id}`

- **Route Name**: `private-security.tours.show`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\TourResource`
  - `id`: `(string) $this->id`
  - `site_id`: `$this->site_id`
  - `tour_code`: `$this->tour_code`
  - `name`: `$this->name`
  - `route_description`: `$this->route_description`
  - `scheduled_start_time`: `$this->scheduled_start_time`
  - `expected_duration_minutes`: `(int) $this->expected_duration_minutes`
  - `recurrence`: `$this->recurrence->value`
  - `tolerance_minutes`: `(int) $this->tolerance_minutes`
  - `is_active`: `$this->is_active`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name])`
  - `checkpoints`: `CheckpointResource::collection($this->whenLoaded('checkpoints'))`
  - **Nested Resource `Modules\PrivateSecurityVigilance\Http\Resources\CheckpointResource`**:
    - `id`: `(string) $this->id`
    - `patrol_tour_id`: `$this->patrol_tour_id`
    - `sequence_order`: `(int) $this->sequence_order`
    - `checkpoint_name`: `$this->checkpoint_name`
    - `nfc_tag_uid`: `$this->nfc_tag_uid`
    - `qr_fallback_code`: `$this->qr_fallback_code`
    - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
    - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
    - `geofence_radius_meters`: `(int) $this->geofence_radius_meters`
    - `expected_offset_minutes`: `(int) $this->expected_offset_minutes`
    - `mandatory_photo`: `$this->mandatory_photo`
    - `instructions`: `$this->instructions`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/private-security/patrol-tours/{id}`

- **Route Name**: `private-security.tours.update`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SavePatrolTourRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `site_id`: `['nullable', 'uuid', $this->inTenant('psv_sites')]`
    - `tour_code`: `[$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_patrol_tours', 'tour_code')]`
    - `name`: `[$this->requiredOnCreate(), 'string', 'max:160']`
    - `route_description`: `['nullable', 'string', 'max:4000']`
    - `scheduled_start_time`: `[$this->requiredOnCreate(), 'date_format:H:i']`
    - `expected_duration_minutes`: `['sometimes', 'integer', 'between:1,1440']`
    - `recurrence`: `['sometimes', Rule::enum(PatrolRecurrence::class)]`
    - `tolerance_minutes`: `['sometimes', 'integer', 'between:0,240']`
    - `is_active`: `['sometimes', 'boolean']`
    - `checkpoints`: `['sometimes', 'array', 'max:200']`
    - `checkpoints.*.id`: `['nullable', 'uuid']`
    - `checkpoints.*.sequence_order`: `['required', 'integer', 'min:1', 'distinct']`
    - `checkpoints.*.checkpoint_name`: `['required', 'string', 'max:160']`
    - `checkpoints.*.nfc_tag_uid`: `['required', 'string', 'max:60', 'distinct:ignore_case']`
    - `checkpoints.*.qr_fallback_code`: `['nullable', 'string', 'max:60']`
    - `checkpoints.*.latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `checkpoints.*.longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `checkpoints.*.geofence_radius_meters`: `['sometimes', 'integer', 'between:1,5000']`
    - `checkpoints.*.expected_offset_minutes`: `['sometimes', 'integer', 'between:0,1440']`
    - `checkpoints.*.mandatory_photo`: `['sometimes', 'boolean']`
    - `checkpoints.*.instructions`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\TourResource`
  - `id`: `(string) $this->id`
  - `site_id`: `$this->site_id`
  - `tour_code`: `$this->tour_code`
  - `name`: `$this->name`
  - `route_description`: `$this->route_description`
  - `scheduled_start_time`: `$this->scheduled_start_time`
  - `expected_duration_minutes`: `(int) $this->expected_duration_minutes`
  - `recurrence`: `$this->recurrence->value`
  - `tolerance_minutes`: `(int) $this->tolerance_minutes`
  - `is_active`: `$this->is_active`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name])`
  - `checkpoints`: `CheckpointResource::collection($this->whenLoaded('checkpoints'))`
  - **Nested Resource `Modules\PrivateSecurityVigilance\Http\Resources\CheckpointResource`**:
    - `id`: `(string) $this->id`
    - `patrol_tour_id`: `$this->patrol_tour_id`
    - `sequence_order`: `(int) $this->sequence_order`
    - `checkpoint_name`: `$this->checkpoint_name`
    - `nfc_tag_uid`: `$this->nfc_tag_uid`
    - `qr_fallback_code`: `$this->qr_fallback_code`
    - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
    - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
    - `geofence_radius_meters`: `(int) $this->geofence_radius_meters`
    - `expected_offset_minutes`: `(int) $this->expected_offset_minutes`
    - `mandatory_photo`: `$this->mandatory_photo`
    - `instructions`: `$this->instructions`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/private-security/patrol-tours/{id}`

- **Route Name**: `private-security.tours.destroy`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\PatrolController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_shifts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('tour_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/security-guards`

- **Route Name**: `private-security.guards.index`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/private-security/security-guards`

- **Route Name**: `private-security.guards.store`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_guards`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveGuardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `badge_number`: `[$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_security_guards', 'badge_number')]`
    - `full_name`: `[$this->requiredOnCreate(), 'string', 'max:160']`
    - `qualification`: `[$this->requiredOnCreate(), Rule::enum(QualificationType::class)]`
    - `jurisdiction_profile`: `[$this->requiredOnCreate(), Rule::enum(JurisdictionProfile::class)]`
    - `user_id`: `['nullable', 'uuid']`
    - `employee_id`: `['nullable', 'uuid']`
    - `weapon_serial`: `['nullable', 'string', 'max:60']`
    - `weapon_caliber`: `['nullable', 'string', 'max:20']`
    - `radio_terminal_id`: `['nullable', 'string', 'max:40']`
    - `availability_status`: `['sometimes', Rule::enum(AvailabilityStatus::class)]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\GuardResource`
  - `id`: `(string) $this->id`
  - `user_id`: `$this->user_id`
  - `employee_id`: `$this->employee_id`
  - `badge_number`: `$this->badge_number`
  - `full_name`: `$this->full_name`
  - `qualification`: `$this->qualification->value`
  - `jurisdiction_profile`: `$this->jurisdiction_profile->value`
  - `weapon_serial`: `$this->weapon_serial`
  - `weapon_caliber`: `$this->weapon_caliber`
  - `radio_terminal_id`: `$this->radio_terminal_id`
  - `availability_status`: `$this->availability_status->value`
  - `is_active`: `$this->is_active`
  - `compliance_level`: `app(ComplianceService::class)->level($this->resource)->value`
  - `licenses`: `LicenseResource::collection($this->whenLoaded('licenses'))`
  - **Nested Resource `Modules\PrivateSecurityVigilance\Http\Resources\LicenseResource`**:
    - `id`: `(string) $this->id`
    - `security_guard_id`: `$this->security_guard_id`
    - `document_type`: `$this->document_type->value`
    - `document_number`: `$this->document_number`
    - `issuing_authority`: `$this->issuing_authority`
    - `issue_date`: `$this->issue_date?->toDateString()`
    - `expiry_date`: `$this->expiry_date->toDateString()`
    - `grace_days`: `(int) $this->grace_days`
    - `attachment_path`: `$this->attachment_path`
    - `notes`: `$this->notes`
    - `verification_status`: `$compliance->licenseStatus($this->resource)->value`
    - `stored_status`: `$this->verification_status->value`
    - `days_remaining`: `$compliance->daysRemaining($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'licenses'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/security-guards/{id}`

- **Route Name**: `private-security.guards.show`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\GuardResource`
  - `id`: `(string) $this->id`
  - `user_id`: `$this->user_id`
  - `employee_id`: `$this->employee_id`
  - `badge_number`: `$this->badge_number`
  - `full_name`: `$this->full_name`
  - `qualification`: `$this->qualification->value`
  - `jurisdiction_profile`: `$this->jurisdiction_profile->value`
  - `weapon_serial`: `$this->weapon_serial`
  - `weapon_caliber`: `$this->weapon_caliber`
  - `radio_terminal_id`: `$this->radio_terminal_id`
  - `availability_status`: `$this->availability_status->value`
  - `is_active`: `$this->is_active`
  - `compliance_level`: `app(ComplianceService::class)->level($this->resource)->value`
  - `licenses`: `LicenseResource::collection($this->whenLoaded('licenses'))`
  - **Nested Resource `Modules\PrivateSecurityVigilance\Http\Resources\LicenseResource`**:
    - `id`: `(string) $this->id`
    - `security_guard_id`: `$this->security_guard_id`
    - `document_type`: `$this->document_type->value`
    - `document_number`: `$this->document_number`
    - `issuing_authority`: `$this->issuing_authority`
    - `issue_date`: `$this->issue_date?->toDateString()`
    - `expiry_date`: `$this->expiry_date->toDateString()`
    - `grace_days`: `(int) $this->grace_days`
    - `attachment_path`: `$this->attachment_path`
    - `notes`: `$this->notes`
    - `verification_status`: `$compliance->licenseStatus($this->resource)->value`
    - `stored_status`: `$this->verification_status->value`
    - `days_remaining`: `$compliance->daysRemaining($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/private-security/security-guards/{id}`

- **Route Name**: `private-security.guards.update`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_guards`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveGuardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `badge_number`: `[$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_security_guards', 'badge_number')]`
    - `full_name`: `[$this->requiredOnCreate(), 'string', 'max:160']`
    - `qualification`: `[$this->requiredOnCreate(), Rule::enum(QualificationType::class)]`
    - `jurisdiction_profile`: `[$this->requiredOnCreate(), Rule::enum(JurisdictionProfile::class)]`
    - `user_id`: `['nullable', 'uuid']`
    - `employee_id`: `['nullable', 'uuid']`
    - `weapon_serial`: `['nullable', 'string', 'max:60']`
    - `weapon_caliber`: `['nullable', 'string', 'max:20']`
    - `radio_terminal_id`: `['nullable', 'string', 'max:40']`
    - `availability_status`: `['sometimes', Rule::enum(AvailabilityStatus::class)]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\GuardResource`
  - `id`: `(string) $this->id`
  - `user_id`: `$this->user_id`
  - `employee_id`: `$this->employee_id`
  - `badge_number`: `$this->badge_number`
  - `full_name`: `$this->full_name`
  - `qualification`: `$this->qualification->value`
  - `jurisdiction_profile`: `$this->jurisdiction_profile->value`
  - `weapon_serial`: `$this->weapon_serial`
  - `weapon_caliber`: `$this->weapon_caliber`
  - `radio_terminal_id`: `$this->radio_terminal_id`
  - `availability_status`: `$this->availability_status->value`
  - `is_active`: `$this->is_active`
  - `compliance_level`: `app(ComplianceService::class)->level($this->resource)->value`
  - `licenses`: `LicenseResource::collection($this->whenLoaded('licenses'))`
  - **Nested Resource `Modules\PrivateSecurityVigilance\Http\Resources\LicenseResource`**:
    - `id`: `(string) $this->id`
    - `security_guard_id`: `$this->security_guard_id`
    - `document_type`: `$this->document_type->value`
    - `document_number`: `$this->document_number`
    - `issuing_authority`: `$this->issuing_authority`
    - `issue_date`: `$this->issue_date?->toDateString()`
    - `expiry_date`: `$this->expiry_date->toDateString()`
    - `grace_days`: `(int) $this->grace_days`
    - `attachment_path`: `$this->attachment_path`
    - `notes`: `$this->notes`
    - `verification_status`: `$compliance->licenseStatus($this->resource)->value`
    - `stored_status`: `$this->verification_status->value`
    - `days_remaining`: `$compliance->daysRemaining($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'licenses'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/private-security/security-guards/{id}`

- **Route Name**: `private-security.guards.destroy`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_guards`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('guard_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/security-guards/{id}/eligibility`

- **Route Name**: `private-security.guards.eligibility`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@eligibility`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\EligibilityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `service_type`: `['required', Rule::enum(ServiceType::class)]`
    - `requires_armed_guard`: `['sometimes', 'boolean']`
    - `until`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($report->toArray() + ['guard_id' => (string) $guard->id, 'until' => $until->toDateString()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-security/security-guards/{id}/firearm-licenses`

- **Route Name**: `private-security.licenses.store`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@storeLicense`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_licenses`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveLicenseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `[$this->requiredOnCreate(), Rule::enum(DocumentType::class)]`
    - `document_number`: `['nullable', 'string', 'max:80']`
    - `issuing_authority`: `['nullable', 'string', 'max:160']`
    - `issue_date`: `['nullable', 'date']`
    - `expiry_date`: `[$this->requiredOnCreate(), 'date', 'after_or_equal:issue_date']`
    - `grace_days`: `['sometimes', 'integer', 'between:0,365']`
    - `verification_status`: `['sometimes', Rule::enum(VerificationStatus::class)]`
    - `attachment_path`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\LicenseResource`
  - `id`: `(string) $this->id`
  - `security_guard_id`: `$this->security_guard_id`
  - `document_type`: `$this->document_type->value`
  - `document_number`: `$this->document_number`
  - `issuing_authority`: `$this->issuing_authority`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `expiry_date`: `$this->expiry_date->toDateString()`
  - `grace_days`: `(int) $this->grace_days`
  - `attachment_path`: `$this->attachment_path`
  - `notes`: `$this->notes`
  - `verification_status`: `$compliance->licenseStatus($this->resource)->value`
  - `stored_status`: `$this->verification_status->value`
  - `days_remaining`: `$compliance->daysRemaining($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/private-security/security-guards/{id}/firearm-licenses/{licenseId}`

- **Route Name**: `private-security.licenses.update`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@updateLicense`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_licenses`

#### Parametri di Route e Query String
- **Route Params**: `id`, `licenseId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveLicenseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `[$this->requiredOnCreate(), Rule::enum(DocumentType::class)]`
    - `document_number`: `['nullable', 'string', 'max:80']`
    - `issuing_authority`: `['nullable', 'string', 'max:160']`
    - `issue_date`: `['nullable', 'date']`
    - `expiry_date`: `[$this->requiredOnCreate(), 'date', 'after_or_equal:issue_date']`
    - `grace_days`: `['sometimes', 'integer', 'between:0,365']`
    - `verification_status`: `['sometimes', Rule::enum(VerificationStatus::class)]`
    - `attachment_path`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\LicenseResource`
  - `id`: `(string) $this->id`
  - `security_guard_id`: `$this->security_guard_id`
  - `document_type`: `$this->document_type->value`
  - `document_number`: `$this->document_number`
  - `issuing_authority`: `$this->issuing_authority`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `expiry_date`: `$this->expiry_date->toDateString()`
  - `grace_days`: `(int) $this->grace_days`
  - `attachment_path`: `$this->attachment_path`
  - `notes`: `$this->notes`
  - `verification_status`: `$compliance->licenseStatus($this->resource)->value`
  - `stored_status`: `$this->verification_status->value`
  - `days_remaining`: `$compliance->daysRemaining($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/private-security/security-guards/{id}/firearm-licenses/{licenseId}`

- **Route Name**: `private-security.licenses.destroy`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\GuardController@destroyLicense`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_licenses`

#### Parametri di Route e Query String
- **Route Params**: `id`, `licenseId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('license_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/sites`

- **Route Name**: `private-security.sites.index`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@sites`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/private-security/sites`

- **Route Name**: `private-security.sites.store`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@storeSite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_guards`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveSiteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->contactInTenant()]`
    - `site_code`: `[$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_sites', 'site_code')]`
    - `name`: `[$this->requiredOnCreate(), 'string', 'max:160']`
    - `address`: `['nullable', 'string', 'max:200']`
    - `city`: `['nullable', 'string', 'max:100']`
    - `postal_code`: `['nullable', 'string', 'max:20']`
    - `country`: `['sometimes', 'string', 'size:2']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `access_instructions`: `['nullable', 'string', 'max:4000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\SiteResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `$this->customer_id`
  - `site_code`: `$this->site_code`
  - `name`: `$this->name`
  - `address`: `$this->address`
  - `city`: `$this->city`
  - `postal_code`: `$this->postal_code`
  - `country`: `$this->country`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `access_instructions`: `$this->access_instructions`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/private-security/sites/{id}`

- **Route Name**: `private-security.sites.update`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@updateSite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_guards`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveSiteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->contactInTenant()]`
    - `site_code`: `[$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_sites', 'site_code')]`
    - `name`: `[$this->requiredOnCreate(), 'string', 'max:160']`
    - `address`: `['nullable', 'string', 'max:200']`
    - `city`: `['nullable', 'string', 'max:100']`
    - `postal_code`: `['nullable', 'string', 'max:20']`
    - `country`: `['sometimes', 'string', 'size:2']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `access_instructions`: `['nullable', 'string', 'max:4000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\SiteResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `$this->customer_id`
  - `site_code`: `$this->site_code`
  - `name`: `$this->name`
  - `address`: `$this->address`
  - `city`: `$this->city`
  - `postal_code`: `$this->postal_code`
  - `country`: `$this->country`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `access_instructions`: `$this->access_instructions`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/vigilance-contracts`

- **Route Name**: `private-security.contracts.index`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/private-security/vigilance-contracts`

- **Route Name**: `private-security.contracts.store`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_billing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contract_code`: `[$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_vigilance_contracts', 'contract_code')]`
    - `customer_id`: `[$this->requiredOnCreate(), 'uuid', $this->contactInTenant()]`
    - `site_id`: `['nullable', 'uuid', $this->inTenant('psv_sites')]`
    - `service_category`: `[$this->requiredOnCreate(), Rule::enum(ServiceCategory::class)]`
    - `start_date`: `[$this->requiredOnCreate(), 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `billing_cycle`: `['sometimes', Rule::enum(BillingCycle::class)]`
    - `recurring_fee_amount`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `currency`: `['sometimes', 'in:EUR,CHF']`
    - `vat_rate`: `['sometimes', 'numeric', 'between:0,100']`
    - `included_free_callouts_per_period`: `['sometimes', 'integer', 'between:0,1000']`
    - `extra_callout_unit_price`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `false_alarm_surcharge_amount`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `sla_target_minutes`: `['sometimes', 'integer', 'between:1,1440']`
    - `status`: `['sometimes', Rule::enum(ContractStatus::class)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ContractResource`
  - `id`: `(string) $this->id`
  - `contract_code`: `$this->contract_code`
  - `customer_name`: `$this->customer_name`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `service_category`: `$this->service_category->value`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `recurring_fee_amount`: `$this->recurring_fee_amount`
  - `currency`: `$this->currency`
  - `vat_rate`: `$this->vat_rate`
  - `included_free_callouts_per_period`: `(int) $this->included_free_callouts_per_period`
  - `extra_callout_unit_price`: `$this->extra_callout_unit_price`
  - `false_alarm_surcharge_amount`: `$this->false_alarm_surcharge_amount`
  - `sla_target_minutes`: `(int) $this->sla_target_minutes`
  - `status`: `$this->status->value`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-security/vigilance-contracts/{id}`

- **Route Name**: `private-security.contracts.show`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_vigilance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ContractResource`
  - `id`: `(string) $this->id`
  - `contract_code`: `$this->contract_code`
  - `customer_name`: `$this->customer_name`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `service_category`: `$this->service_category->value`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `recurring_fee_amount`: `$this->recurring_fee_amount`
  - `currency`: `$this->currency`
  - `vat_rate`: `$this->vat_rate`
  - `included_free_callouts_per_period`: `(int) $this->included_free_callouts_per_period`
  - `extra_callout_unit_price`: `$this->extra_callout_unit_price`
  - `false_alarm_surcharge_amount`: `$this->false_alarm_surcharge_amount`
  - `sla_target_minutes`: `(int) $this->sla_target_minutes`
  - `status`: `$this->status->value`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/private-security/vigilance-contracts/{id}`

- **Route Name**: `private-security.contracts.update`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_billing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PrivateSecurityVigilance\Http\Requests\SaveContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contract_code`: `[$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_vigilance_contracts', 'contract_code')]`
    - `customer_id`: `[$this->requiredOnCreate(), 'uuid', $this->contactInTenant()]`
    - `site_id`: `['nullable', 'uuid', $this->inTenant('psv_sites')]`
    - `service_category`: `[$this->requiredOnCreate(), Rule::enum(ServiceCategory::class)]`
    - `start_date`: `[$this->requiredOnCreate(), 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `billing_cycle`: `['sometimes', Rule::enum(BillingCycle::class)]`
    - `recurring_fee_amount`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `currency`: `['sometimes', 'in:EUR,CHF']`
    - `vat_rate`: `['sometimes', 'numeric', 'between:0,100']`
    - `included_free_callouts_per_period`: `['sometimes', 'integer', 'between:0,1000']`
    - `extra_callout_unit_price`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `false_alarm_surcharge_amount`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `sla_target_minutes`: `['sometimes', 'integer', 'between:1,1440']`
    - `status`: `['sometimes', Rule::enum(ContractStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PrivateSecurityVigilance\Http\Resources\ContractResource`
  - `id`: `(string) $this->id`
  - `contract_code`: `$this->contract_code`
  - `customer_name`: `$this->customer_name`
  - `customer_id`: `$this->customer_id`
  - `site_id`: `$this->site_id`
  - `service_category`: `$this->service_category->value`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `recurring_fee_amount`: `$this->recurring_fee_amount`
  - `currency`: `$this->currency`
  - `vat_rate`: `$this->vat_rate`
  - `included_free_callouts_per_period`: `(int) $this->included_free_callouts_per_period`
  - `extra_callout_unit_price`: `$this->extra_callout_unit_price`
  - `false_alarm_surcharge_amount`: `$this->false_alarm_surcharge_amount`
  - `sla_target_minutes`: `(int) $this->sla_target_minutes`
  - `status`: `$this->status->value`
  - `site`: `$this->whenLoaded('site', fn(): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/private-security/vigilance-contracts/{id}`

- **Route Name**: `private-security.contracts.destroy`
- **Action**: `Modules\PrivateSecurityVigilance\Http\Controllers\ContractController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_security_billing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('contract_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

