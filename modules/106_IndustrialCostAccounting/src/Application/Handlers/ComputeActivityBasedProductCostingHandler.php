<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Handlers;

use Modules\IndustrialCostAccounting\Application\Commands\ComputeActivityBasedProductCostingCommand;
use Modules\IndustrialCostAccounting\Application\Services\ActivityBasedProductCostingService;
use Modules\IndustrialCostAccounting\Models\AbcProductCostCalculation;

/**
 * Command handler of ComputeActivityBasedProductCostingCommand.
 */
final class ComputeActivityBasedProductCostingHandler
{
    public function __construct(private readonly ActivityBasedProductCostingService $costing) {}

    /**
     * @return list<array{calculation: AbcProductCostCalculation, detail: array<string, mixed>}>
     */
    public function handle(ComputeActivityBasedProductCostingCommand $command): array
    {
        return $this->costing->compute($command);
    }
}
