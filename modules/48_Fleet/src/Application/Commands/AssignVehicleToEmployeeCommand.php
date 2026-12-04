<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Commands;

/**
 * Assigns (or reassigns) a vehicle to an employee from a date, with the fiscal usage of the assignment and the monthly contribution
 * the employee pays for private use. The previous driver's assignment ends on the same date.
 */
final readonly class AssignVehicleToEmployeeCommand
{
    public function __construct(
        public string $tenantId,
        public string $vehicleId,
        public ?string $employeeId,
        public ?string $driverLabel,
        public string $effectiveDate,
        public string $usageClassification,
        public string $monthlyWithholding = '0',
        public ?int $odometerKm = null,
        public ?string $notes = null,
    ) {}
}
