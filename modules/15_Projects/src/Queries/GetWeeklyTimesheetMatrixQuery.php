<?php

declare(strict_types=1);

namespace Modules\Projects\Queries;

/**
 * The weekly grid of an employee: rows, daily totals, billable split, rate snapshots, period status and the comparison
 * with the clocked attendance of each day.
 */
final readonly class GetWeeklyTimesheetMatrixQuery
{
    public function __construct(public string $employeeId, public string $weekIso) {}
}
