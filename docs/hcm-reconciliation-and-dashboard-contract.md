# HCM payroll reconciliation and dashboard: API contract

Base path `/api/v1/hr`. Headers: `Authorization: Bearer <token>`, `X-Tenant-Id: <tenant uuid>`. Access: module `hr` (roles owner, admin, hr, payroll; GET = read, POST = write). Other roles get 403, anonymous 401. Everything is tenant scoped.

Success envelope: `{ "success": true, "message": "<localized>", "data": ..., "meta": ... }`. Errors are RFC 7807 problem details (`type`, `title`, `status`, `detail`, `instance`); validation errors are the standard Laravel 422 `{message, errors:{field:[...]}}`.

## 1. GET `/payroll-reconciliation/{year}/{month}`

Path: `year` 2000-2100, `month` 1-12. Query (all optional): `severity` = `blocking|warning`, `code` (anomaly code), `employee_id` (uuid of the HR employee), `page` (default 1), `per_page` (default 25, max 200). Filters apply to the `anomalies` list only; `summary` and `employees` are always the whole month.

Response 200:

```json
{
  "success": true,
  "message": "Payroll reconciliation computed.",
  "data": {
    "year": 2026, "month": 10, "from": "2026-10-01", "to": "2026-10-31",
    "closing_status": "open",
    "closing_id": null,
    "summary": { "employees": 1, "blocking_anomalies": 1, "warning_anomalies": 0, "can_lock": false, "locked": false },
    "totals": { "...PayableHours (see below)..." },
    "employees": [
      {
        "employee_id": "uuid", "user_id": "uuid|null", "employee_number": "EMP-1", "full_name": "Mario Rossi",
        "jurisdiction": "CH", "fte_ratio": "1.00", "recording_mode": "Detailed|Simplified|Waived|none",
        "anomalies": { "blocking": 1, "warning": 0 },
        "breakdown": { "...PayableHours..." }
      }
    ],
    "anomalies": [
      { "code": "missing_clock_out", "severity": "blocking", "employee_id": "uuid", "employee_name": "Mario Rossi",
        "date": "2026-10-06", "details": { "at": "08:00", "reason": "clock_in_without_clock_out" } }
    ]
  },
  "meta": { "anomalies": { "current_page": 1, "per_page": 25, "total": 1, "last_page": 1 } }
}
```

`closing_status`: `open` (never locked), `closed`, `reopened`. `can_lock` = not locked and no blocking anomaly. `date` is `null` for anomalies of the whole period. Anomalies are ordered blocking first, then employee name, date, code.

### PayableHours (employee `breakdown` and `totals`)
Integers in minutes plus the same figure as a decimal-hours string with 2 places (`worked_minutes` / `worked_hours`, same for every key).

| key (`_minutes` / `_hours`) | meaning |
|---|---|
| `worked` | payroll minutes worked (recorded time with schedule-group tolerance and rounding) |
| `ordinary` | worked minus overtime (`ordinary + overtime = worked`) |
| `overtime` | overtime from the company overtime rules (tiers); without rules, statutory overtime or the daily surplus over target, as the payroll transfer pays it |
| `night` | night work (23:00-06:00), a classification of worked time |
| `sunday_holiday` | worked minutes on Sundays/holidays (basis of the 50% supplement), a classification of worked time |
| `paid_leave`, `unpaid_leave`, `sick`, `accident` | working-day minutes covered by approved leave, by category (sick and accident by leave type category; unpaid = category `unpaid` or not paid; else paid) |
| `credited` | minutes credited by paid absences according to the working time engine |
| `payable` | `worked + credited` |
| `target` | contract target of the month (after holidays and unpaid leave) |
| `fte_target` | full-time monthly target of the jurisdiction (CH 42 h/week, IT 40 h/week, config `hr_reconciliation.full_time_weekly_hours`) x `fte_ratio`, on Mon-Fri non-holiday employed days |
| `balance` | `payable - target` (can be negative) |

Plus `overtime_tiers`: `[ { "rule_code": "D1", "basis": "daily|weekly|null", "minutes": 180, "hours": "3.00", "premium_percent": "25", "wage_type_code": "1500|null" } ]` (tiers with rule code `statutory` or `target_surplus` appear when no overtime rule exists).

