<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Handlers;

use Illuminate\Database\Eloquent\Collection;
use Modules\IndustrialCostAccounting\Application\Commands\GenerateWipInventoryValuationCommand;
use Modules\IndustrialCostAccounting\Application\Services\WipInventoryValuationExportService;
use Modules\IndustrialCostAccounting\Models\WipInventoryValuation;

/**
 * Command handler of GenerateWipInventoryValuationCommand.
 */
final class GenerateWipInventoryValuationHandler
{
    public function __construct(private readonly WipInventoryValuationExportService $wip) {}

    /**
     * @return Collection<int, WipInventoryValuation>
     */
    public function handle(GenerateWipInventoryValuationCommand $command): Collection
    {
        return $this->wip->generate($command);
    }
}
