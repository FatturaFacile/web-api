<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Infrastructure;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Modules\JobCostAllocation\Application\Contracts\JobCostSource;
use Modules\JobCostAllocation\Application\Support\JobInfo;
use Modules\JobCostAllocation\Domain\Enums\DriverType;
use Modules\JobCostAllocation\Domain\ValueObjects\EmployeeHours;
use Modules\JobCostAllocation\Domain\ValueObjects\JobMarginFigures;
use Modules\JobCostAllocation\Models\CostAllocationPool;

/**
 * Reads the general ledger, Projects and payroll tables of the active company with the query builder (one aggregate per source, never a row per job).
 * Amounts are rounded to the scale of the module here, at the border, so that the domain works on exact decimal strings.
 */
final class DatabaseJobCostSource implements JobCostSource
{
    /** Cost entry categories that are materials and other direct costs; "supplier" is subcontracting and "labour" comes from the approved timesheets. */
    private const array MATERIAL_CATEGORIES = ['material', 'equipment', 'fleet', 'expense'];

    private const array SUBCONTRACT_CATEGORIES = ['supplier'];

    private const float HOURS_PER_PAID_DAY = 8.0;

    public function __construct(private readonly TenantContext $tenantContext) {}

    public function poolAmount(CostAllocationPool $pool, CarbonImmutable $from, CarbonImmutable $to): string
    {
        $query = DB::table('journal_lines as jl')
            ->join('journal_entries as je', 'je.id', '=', 'jl.journal_entry_id')
            ->join('chart_of_accounts as acc', 'acc.id', '=', 'jl.account_id')
            ->where('jl.tenant_id', $this->tenantId())
            ->whereIn('je.status', ['posted', 'reversed'])
            ->whereNull('jl.deleted_at')
            ->whereNull('je.deleted_at')
            ->whereNull('jl.project_id')
            ->whereBetween('je.posting_date', [$from->toDateString(), $to->toDateString()]);

        $codes = array_values(array_filter($pool->source_account_codes ?? [], static fn (string $code): bool => $code !== ''));
        $costCenters = array_values(array_filter($pool->source_cost_center_ids ?? [], static fn (string $id): bool => $id !== ''));

        if ($codes !== []) {
            $query->where(static function (Builder $inner) use ($codes): void {
                foreach ($codes as $code) {
                    str_ends_with($code, '*')
                        ? $inner->orWhere('acc.code', 'like', rtrim($code, '*').'%')
                        : $inner->orWhere('acc.code', $code);
                }
            });
        }

        if ($costCenters !== []) {
            $query->whereIn('jl.cost_center_id', $costCenters);
        }

        $total = $query->selectRaw(
            'COALESCE(SUM(COALESCE(NULLIF(jl.functional_debit, 0), jl.debit_amount) - COALESCE(NULLIF(jl.functional_credit, 0), jl.credit_amount)), 0) as total',
        )->value('total');

        return $this->decimal($total, 2);
    }

    public function activeJobs(CarbonImmutable $from, CarbonImmutable $to): array
    {
        $rows = DB::table('projects')
            ->where('tenant_id', $this->tenantId())
            ->whereNull('deleted_at')
            ->whereNotIn('status', ['draft', 'cancelled'])
            ->where(static fn (Builder $query) => $query->where('status', '!=', 'closed')->orWhere('closed_at', '>=', $from->startOfDay()->toDateTimeString()))
            ->where(static fn (Builder $query) => $query->whereNull('actual_start_date')->orWhere('actual_start_date', '<=', $to->toDateString()))
            ->orderBy('project_number')
            ->get(['id', 'project_number', 'name', 'contact_id', 'project_manager_user_id', 'status', 'project_type']);

        $jobs = [];

        foreach ($rows as $row) {
            $jobs[] = new JobInfo(
                (string) $row->id,
                (string) $row->project_number,
                (string) $row->name,
                $row->contact_id === null ? null : (string) $row->contact_id,
                $row->project_manager_user_id === null ? null : (string) $row->project_manager_user_id,
                (string) $row->status,
                $row->project_type === null ? null : (string) $row->project_type,
            );
        }

        return $jobs;
    }

    public function driverBases(DriverType $driver, array $projectIds, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $bases = array_fill_keys($projectIds, '0.0000');

        $values = match ($driver) {
            DriverType::DirectLaborHours => $this->directHoursByJob($from, $to),
            DriverType::DirectMaterialCost => $this->costEntryTotals($projectIds, $from, $to, self::MATERIAL_CATEGORIES),
            DriverType::AccruedJobRevenue => $this->revenueByJob($projectIds, $from, $to),
            DriverType::ProductionValue => $this->productionValue($projectIds, $from, $to),
            default => [],
        };

        foreach ($values as $projectId => $value) {
            if (isset($bases[$projectId])) {
                $bases[$projectId] = $this->decimal($value, 4);
            }
        }

        return $bases;
    }

