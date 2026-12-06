# Modulo: ATTENDANCE TRACKING

Totale endpoint: **41**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/attendance/approvals` | `attendance.approvals` | `Modules\AttendanceTracking\Http\Controllers\ApprovalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/audit-export` | `attendance.audit-export` | `Modules\AttendanceTracking\Http\Controllers\AuditExportController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/audit-logs` | `attendance.audit-logs.index` | `Modules\AttendanceTracking\Http\Controllers\AuditLogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/break-end` | `attendance.break-end` | `Modules\AttendanceTracking\Http\Controllers\ClockController@breakEnd` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/break-start` | `attendance.break-start` | `Modules\AttendanceTracking\Http\Controllers\ClockController@breakStart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/clock` | `attendance.clock` | `Modules\AttendanceTracking\Http\Controllers\ClockController@clock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/clock-in` | `attendance.clock-in` | `Modules\AttendanceTracking\Http\Controllers\ClockController@clockIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/clock-out` | `attendance.clock-out` | `Modules\AttendanceTracking\Http\Controllers\ClockController@clockOut` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `GET|HEAD` | `/api/v1/attendance/corrections` | `attendance.corrections.index` | `Modules\AttendanceTracking\Http\Controllers\CorrectionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/corrections` | `attendance.corrections.store` | `Modules\AttendanceTracking\Http\Controllers\CorrectionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/corrections/{id}/approve` | `attendance.corrections.approve` | `Modules\AttendanceTracking\Http\Controllers\CorrectionController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `POST` | `/api/v1/attendance/corrections/{id}/reject` | `attendance.corrections.reject` | `Modules\AttendanceTracking\Http\Controllers\CorrectionController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/exports/lul` | `attendance.exports.lul` | `Modules\AttendanceTracking\Http\Controllers\AuditExportController@exportLul` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/exports/seco` | `attendance.exports.seco` | `Modules\AttendanceTracking\Http\Controllers\AuditExportController@exportSeco` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/geofence-sites` | `attendance.geofence-sites.index` | `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `POST` | `/api/v1/attendance/geofence-sites` | `attendance.geofence-sites.store` | `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/geofence-sites/{id}` | `attendance.geofence-sites.show` | `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `PUT` | `/api/v1/attendance/geofence-sites/{id}` | `attendance.geofence-sites.update` | `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `DELETE` | `/api/v1/attendance/geofence-sites/{id}` | `attendance.geofence-sites.destroy` | `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `POST` | `/api/v1/attendance/geofence-sites/{id}/kiosk-token` | `attendance.geofence-sites.kiosk-token.issue` | `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@issueKioskToken` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `DELETE` | `/api/v1/attendance/geofence-sites/{id}/kiosk-token` | `attendance.geofence-sites.kiosk-token.revoke` | `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@revokeKioskToken` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `POST` | `/api/v1/attendance/gps-consent` | `attendance.gps-consent` | `Modules\AttendanceTracking\Http\Controllers\ClockController@acceptGpsConsent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/kiosk/clock` | `attendance.kiosk.clock` | `Modules\AttendanceTracking\Http\Controllers\TerminalController@kioskClock` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/attendance/manual-entry` | `attendance.manual-entry` | `Modules\AttendanceTracking\Http\Controllers\ManualEntryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/presence` | `attendance.presence` | `Modules\AttendanceTracking\Http\Controllers\PresenceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/profiles` | `attendance.profiles.index` | `Modules\AttendanceTracking\Http\Controllers\ProfileController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/profiles/{employeeId}` | `attendance.profiles.show` | `Modules\AttendanceTracking\Http\Controllers\ProfileController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `PUT` | `/api/v1/attendance/profiles/{employeeId}` | `attendance.profiles.save` | `Modules\AttendanceTracking\Http\Controllers\ProfileController@save` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/settings` | `attendance.settings.show` | `Modules\AttendanceTracking\Http\Controllers\AttendanceSettingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `PUT` | `/api/v1/attendance/settings` | `attendance.settings.update` | `Modules\AttendanceTracking\Http\Controllers\AttendanceSettingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `POST` | `/api/v1/attendance/simplified-daily` | `attendance.simplified-daily` | `Modules\AttendanceTracking\Http\Controllers\ClockController@simplifiedDaily` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `GET|HEAD` | `/api/v1/attendance/sites` | `attendance.sites` | `Modules\AttendanceTracking\Http\Controllers\ClockController@sites` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `GET|HEAD` | `/api/v1/attendance/status` | `attendance.status` | `Modules\AttendanceTracking\Http\Controllers\ClockController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/terminals/events` | `attendance.terminals.events` | `Modules\AttendanceTracking\Http\Controllers\TerminalController@events` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/attendance/time-bank/{employeeId}` | `attendance.time-bank` | `Modules\AttendanceTracking\Http\Controllers\TimesheetController@timeBank` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/time-bank/{employeeId}/adjustments` | `attendance.time-bank.adjustments` | `Modules\AttendanceTracking\Http\Controllers\TimesheetController@adjustTimeBank` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `GET|HEAD` | `/api/v1/attendance/time-bank/{employeeId}/ledger` | `attendance.time-bank.ledger` | `Modules\AttendanceTracking\Http\Controllers\TimesheetController@timeBankLedger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `GET|HEAD` | `/api/v1/attendance/timesheets/daily/{workDate}` | `attendance.timesheets.daily` | `Modules\AttendanceTracking\Http\Controllers\TimesheetController@daily` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `GET|HEAD` | `/api/v1/attendance/timesheets/monthly` | `attendance.timesheets.monthly` | `Modules\AttendanceTracking\Http\Controllers\TimesheetController@monthly` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self` |
| `POST` | `/api/v1/attendance/timesheets/monthly-close` | `attendance.timesheets.monthly-close` | `Modules\AttendanceTracking\Http\Controllers\TimesheetController@monthlyClose` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |
| `POST` | `/api/v1/attendance/timesheets/{id}/validate` | `attendance.timesheets.validate` | `Modules\AttendanceTracking\Http\Controllers\TimesheetController@validateDay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/attendance/approvals`

- **Route Name**: `attendance.approvals`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ApprovalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\PeriodQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `employee_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::enum(Jurisdiction::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\ApprovalsResource`
  - `year`: `$queue['year']`
  - `month`: `$queue['month']`
  - `corrections`: `$queue['corrections']->map(static fn(AttendanceCorrectionRequest $correction): array => ['request' => new CorrectionResource($correction), 'original_events' => ClockEventResource::collection($queue['original_events']->get($correction->employee_id . '|' . $correction->work_date->format('Y-m-d'), collect()))])->values()->all()`
  - `anomalies`: `TimesheetResource::collection($queue['anomalies'])`
  - `overtime`: `$queue['overtime']->map(static fn(array $row): array => ['employee' => new EmployeeSummaryResource($row['employee'])] + array_diff_key($row, ['employee' => true]))->all()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\ClockEventResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `occurred_at_local`: `$this->occurred_at->setTimezone($this->timezone)->toIso8601String()`
    - `timezone`: `$this->timezone`
    - `event_type`: `$this->event_type->value`
    - `work_mode`: `$this->work_mode->value`
    - `channel`: `$this->channel->value`
    - `duration_minutes`: `$this->duration_minutes`
    - `geo_latitude`: `$this->geo_latitude === null ? null : (float) $this->geo_latitude`
    - `geo_longitude`: `$this->geo_longitude === null ? null : (float) $this->geo_longitude`
    - `geo_accuracy_meters`: `$this->geo_accuracy_meters`
    - `virtual_geofence_site_id`: `$this->virtual_geofence_site_id`
    - `is_within_geofence`: `$this->is_within_geofence`
    - `wifi_ssid_matched`: `$this->wifi_ssid_matched`
    - `badge_or_device_identifier`: `$this->badge_or_device_identifier`
    - `is_manual_correction`: `$this->is_manual_correction`
    - `correction_request_id`: `$this->correction_request_id`
    - `anomaly_reason`: `$this->anomaly_reason`
    - `recorded_by_user_id`: `$this->recorded_by_user_id`
    - `ip_address`: `$this->ip_address`
    - `device_info`: `$this->device_info`
    - `notes`: `$this->notes`
    - `status`: `$this->status->value`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\CorrectionResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `requested_event_type`: `$this->requested_event_type->value`
    - `requested_timestamp`: `$this->requested_timestamp?->toIso8601String()`
    - `requested_duration_minutes`: `$this->requested_duration_minutes`
    - `requested_work_mode`: `$this->requested_work_mode->value`
    - `reason_code`: `$this->reason_code->value`
    - `notes`: `$this->notes`
    - `status`: `$this->status->value`
    - `requested_by_user_id`: `$this->requested_by_user_id`
    - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
    - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
    - `rejection_reason`: `$this->rejection_reason`
    - `resulting_event_id`: `$this->resulting_event_id`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\TimesheetResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `seco_regime`: `$this->seco_regime?->value`
    - `work_mode`: `$this->work_mode?->value`
    - `first_clock_in_at`: `$this->first_clock_in_at?->toIso8601String()`
    - `last_clock_out_at`: `$this->last_clock_out_at?->toIso8601String()`
    - `scheduled_minutes`: `$this->scheduled_minutes`
    - `actual_worked_minutes`: `$this->actual_worked_minutes`
    - `break_minutes`: `$this->break_minutes`
    - `mandatory_unpaid_break_deducted_minutes`: `$this->mandatory_unpaid_break_deducted_minutes`
    - `delta_flextime_minutes`: `$this->delta_flextime_minutes`
    - `swiss_ueberstunden_minutes`: `$this->swiss_ueberstunden_minutes`
    - `swiss_ueberzeit_minutes`: `$this->swiss_ueberzeit_minutes`
    - `italian_overtime_minutes`: `$this->italian_overtime_minutes`
    - `approved_overtime_minutes`: `$this->approved_overtime_minutes`
    - `overtime_compensation_mode`: `$this->overtime_compensation_mode?->value`
    - `night_shift_minutes`: `$this->night_shift_minutes`
    - `sunday_holiday_minutes`: `$this->sunday_holiday_minutes`
    - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
    - `compliance_status`: `$this->compliance_status->value`
    - `compliance_anomalies`: `$this->compliance_anomalies ?? []`
    - `status`: `$this->status->value`
    - `validated_at`: `$this->validated_at?->toIso8601String()`
    - `validated_by_user_id`: `$this->validated_by_user_id`
    - `validation_note`: `$this->validation_note`
    - `closed_at`: `$this->closed_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/audit-export`

- **Route Name**: `attendance.audit-export`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\AuditExportController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\AuditExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::enum(Jurisdiction::class)]`
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `employee_id`: `['nullable', 'uuid']`
    - `department_id`: `['nullable', 'uuid']`
    - `format`: `['nullable', Rule::in(AuditReportRenderer::FORMATS)]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/audit-logs`

