<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Queries;

/**
 * The monthly timesheet of an employee: one row per day with the punches, the scheduled and worked time, the flextime delta, the overtime, the
 * meal voucher and the compliance status.
 */
final readonly class GetEmployeeMonthlyTimesheetQuery
{
    public function __construct(
        public string $employeeId,
        public int $year,
        public int $month,
    ) {}
}
