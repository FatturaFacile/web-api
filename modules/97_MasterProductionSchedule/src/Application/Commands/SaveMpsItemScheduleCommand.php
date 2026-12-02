<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Commands;

use Modules\MasterProductionSchedule\Domain\Enums\LotSizingPolicy;
use Modules\MasterProductionSchedule\Domain\Enums\NetDemandConsumptionRule;

/**
 * Adds an item to a horizon (`id` null, `horizonId` given) or changes its lot sizing and stock parameters (`id` given, the
 * horizon is the one of the schedule). A null initial on-hand quantity is read from the warehouse inventory.
 */
final readonly class SaveMpsItemScheduleCommand
{
    public function __construct(
        public string $tenantId,
        public ?string $horizonId,
        public ?string $id,
        public string $mfgItemId,
        public ?string $warehouseId,
        public LotSizingPolicy $policy,
        public float $fixedOrderQty,
        public float $eoqQty,
        public int $periodOrderBuckets,
        public float $minimumOrderQty,
        public float $orderMultipleQty,
        public int $leadTimeDays,
        public float $safetyStockQty,
        public ?float $initialOnHandQty,
        public ?NetDemandConsumptionRule $rule,
        public float $salesQuotaSharePct,
    ) {}
}
