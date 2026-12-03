# HCM master data — API contract (issue #170, gaps 1-6)

All routes need `Authorization: Bearer <token>` and `X-Tenant-Id: <tenant uuid>`. Dates are `YYYY-MM-DD`. Responses use the
envelope `{ "success": true, "message": "...", "data": ..., "meta": {...}? }` unless noted. Errors are RFC 7807
(`application/problem+json`, fields `type,title,status,detail,instance`); validation errors are Laravel 422 `{message, errors:{field:[..]}}`.
Frontend texts are served by the API (keys `HCM_MD.*`, seeder `HcmMasterDataFrontendTranslations`). Unverified items are listed at the end.

Existing HR time endpoints (`/api/v1/hr/time/*`, `/api/v1/hr/me/*`) keep their own `{ "data": ... }` envelope (no `success`).

---

## 1. Safety appointments (module HSE) — prefix `/api/v1/hse`

Access: `hse` module. Read: any member. Write: owner, admin, hr, hse.

Roles (`role`): `rspp, rls, fire_safety_officer, first_aid_officer, preposto` (IT and CH tenants) and
`safety_officer_ch, asa_mssl_contact, suva_contact` (CH tenants only; others answer 422).
Required certificate per role: rspp -> `rspp_asl_training`; rls -> none; fire_safety_officer -> `fire_safety_antincendio`;
first_aid_officer -> `first_aid_primo_soccorso`; preposto -> `general_safety_accordo_stato_regioni`;
safety_officer_ch and asa_mssl_contact -> `sibe_ekas_training`; suva_contact -> `suva_psa_training`.

| Method | Path | Notes |
|---|---|---|
| GET | `/appointments?employee_id&role&active=1&lacking_certificate=1` | `active` = valid today; `lacking_certificate` = active and without a valid required certificate |
| POST | `/appointments` | 201 |
| PUT | `/appointments/{id}` | only `valid_from, valid_to, appointing_document_reference, document_id, notes`; `employee_id` and `role` are refused |
| POST | `/appointments/{id}/revoke` | sets `revoked_at` |

POST body: `{ "employee_id": uuid, "role": "first_aid_officer", "valid_from": "2027-01-01", "valid_to": "2029-12-31"|null, "appointing_document_reference": "Lettera di nomina 12/2027"|null, "document_id": uuid|null, "notes": string|null }`

Appointment object:
```json
{ "id": "uuid", "employee_id": "uuid", "role": "first_aid_officer", "valid_from": "2027-01-01", "valid_to": "2029-12-31",
  "appointing_document_reference": "Lettera di nomina 12/2027", "document_id": null, "notes": null, "revoked_at": null,
  "is_active": true, "required_certificate_types": ["first_aid_primo_soccorso"],
  "lacks_valid_certificate": true, "missing_certificate_types": ["first_aid_primo_soccorso"] }
```
422 (problem details): overlapping appointment of the same role, role not allowed in the tenant jurisdiction, window inverted, revoked appointment edited. 404: unknown employee/appointment (also other tenant).
`GET /api/v1/hse/expirations` now also returns `subject_type: "appointment"` items (`label: "appointment_<role>"`) for appointments with `valid_to`; `hse:check-expirations` alerts them at 60/30/7 days and daily once overdue.

---

## 2. Time bank (banca ore) — prefix `/api/v1/hr/time-bank`

The employee is the **user id** (as in `/api/v1/hr/time/*`): `employee_id` = user uuid, omitted = authenticated user.
Read (balance, ledger): own, or owner/admin of the tenant. Write: owner/admin only (403 otherwise). Writes into a closed time period answer **409**. Unknown/foreign user: 404.
Money-like amounts are **minutes** (integers, signed).

| Method | Path | Body / query |
|---|---|---|
| GET | `/balance?employee_id` | |
| GET | `/ledger?employee_id&from&to` | lines newest first |
| POST | `/opening-balance` | `{employee_id, minutes, as_of, reason}` once per employee (else 422 on `minutes`) |
| POST | `/adjustments` | `{employee_id, minutes (non zero, signed), date?, reason (required, min 3)}` |
| POST | `/conversions` | `{employee_id, month: "YYYY-MM"}` converts overtime of rules with `time_bank_eligible=true` |
| POST | `/time-off` | `{employee_id, date, minutes>0, reason?}` 422 on `minutes` when the balance is too low |
| PUT | `/settings/{employeeId}` | `{cap_minutes: int|null, expiry_months: int|null}` (both keys required, null removes the limit) |

