<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Queries;

use Carbon\CarbonImmutable;

final readonly class ExportSecoReportQuery
{
    public const int MAXIMUM_RANGE_DAYS = 366;

    public function __construct(
        public CarbonImmutable $from,
        public CarbonImmutable $to,
        public ?string $employeeId = null,
        public ?string $departmentId = null,
    ) {}
}
