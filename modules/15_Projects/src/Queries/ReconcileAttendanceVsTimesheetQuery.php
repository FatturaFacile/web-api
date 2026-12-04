<?php

declare(strict_types=1);

namespace Modules\Projects\Queries;

/**
 * Compares, day by day and week by week, the hours logged on projects with the hours the employee clocked (Mod 072).
 */
final readonly class ReconcileAttendanceVsTimesheetQuery
{
    public function __construct(public string $employeeId, public string $from, public string $to) {}
}
