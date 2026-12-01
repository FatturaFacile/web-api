<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Queries;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;

/**
 * The inspection-ready audit of the working time: the SECO / ArG audit of the Swiss employees or the LUL / D.Lgs. 66/2003 audit of the Italian
 * ones, over a date range, for everybody or one employee or department.
 */
final readonly class ExportInspectionAuditReportQuery
{
    public const int MAXIMUM_RANGE_DAYS = 366;

    public function __construct(
        public Jurisdiction $jurisdiction,
        public CarbonImmutable $from,
        public CarbonImmutable $to,
        public ?string $employeeId = null,
        public ?string $departmentId = null,
    ) {}
}