    public function employeeHours(CarbonImmutable $from, CarbonImmutable $to): array
    {
        $tenantId = $this->tenantId();

        $employees = DB::table('hr_employees')
            ->where('tenant_id', $tenantId)
            ->whereNull('deleted_at')
            ->where(static fn (Builder $query) => $query->whereNull('hire_date')->orWhere('hire_date', '<=', $to->toDateString()))
            ->where(static fn (Builder $query) => $query->whereNull('termination_date')->orWhere('termination_date', '>=', $from->toDateString()))
            ->get(['id', 'user_id', 'department_id', 'hourly_cost_rate', 'fte_ratio']);

        if ($employees->isEmpty()) {
            return [];
        }

        $attendance = DB::table('hr_attendance_records')
            ->where('tenant_id', $tenantId)->whereNull('deleted_at')
            ->whereBetween('work_date', [$from->toDateString(), $to->toDateString()])
            ->selectRaw('employee_id, SUM(COALESCE(regular_hours, 0) + COALESCE(overtime_hours, 0)) as hours')
            ->groupBy('employee_id')->pluck('hours', 'employee_id');

        $payslips = DB::table('payroll_payslips')
            ->where('tenant_id', $tenantId)->whereNull('deleted_at')
            ->where('year', $from->year)->where('month', $from->month)
            ->selectRaw('employee_id, SUM(COALESCE(paid_days, 0)) as paid_days, SUM(COALESCE(gross_salary, 0) + COALESCE(employer_contributions, 0)) as cost')
            ->groupBy('employee_id')->get()->keyBy('employee_id');

        $booked = DB::table('project_timesheets')
            ->where('tenant_id', $tenantId)->whereNull('deleted_at')->where('status', 'approved')
            ->whereBetween('work_date', [$from->toDateString(), $to->toDateString()])
            ->selectRaw('user_id, SUM(COALESCE(hours_worked, 0) + COALESCE(overtime_hours, 0)) as hours')
            ->groupBy('user_id')->pluck('hours', 'user_id');

        $result = [];

        foreach ($employees as $employee) {
            $id = (string) $employee->id;
            $payslip = $payslips->get($id);
            $paid = (float) ($attendance[$id] ?? 0);

            if ($paid <= 0 && $payslip !== null) {
                $paid = (float) $payslip->paid_days * self::HOURS_PER_PAID_DAY * ((float) ($employee->fte_ratio ?? 1) ?: 1.0);
            }

            $direct = $employee->user_id === null ? 0.0 : (float) ($booked[(string) $employee->user_id] ?? 0);

            if ($paid <= 0 && $direct <= 0) {
                continue;
            }

            $cost = $payslip !== null && (float) $payslip->cost > 0 ? (float) $payslip->cost : $paid * (float) ($employee->hourly_cost_rate ?? 0);

            $result[] = new EmployeeHours(
                $id,
                $employee->department_id === null ? null : (string) $employee->department_id,
                $this->decimal($paid, 2),
                $this->decimal($direct, 2),
                $this->decimal($cost, 2),
            );
        }

        return $result;
    }

    public function directHoursByJob(CarbonImmutable $from, CarbonImmutable $to): array
    {
        $rows = DB::table('project_timesheets')
            ->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->where('status', 'approved')
            ->whereBetween('work_date', [$from->toDateString(), $to->toDateString()])
            ->selectRaw('project_id, SUM(COALESCE(hours_worked, 0) + COALESCE(overtime_hours, 0)) as hours')
            ->groupBy('project_id')->pluck('hours', 'project_id');

        $hours = [];

        foreach ($rows as $projectId => $value) {
            $hours[(string) $projectId] = $this->decimal($value, 2);
        }

        return $hours;
    }

    public function actualDirectFigures(array $projectIds, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $labor = DB::table('project_timesheets')
            ->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->where('status', 'approved')
            ->whereIn('project_id', $projectIds)
            ->whereBetween('work_date', [$from->toDateString(), $to->toDateString()])
            ->selectRaw('project_id, SUM(COALESCE(total_cost, 0)) as total')
            ->groupBy('project_id')->pluck('total', 'project_id');

        $materials = $this->costEntryTotals($projectIds, $from, $to, self::MATERIAL_CATEGORIES);
        $subcontracting = $this->costEntryTotals($projectIds, $from, $to, self::SUBCONTRACT_CATEGORIES);
        $revenue = $this->revenueByJob($projectIds, $from, $to);

        $figures = [];

        foreach ($projectIds as $projectId) {
            $figures[$projectId] = new JobMarginFigures(
                revenue: $this->decimal($revenue[$projectId] ?? 0, 2),
                directMaterials: $this->decimal($materials[$projectId] ?? 0, 2),
                directLabor: $this->decimal($labor[$projectId] ?? 0, 2),
                subcontracting: $this->decimal($subcontracting[$projectId] ?? 0, 2),
            );
        }

        return $figures;
    }

