<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\ValueObjects;

/** Hours of one employee in a period: paid at payroll (Mod 051) against the hours booked on job orders (Mod 049 / 056). */
final readonly class EmployeeHours
{
    /**
     * @param  numeric-string  $payrollHours
     * @param  numeric-string  $directHours
     * @param  numeric-string  $payrollCost  total employer cost of the period
     */
    public function __construct(
        public string $employeeId,
        public ?string $departmentId,
        public string $payrollHours,
        public string $directHours,
        public string $payrollCost,
    ) {}
}
