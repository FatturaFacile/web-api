<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Commands;

use Carbon\CarbonImmutable;

/**
 * Rebuild the daily timesheet of an employee from the punches and judge it against the labour law. The days after it up to the end of the week
 * follow (the overtime of a day depends on the days before it), and so does the next day (the daily rest).
 */
final readonly class EvaluateDailyLaborLawComplianceCommand
{
    public function __construct(
        public string $employeeId,
        public CarbonImmutable $workDate,
        public bool $cascade = true,
    ) {}
}
