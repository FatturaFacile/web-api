<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Contracts;

use Carbon\CarbonImmutable;

/**
 * The approved absences of an employee (leave, sickness): a day on leave has no scheduled time.
 */
interface ApprovedAbsencePort
{
    /**
     * @return array<string, true> the Y-m-d dates of the range on which the employee is absent, as array keys
     */
    public function absentDates(string $employeeId, CarbonImmutable $from, CarbonImmutable $to): array;
}
