<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\GrantsInnovation\Domain\Enums\TimesheetStatus;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Domain\Services\RdHourlyCost;
use Modules\GrantsInnovation\Domain\Services\SignatureHasher;
use Modules\GrantsInnovation\Models\RdInnosuisseTimesheet;

/**
 * Workflow of the R&D / Innosuisse timesheets: submit, dual digital signature (researcher, then technical / project manager) with the integrity hash,
 * certification, and the monthly matrix with the hours left on the attendance of every employee.
 */
final class TimesheetService
{
    public const string ROLE_RESEARCHER = 'researcher';

    public const string ROLE_PM = 'pm';

    public function __construct(
        private readonly ProjectService $projects,
        private readonly RdHourlyCost $cost,
        private readonly SignatureHasher $hasher,
        private readonly PayrollCostResolver $payroll,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, RdInnosuisseTimesheet>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = RdInnosuisseTimesheet::query()->orderByDesc('period_year')->orderByDesc('period_month');

        foreach (['project_id', 'employee_id', 'status', 'period_year', 'period_month', 'contribution_type'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, (string) $filters[$column]);
            }
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws GrantsDomainException timesheet_not_found
     */
    public function find(string $id): RdInnosuisseTimesheet
    {
        return RdInnosuisseTimesheet::query()->find($id) ?? throw GrantsDomainException::because('timesheet_not_found', [], 404);
    }

    public function submit(string $id): RdInnosuisseTimesheet
    {
        $sheet = $this->find($id);

        if ($sheet->status !== TimesheetStatus::Draft) {
            throw GrantsDomainException::because('timesheet_not_draft');
        }

        $this->assertWithinAttendance($sheet);
        $sheet->forceFill(['status' => TimesheetStatus::Submitted->value, 'double_dipping_verified' => true])->save();

        return $sheet->refresh();
    }

    /**
     * Dual sign-off: the researcher signs the submitted sheet, then the project manager; the second signature completes it.
     *
     * @throws GrantsDomainException timesheet_not_submitted, researcher_signature_required, already_signed, signer_not_employee, signer_not_project_manager, four_eyes_violation, double_dipping_exceeded
     */
    public function sign(string $id, string $role, string $userId): RdInnosuisseTimesheet
    {
        if (! in_array($role, [self::ROLE_RESEARCHER, self::ROLE_PM], true)) {
            throw GrantsDomainException::because('signature_role_invalid');
        }

        return DB::transaction(function () use ($id, $role, $userId): RdInnosuisseTimesheet {
            $sheet = RdInnosuisseTimesheet::query()->lockForUpdate()->find($id) ?? throw GrantsDomainException::because('timesheet_not_found', [], 404);

            if ($sheet->status !== TimesheetStatus::Submitted) {
                throw GrantsDomainException::because($sheet->status->isLocked() ? 'already_signed' : 'timesheet_not_submitted');
            }

            if ($role === self::ROLE_PM && $sheet->researcher_signed_at === null) {
                throw GrantsDomainException::because('researcher_signature_required');
            }

            if (($role === self::ROLE_RESEARCHER && $sheet->researcher_signed_at !== null) || ($role === self::ROLE_PM && $sheet->pm_signed_at !== null)) {
                throw GrantsDomainException::because('already_signed');
            }

            $this->assertSignerIdentity($sheet, $role, $userId);

            // Signing is blocked when the month is over-booked by the other projects of the employee.
            $this->assertWithinAttendance($sheet);

            $signedAt = now();
            $hash = $this->hasher->hash($this->figures($sheet), $role, $userId, $signedAt->toIso8601String());

            if ($role === self::ROLE_RESEARCHER) {
                $sheet->forceFill(['researcher_signed_at' => $signedAt, 'researcher_signature_hash' => $hash, 'researcher_signed_by' => $userId]);
            } else {
                $sheet->forceFill(['pm_signed_at' => $signedAt, 'pm_signature_hash' => $hash, 'pm_signed_by' => $userId, 'status' => TimesheetStatus::Signed->value]);
            }

            $sheet->save();

            return $sheet->refresh();
        });
    }

    public function certify(string $id): RdInnosuisseTimesheet
    {
        $sheet = $this->find($id);

        if ($sheet->status !== TimesheetStatus::Signed) {
            throw GrantsDomainException::because('timesheet_not_signed');
        }

        if (! $this->signaturesValid($sheet)) {
            throw GrantsDomainException::because('signature_integrity_failed');
        }

        $sheet->forceFill(['status' => TimesheetStatus::Certified->value])->save();

        return $sheet->refresh();
    }

    public function delete(string $id): void
    {
        $sheet = $this->find($id);

        if ($sheet->status->isLocked()) {
            throw GrantsDomainException::because('timesheet_locked');
        }

        $sheet->delete();
    }

    /**
     * Whether the stored hashes still match the signed figures.
     */
    public function signaturesValid(RdInnosuisseTimesheet $sheet): bool
    {
        $figures = $this->figures($sheet);

        foreach ([[self::ROLE_RESEARCHER, $sheet->researcher_signature_hash, $sheet->researcher_signed_by, $sheet->researcher_signed_at], [self::ROLE_PM, $sheet->pm_signature_hash, $sheet->pm_signed_by, $sheet->pm_signed_at]] as [$role, $hash, $by, $at]) {
            if ($hash === null) {
                continue;
            }

            if ($by === null || $at === null || ! $this->hasher->verify((string) $hash, $figures, $role, (string) $by, $at->toIso8601String())) {
                return false;
            }
        }

        return true;
    }

    /**
     * Matrix of a month: one row per employee with the hours on the project, the hours on all the projects, the attendance and the hours left.
     *
     * @return list<array<string, mixed>>
     */
    public function matrix(string $projectId, int $year, int $month): array
    {
        $project = $this->projects->find($projectId);
        $sheets = RdInnosuisseTimesheet::query()->where('project_id', $project->id)->where('period_year', $year)->where('period_month', $month)->orderBy('employee_id')->get();

        return $sheets->map(function (RdInnosuisseTimesheet $sheet) use ($year, $month): array {
            $all = (float) RdInnosuisseTimesheet::query()->where('employee_id', $sheet->employee_id)->where('period_year', $year)->where('period_month', $month)->get(['id', 'hours_logged'])->sum('hours_logged');
            $worked = (float) $sheet->total_employee_worked_hours_month;

            return [
                'id' => (string) $sheet->id,
                'employee_id' => (string) $sheet->employee_id,
                'contribution_type' => $sheet->contribution_type->value,
                'role_category' => $sheet->role_category,
                'hours_logged' => (float) $sheet->hours_logged,
                'hours_all_projects' => round($all, 2),
                'worked_hours' => $worked,
                'remaining_hours' => $this->cost->remainingHours($all, $worked),
                'attendance_pct' => $worked > 0 ? round($all / $worked * 100, 2) : 0.0,
                'actual_hourly_employer_cost' => (float) $sheet->actual_hourly_employer_cost,
                'innosuisse_max_hourly_cap' => $sheet->innosuisse_max_hourly_cap === null ? null : (float) $sheet->innosuisse_max_hourly_cap,
                'applied_hourly_rate' => (float) $sheet->applied_hourly_rate,
                'cap_applied' => $sheet->innosuisse_max_hourly_cap !== null && (float) $sheet->actual_hourly_employer_cost > (float) $sheet->innosuisse_max_hourly_cap,
                'total_eligible_cost' => (float) $sheet->total_eligible_cost,
                'double_dipping_verified' => $sheet->double_dipping_verified,
                'status' => $sheet->status->value,
                'researcher_signed' => $sheet->researcher_signed_at !== null,
                'pm_signed' => $sheet->pm_signed_at !== null,
            ];
        })->all();
    }

    /**
     * Binds the signature to an identity: the researcher signature must come from the user linked to the employee of the sheet; the manager signature
     * from the project manager named on the project (when set), never from the employee and never from the user who signed as researcher.
     */
    private function assertSignerIdentity(RdInnosuisseTimesheet $sheet, string $role, string $userId): void
    {
        $employeeUser = $this->payroll->employeeUserId((string) $sheet->employee_id);

        if ($role === self::ROLE_RESEARCHER) {
            if ($employeeUser === null || $employeeUser !== $userId) {
                throw GrantsDomainException::because('signer_not_employee', [], 403);
            }

            return;
        }

        if ($userId === $employeeUser || $userId === (string) $sheet->researcher_signed_by) {
            throw GrantsDomainException::because('four_eyes_violation', [], 403);
        }

        $manager = $this->projects->find((string) $sheet->project_id)->project_manager_user_id;

        if ($manager !== null && $manager !== $userId) {
            throw GrantsDomainException::because('signer_not_project_manager', [], 403);
        }
    }

    private function assertWithinAttendance(RdInnosuisseTimesheet $sheet): void
    {
        $others = (float) RdInnosuisseTimesheet::query()->where('employee_id', $sheet->employee_id)->where('period_year', $sheet->period_year)
            ->where('period_month', $sheet->period_month)->whereKeyNot($sheet->id)->get(['id', 'hours_logged'])->sum('hours_logged');

        $this->cost->assertWithinAttendance($others, (float) $sheet->hours_logged, (float) $sheet->total_employee_worked_hours_month);
    }

    /**
     * @return array<string, scalar|null>
     */
    private function figures(RdInnosuisseTimesheet $sheet): array
    {
        return [
            'timesheet' => (string) $sheet->id,
            'project' => (string) $sheet->project_id,
            'employee' => (string) $sheet->employee_id,
            'year' => (int) $sheet->period_year,
            'month' => (int) $sheet->period_month,
            'type' => $sheet->contribution_type->value,
            'hours' => number_format((float) $sheet->hours_logged, 2, '.', ''),
            'rate' => number_format((float) $sheet->applied_hourly_rate, 4, '.', ''),
            'cost' => number_format((float) $sheet->total_eligible_cost, 2, '.', ''),
        ];
    }
}