### Anomaly codes
| code | severity | meaning / `details` |
|---|---|---|
| `missing_clock_out` | blocking | clock-in never closed (`at`, `reason`) |
| `orphan_clock_out` | blocking | clock-out without clock-in |
| `scheduled_without_record` | blocking | published working shift in the past, no worked time, no absence (`planned_minutes`) |
| `pending_leave_approval` | blocking | leave overlapping the month still pending (`request_id`, `source` = `human_resources|leave_management`, `leave_type`, `start_date`, `end_date`, `days_waiting`) |
| `leave_overlap` | blocking | two leave requests overlap (`request_ids`, `overlap_from`, `overlap_to`) |
| `leave_overlaps_attendance` | warning | approved leave on days with worked time (`request_id`, `dates`) |
| `daily_rest_violation` | blocking | CH rest under 8 h (ArG 15a) / IT rest under 11 h (D.Lgs. 66/2003 art. 7) (`rest_minutes`, `threshold_minutes`, `rule`) |
| `daily_rest_reduced` | warning | CH rest 8-11 h |
| `weekly_limit_exceeded` | warning | CH week above legal maximum (`week_start`, `worked_minutes`, `legal_maximum_minutes`) |
| `weekly_48h_average_exceeded` | blocking | IT average weekly time over the month above 48 h (`average_weekly_minutes`, `limit_minutes`) |
| `break_missing` | warning | CH mandatory break not taken (detailed recording only) |
| `statutory_overtime_cap_exceeded` | blocking | CH yearly statutory overtime above cap (`year_minutes`, `cap_minutes`) |
| `overtime_annual_limit_exceeded` | blocking | IT year-to-date overtime above 250 h (config) |
| `overtime_monthly_limit_exceeded` | warning | only when `hr_reconciliation.overtime.monthly_limit_minutes` is set |
| `overtime_without_rule` | warning | surplus over target of at least 60 min and no overtime rule (`surplus_minutes`) |
| `overtime_rule_without_wage_type` | warning | overtime tier with no wage type code (`rule_code`, `minutes`) |
| `no_time_account` | warning | employee not linked to a user, no time data |

Jurisdiction per employee: time recording profile `jurisdiction` (CH|IT), else IT if the tenant country is IT, else CH.

Note: reading a month refreshes (idempotently) the night work compensation balance of the employees, as the payroll view does.

## 2. POST `/payroll-reconciliation/{year}/{month}/lock`

Body (all optional): `acknowledge_blocking_anomalies` boolean, `override_reason` string max 1000, `transfer_to_payroll` boolean (also runs the time-to-payroll transfer).

Rules: with blocking anomalies the lock needs `acknowledge_blocking_anomalies: true` and an `override_reason` of at least 10 characters (config `hr_reconciliation.override_reason_min_length`); otherwise 422 problem details (`title` "Human Resources Rule Violation"). Already locked month: 409. On success the month is closed (clock events and daily records frozen), a snapshot is stored and the time audit gets `Locked` or `LockedWithOverride` (with the reason). Reopen with the existing `POST /time-closings/{id}/reopen`; a later lock supersedes the earlier snapshot.

Response 201:

```json
{
  "success": true, "message": "The payroll month has been reconciled and locked.",
  "data": {
    "id": "uuid", "year": 2026, "month": 10, "status": "active",
    "time_period_closing_id": "uuid", "locked_at": "2026-11-06T10:00:00+00:00", "locked_by": "uuid",
    "blocking_anomalies": 1, "warning_anomalies": 0,
    "overridden": true, "override_reason": "text|null",
    "totals": { "...PayableHours..." }, "employees": 1
  },
  "meta": {}
}
```
(`employees` is the number of employees in the snapshot.)

## 3. GET `/payroll-reconciliation/{year}/{month}/export`

Query: `format` required, one of `lul_csv`, `lul_json`, `lul_xml`, `swissdec_elm`; `jurisdiction` optional `CH|IT|all` (default IT for `lul_*`, CH for `swissdec_elm`). Month not locked: 409 problem details; bad format: 422.

Returns a file (not the envelope), built from the lock snapshot. Headers `Content-Type`, `Content-Disposition: attachment; filename="..."`, `X-Swissdec-Certified: false`.

