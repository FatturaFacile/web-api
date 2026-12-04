<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Commands;

/**
 * Calculates the fringe benefit of every vehicle assigned to an employee for a month (YYYY-MM), optionally for one legal entity, and
 * hands the amounts to payroll.
 */
final readonly class CalculateMonthlyVehicleFringeBenefitCommand
{
    public function __construct(
        public string $tenantId,
        public string $period,
        public ?string $legalEntityId = null,
        public bool $syncPayroll = true,
    ) {}
}