Balance (`data`):
```json
{ "employee_id": "uuid", "balance_minutes": 135, "ledger_minutes": 135, "expired_minutes": 0,
  "expiring": [ { "minutes": 30, "expires_on": "2026-12-06" } ], "cap_minutes": null, "expiry_months": 1 }
```
`balance_minutes` already excludes credits that expired and were not consumed. Debits consume the credit expiring first.

Ledger line:
```json
{ "id": "uuid", "employee_id": "uuid", "entry_type": "overtime_credit", "minutes": 45, "hours": 0.75, "effective_date": "2026-11-06",
  "expires_on": "2026-12-06", "source_key": "overtime:2026-11:OT25", "capped_minutes": 0, "reason": null,
  "actor_id": "uuid", "actor_name": "Admin", "created_at": "2026-11-06T10:00:00+00:00" }
```
`entry_type`: `opening, overtime_credit, time_off_debit, adjustment, expiry` (expiry lines are created by the system, `actor_name: "system"`). Lines are append-only.
Conversion result: `{ "month": "2026-11", "credited_minutes": 90, "capped_minutes": 0, "entries": [ledger line...] }`. Re-running the same month books only an increase; `capped_minutes` is what the employee cap left out.
Overtime rules (`/api/v1/hr/overtime-rules`) accept `time_bank_eligible` (bool) and `time_bank_credit_percent` (decimal 0-500, default 100).

---

## 3. Multi-step leave approval — prefix `/api/v1/leave-management`

Module `leave_management` (any member reaches the routes; authority is checked per endpoint).
New status `in_approval` on `LeaveRequest.status` (some steps approved, more pending); it behaves like `pending_approval` everywhere (calendar, overlap, staffing, reject, cancel). The balance moves only on the final approval.
Requests of leave types **without** a configured chain keep the single step flow (`POST requests/{id}/approve|reject`, HR/admin/payroll/department_manager). When the Mod 006 workflow engine takes the request (`workflow_instance_id` set, `is_locked`) no native steps are created.

| Method | Path | Who |
|---|---|---|
| GET | `/approval-chains` | any member |
| POST / PUT `{id}` / DELETE `{id}` | `/approval-chains` | HR/admin (`manageConfiguration`), 403 otherwise |
| GET | `/requests/{id}/approval-steps` | HR/admin, an approver of the request, the requester |
| POST | `/requests/{id}/decisions` | approver of the **current** step or active substitute |
| GET | `/approvals/pending` | steps the user can decide now |
| GET | `/approval-delegations` | own (as delegator or delegate); HR/admin all |
| POST | `/approval-delegations` | self; `delegator_user_id` for others needs HR/admin |
| DELETE | `/approval-delegations/{id}` | delegator or HR/admin |

Chain body: `{ "name": "Vacation chain", "leave_type": "AnnualVacation_Ferie_Ferien", "country": "CH"|"IT"|null, "is_active": true,
"steps": [ { "approver_kind": "line_manager" }, { "approver_kind": "role", "approver_role": "hr", "label": "HR" }, { "approver_kind": "user", "approver_user_id": "uuid" } ] }`
1 to 3 steps. `approver_role` in `owner, admin, hr, payroll, department_manager`. One active chain per tenant + leave type + country (409 otherwise). Changing a chain does not alter requests in flight.
Chain response: same fields + `id`, `steps[]` each `{step_order, label, approver_kind, approver_role, approver_user_id}`.

Decision body: `{ "decision": "approve"|"reject", "comment": string|null }` (`comment` required for reject). Response = leave request (see below) with `approval_steps`.
Errors: 403 `not_current_approver`, 403 `own_request_approval`, 409 `no_open_approval_step` / `invalid_state_transition`, 409 `locked_by_workflow`; the body is problem details with `invalid_params[0].code`.
The single `POST requests/{id}/approve` / `reject` endpoints, when the request has steps, act as a decision of the caller on the current step (same rules).
A line manager step whose manager has no user account can be decided by owner/admin/hr.

