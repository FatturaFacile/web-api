<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Queries;

final readonly class ExportLulReportQuery
{
    public function __construct(
        public int $year,
        public int $month,
        public ?string $employeeId = null,
        public ?string $departmentId = null,
    ) {}
}