- **Route Name**: `attendance.audit-logs.index`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\AuditLogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\AuditLogFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `time_entry_id`: `['nullable', 'uuid']`
    - `action`: `['nullable', Rule::enum(AuditLogAction::class)]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$manager)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/break-end`

- **Route Name**: `attendance.break-end`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ClockController@breakEnd`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\PunchActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `work_mode`: `['sometimes', Rule::enum(WorkMode::class)]`
    - `channel`: `['nullable', Rule::in([ClockChannel::Web->value, ClockChannel::MobileApp->value])]`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `accuracy_meters`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `wifi_ssid`: `['nullable', 'string', 'max:64']`
    - `virtual_geofence_site_id`: `['nullable', 'uuid']`
    - `badge_or_device_identifier`: `['nullable', 'string', 'max:120']`
    - `device_info`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/break-start`

- **Route Name**: `attendance.break-start`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ClockController@breakStart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\PunchActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `work_mode`: `['sometimes', Rule::enum(WorkMode::class)]`
    - `channel`: `['nullable', Rule::in([ClockChannel::Web->value, ClockChannel::MobileApp->value])]`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `accuracy_meters`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `wifi_ssid`: `['nullable', 'string', 'max:64']`
    - `virtual_geofence_site_id`: `['nullable', 'uuid']`
    - `badge_or_device_identifier`: `['nullable', 'string', 'max:120']`
    - `device_info`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/clock`

- **Route Name**: `attendance.clock`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ClockController@clock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `channel` (default: `ClockChannel::Web->value`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\ClockRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `event_type`: `['required', Rule::in([ClockEventType::ClockIn->value, ClockEventType::BreakStart->value, ClockEventType::BreakEnd->value, ClockEventType::ClockOut->value])]`
    - `work_mode`: `['required', Rule::enum(WorkMode::class)]`
    - `channel`: `['nullable', Rule::in([ClockChannel::Web->value, ClockChannel::MobileApp->value])]`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `accuracy_meters`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `wifi_ssid`: `['nullable', 'string', 'max:64']`
    - `virtual_geofence_site_id`: `['nullable', 'uuid']`
    - `badge_or_device_identifier`: `['nullable', 'string', 'max:120']`
    - `device_info`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\ClockEventResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`
  - `occurred_at_local`: `$this->occurred_at->setTimezone($this->timezone)->toIso8601String()`
  - `timezone`: `$this->timezone`
  - `event_type`: `$this->event_type->value`
  - `work_mode`: `$this->work_mode->value`
  - `channel`: `$this->channel->value`
  - `duration_minutes`: `$this->duration_minutes`
  - `geo_latitude`: `$this->geo_latitude === null ? null : (float) $this->geo_latitude`
  - `geo_longitude`: `$this->geo_longitude === null ? null : (float) $this->geo_longitude`
  - `geo_accuracy_meters`: `$this->geo_accuracy_meters`
  - `virtual_geofence_site_id`: `$this->virtual_geofence_site_id`
  - `is_within_geofence`: `$this->is_within_geofence`
  - `wifi_ssid_matched`: `$this->wifi_ssid_matched`
  - `badge_or_device_identifier`: `$this->badge_or_device_identifier`
  - `is_manual_correction`: `$this->is_manual_correction`
  - `correction_request_id`: `$this->correction_request_id`
  - `anomaly_reason`: `$this->anomaly_reason`
  - `recorded_by_user_id`: `$this->recorded_by_user_id`
  - `ip_address`: `$this->ip_address`
  - `device_info`: `$this->device_info`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\TimesheetResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `seco_regime`: `$this->seco_regime?->value`
  - `work_mode`: `$this->work_mode?->value`
  - `first_clock_in_at`: `$this->first_clock_in_at?->toIso8601String()`
  - `last_clock_out_at`: `$this->last_clock_out_at?->toIso8601String()`
  - `scheduled_minutes`: `$this->scheduled_minutes`
  - `actual_worked_minutes`: `$this->actual_worked_minutes`
  - `break_minutes`: `$this->break_minutes`
  - `mandatory_unpaid_break_deducted_minutes`: `$this->mandatory_unpaid_break_deducted_minutes`
  - `delta_flextime_minutes`: `$this->delta_flextime_minutes`
  - `swiss_ueberstunden_minutes`: `$this->swiss_ueberstunden_minutes`
  - `swiss_ueberzeit_minutes`: `$this->swiss_ueberzeit_minutes`
  - `italian_overtime_minutes`: `$this->italian_overtime_minutes`
  - `approved_overtime_minutes`: `$this->approved_overtime_minutes`
  - `overtime_compensation_mode`: `$this->overtime_compensation_mode?->value`
  - `night_shift_minutes`: `$this->night_shift_minutes`
  - `sunday_holiday_minutes`: `$this->sunday_holiday_minutes`
  - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
  - `compliance_status`: `$this->compliance_status->value`
  - `compliance_anomalies`: `$this->compliance_anomalies ?? []`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `validated_by_user_id`: `$this->validated_by_user_id`
  - `validation_note`: `$this->validation_note`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/clock-in`

- **Route Name**: `attendance.clock-in`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ClockController@clockIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\PunchActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `work_mode`: `['sometimes', Rule::enum(WorkMode::class)]`
    - `channel`: `['nullable', Rule::in([ClockChannel::Web->value, ClockChannel::MobileApp->value])]`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `accuracy_meters`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `wifi_ssid`: `['nullable', 'string', 'max:64']`
    - `virtual_geofence_site_id`: `['nullable', 'uuid']`
    - `badge_or_device_identifier`: `['nullable', 'string', 'max:120']`
    - `device_info`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/clock-out`

- **Route Name**: `attendance.clock-out`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ClockController@clockOut`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\PunchActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `work_mode`: `['sometimes', Rule::enum(WorkMode::class)]`
    - `channel`: `['nullable', Rule::in([ClockChannel::Web->value, ClockChannel::MobileApp->value])]`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `accuracy_meters`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `wifi_ssid`: `['nullable', 'string', 'max:64']`
    - `virtual_geofence_site_id`: `['nullable', 'uuid']`
    - `badge_or_device_identifier`: `['nullable', 'string', 'max:120']`
    - `device_info`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/corrections`

