<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Handlers;

use Modules\IndustrialCostAccounting\Application\Commands\ExecuteStepDownCostCenterAllocationCommand;
use Modules\IndustrialCostAccounting\Application\Services\BabAllocationEngineService;
use Modules\IndustrialCostAccounting\Models\CostAllocationCascadeRun;

/**
 * Command handler of ExecuteStepDownCostCenterAllocationCommand.
 */
final class ExecuteStepDownCostCenterAllocationHandler
{
    public function __construct(private readonly BabAllocationEngineService $engine) {}

    public function handle(ExecuteStepDownCostCenterAllocationCommand $command): CostAllocationCascadeRun
    {
        return $this->engine->execute($command);
    }
}
