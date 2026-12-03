<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\GrantsInnovation\Application\Services\PayrollCostResolver;
use Modules\GrantsInnovation\Application\Services\ProjectService;
use Modules\GrantsInnovation\Application\Services\ReferenceData;
use Modules\GrantsInnovation\Domain\Enums\ContributionType;
use Modules\GrantsInnovation\Domain\Enums\ProjectType;
use Modules\GrantsInnovation\Domain\Enums\TimesheetStatus;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Domain\Services\RdHourlyCost;
use Modules\GrantsInnovation\Models\RdInnosuisseTimesheet;

/**
 * Books the hours of an employee on a project of a month. The hourly cost comes from the payroll (gross + employer contributions + TFR + 13th / 14th
 * accruals, divided by the worked hours); on the Innosuisse in-kind hours the rate is capped by the maximum of the role category. The hours of the employee
 * on ALL the projects of the month can never exceed the worked hours (attendance / LUL): with the strict lock of the project the booking is refused, otherwise
 * it is stored as not verified. Any change of a booked sheet resets it to draft and drops the signatures.
 */
final class ComputeRdPersonnelHourlyCostAndPreventDoubleFundingCommand
{
    public function __construct(
        private readonly ProjectService $projects,
        private readonly PayrollCostResolver $payroll,
        private readonly ReferenceData $reference,
        private readonly RdHourlyCost $cost,
    ) {}

    /**
     * @param  array<string, mixed>  $data  employee_id, period_year, period_month, contribution_type, hours_logged, role_category and the optional overrides
     *                                      (worked_hours, gross_salary, social_contributions, tfr_accrual, extra_month_accruals, extra_months)
     */
    public function handle(string $projectId, array $data, ?string $userId, ?string $timesheetId = null): RdInnosuisseTimesheet
    {
        $project = $this->projects->find($projectId);
        $type = ContributionType::from((string) $data['contribution_type']);
        $this->assertTypeMatchesProject($project->project_type, $type);

        $employeeId = (string) $data['employee_id'];
        $year = (int) $data['period_year'];
        $month = (int) $data['period_month'];
        $hours = round((float) $data['hours_logged'], 2);

        return DB::transaction(function () use ($project, $data, $type, $employeeId, $year, $month, $hours, $userId, $timesheetId): RdInnosuisseTimesheet {
            $sheet = $timesheetId !== null
                ? (RdInnosuisseTimesheet::query()->where('project_id', $project->id)->lockForUpdate()->find($timesheetId) ?? throw GrantsDomainException::because('timesheet_not_found', [], 404))
                : RdInnosuisseTimesheet::query()->where('project_id', $project->id)->where('employee_id', $employeeId)->where('period_year', $year)
                    ->where('period_month', $month)->where('contribution_type', $type->value)->first();
            $sheet ??= new RdInnosuisseTimesheet;

            if ($sheet->exists && $sheet->status->isLocked()) {
                throw GrantsDomainException::because('timesheet_locked');
            }

            $worked = isset($data['worked_hours']) && $data['worked_hours'] !== '' ? (float) $data['worked_hours'] : $this->payroll->workedHours($employeeId, $year, $month);
            $breakdown = $this->costBreakdown($employeeId, $year, $month, $data, $worked);

            $cap = null;

            if ($type->appliesHourlyCap()) {
                $role = (string) ($data['role_category'] ?? '');
                $cap = $this->reference->innosuisseCap($role) ?? throw GrantsDomainException::because('role_category_required');
            }

            $applied = $this->cost->appliedRate($breakdown['hourly_cost'], $cap);

            // Hours of the employee on every project of the month (this sheet excluded): the same hour is never funded twice.
            // The rows are locked and summed in PHP: PostgreSQL refuses FOR UPDATE together with an aggregate.
            $others = (float) RdInnosuisseTimesheet::query()->where('employee_id', $employeeId)->where('period_year', $year)->where('period_month', $month)
                ->when($sheet->exists, static fn ($query) => $query->whereKeyNot($sheet->id))->lockForUpdate()->get(['id', 'hours_logged'])->sum('hours_logged');
            $withinAttendance = round($others + $hours, 2) <= round($worked, 2);

            if ($project->double_dipping_strict_lock) {
                $this->cost->assertWithinAttendance($others, $hours, $worked);
            }

            $sheet->forceFill([
                'project_id' => $project->id, 'employee_id' => $employeeId, 'period_year' => $year, 'period_month' => $month, 'contribution_type' => $type->value,
                'role_category' => $data['role_category'] ?? null, 'hours_logged' => $hours, 'total_employee_worked_hours_month' => $worked,
                'actual_hourly_employer_cost' => $breakdown['hourly_cost'], 'cost_breakdown' => $breakdown, 'innosuisse_max_hourly_cap' => $cap,
                'applied_hourly_rate' => $applied, 'total_eligible_cost' => $this->cost->eligibleCost($hours, $applied), 'double_dipping_verified' => $withinAttendance,
                'status' => TimesheetStatus::Draft->value, 'researcher_signed_at' => null, 'researcher_signature_hash' => null, 'researcher_signed_by' => null,
                'pm_signed_at' => null, 'pm_signature_hash' => null, 'pm_signed_by' => null,
            ]);

            if (! $sheet->exists) {
                $sheet->created_by = $userId;
            }

            $sheet->save();

            return $sheet->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array{gross_salary: float, social_contributions: float, tfr_accrual: float, extra_month_accruals: float, total_cost: float, worked_hours: float, hourly_cost: float}
     */
    private function costBreakdown(string $employeeId, int $year, int $month, array $data, float $worked): array
    {
        $gross = isset($data['gross_salary']) && $data['gross_salary'] !== '' ? (float) $data['gross_salary'] : null;
        $contributions = isset($data['social_contributions']) && $data['social_contributions'] !== '' ? (float) $data['social_contributions'] : null;

        if ($gross === null || $contributions === null) {
            $payslip = $this->payroll->payslipCost($employeeId, $year, $month) ?? throw GrantsDomainException::because('payroll_cost_missing');
            $gross ??= $payslip['gross_salary'];
            $contributions ??= $payslip['social_contributions'];
        }

        return $this->cost->hourlyCost(
            $gross,
            $contributions,
            isset($data['tfr_accrual']) && $data['tfr_accrual'] !== '' ? (float) $data['tfr_accrual'] : null,
            isset($data['extra_month_accruals']) && $data['extra_month_accruals'] !== '' ? (float) $data['extra_month_accruals'] : null,
            $worked,
            (int) ($data['extra_months'] ?? 1),
        );
    }

    private function assertTypeMatchesProject(ProjectType $project, ContributionType $type): void
    {
        $allowed = match ($project) {
            ProjectType::InnosuisseCh => [ContributionType::InnosuisseInKindCh],
            ProjectType::SefriHorizonCh => [ContributionType::SefriHorizonCh],
            ProjectType::RdTaxCreditIt, ProjectType::Transition50It, ProjectType::Industria40It, ProjectType::RegionalGrantCup => [ContributionType::RdIt],
        };

        if (! in_array($type, $allowed, true)) {
            throw GrantsDomainException::because('contribution_type_mismatch', ['type' => $type->value]);
        }
    }
}
