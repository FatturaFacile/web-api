<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\ValueObjects;

/** Result of the reconciliation of one employee: paid hours, direct hours, the unallocated (indirect) remainder and the blended hourly cost. */
final readonly class HoursReconciliationLine
{
    /**
     * @param  numeric-string  $payrollHours
     * @param  numeric-string  $directHours
     * @param  numeric-string  $indirectHours  paid hours not booked on a job (workshop, meetings, idle time); never negative
     * @param  numeric-string  $overbookedHours  hours booked on jobs above the paid hours, a data quality finding
     * @param  numeric-string  $hourlyCostRate  blended cost per paid hour
     * @param  numeric-string  $indirectCost  indirect hours valued at the blended rate
     */
    public function __construct(
        public string $employeeId,
        public ?string $departmentId,
        public string $payrollHours,
        public string $directHours,
        public string $indirectHours,
        public string $overbookedHours,
        public string $hourlyCostRate,
        public string $indirectCost,
    ) {}
}
