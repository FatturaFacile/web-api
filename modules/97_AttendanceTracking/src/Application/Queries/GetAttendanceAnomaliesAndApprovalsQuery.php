<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Queries;

/**
 * The work queue of the personnel office for a month: the pending correction requests, the days with anomalies and the overtime to approve with
 * the state of the monthly close.
 */
final readonly class GetAttendanceAnomaliesAndApprovalsQuery
{
    public function __construct(
        public int $year,
        public int $month,
        public ?string $jurisdiction = null,
        public ?string $employeeId = null,
    ) {}
}