Delegation body: `{ "delegator_user_id": uuid?, "delegate_user_id": uuid, "valid_from": "2026-12-01", "valid_to": "2026-12-15", "reason": string? }`; object adds `id, revoked_at, is_active`.

Leave request resource gains `approval_steps` (when loaded; always on list and show):
```json
{ "id": "uuid", "step_order": 1, "label": null, "approver_kind": "line_manager", "approver_role": null, "approver_user_id": "uuid",
  "decision": "approved", "decided_by_user_id": "uuid", "on_behalf_of_user_id": null, "comment": "Fine by me", "decided_at": "2026-11-06T10:00:00+00:00" }
```
`decision`: `pending, approved, rejected, skipped` (steps after a rejection). `status` values: `draft, pending_approval, in_approval, approved, rejected, cancelled`.

---

## 4. Work location

`work_location` in `office, remote, smart_working, client_site, field` (nullable = not recorded) and `work_location_note` (string<=255).
- `POST /api/v1/hr/time/events` and `POST /api/v1/hr/me/clock`: optional `work_location`, `work_location_note`.
- `PATCH /api/v1/hr/time/events/{id}`: optional `work_location`, `work_location_note` (if `work_location` is sent the note is replaced; if omitted the previous location is kept in the replacement event).
- `PUT /api/v1/hr/time/daily-records`: optional `work_location`, `work_location_note` (omitted = unchanged).
- Event and daily record resources return `work_location`, `work_location_note`; the audit history includes them when set.
- `GET /api/v1/hr/time/report` adds `data.work_location_days`: `{ "office":1, "remote":1, "smart_working":0, "client_site":0, "field":0, "unspecified":1, "remote_work_days":1, "total_days":3 }` (a day counts once: daily record location, else the first event location of the local day; `remote_work_days = remote + smart_working`).
- Legal exports append a last column: `LUOGO_LAVORO` (LUL CSV) / `Arbeitsort` (SECO CSV) with the raw code.
- GPS is never stored for `remote` and `smart_working` events, and otherwise only with the existing profile consent (`geolocation_enabled` + privacy notice).

---

## 5. Employee master data — prefix `/api/v1/hr` (module `hr`: owner, admin, hr, payroll)

`GET /employees/{id}` (and the status endpoints) return the employee resource with the new fields:
`is_eu_eea_ch_citizen: bool|null`, `status_period: {started_on, ends_on, reason, previous_status}`, and on `show` only:
`emergency_contacts: [..]`, `residence_permits: [..]`, `swiss_permit: {type, number, valid_until}|null` (read-through from the payroll profile; the keys are present only when the Payroll module is active).
`employment_status` now also takes `suspended` and `parental_leave`. `PUT /employees/{id}` accepts `is_eu_eea_ch_citizen`.

Emergency contacts: `GET|POST /employees/{id}/emergency-contacts`, `PUT|DELETE /employees/{id}/emergency-contacts/{contactId}`.
```json
{ "id": "uuid", "employee_id": "uuid", "name": "Anna Rossi", "relationship": "spouse", "phone": "+41 79 111 22 33", "alternate_phone": null, "email": null, "priority": 1, "notes": null }
```
POST requires `name`, `phone`; `priority` 1-99 defaults to the next free one. The legacy `emergency_contact` json is copied into this table by the migration and kept.

Residence permits (non-EU): `GET|POST /employees/{id}/residence-permits`, `PUT|DELETE /employees/{id}/residence-permits/{permitId}`.
```json
{ "id": "uuid", "employee_id": "uuid", "permit_type": "eu_blue_card", "permit_number": "IT-123456", "issued_on": "2025-01-10", "expires_on": "2027-01-09",
  "renewal_requested": false, "renewal_requested_on": null, "is_expired": false, "notes": null }
```
`permit_type`: `employment, self_employment, family_reasons, study, research, eu_long_term, eu_blue_card, other`. All types except `eu_long_term` need `issued_on` and `expires_on` on create; `renewal_requested=true` needs `renewal_requested_on`. POST answers 422 when the employee has `is_eu_eea_ch_citizen=true`.