- `lul_csv`: `text/csv; charset=UTF-8`, `lul_attendance_YYYY-MM.csv`; the existing LUL daily extract (`;` separated, header `matricola;cognome;nome;data;ore_lavorate;ore_supplementari;ore_straordinarie;riposo_min;riposo_ok`), one block per employee, single header. Empty body if there are no rows.
- `lul_json`: `application/json`, `lul_attendance_YYYY-MM.json`:
```json
{ "schema": "fatturafacile.hr.lul-attendance", "version": "1.0",
  "period": { "year": 2026, "month": 10, "from": "2026-10-01", "to": "2026-10-31" },
  "company": { "name": "Orari SA" },
  "reconciliation": { "locked_at": "ISO-8601", "blocking_anomalies": 0, "warning_anomalies": 0, "overridden": false },
  "employees": [ { "employee_id": "uuid", "employee_number": "EMP-1", "full_name": "...", "jurisdiction": "IT", "fte_ratio": "1.00", "payable_hours": { "...PayableHours..." } } ],
  "totals": { "...PayableHours..." } }
```
- `lul_xml`: `application/xml`, `lul_attendance_YYYY-MM.xml`, namespace `urn:fatturafacile:hr:lul-attendance:1.0`, schema `modules/18_HumanResources/resources/schemas/LulAttendance.xsd` (company format, not an official LUL schema). Root `LulAttendance@version=1.0` > `Period@year,month,from,to`, `Company/Name`, `Reconciliation@lockedAt,blockingAnomalies,warningAnomalies,overridden`, `Employees/Employee@id,number,jurisdiction` (`FullName`, `FteRatio`, `PayableHours`), `Totals`. `PayableHours` children `Worked, Ordinary, Overtime, Night, SundayHoliday, PaidLeave, UnpaidLeave, Sick, Accident, Credited, Payable, Target, FteTarget, Balance` (decimal hours, attribute `minutes`) and optional `OvertimeTiers/Tier@minutes,ruleCode,wageTypeCode,premiumPercent`.
- `swissdec_elm`: `application/xml`, `swissdec_elm_attendance_YYYY-MM.xml`. Serialized with the Payroll `SwissdecElmXmlSerializer`: `SalaryDeclaration` > `Company` (`CompanyDescription`, `Person[]` with `Particulars`, `Work`, `StatisticSalaries`, and a non-standard `x-AttendanceSummary` with the minutes of the month, `SalaryCounters`) and `GeneralSalaryDeclarationDescription`. ELM-ready structure only: not validated against the official schema, not Swissdec certified; wages and contributions are not filled (they belong to the payroll run).

## 4. GET `/hcm-dashboard`

Query (optional): `days` 1-365 (default 60), `year` + `month` (both or none; payroll month of `payroll_readiness`, default the previous calendar month). Computed on every request, not cached.

```json
{
  "success": true, "message": "HCM dashboard computed.", "meta": {},
  "data": {
    "as_of": "2026-11-06", "window_days": 60,
    "headcount": {
      "total": 4, "active": 2, "probation": 1, "on_leave": 1, "suspended": 0, "terminated_last_12m": 1,
      "by_employment_type": [ { "employment_type": "full_time", "headcount": 3 } ],
      "by_department": [ { "department_id": "uuid|null", "department_name": "Sales", "headcount": 3 } ]
    },
    "expiring": {
      "contracts": { "count": 1, "items": [ { "contract_id": "uuid", "employee_id": "uuid", "full_name": "..", "contract_number": "..", "contract_type": "fixed_term", "end_date": "2026-11-30", "days_remaining": 24 } ] },
      "probations": { "count": 1, "items": [ { "employee_id": "uuid", "employee_number": "..", "full_name": "..", "department_id": "uuid|null", "probation_end_date": "2026-11-20", "days_remaining": 14 } ] },
      "work_permits": { "count": 1, "items": [ { "employee_id": "uuid", "employee_name": "..", "permit_type": "B", "valid_until": "2026-12-01|null", "days_left": 25, "status": "expired|expiring|validity_missing" } ] },
      "safety_certificates": { "count": 1, "items": [ { "subject_type": "certificate", "subject_id": "uuid", "employee_id": "uuid", "employee_name": "..|null", "label": "first_aid_primo_soccorso", "due_date": "2026-11-20", "days_left": 14 } ] },
      "ppe_replacements": { "count": 0, "items": [] },
      "medical_visits": { "count": 0, "items": [] }
    },
    "pending_leave_approvals": {
      "count": 3, "oldest_days": 5,
      "items": [ { "request_id": "uuid", "source": "leave_management|human_resources", "employee_id": "uuid", "employee_name": "..|null", "leave_type": "vacation|null", "start_date": "2026-11-20", "end_date": "2026-11-21", "requested_days": "2.00", "submitted_at": "ISO-8601|null", "days_waiting": 5 } ]
    },
    "payroll_readiness": { "year": 2026, "month": 10, "closing_status": "open|closed|reopened", "blocking_anomalies": 0, "warning_anomalies": 4, "ready": true }
  }
}
```
Notes: `count` is the total, `items` is capped at 25 (10 for pending leave, oldest first). Items already overdue have negative `days_left`/`days_remaining`. `ppe_replacements` and `medical_visits` have the same item shape as `safety_certificates` (`subject_type` `ppe` / `medical_visit`; `label` is the product id for PPE). `ready` = no blocking anomaly (also true when already locked: check `closing_status`). `suspended` stays 0 unless that status is used. Leave requests mirrored between the Human Resources desk and Leave Management are counted once.

## Frontend translation keys
Served by the API (`HcmReconciliationFrontendTranslations`): prefixes `HCM_RECON.*` (anomaly labels are `HCM_RECON.ANOMALY_<CODE UPPERCASE>`, severities `HCM_RECON.SEVERITY_BLOCKING|WARNING`) and `HCM_DASH.*`.
