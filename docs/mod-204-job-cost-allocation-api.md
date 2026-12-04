# Mod 204 — Job Cost Allocation & Three Level Full Costing (API contract)

Issue #450. Module `modules/99_JobCostAllocation` (`Modules\JobCostAllocation`). Base path: `/api/v1/job-cost-allocation`.
Middleware: `auth:sanctum`, `tenant`, `locale`, `module.access:job_cost_allocation` (feature flag `job_cost_allocation`;
owner / admin / accountant write, read adds the read-only finance roles, `project_manager`, `operations_manager`, `member`).
Success envelope `{success, message, data, meta}`. Business rule violations are RFC 7807 `application/problem+json` with a translated `detail`
(group `JOBCOST`, `JOBCOST.ERR.<CODE>`) and a `code`. Money and hours are decimal **strings** (`"1234.50"`); percentages have six decimals for weights
and two for margins.

Standards: OIC 23 (Italy) and Swiss GAAP FER 22 (Switzerland) for long-term contracts and work in progress.
Market parity: SAP Project System overhead calculation, Abacus Projektrechnung Umlagen, TeamSystem Controllo di Gestione Commesse.

## Concepts

- **Overhead cost pool** (`cost_allocation_pools`): indirect costs read from general ledger accounts (`source_account_codes`, trailing `*` is a prefix) and / or
  cost centers (`source_cost_center_ids`). Only posted ledger lines that are not already charged to a job count. The tier decides the margin it lowers:
  `industrial_overhead` (technical / industrial, 2nd margin) or `general_admin` (general and administrative, 3rd margin).
- **Allocation key** (`driver_type`): `direct_labor_hours`, `machine_hours`, `direct_material_cost`, `accrued_job_revenue`, `production_value`,
  `workshop_square_meters`, `custom_weight_percentage`. `machine_hours`, `workshop_square_meters` and `custom_weight_percentage` are *manual*: the controller types the
  base of each job per period (`PUT /pools/{id}/driver-weights`). A pool may name a `fallback_driver_type`, used when the main key has no base.
  `eligibility_filters` (`project_types`, `statuses`, `excluded_project_ids`) decide which active jobs take part.
- **Indirect hours reconciliation**: per employee, hours paid (attendance, else payroll paid days x 8 x FTE) minus approved hours booked on jobs. The remainder is
  indirect (workshop, meetings, idle time) and is valued at the blended hourly cost (payroll gross + employer contributions / paid hours, else the HR cost rate), then
  spread over the active jobs pro rata to their direct hours. Hours booked above the paid hours are reported as `overbooked_hours`.
- **Penny exact allocation**: every split uses the largest remainder method in bcmath; the parts always add up to the pool. Rounding of rates is banker's rounding.
- **Run** (`job_cost_allocation_runs`; the table is not called `cost_allocation_runs` because that name belongs to Mod 064 Controlling):
  `draft_simulation` (what-if, nothing is posted, one draft per month) -> `consolidated` (immutable postings, reconciliation, weights and job snapshots; one per month)
  -> `reversed` (opposite postings; the originals are kept and the month is free again).
- **Margin ladder**: 1st margin = revenue - (direct materials + direct labour + subcontracting); 2nd = 1st - (indirect labour + industrial overhead);
  3rd = 2nd - general and administrative overhead. The standard of a month is the job budget earned by the progress of the month; the standard overhead is the actual
  overhead rate applied to the standard direct cost.
- **WIP valuation**: cost accumulated by the consolidated runs of the job up to the year end: direct costs + indirect labour + industrial overhead. General and
  administrative overhead is a period cost and never enters the valuation. A job that is `closed` is not carried.

## Endpoints

| Method | Path | Notes |
| --- | --- | --- |
| GET | `/lookups` | cost centers, allocation keys (`is_manual`), cost tiers |
| GET | `/jobs?year&month` | active jobs of the period |
| GET, POST | `/pools` | list (`cost_tier`, `is_active` filters), create |
| GET, PUT, DELETE | `/pools/{id}` | a pool that has postings cannot be deleted (`pool_has_postings`): deactivate it |
| GET, PUT | `/pools/{id}/driver-weights` | manual bases of a period `{year, month, bases:[{project_id, raw_base_value}]}` -> normalised weights, `is_normalised` |
| GET | `/runs` | filters `run_status`, `year`, `month` |
| POST | `/runs/simulate` | `{year, month, notes?}` -> draft run with the full `preview` |
| GET | `/runs/{id}`, `/runs/{id}/preview` | run, pool x job matrix, margins, Sankey nodes and links |
| GET | `/runs/{id}/reconciliation`, `/runs/{id}/postings` | hours reconciliation, analytical postings |
| POST | `/runs/{id}/consolidate` | draft -> consolidated |
| POST | `/runs/{id}/reverse` | `{reason}`; consolidated -> reversed |
| GET | `/reports/three-level-margins` | `period_from`, `period_to` (`YYYY-MM`), `project_id`, `customer_id`, `project_manager_id`, `status` |
| GET | `/reports/wip-valuation` | `year`, `format=json|csv|xlsx` (`download=1` forces a json file) |

### Preview

`preview = {period, totals, warnings[], jobs[], pools[], reconciliation[], sankey}`. `pools[]` lists every active pool plus the indirect labour (`pool_id: null`,
`code: INDIRECT_LABOR`) with `bases`, `weights` (sum 100) and `amounts` (sum = pool amount) keyed by job. `sankey.nodes` are `pool`, `driver` and `job` nodes;
drivers carry a `label_key` (`JOBCOST.V.DRIVER.<driver>`), the indirect labour pool `JOBCOST.V.POOL.INDIRECT_LABOR`. Warnings are codes of `JOBCOST.ERR.<CODE>`.

### Error codes (HTTP status)

`no_allocation_targets`, `negative_driver_base`, `driver_bases_all_zero`, `pool_needs_a_source`, `fallback_equals_driver`, `driver_is_not_manual`,
`no_active_jobs`, `unallocated_pools` (422); `run_not_draft`, `run_not_consolidated`, `period_already_consolidated`, `pool_has_postings`, `posting_is_immutable` (409).
A pool that carries an amount but has no allocation base blocks the consolidation, so no cost is ever silently lost.

## Data sources (read side)

General ledger (`journal_lines`, `journal_entries`, `chart_of_accounts`), job orders and costs (`projects`, `project_timesheets`, `project_cost_entries`,
`project_revenue_recognition`, `project_budgets`), payroll and HR (`hr_attendance_records`, `payroll_payslips`, `hr_employees`). Behind the
`Application\Contracts\JobCostSource` port, implemented by `Infrastructure\DatabaseJobCostSource`.

## Translations

Backend dictionary group `JOBCOST` (`JobCostAllocationTranslationsSeeder`: errors, messages and export labels) and the screen texts served by
`FrontendTranslationSeeder` (`NAV.JOBCOST*`, `PAGE_TITLE.JOBCOST*`, `JOBCOST.UI.*`, `JOBCOST.V.*`). Italian serves it-IT and it-CH, German de-CH, French fr-CH.