Status periods: `POST /employees/{id}/suspend` (`reason` required), `POST /employees/{id}/reinstate`, `POST /employees/{id}/parental-leave/start`, `POST /employees/{id}/parental-leave/end`. Body (all optional except suspend reason): `{ "effective_date": "2026-11-02", "ends_on": "2026-11-30", "reason": "..." }` (`ends_on` >= `effective_date`). Response: employee resource.
Transitions: suspend / parental-leave start only from `onboarding, probation, active, promoted, transferred, rehired`; reinstate only from `suspended`; end parental leave only from `parental_leave`; both restore the previous status. Invalid transitions answer 422 (problem details). Each change writes a lifecycle event (`suspension, reinstatement, parental_leave_start, parental_leave_end`).

QR-IBAN (Payroll): `PUT /api/v1/payroll/employee-profiles/{employeeId}` accepts `qr_iban` (CH/LI IBAN, valid mod-97, IID 30000-31999, else 422 on `qr_iban`); the profile resource returns `qr_iban` and `iban_warnings: []|["iban_checksum_invalid"]` (soft check of `iban`, never a rejection; the AHV number is not newly validated).

---

## 6. Contracts and documents

Contract create `POST /employees/{id}/contracts` and update `PUT /contracts/{id}` accept: `notice_period_value` (0-60) + `notice_period_unit` (`months|weeks|days`, required together), the same pair as `notice_period_employer_*` and `notice_period_employee_*`, `notice_period_basis` (`co_335c|ccnl|contract|other`), `installments_per_year` (12|13|14|15, default 12). The contract resource returns them plus read-only `notice_end_date`.
`POST /employees/{id}/terminate` accepts optional `notice_given_on` (default today) and `terminated_by` (`employer|employee`, default employer). The notice of the terminating party wins over the general one; with basis `co_335c` and months the notice ends on the last day of the month reached, otherwise the period is added to `notice_given_on`. Stored on the contract (`notice_end_date`) and in the lifecycle event snapshot.
Payroll bridge: the active contract's `installments_per_year` is used when it differs from 12, otherwise the payroll profile value.

Scheduled `hr:check-contract-deadlines` (daily 06:35): database notifications to HR users and the line manager at exactly 60/30/7 days, once per deadline, for `fixed_term` contract end (`activity: hr_contract_expiring`), probation end of employees in `probation` (`hr_probation_ending`) and residence permit expiry, renewals superseding the older permit (`hr_residence_permit_expiring`). Payload: `{activity, subject_id, employee_id, employee_name, due_date, days_left}`.

Document versions (types `contract, amendment, payslip` only):
- `POST /api/v1/hr/employee-documents/{id}/versions` multipart: `file` (required, pdf/jpg/png/doc/docx/odt/txt, <=20 MB), optional `title, issue_date, expiry_date`. 201 + document. 422 when the type is not versioned or `{id}` is not the latest version.
- `GET /api/v1/hr/employee-documents/{id}/versions` -> documents oldest first.
- Download a specific version with the existing `GET /api/v1/hr/employee-documents/{versionId}/download`.
- Document resource gains `version, version_group_id, supersedes_id, is_current, checksum_sha256, uploaded_by`. `GET /employees/{id}/documents` lists the current versions only. Deleting a version > 1 or a superseded version answers 422 (history is immutable); old files are never removed.

---

## Unverified / assumptions
- Tests were authored but could not be run in the worktree (the committed `database/schema/sqlite-schema.sql` fails to load: `near "CREATE": syntax error`); the schema dump must be regenerated by the lead before the test files can pass.
- Time bank is keyed on the user (time tracking identity), not on `hr_employees.id`.
- Overtime converted to the bank is not removed from the existing time-to-payroll transfer: eligible rules should not also be paid.
- Notice end rule for `co_335c` is the end of the month reached; CCNL rules are plain addition. Italian CCNL specifics (e.g. decorrenza) are not modelled.
