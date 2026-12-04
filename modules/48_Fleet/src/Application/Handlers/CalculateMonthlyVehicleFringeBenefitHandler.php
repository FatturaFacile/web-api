<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Handlers;

use Modules\Fleet\Application\Commands\CalculateMonthlyVehicleFringeBenefitCommand;
use Modules\Fleet\Models\FleetFringeBenefitResult;
use Modules\Fleet\Services\FringeBenefitService;

/**
 * Calculates the monthly fringe benefit of the assigned vehicles and syncs it to payroll.
 */
final readonly class CalculateMonthlyVehicleFringeBenefitHandler
{
    public function __construct(private FringeBenefitService $fringe) {}

    /**
     * @return array{period: string, results: list<FleetFringeBenefitResult>, skipped: list<array<string, string|null>>}
     */
    public function handle(CalculateMonthlyVehicleFringeBenefitCommand $command): array
    {
        return $this->fringe->calculate($command->tenantId, $command->period, $command->legalEntityId, $command->syncPayroll);
    }
}