- **Route Name**: `attendance.corrections.index`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\CorrectionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/corrections`

- **Route Name**: `attendance.corrections.store`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\CorrectionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\StoreCorrectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `work_date`: `['required', 'date_format:Y-m-d']`
    - `requested_event_type`: `['required', Rule::enum(ClockEventType::class)]`
    - `requested_timestamp`: `['nullable', 'required_unless:requested_event_type,' . $simplified, 'date_format:Y-m-d\TH:i,Y-m-d H:i,Y-m-d\TH:i:s,Y-m-d H:i:s']`
    - `requested_duration_minutes`: `['nullable', 'required_if:requested_event_type,' . $simplified, 'integer', 'min:0', 'max:1440']`
    - `requested_work_mode`: `['required', Rule::enum(WorkMode::class)]`
    - `reason_code`: `['required', Rule::enum(CorrectionReason::class)]`
    - `notes`: `['nullable', 'string', 'max:2000']`
- **FormRequest**: `Modules\AttendanceTracking\Application\Handlers\RequestAttendanceCorrectionAnomalyHandler`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\CorrectionResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `requested_event_type`: `$this->requested_event_type->value`
  - `requested_timestamp`: `$this->requested_timestamp?->toIso8601String()`
  - `requested_duration_minutes`: `$this->requested_duration_minutes`
  - `requested_work_mode`: `$this->requested_work_mode->value`
  - `reason_code`: `$this->reason_code->value`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
  - `requested_by_user_id`: `$this->requested_by_user_id`
  - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `resulting_event_id`: `$this->resulting_event_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/attendance/corrections/{id}/approve`

- **Route Name**: `attendance.corrections.approve`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\CorrectionController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\ApproveCorrectionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\CorrectionResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `requested_event_type`: `$this->requested_event_type->value`
  - `requested_timestamp`: `$this->requested_timestamp?->toIso8601String()`
  - `requested_duration_minutes`: `$this->requested_duration_minutes`
  - `requested_work_mode`: `$this->requested_work_mode->value`
  - `reason_code`: `$this->reason_code->value`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
  - `requested_by_user_id`: `$this->requested_by_user_id`
  - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `resulting_event_id`: `$this->resulting_event_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/corrections/{id}/reject`

- **Route Name**: `attendance.corrections.reject`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\CorrectionController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\RejectCorrectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rejection_reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\CorrectionResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `requested_event_type`: `$this->requested_event_type->value`
  - `requested_timestamp`: `$this->requested_timestamp?->toIso8601String()`
  - `requested_duration_minutes`: `$this->requested_duration_minutes`
  - `requested_work_mode`: `$this->requested_work_mode->value`
  - `reason_code`: `$this->reason_code->value`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
  - `requested_by_user_id`: `$this->requested_by_user_id`
  - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `resulting_event_id`: `$this->resulting_event_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/exports/lul`

- **Route Name**: `attendance.exports.lul`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\AuditExportController@exportLul`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\LulExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `month`: `['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `format`: `['sometimes', Rule::in(AuditReportRenderer::FORMATS)]`
    - `employee_id`: `['nullable', 'uuid']`
    - `department_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/exports/seco`

- **Route Name**: `attendance.exports.seco`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\AuditExportController@exportSeco`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\SecoExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `format`: `['sometimes', Rule::in(AuditReportRenderer::FORMATS)]`
    - `employee_id`: `['nullable', 'uuid']`
    - `department_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/geofence-sites`

- **Route Name**: `attendance.geofence-sites.index`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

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

### `POST /api/v1/attendance/geofence-sites`

- **Route Name**: `attendance.geofence-sites.store`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\GeofenceSiteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:160']`
    - `code`: `[$required, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('attendance_geofence_sites', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `address`: `['nullable', 'string', 'max:255']`
    - `country_code`: `[$required, Rule::in(['CH', 'IT'])]`
    - `latitude`: `[$required, 'numeric', 'between:-90,90']`
    - `longitude`: `[$required, 'numeric', 'between:-180,180']`
    - `radius_meters`: `['nullable', 'integer', 'between:10,5000']`
    - `allowed_wifi_ssids`: `['nullable', 'array', 'max:20']`
    - `allowed_wifi_ssids.*`: `['string', 'max:64']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\GeofenceSiteResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `address`: `$this->address`
  - `country_code`: `$this->country_code`
  - `latitude`: `(float) $this->latitude`
  - `longitude`: `(float) $this->longitude`
  - `radius_meters`: `$this->radius_meters`
  - `allowed_wifi_ssids`: `$this->allowed_wifi_ssids ?? []`
  - `has_kiosk_token`: `$this->hasKioskToken()`
  - `kiosk_token_issued_at`: `$this->kiosk_token_issued_at?->toIso8601String()`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/geofence-sites/{id}`

- **Route Name**: `attendance.geofence-sites.show`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\GeofenceSiteResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `address`: `$this->address`
  - `country_code`: `$this->country_code`
  - `latitude`: `(float) $this->latitude`
  - `longitude`: `(float) $this->longitude`
  - `radius_meters`: `$this->radius_meters`
  - `allowed_wifi_ssids`: `$this->allowed_wifi_ssids ?? []`
  - `has_kiosk_token`: `$this->hasKioskToken()`
  - `kiosk_token_issued_at`: `$this->kiosk_token_issued_at?->toIso8601String()`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/attendance/geofence-sites/{id}`

- **Route Name**: `attendance.geofence-sites.update`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\GeofenceSiteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:160']`
    - `code`: `[$required, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('attendance_geofence_sites', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `address`: `['nullable', 'string', 'max:255']`
    - `country_code`: `[$required, Rule::in(['CH', 'IT'])]`
    - `latitude`: `[$required, 'numeric', 'between:-90,90']`
    - `longitude`: `[$required, 'numeric', 'between:-180,180']`
    - `radius_meters`: `['nullable', 'integer', 'between:10,5000']`
    - `allowed_wifi_ssids`: `['nullable', 'array', 'max:20']`
    - `allowed_wifi_ssids.*`: `['string', 'max:64']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\GeofenceSiteResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `address`: `$this->address`
  - `country_code`: `$this->country_code`
  - `latitude`: `(float) $this->latitude`
  - `longitude`: `(float) $this->longitude`
  - `radius_meters`: `$this->radius_meters`
  - `allowed_wifi_ssids`: `$this->allowed_wifi_ssids ?? []`
  - `has_kiosk_token`: `$this->hasKioskToken()`
  - `kiosk_token_issued_at`: `$this->kiosk_token_issued_at?->toIso8601String()`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/attendance/geofence-sites/{id}`

- **Route Name**: `attendance.geofence-sites.destroy`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('site_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/geofence-sites/{id}/kiosk-token`

- **Route Name**: `attendance.geofence-sites.kiosk-token.issue`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@issueKioskToken`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\IssueKioskTokenRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\GeofenceSiteResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `address`: `$this->address`
  - `country_code`: `$this->country_code`
  - `latitude`: `(float) $this->latitude`
  - `longitude`: `(float) $this->longitude`
  - `radius_meters`: `$this->radius_meters`
  - `allowed_wifi_ssids`: `$this->allowed_wifi_ssids ?? []`
  - `has_kiosk_token`: `$this->hasKioskToken()`
  - `kiosk_token_issued_at`: `$this->kiosk_token_issued_at?->toIso8601String()`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/attendance/geofence-sites/{id}/kiosk-token`

- **Route Name**: `attendance.geofence-sites.kiosk-token.revoke`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\GeofenceSiteController@revokeKioskToken`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\GeofenceSiteResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `address`: `$this->address`
  - `country_code`: `$this->country_code`
  - `latitude`: `(float) $this->latitude`
  - `longitude`: `(float) $this->longitude`
  - `radius_meters`: `$this->radius_meters`
  - `allowed_wifi_ssids`: `$this->allowed_wifi_ssids ?? []`
  - `has_kiosk_token`: `$this->hasKioskToken()`
  - `kiosk_token_issued_at`: `$this->kiosk_token_issued_at?->toIso8601String()`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/gps-consent`

