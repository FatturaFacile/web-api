<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Commands;

use Modules\AttendanceTracking\Domain\Enums\OvertimeCompensationMode;

/**
 * Approve the overtime of a month, split it between the time bank and the payroll, lock the daily timesheets and hand the payroll payload to Mod
 * 076 / 077.
 */
final readonly class ApproveOvertimeAndCloseMonthlyAttendanceCommand
{
    /**
     * @param  list<string>|null  $employeeIds  null closes every employee with a profile or a timesheet in the month
     * @param  array<string, array{mode: OvertimeCompensationMode, approved_minutes: int|null}>  $allocations  by employee id
     */
    public function __construct(
        public int $year,
        public int $month,
        public string $closedByUserId,
        public ?array $employeeIds = null,
        public OvertimeCompensationMode $defaultMode = OvertimeCompensationMode::TimeBankGleitzeit,
        public array $allocations = [],
    ) {}
}
