<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Commands;

/**
 * Books a pool vehicle for an employee for a period.
 */
final readonly class BookPoolVehicleCommand
{
    public function __construct(
        public string $tenantId,
        public string $vehicleId,
        public string $employeeId,
        public string $startDatetime,
        public string $endDatetime,
        public ?string $purpose = null,
    ) {}
}
