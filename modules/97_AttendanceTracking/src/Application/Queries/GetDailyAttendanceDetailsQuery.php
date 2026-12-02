<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Queries;

use Carbon\CarbonImmutable;

final readonly class GetDailyAttendanceDetailsQuery
{
    public function __construct(
        public string $employeeId,
        public CarbonImmutable $workDate,
    ) {}
}
