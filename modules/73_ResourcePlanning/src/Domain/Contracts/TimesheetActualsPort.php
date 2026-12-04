<?php

declare(strict_types=1);

namespace Modules\ResourcePlanning\Domain\Contracts;

/**
 * Hours actually booked on the timesheets (Mod 015), the actual side of a planned allocation.
 */
interface TimesheetActualsPort
{
    /**
     * Hours of an employee booked on a project (and on one WBS node when given) between two dates, rejected sheets excluded.
     *
     * @return array{total: float, billable: float, approved: float}
     */
    public function workedHours(string $employeeId, string $projectId, ?string $wbsNodeId, string $from, string $to): array;
}