- **Route Name**: `attendance.gps-consent`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ClockController@acceptGpsConsent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\AcceptGpsConsentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `accepted`: `['required', 'accepted']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\ProfileResource`
  - `id`: `$this->exists ? $this->id : null`
  - `is_default`: `!$this->exists`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `country_regime`: `$this->jurisdiction->value`
  - `timezone`: `$this->jurisdiction->timezone()`
  - `swiss_seco_regime`: `$this->swiss_seco_regime?->value`
  - `effective_regime`: `$this->effectiveRegime()?->value`
  - `tracking_mode`: `$this->trackingMode()->value`
  - `individual_waiver_signed`: `$this->individual_waiver_signed`
  - `waiver_signed_at`: `$this->waiver_signed_at?->toIso8601String()`
  - `annual_gross_salary_chf`: `$this->annual_gross_salary_chf === null ? null : (float) $this->annual_gross_salary_chf`
  - `weekly_contractual_minutes`: `$this->weekly_contractual_minutes`
  - `contractual_weekly_minutes`: `$this->weekly_contractual_minutes`
  - `contractual_daily_minutes`: `$this->dailyContractualMinutes()`
  - `swiss_max_weekly_legal_minutes`: `$this->swiss_max_weekly_legal_minutes`
  - `is_cross_border_commuter`: `$this->is_cross_border_commuter`
  - `telework_max_percentage`: `(float) $this->telework_max_percentage`
  - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
  - `meal_voucher_min_worked_minutes`: `$this->meal_voucher_min_worked_minutes`
  - `geofencing_required_onsite`: `$this->geofencing_required_onsite`
  - `allow_remote_smart_working`: `$this->allow_remote_smart_working`
  - `auto_deduct_mandatory_break`: `$this->auto_deduct_mandatory_break`
  - `gps_consent_accepted_at`: `$this->gps_consent_accepted_at?->toIso8601String()`
  - `badge_identifier`: `$this->badge_identifier`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/kiosk/clock`

- **Route Name**: `attendance.kiosk.clock`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\TerminalController@kioskClock`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\KioskClockRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `badge_identifier`: `['required', 'string', 'max:120']`
    - `event_type`: `['nullable', Rule::in([ClockEventType::ClockIn->value, ClockEventType::BreakStart->value, ClockEventType::BreakEnd->value, ClockEventType::ClockOut->value])]`
    - `work_mode`: `['nullable', Rule::enum(WorkMode::class)]`
    - `external_id`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse($result, $this->message($result['status'] === 'duplicate' ? 'clock_duplicate' : 'clock_recorded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($result['status'] === 'rejected')`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/manual-entry`

- **Route Name**: `attendance.manual-entry`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ManualEntryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\ManualEntryRequest`
  - `authorize()`: `return Gate::allows('manage', EmployeeAttendanceProfile::class);`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `event_type`: `['required', Rule::in([ClockEventType::ClockIn->value, ClockEventType::ClockOut->value, ClockEventType::BreakStart->value, ClockEventType::BreakEnd->value])]`
    - `occurred_at`: `['required', 'date']`
    - `work_mode`: `['nullable', Rule::enum(WorkMode::class)]`
    - `reason`: `['required', 'string', 'min:5', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\ClockEventResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`
  - `occurred_at_local`: `$this->occurred_at->setTimezone($this->timezone)->toIso8601String()`
  - `timezone`: `$this->timezone`
  - `event_type`: `$this->event_type->value`
  - `work_mode`: `$this->work_mode->value`
  - `channel`: `$this->channel->value`
  - `duration_minutes`: `$this->duration_minutes`
  - `geo_latitude`: `$this->geo_latitude === null ? null : (float) $this->geo_latitude`
  - `geo_longitude`: `$this->geo_longitude === null ? null : (float) $this->geo_longitude`
  - `geo_accuracy_meters`: `$this->geo_accuracy_meters`
  - `virtual_geofence_site_id`: `$this->virtual_geofence_site_id`
  - `is_within_geofence`: `$this->is_within_geofence`
  - `wifi_ssid_matched`: `$this->wifi_ssid_matched`
  - `badge_or_device_identifier`: `$this->badge_or_device_identifier`
  - `is_manual_correction`: `$this->is_manual_correction`
  - `correction_request_id`: `$this->correction_request_id`
  - `anomaly_reason`: `$this->anomaly_reason`
  - `recorded_by_user_id`: `$this->recorded_by_user_id`
  - `ip_address`: `$this->ip_address`
  - `device_info`: `$this->device_info`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\TimesheetResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `seco_regime`: `$this->seco_regime?->value`
  - `work_mode`: `$this->work_mode?->value`
  - `first_clock_in_at`: `$this->first_clock_in_at?->toIso8601String()`
  - `last_clock_out_at`: `$this->last_clock_out_at?->toIso8601String()`
  - `scheduled_minutes`: `$this->scheduled_minutes`
  - `actual_worked_minutes`: `$this->actual_worked_minutes`
  - `break_minutes`: `$this->break_minutes`
  - `mandatory_unpaid_break_deducted_minutes`: `$this->mandatory_unpaid_break_deducted_minutes`
  - `delta_flextime_minutes`: `$this->delta_flextime_minutes`
  - `swiss_ueberstunden_minutes`: `$this->swiss_ueberstunden_minutes`
  - `swiss_ueberzeit_minutes`: `$this->swiss_ueberzeit_minutes`
  - `italian_overtime_minutes`: `$this->italian_overtime_minutes`
  - `approved_overtime_minutes`: `$this->approved_overtime_minutes`
  - `overtime_compensation_mode`: `$this->overtime_compensation_mode?->value`
  - `night_shift_minutes`: `$this->night_shift_minutes`
  - `sunday_holiday_minutes`: `$this->sunday_holiday_minutes`
  - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
  - `compliance_status`: `$this->compliance_status->value`
  - `compliance_anomalies`: `$this->compliance_anomalies ?? []`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `validated_by_user_id`: `$this->validated_by_user_id`
  - `validation_note`: `$this->validation_note`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/presence`

- **Route Name**: `attendance.presence`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\PresenceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\PresenceQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `state`: `['nullable', Rule::in(['working', 'break', 'out'])]`
    - `department_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($presence, $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/profiles`

- **Route Name**: `attendance.profiles.index`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ProfileController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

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

### `GET|HEAD /api/v1/attendance/profiles/{employeeId}`

- **Route Name**: `attendance.profiles.show`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ProfileController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\ProfileResource`
  - `id`: `$this->exists ? $this->id : null`
  - `is_default`: `!$this->exists`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `country_regime`: `$this->jurisdiction->value`
  - `timezone`: `$this->jurisdiction->timezone()`
  - `swiss_seco_regime`: `$this->swiss_seco_regime?->value`
  - `effective_regime`: `$this->effectiveRegime()?->value`
  - `tracking_mode`: `$this->trackingMode()->value`
  - `individual_waiver_signed`: `$this->individual_waiver_signed`
  - `waiver_signed_at`: `$this->waiver_signed_at?->toIso8601String()`
  - `annual_gross_salary_chf`: `$this->annual_gross_salary_chf === null ? null : (float) $this->annual_gross_salary_chf`
  - `weekly_contractual_minutes`: `$this->weekly_contractual_minutes`
  - `contractual_weekly_minutes`: `$this->weekly_contractual_minutes`
  - `contractual_daily_minutes`: `$this->dailyContractualMinutes()`
  - `swiss_max_weekly_legal_minutes`: `$this->swiss_max_weekly_legal_minutes`
  - `is_cross_border_commuter`: `$this->is_cross_border_commuter`
  - `telework_max_percentage`: `(float) $this->telework_max_percentage`
  - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
  - `meal_voucher_min_worked_minutes`: `$this->meal_voucher_min_worked_minutes`
  - `geofencing_required_onsite`: `$this->geofencing_required_onsite`
  - `allow_remote_smart_working`: `$this->allow_remote_smart_working`
  - `auto_deduct_mandatory_break`: `$this->auto_deduct_mandatory_break`
  - `gps_consent_accepted_at`: `$this->gps_consent_accepted_at?->toIso8601String()`
  - `badge_identifier`: `$this->badge_identifier`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/attendance/profiles/{employeeId}`

- **Route Name**: `attendance.profiles.save`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ProfileController@save`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\AttendanceProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['sometimes', Rule::enum(Jurisdiction::class)]`
    - `country_regime`: `['sometimes', Rule::enum(Jurisdiction::class)]`
    - `swiss_seco_regime`: `['nullable', Rule::enum(SecoRegime::class)]`
    - `tracking_mode`: `['sometimes', Rule::enum(TrackingMode::class)]`
    - `individual_waiver_signed`: `['sometimes', 'boolean']`
    - `waiver_signed_at`: `['nullable', 'date']`
    - `annual_gross_salary_chf`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `weekly_contractual_minutes`: `['sometimes', 'integer', 'between:60,3600']`
    - `contractual_weekly_minutes`: `['sometimes', 'integer', 'between:60,3600']`
    - `contractual_daily_minutes`: `['nullable', 'integer', 'between:60,1440']`
    - `swiss_max_weekly_legal_minutes`: `['sometimes', Rule::in([2700, 3000])]`
    - `is_cross_border_commuter`: `['sometimes', 'boolean']`
    - `telework_max_percentage`: `['sometimes', 'numeric', 'between:0,100']`
    - `meal_voucher_eligible`: `['sometimes', 'boolean']`
    - `meal_voucher_min_worked_minutes`: `['sometimes', 'integer', 'between:0,1440']`
    - `geofencing_required_onsite`: `['sometimes', 'boolean']`
    - `allow_remote_smart_working`: `['sometimes', 'boolean']`
    - `auto_deduct_mandatory_break`: `['sometimes', 'boolean']`
    - `gps_consent_accepted_at`: `['nullable', 'date']`
    - `badge_identifier`: `['nullable', 'string', 'max:120', Rule::unique('attendance_employee_profiles', 'badge_identifier')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('employeeId'), 'employee_id')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\ProfileResource`
  - `id`: `$this->exists ? $this->id : null`
  - `is_default`: `!$this->exists`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `country_regime`: `$this->jurisdiction->value`
  - `timezone`: `$this->jurisdiction->timezone()`
  - `swiss_seco_regime`: `$this->swiss_seco_regime?->value`
  - `effective_regime`: `$this->effectiveRegime()?->value`
  - `tracking_mode`: `$this->trackingMode()->value`
  - `individual_waiver_signed`: `$this->individual_waiver_signed`
  - `waiver_signed_at`: `$this->waiver_signed_at?->toIso8601String()`
  - `annual_gross_salary_chf`: `$this->annual_gross_salary_chf === null ? null : (float) $this->annual_gross_salary_chf`
  - `weekly_contractual_minutes`: `$this->weekly_contractual_minutes`
  - `contractual_weekly_minutes`: `$this->weekly_contractual_minutes`
  - `contractual_daily_minutes`: `$this->dailyContractualMinutes()`
  - `swiss_max_weekly_legal_minutes`: `$this->swiss_max_weekly_legal_minutes`
  - `is_cross_border_commuter`: `$this->is_cross_border_commuter`
  - `telework_max_percentage`: `(float) $this->telework_max_percentage`
  - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
  - `meal_voucher_min_worked_minutes`: `$this->meal_voucher_min_worked_minutes`
  - `geofencing_required_onsite`: `$this->geofencing_required_onsite`
  - `allow_remote_smart_working`: `$this->allow_remote_smart_working`
  - `auto_deduct_mandatory_break`: `$this->auto_deduct_mandatory_break`
  - `gps_consent_accepted_at`: `$this->gps_consent_accepted_at?->toIso8601String()`
  - `badge_identifier`: `$this->badge_identifier`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/settings`

- **Route Name**: `attendance.settings.show`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\AttendanceSettingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\AttendanceSettingResource`
  - `id`: `$this->exists ? $this->id : null`
  - `is_default`: `!$this->exists`
  - `default_country_regime`: `$this->default_country_regime->value`
  - `standard_daily_minutes`: `$this->standard_daily_minutes`
  - `standard_weekly_minutes`: `$this->standard_weekly_minutes`
  - `annual_overtime_cap_minutes`: `$this->annual_overtime_cap_minutes`
  - `geofence_enforcement_mode`: `$this->geofence_enforcement_mode->value`
  - `gps_privacy_disclosure_key`: `$this->gps_privacy_disclosure_key`
  - `retention_lock_years`: `$this->retention_lock_years`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/attendance/settings`

- **Route Name**: `attendance.settings.update`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\AttendanceSettingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\AttendanceSettingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `default_country_regime`: `['sometimes', Rule::enum(Jurisdiction::class)]`
    - `standard_daily_minutes`: `['sometimes', 'integer', 'between:60,1440']`
    - `standard_weekly_minutes`: `['sometimes', 'integer', 'between:60,3600']`
    - `annual_overtime_cap_minutes`: `['sometimes', 'integer', 'between:0,60000']`
    - `geofence_enforcement_mode`: `['sometimes', Rule::enum(GeofenceEnforcementMode::class)]`
    - `gps_privacy_disclosure_key`: `['sometimes', 'string', 'max:120']`
    - `retention_lock_years`: `['sometimes', 'integer', 'min:' . RetentionPolicyService::MINIMUM_RETENTION_YEARS, 'max:50']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\AttendanceSettingResource`
  - `id`: `$this->exists ? $this->id : null`
  - `is_default`: `!$this->exists`
  - `default_country_regime`: `$this->default_country_regime->value`
  - `standard_daily_minutes`: `$this->standard_daily_minutes`
  - `standard_weekly_minutes`: `$this->standard_weekly_minutes`
  - `annual_overtime_cap_minutes`: `$this->annual_overtime_cap_minutes`
  - `geofence_enforcement_mode`: `$this->geofence_enforcement_mode->value`
  - `gps_privacy_disclosure_key`: `$this->gps_privacy_disclosure_key`
  - `retention_lock_years`: `$this->retention_lock_years`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/simplified-daily`

- **Route Name**: `attendance.simplified-daily`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ClockController@simplifiedDaily`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `channel` (default: `ClockChannel::Web->value`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\SimplifiedDailyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `work_date`: `['required', 'date_format:Y-m-d']`
    - `duration_minutes`: `['required', 'integer', 'min:0', 'max:1440']`
    - `work_mode`: `['required', Rule::enum(WorkMode::class)]`
    - `channel`: `['nullable', Rule::in([ClockChannel::Web->value, ClockChannel::MobileApp->value])]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\ClockEventResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`
  - `occurred_at_local`: `$this->occurred_at->setTimezone($this->timezone)->toIso8601String()`
  - `timezone`: `$this->timezone`
  - `event_type`: `$this->event_type->value`
  - `work_mode`: `$this->work_mode->value`
  - `channel`: `$this->channel->value`
  - `duration_minutes`: `$this->duration_minutes`
  - `geo_latitude`: `$this->geo_latitude === null ? null : (float) $this->geo_latitude`
  - `geo_longitude`: `$this->geo_longitude === null ? null : (float) $this->geo_longitude`
  - `geo_accuracy_meters`: `$this->geo_accuracy_meters`
  - `virtual_geofence_site_id`: `$this->virtual_geofence_site_id`
  - `is_within_geofence`: `$this->is_within_geofence`
  - `wifi_ssid_matched`: `$this->wifi_ssid_matched`
  - `badge_or_device_identifier`: `$this->badge_or_device_identifier`
  - `is_manual_correction`: `$this->is_manual_correction`
  - `correction_request_id`: `$this->correction_request_id`
  - `anomaly_reason`: `$this->anomaly_reason`
  - `recorded_by_user_id`: `$this->recorded_by_user_id`
  - `ip_address`: `$this->ip_address`
  - `device_info`: `$this->device_info`
  - `notes`: `$this->notes`
  - `status`: `$this->status->value`
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\TimesheetResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `seco_regime`: `$this->seco_regime?->value`
  - `work_mode`: `$this->work_mode?->value`
  - `first_clock_in_at`: `$this->first_clock_in_at?->toIso8601String()`
  - `last_clock_out_at`: `$this->last_clock_out_at?->toIso8601String()`
  - `scheduled_minutes`: `$this->scheduled_minutes`
  - `actual_worked_minutes`: `$this->actual_worked_minutes`
  - `break_minutes`: `$this->break_minutes`
  - `mandatory_unpaid_break_deducted_minutes`: `$this->mandatory_unpaid_break_deducted_minutes`
  - `delta_flextime_minutes`: `$this->delta_flextime_minutes`
  - `swiss_ueberstunden_minutes`: `$this->swiss_ueberstunden_minutes`
  - `swiss_ueberzeit_minutes`: `$this->swiss_ueberzeit_minutes`
  - `italian_overtime_minutes`: `$this->italian_overtime_minutes`
  - `approved_overtime_minutes`: `$this->approved_overtime_minutes`
  - `overtime_compensation_mode`: `$this->overtime_compensation_mode?->value`
  - `night_shift_minutes`: `$this->night_shift_minutes`
  - `sunday_holiday_minutes`: `$this->sunday_holiday_minutes`
  - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
  - `compliance_status`: `$this->compliance_status->value`
  - `compliance_anomalies`: `$this->compliance_anomalies ?? []`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `validated_by_user_id`: `$this->validated_by_user_id`
  - `validation_note`: `$this->validation_note`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/sites`

- **Route Name**: `attendance.sites`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ClockController@sites`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\GeofenceSiteResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `address`: `$this->address`
  - `country_code`: `$this->country_code`
  - `latitude`: `(float) $this->latitude`
  - `longitude`: `(float) $this->longitude`
  - `radius_meters`: `$this->radius_meters`
  - `allowed_wifi_ssids`: `$this->allowed_wifi_ssids ?? []`
  - `has_kiosk_token`: `$this->hasKioskToken()`
  - `kiosk_token_issued_at`: `$this->kiosk_token_issued_at?->toIso8601String()`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/status`

- **Route Name**: `attendance.status`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\ClockController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\AttendanceStatusResource`
  - `employee`: `new EmployeeSummaryResource($status['employee'])`
  - `profile`: `new ProfileResource($status['profile'])`
  - `settings`: `new AttendanceSettingResource($status['settings'])`
  - `state`: `$status['state']`
  - `work_mode`: `$status['work_mode']?->value`
  - `work_date`: `$status['work_date']`
  - `shift_started_at`: `$status['shift_started_at']`
  - `current_interval_started_at`: `$status['current_interval_started_at']`
  - `closed_worked_minutes`: `$status['closed_worked_minutes']`
  - `live_worked_minutes`: `$status['live_worked_minutes']`
  - `break_minutes`: `$status['break_minutes']`
  - `required_break_minutes`: `$status['required_break_minutes']`
  - `remaining_break_minutes`: `$status['remaining_break_minutes']`
  - `allowed_actions`: `$status['allowed_actions']`
  - `seco_regime`: `$status['seco_regime']`
  - `simplified_entry`: `$status['simplified_entry']`
  - `events`: `ClockEventResource::collection($status['events'])`
  - `timesheet`: `$status['timesheet'] === null ? null : new TimesheetResource($status['timesheet'])`
  - `time_bank`: `new TimeBankLedgerResource($status['time_bank'])`
  - `meal_vouchers_month`: `$status['meal_vouchers_month']`
  - `telework`: `$status['telework']`
  - `geofencing_required_onsite`: `$status['geofencing_required_onsite']`
  - `sites`: `GeofenceSiteResource::collection($status['sites'])`
  - `server_time`: `$status['server_time']`
  - `timezone`: `$status['timezone']`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\ProfileResource`**:
    - `id`: `$this->exists ? $this->id : null`
    - `is_default`: `!$this->exists`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `country_regime`: `$this->jurisdiction->value`
    - `timezone`: `$this->jurisdiction->timezone()`
    - `swiss_seco_regime`: `$this->swiss_seco_regime?->value`
    - `effective_regime`: `$this->effectiveRegime()?->value`
    - `tracking_mode`: `$this->trackingMode()->value`
    - `individual_waiver_signed`: `$this->individual_waiver_signed`
    - `waiver_signed_at`: `$this->waiver_signed_at?->toIso8601String()`
    - `annual_gross_salary_chf`: `$this->annual_gross_salary_chf === null ? null : (float) $this->annual_gross_salary_chf`
    - `weekly_contractual_minutes`: `$this->weekly_contractual_minutes`
    - `contractual_weekly_minutes`: `$this->weekly_contractual_minutes`
    - `contractual_daily_minutes`: `$this->dailyContractualMinutes()`
    - `swiss_max_weekly_legal_minutes`: `$this->swiss_max_weekly_legal_minutes`
    - `is_cross_border_commuter`: `$this->is_cross_border_commuter`
    - `telework_max_percentage`: `(float) $this->telework_max_percentage`
    - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
    - `meal_voucher_min_worked_minutes`: `$this->meal_voucher_min_worked_minutes`
    - `geofencing_required_onsite`: `$this->geofencing_required_onsite`
    - `allow_remote_smart_working`: `$this->allow_remote_smart_working`
    - `auto_deduct_mandatory_break`: `$this->auto_deduct_mandatory_break`
    - `gps_consent_accepted_at`: `$this->gps_consent_accepted_at?->toIso8601String()`
    - `badge_identifier`: `$this->badge_identifier`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\AttendanceSettingResource`**:
    - `id`: `$this->exists ? $this->id : null`
    - `is_default`: `!$this->exists`
    - `default_country_regime`: `$this->default_country_regime->value`
    - `standard_daily_minutes`: `$this->standard_daily_minutes`
    - `standard_weekly_minutes`: `$this->standard_weekly_minutes`
    - `annual_overtime_cap_minutes`: `$this->annual_overtime_cap_minutes`
    - `geofence_enforcement_mode`: `$this->geofence_enforcement_mode->value`
    - `gps_privacy_disclosure_key`: `$this->gps_privacy_disclosure_key`
    - `retention_lock_years`: `$this->retention_lock_years`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\ClockEventResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `occurred_at_local`: `$this->occurred_at->setTimezone($this->timezone)->toIso8601String()`
    - `timezone`: `$this->timezone`
    - `event_type`: `$this->event_type->value`
    - `work_mode`: `$this->work_mode->value`
    - `channel`: `$this->channel->value`
    - `duration_minutes`: `$this->duration_minutes`
    - `geo_latitude`: `$this->geo_latitude === null ? null : (float) $this->geo_latitude`
    - `geo_longitude`: `$this->geo_longitude === null ? null : (float) $this->geo_longitude`
    - `geo_accuracy_meters`: `$this->geo_accuracy_meters`
    - `virtual_geofence_site_id`: `$this->virtual_geofence_site_id`
    - `is_within_geofence`: `$this->is_within_geofence`
    - `wifi_ssid_matched`: `$this->wifi_ssid_matched`
    - `badge_or_device_identifier`: `$this->badge_or_device_identifier`
    - `is_manual_correction`: `$this->is_manual_correction`
    - `correction_request_id`: `$this->correction_request_id`
    - `anomaly_reason`: `$this->anomaly_reason`
    - `recorded_by_user_id`: `$this->recorded_by_user_id`
    - `ip_address`: `$this->ip_address`
    - `device_info`: `$this->device_info`
    - `notes`: `$this->notes`
    - `status`: `$this->status->value`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\TimesheetResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `seco_regime`: `$this->seco_regime?->value`
    - `work_mode`: `$this->work_mode?->value`
    - `first_clock_in_at`: `$this->first_clock_in_at?->toIso8601String()`
    - `last_clock_out_at`: `$this->last_clock_out_at?->toIso8601String()`
    - `scheduled_minutes`: `$this->scheduled_minutes`
    - `actual_worked_minutes`: `$this->actual_worked_minutes`
    - `break_minutes`: `$this->break_minutes`
    - `mandatory_unpaid_break_deducted_minutes`: `$this->mandatory_unpaid_break_deducted_minutes`
    - `delta_flextime_minutes`: `$this->delta_flextime_minutes`
    - `swiss_ueberstunden_minutes`: `$this->swiss_ueberstunden_minutes`
    - `swiss_ueberzeit_minutes`: `$this->swiss_ueberzeit_minutes`
    - `italian_overtime_minutes`: `$this->italian_overtime_minutes`
    - `approved_overtime_minutes`: `$this->approved_overtime_minutes`
    - `overtime_compensation_mode`: `$this->overtime_compensation_mode?->value`
    - `night_shift_minutes`: `$this->night_shift_minutes`
    - `sunday_holiday_minutes`: `$this->sunday_holiday_minutes`
    - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
    - `compliance_status`: `$this->compliance_status->value`
    - `compliance_anomalies`: `$this->compliance_anomalies ?? []`
    - `status`: `$this->status->value`
    - `validated_at`: `$this->validated_at?->toIso8601String()`
    - `validated_by_user_id`: `$this->validated_by_user_id`
    - `validation_note`: `$this->validation_note`
    - `closed_at`: `$this->closed_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\TimeBankLedgerResource`**:
    - `employee_id`: `$this->employee_id`
    - `gleitzeit_balance_minutes`: `$this->gleitzeit_balance_minutes`
    - `ueberzeit_arg_balance_minutes`: `$this->ueberzeit_arg_balance_minutes`
    - `ytd_year`: `$this->ytd_year`
    - `telework_days_ytd`: `$this->telework_days_ytd`
    - `total_working_days_ytd`: `$this->total_working_days_ytd`
    - `telework_percentage_ytd`: `(float) $this->telework_percentage_ytd`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\GeofenceSiteResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `code`: `$this->code`
    - `address`: `$this->address`
    - `country_code`: `$this->country_code`
    - `latitude`: `(float) $this->latitude`
    - `longitude`: `(float) $this->longitude`
    - `radius_meters`: `$this->radius_meters`
    - `allowed_wifi_ssids`: `$this->allowed_wifi_ssids ?? []`
    - `has_kiosk_token`: `$this->hasKioskToken()`
    - `kiosk_token_issued_at`: `$this->kiosk_token_issued_at?->toIso8601String()`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/terminals/events`

- **Route Name**: `attendance.terminals.events`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\TerminalController@events`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\TerminalEventsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `events`: `['required', 'array', 'min:1', 'max:500']`
    - `events.*.external_id`: `['nullable', 'string', 'max:80']`
    - `events.*.badge_identifier`: `['required', 'string', 'max:120']`
    - `events.*.event_type`: `['nullable', Rule::in([ClockEventType::ClockIn->value, ClockEventType::BreakStart->value, ClockEventType::BreakEnd->value, ClockEventType::ClockOut->value])]`
    - `events.*.occurred_at`: `['nullable', 'date']`
    - `events.*.work_mode`: `['nullable', Rule::enum(WorkMode::class)]`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse($results, __('attendance_tracking.messages.terminal_processed'), 200, ['accepted' => count(array_filter($results, static fn(array $result): bool => $result['status'] === 'accepted')), 'duplicates' => count(array_filter($results, static fn(array $result): bool => $result['status'] === 'duplicate')), 'rejected' => count(array_filter($results, static fn(array $result): bool => $result['status'] === 'rejected'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/time-bank/{employeeId}`

- **Route Name**: `attendance.time-bank`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\TimesheetController@timeBank`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\TimeBankStatusResource`
  - `employee`: `new EmployeeSummaryResource($status['employee'])`
  - `ledger`: `new TimeBankLedgerResource($status['ledger'])`
  - `transactions`: `TimeBankTransactionResource::collection($status['transactions'])`
  - `meal_vouchers_month`: `$status['meal_vouchers_month']`
  - `telework`: `$status['telework']`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\TimeBankLedgerResource`**:
    - `employee_id`: `$this->employee_id`
    - `gleitzeit_balance_minutes`: `$this->gleitzeit_balance_minutes`
    - `ueberzeit_arg_balance_minutes`: `$this->ueberzeit_arg_balance_minutes`
    - `ytd_year`: `$this->ytd_year`
    - `telework_days_ytd`: `$this->telework_days_ytd`
    - `total_working_days_ytd`: `$this->total_working_days_ytd`
    - `telework_percentage_ytd`: `(float) $this->telework_percentage_ytd`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\TimeBankTransactionResource`**:
    - `id`: `$this->id`
    - `daily_attendance_timesheet_id`: `$this->daily_attendance_timesheet_id`
    - `monthly_closure_id`: `$this->monthly_closure_id`
    - `bucket`: `$this->bucket->value`
    - `type`: `$this->type->value`
    - `minutes`: `$this->minutes`
    - `balance_after_minutes`: `$this->balance_after_minutes`
    - `effective_date`: `$this->effective_date->format('Y-m-d')`
    - `reason_code`: `$this->reason_code`
    - `reference_type`: `$this->reference_type`
    - `reference_id`: `$this->reference_id`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/time-bank/{employeeId}/adjustments`

- **Route Name**: `attendance.time-bank.adjustments`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\TimesheetController@adjustTimeBank`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\TimeBankAdjustmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bucket`: `['sometimes', Rule::enum(TimeBankBucket::class)]`
    - `type`: `['sometimes', Rule::in([TimeBankTransactionType::Accrual->value, TimeBankTransactionType::Usage->value, TimeBankTransactionType::PayrollPayout->value, TimeBankTransactionType::ManualAdjustment->value, TimeBankTransactionType::MonthlyClose->value])]`
    - `minutes_delta`: `['required', 'integer', 'not_in:0', 'between:-60000,60000']`
    - `entry_date`: `['sometimes', 'date_format:Y-m-d']`
    - `reason`: `['required', 'string', 'max:60']`
    - `notes`: `['nullable', 'string', 'max:1000']`
    - `reference_type`: `['nullable', 'string', 'max:60']`
    - `reference_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\TimeBankTransactionResource`
  - `id`: `$this->id`
  - `daily_attendance_timesheet_id`: `$this->daily_attendance_timesheet_id`
  - `monthly_closure_id`: `$this->monthly_closure_id`
  - `bucket`: `$this->bucket->value`
  - `type`: `$this->type->value`
  - `minutes`: `$this->minutes`
  - `balance_after_minutes`: `$this->balance_after_minutes`
  - `effective_date`: `$this->effective_date->format('Y-m-d')`
  - `reason_code`: `$this->reason_code`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `notes`: `$this->notes`
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\TimeBankLedgerResource`
  - `employee_id`: `$this->employee_id`
  - `gleitzeit_balance_minutes`: `$this->gleitzeit_balance_minutes`
  - `ueberzeit_arg_balance_minutes`: `$this->ueberzeit_arg_balance_minutes`
  - `ytd_year`: `$this->ytd_year`
  - `telework_days_ytd`: `$this->telework_days_ytd`
  - `total_working_days_ytd`: `$this->total_working_days_ytd`
  - `telework_percentage_ytd`: `(float) $this->telework_percentage_ytd`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/time-bank/{employeeId}/ledger`

- **Route Name**: `attendance.time-bank.ledger`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\TimesheetController@timeBankLedger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\TimeBankLedgerFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bucket`: `['nullable', Rule::enum(TimeBankBucket::class)]`
    - `type`: `['nullable', Rule::enum(TimeBankTransactionType::class)]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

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

### `GET|HEAD /api/v1/attendance/timesheets/daily/{workDate}`

- **Route Name**: `attendance.timesheets.daily`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\TimesheetController@daily`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: `workDate`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\DailyAttendanceDetailsResource`
  - `work_date`: `$payload['work_date']`
  - `employee`: `new EmployeeSummaryResource($payload['employee'])`
  - `profile`: `new ProfileResource($payload['profile'])`
  - `timesheet`: `$payload['timesheet'] === null ? null : new TimesheetResource($payload['timesheet'])`
  - `events`: `ClockEventResource::collection($payload['events'])`
  - `corrections`: `CorrectionResource::collection($payload['corrections'])`
  - `audit_logs`: `TimeEntryAuditLogResource::collection($payload['audit_logs'])`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\ProfileResource`**:
    - `id`: `$this->exists ? $this->id : null`
    - `is_default`: `!$this->exists`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `country_regime`: `$this->jurisdiction->value`
    - `timezone`: `$this->jurisdiction->timezone()`
    - `swiss_seco_regime`: `$this->swiss_seco_regime?->value`
    - `effective_regime`: `$this->effectiveRegime()?->value`
    - `tracking_mode`: `$this->trackingMode()->value`
    - `individual_waiver_signed`: `$this->individual_waiver_signed`
    - `waiver_signed_at`: `$this->waiver_signed_at?->toIso8601String()`
    - `annual_gross_salary_chf`: `$this->annual_gross_salary_chf === null ? null : (float) $this->annual_gross_salary_chf`
    - `weekly_contractual_minutes`: `$this->weekly_contractual_minutes`
    - `contractual_weekly_minutes`: `$this->weekly_contractual_minutes`
    - `contractual_daily_minutes`: `$this->dailyContractualMinutes()`
    - `swiss_max_weekly_legal_minutes`: `$this->swiss_max_weekly_legal_minutes`
    - `is_cross_border_commuter`: `$this->is_cross_border_commuter`
    - `telework_max_percentage`: `(float) $this->telework_max_percentage`
    - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
    - `meal_voucher_min_worked_minutes`: `$this->meal_voucher_min_worked_minutes`
    - `geofencing_required_onsite`: `$this->geofencing_required_onsite`
    - `allow_remote_smart_working`: `$this->allow_remote_smart_working`
    - `auto_deduct_mandatory_break`: `$this->auto_deduct_mandatory_break`
    - `gps_consent_accepted_at`: `$this->gps_consent_accepted_at?->toIso8601String()`
    - `badge_identifier`: `$this->badge_identifier`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\TimesheetResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `seco_regime`: `$this->seco_regime?->value`
    - `work_mode`: `$this->work_mode?->value`
    - `first_clock_in_at`: `$this->first_clock_in_at?->toIso8601String()`
    - `last_clock_out_at`: `$this->last_clock_out_at?->toIso8601String()`
    - `scheduled_minutes`: `$this->scheduled_minutes`
    - `actual_worked_minutes`: `$this->actual_worked_minutes`
    - `break_minutes`: `$this->break_minutes`
    - `mandatory_unpaid_break_deducted_minutes`: `$this->mandatory_unpaid_break_deducted_minutes`
    - `delta_flextime_minutes`: `$this->delta_flextime_minutes`
    - `swiss_ueberstunden_minutes`: `$this->swiss_ueberstunden_minutes`
    - `swiss_ueberzeit_minutes`: `$this->swiss_ueberzeit_minutes`
    - `italian_overtime_minutes`: `$this->italian_overtime_minutes`
    - `approved_overtime_minutes`: `$this->approved_overtime_minutes`
    - `overtime_compensation_mode`: `$this->overtime_compensation_mode?->value`
    - `night_shift_minutes`: `$this->night_shift_minutes`
    - `sunday_holiday_minutes`: `$this->sunday_holiday_minutes`
    - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
    - `compliance_status`: `$this->compliance_status->value`
    - `compliance_anomalies`: `$this->compliance_anomalies ?? []`
    - `status`: `$this->status->value`
    - `validated_at`: `$this->validated_at?->toIso8601String()`
    - `validated_by_user_id`: `$this->validated_by_user_id`
    - `validation_note`: `$this->validation_note`
    - `closed_at`: `$this->closed_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\ClockEventResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `occurred_at_local`: `$this->occurred_at->setTimezone($this->timezone)->toIso8601String()`
    - `timezone`: `$this->timezone`
    - `event_type`: `$this->event_type->value`
    - `work_mode`: `$this->work_mode->value`
    - `channel`: `$this->channel->value`
    - `duration_minutes`: `$this->duration_minutes`
    - `geo_latitude`: `$this->geo_latitude === null ? null : (float) $this->geo_latitude`
    - `geo_longitude`: `$this->geo_longitude === null ? null : (float) $this->geo_longitude`
    - `geo_accuracy_meters`: `$this->geo_accuracy_meters`
    - `virtual_geofence_site_id`: `$this->virtual_geofence_site_id`
    - `is_within_geofence`: `$this->is_within_geofence`
    - `wifi_ssid_matched`: `$this->wifi_ssid_matched`
    - `badge_or_device_identifier`: `$this->badge_or_device_identifier`
    - `is_manual_correction`: `$this->is_manual_correction`
    - `correction_request_id`: `$this->correction_request_id`
    - `anomaly_reason`: `$this->anomaly_reason`
    - `recorded_by_user_id`: `$this->recorded_by_user_id`
    - `ip_address`: `$this->ip_address`
    - `device_info`: `$this->device_info`
    - `notes`: `$this->notes`
    - `status`: `$this->status->value`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\CorrectionResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `requested_event_type`: `$this->requested_event_type->value`
    - `requested_timestamp`: `$this->requested_timestamp?->toIso8601String()`
    - `requested_duration_minutes`: `$this->requested_duration_minutes`
    - `requested_work_mode`: `$this->requested_work_mode->value`
    - `reason_code`: `$this->reason_code->value`
    - `notes`: `$this->notes`
    - `status`: `$this->status->value`
    - `requested_by_user_id`: `$this->requested_by_user_id`
    - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
    - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
    - `rejection_reason`: `$this->rejection_reason`
    - `resulting_event_id`: `$this->resulting_event_id`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\TimeEntryAuditLogResource`**:
    - `id`: `$this->id`
    - `time_entry_id`: `$this->time_entry_id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `action`: `$this->action->value`
    - `old_values`: `$this->old_values`
    - `new_values`: `$this->new_values`
    - `reason`: `$this->reason`
    - `performed_by_user_id`: `$this->performed_by_user_id`
    - `performed_at`: `$this->performed_at->toIso8601String()`
    - `ip_address`: `$this->ip_address`
    - `user_agent`: `$this->user_agent`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attendance/timesheets/monthly`

- **Route Name**: `attendance.timesheets.monthly`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\TimesheetController@monthly`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\PeriodQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `employee_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::enum(Jurisdiction::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\MonthlyTimesheetResource`
  - `employee`: `new EmployeeSummaryResource($grid['employee'])`
  - `profile`: `new ProfileResource($grid['profile'])`
  - `year`: `$grid['year']`
  - `month`: `$grid['month']`
  - `days`: `array_map(static fn(array $day): array => ['date' => $day['date'], 'weekday' => $day['weekday'], 'is_holiday' => $day['is_holiday'], 'is_weekend' => $day['is_weekend'], 'is_absent' => $day['is_absent'], 'scheduled_minutes' => $day['scheduled_minutes'], 'timesheet' => $day['timesheet'] === null ? null : new TimesheetResource($day['timesheet']), 'events' => ClockEventResource::collection($day['events']), 'pending_corrections' => CorrectionResource::collection($day['pending_corrections'])], $grid['days'])`
  - `totals`: `$grid['totals']`
  - `time_bank`: `new TimeBankLedgerResource($grid['time_bank'])`
  - `closure`: `$grid['closure'] === null ? null : new ClosureResource($grid['closure'])`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\ProfileResource`**:
    - `id`: `$this->exists ? $this->id : null`
    - `is_default`: `!$this->exists`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `country_regime`: `$this->jurisdiction->value`
    - `timezone`: `$this->jurisdiction->timezone()`
    - `swiss_seco_regime`: `$this->swiss_seco_regime?->value`
    - `effective_regime`: `$this->effectiveRegime()?->value`
    - `tracking_mode`: `$this->trackingMode()->value`
    - `individual_waiver_signed`: `$this->individual_waiver_signed`
    - `waiver_signed_at`: `$this->waiver_signed_at?->toIso8601String()`
    - `annual_gross_salary_chf`: `$this->annual_gross_salary_chf === null ? null : (float) $this->annual_gross_salary_chf`
    - `weekly_contractual_minutes`: `$this->weekly_contractual_minutes`
    - `contractual_weekly_minutes`: `$this->weekly_contractual_minutes`
    - `contractual_daily_minutes`: `$this->dailyContractualMinutes()`
    - `swiss_max_weekly_legal_minutes`: `$this->swiss_max_weekly_legal_minutes`
    - `is_cross_border_commuter`: `$this->is_cross_border_commuter`
    - `telework_max_percentage`: `(float) $this->telework_max_percentage`
    - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
    - `meal_voucher_min_worked_minutes`: `$this->meal_voucher_min_worked_minutes`
    - `geofencing_required_onsite`: `$this->geofencing_required_onsite`
    - `allow_remote_smart_working`: `$this->allow_remote_smart_working`
    - `auto_deduct_mandatory_break`: `$this->auto_deduct_mandatory_break`
    - `gps_consent_accepted_at`: `$this->gps_consent_accepted_at?->toIso8601String()`
    - `badge_identifier`: `$this->badge_identifier`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\ClockEventResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `occurred_at_local`: `$this->occurred_at->setTimezone($this->timezone)->toIso8601String()`
    - `timezone`: `$this->timezone`
    - `event_type`: `$this->event_type->value`
    - `work_mode`: `$this->work_mode->value`
    - `channel`: `$this->channel->value`
    - `duration_minutes`: `$this->duration_minutes`
    - `geo_latitude`: `$this->geo_latitude === null ? null : (float) $this->geo_latitude`
    - `geo_longitude`: `$this->geo_longitude === null ? null : (float) $this->geo_longitude`
    - `geo_accuracy_meters`: `$this->geo_accuracy_meters`
    - `virtual_geofence_site_id`: `$this->virtual_geofence_site_id`
    - `is_within_geofence`: `$this->is_within_geofence`
    - `wifi_ssid_matched`: `$this->wifi_ssid_matched`
    - `badge_or_device_identifier`: `$this->badge_or_device_identifier`
    - `is_manual_correction`: `$this->is_manual_correction`
    - `correction_request_id`: `$this->correction_request_id`
    - `anomaly_reason`: `$this->anomaly_reason`
    - `recorded_by_user_id`: `$this->recorded_by_user_id`
    - `ip_address`: `$this->ip_address`
    - `device_info`: `$this->device_info`
    - `notes`: `$this->notes`
    - `status`: `$this->status->value`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\CorrectionResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `requested_event_type`: `$this->requested_event_type->value`
    - `requested_timestamp`: `$this->requested_timestamp?->toIso8601String()`
    - `requested_duration_minutes`: `$this->requested_duration_minutes`
    - `requested_work_mode`: `$this->requested_work_mode->value`
    - `reason_code`: `$this->reason_code->value`
    - `notes`: `$this->notes`
    - `status`: `$this->status->value`
    - `requested_by_user_id`: `$this->requested_by_user_id`
    - `reviewed_by_user_id`: `$this->reviewed_by_user_id`
    - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
    - `rejection_reason`: `$this->rejection_reason`
    - `resulting_event_id`: `$this->resulting_event_id`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\TimesheetResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
    - `work_date`: `$this->work_date->format('Y-m-d')`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `seco_regime`: `$this->seco_regime?->value`
    - `work_mode`: `$this->work_mode?->value`
    - `first_clock_in_at`: `$this->first_clock_in_at?->toIso8601String()`
    - `last_clock_out_at`: `$this->last_clock_out_at?->toIso8601String()`
    - `scheduled_minutes`: `$this->scheduled_minutes`
    - `actual_worked_minutes`: `$this->actual_worked_minutes`
    - `break_minutes`: `$this->break_minutes`
    - `mandatory_unpaid_break_deducted_minutes`: `$this->mandatory_unpaid_break_deducted_minutes`
    - `delta_flextime_minutes`: `$this->delta_flextime_minutes`
    - `swiss_ueberstunden_minutes`: `$this->swiss_ueberstunden_minutes`
    - `swiss_ueberzeit_minutes`: `$this->swiss_ueberzeit_minutes`
    - `italian_overtime_minutes`: `$this->italian_overtime_minutes`
    - `approved_overtime_minutes`: `$this->approved_overtime_minutes`
    - `overtime_compensation_mode`: `$this->overtime_compensation_mode?->value`
    - `night_shift_minutes`: `$this->night_shift_minutes`
    - `sunday_holiday_minutes`: `$this->sunday_holiday_minutes`
    - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
    - `compliance_status`: `$this->compliance_status->value`
    - `compliance_anomalies`: `$this->compliance_anomalies ?? []`
    - `status`: `$this->status->value`
    - `validated_at`: `$this->validated_at?->toIso8601String()`
    - `validated_by_user_id`: `$this->validated_by_user_id`
    - `validation_note`: `$this->validation_note`
    - `closed_at`: `$this->closed_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\TimeBankLedgerResource`**:
    - `employee_id`: `$this->employee_id`
    - `gleitzeit_balance_minutes`: `$this->gleitzeit_balance_minutes`
    - `ueberzeit_arg_balance_minutes`: `$this->ueberzeit_arg_balance_minutes`
    - `ytd_year`: `$this->ytd_year`
    - `telework_days_ytd`: `$this->telework_days_ytd`
    - `total_working_days_ytd`: `$this->total_working_days_ytd`
    - `telework_percentage_ytd`: `(float) $this->telework_percentage_ytd`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\ClosureResource`**:
    - `id`: `$this->id`
    - `employee_id`: `$this->employee_id`
    - `year`: `$this->year`
    - `month`: `$this->month`
    - `jurisdiction`: `$this->jurisdiction->value`
    - `totals`: `$this->totals`
    - `payroll_payload`: `$this->payroll_payload`
    - `closed_by_user_id`: `$this->closed_by_user_id`
    - `closed_at`: `$this->closed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/timesheets/monthly-close`

- **Route Name**: `attendance.timesheets.monthly-close`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\TimesheetController@monthlyClose`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\MonthlyCloseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`
    - `employee_ids`: `['nullable', 'array', 'min:1', 'max:1000']`
    - `employee_ids.*`: `['uuid', 'distinct']`
    - `default_mode`: `['nullable', Rule::enum(OvertimeCompensationMode::class)]`
    - `allocations`: `['nullable', 'array', 'max:1000']`
    - `allocations.*.employee_id`: `['required', 'uuid', 'distinct']`
    - `allocations.*.mode`: `['required', Rule::enum(OvertimeCompensationMode::class)]`
    - `allocations.*.approved_minutes`: `['nullable', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message($result['blocked'] === [] ? 'month_closed' : 'month_closed_partially'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attendance/timesheets/{id}/validate`

- **Route Name**: `attendance.timesheets.validate`
- **Action**: `Modules\AttendanceTracking\Http\Controllers\TimesheetController@validateDay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:attendance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AttendanceTracking\Http\Requests\ValidateTimesheetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AttendanceTracking\Http\Resources\TimesheetResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee', fn(): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee))`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `seco_regime`: `$this->seco_regime?->value`
  - `work_mode`: `$this->work_mode?->value`
  - `first_clock_in_at`: `$this->first_clock_in_at?->toIso8601String()`
  - `last_clock_out_at`: `$this->last_clock_out_at?->toIso8601String()`
  - `scheduled_minutes`: `$this->scheduled_minutes`
  - `actual_worked_minutes`: `$this->actual_worked_minutes`
  - `break_minutes`: `$this->break_minutes`
  - `mandatory_unpaid_break_deducted_minutes`: `$this->mandatory_unpaid_break_deducted_minutes`
  - `delta_flextime_minutes`: `$this->delta_flextime_minutes`
  - `swiss_ueberstunden_minutes`: `$this->swiss_ueberstunden_minutes`
  - `swiss_ueberzeit_minutes`: `$this->swiss_ueberzeit_minutes`
  - `italian_overtime_minutes`: `$this->italian_overtime_minutes`
  - `approved_overtime_minutes`: `$this->approved_overtime_minutes`
  - `overtime_compensation_mode`: `$this->overtime_compensation_mode?->value`
  - `night_shift_minutes`: `$this->night_shift_minutes`
  - `sunday_holiday_minutes`: `$this->sunday_holiday_minutes`
  - `meal_voucher_eligible`: `$this->meal_voucher_eligible`
  - `compliance_status`: `$this->compliance_status->value`
  - `compliance_anomalies`: `$this->compliance_anomalies ?? []`
  - `status`: `$this->status->value`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `validated_by_user_id`: `$this->validated_by_user_id`
  - `validation_note`: `$this->validation_note`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - **Nested Resource `Modules\AttendanceTracking\Http\Resources\EmployeeSummaryResource`**:
    - `id`: `$this->id`
    - `employee_number`: `$this->employee_number`
    - `full_name`: `$this->full_name`
    - `department_id`: `$this->department_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