    public function budgets(array $projectIds): array
    {
        $tenantId = $this->tenantId();
        $projects = DB::table('projects')->where('tenant_id', $tenantId)->whereIn('id', $projectIds)
            ->get(['id', 'progress_percentage', 'planned_revenue', 'contract_value'])->keyBy('id');

        $budgets = [];

        foreach (DB::table('project_budgets')->where('tenant_id', $tenantId)->whereNull('deleted_at')->whereIn('project_id', $projectIds)->orderByDesc('current_version_number')->get() as $row) {
            $budgets[(string) $row->project_id] ??= $row;
        }

        $result = [];

        foreach ($projectIds as $projectId) {
            $project = $projects->get($projectId);
            $budget = $budgets[$projectId] ?? null;

            $revenue = (float) ($budget->total_revenue_budget ?? 0) ?: (float) ($project->planned_revenue ?? 0) ?: (float) ($project->contract_value ?? 0);

            $result[$projectId] = [
                'budget' => new JobMarginFigures(
                    revenue: $this->decimal($revenue, 2),
                    directMaterials: $this->decimal((float) ($budget->material_budget ?? 0) + (float) ($budget->fleet_budget ?? 0) + (float) ($budget->expense_budget ?? 0), 2),
                    directLabor: $this->decimal($budget->labour_budget ?? 0, 2),
                    subcontracting: $this->decimal($budget->supplier_budget ?? 0, 2),
                ),
                'progress' => $this->decimal($project->progress_percentage ?? 0, 4),
            ];
        }

        return $result;
    }

    /**
     * @param  list<string>  $projectIds
     * @param  list<string>  $categories
     * @return array<string, string>
     */
    private function costEntryTotals(array $projectIds, CarbonImmutable $from, CarbonImmutable $to, array $categories): array
    {
        $rows = DB::table('project_cost_entries')
            ->where('tenant_id', $this->tenantId())->whereNull('deleted_at')
            ->whereIn('project_id', $projectIds)->whereIn('cost_category', $categories)
            ->where(static fn (Builder $query) => $query->whereNull('approval_status')->orWhere('approval_status', '!=', 'rejected'))
            ->whereBetween('incurred_date', [$from->toDateString(), $to->toDateString()])
            ->selectRaw('project_id, SUM(COALESCE(total_cost, 0)) as total')
            ->groupBy('project_id')->pluck('total', 'project_id');

        $totals = [];

        foreach ($rows as $projectId => $value) {
            $totals[(string) $projectId] = $this->decimal($value, 4);
        }

        return $totals;
    }

    /**
     * @param  list<string>  $projectIds
     * @return array<string, string>
     */
    private function revenueByJob(array $projectIds, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $rows = DB::table('project_revenue_recognition')
            ->where('tenant_id', $this->tenantId())->whereNull('deleted_at')
            ->whereIn('project_id', $projectIds)
            ->whereBetween('accounting_period_date', [$from->toDateString(), $to->toDateString()])
            ->selectRaw('project_id, SUM(COALESCE(period_revenue_adjustment, 0)) as total')
            ->groupBy('project_id')->pluck('total', 'project_id');

        $totals = [];

        foreach ($rows as $projectId => $value) {
            $totals[(string) $projectId] = $this->decimal($value, 4);
        }

        return $totals;
    }

    /**
     * Production value of the period: the accrued revenue, or the direct cost incurred while the job has no accrued revenue yet.
     *
     * @param  list<string>  $projectIds
     * @return array<string, string>
     */
    private function productionValue(array $projectIds, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $values = [];

        foreach ($this->actualDirectFigures($projectIds, $from, $to) as $projectId => $figures) {
            $direct = bcadd(bcadd($figures->directMaterials, $figures->directLabor, 2), $figures->subcontracting, 2);
            $values[$projectId] = bccomp($figures->revenue, '0', 2) > 0 ? $figures->revenue : $direct;
        }

        return $values;
    }

    private function tenantId(): string
    {
        return (string) $this->tenantContext->getTenantId();
    }

    /** @return numeric-string */
    private function decimal(mixed $value, int $scale): string
    {
        return number_format(round((float) $value, $scale), $scale, '.', '');
    }
}
