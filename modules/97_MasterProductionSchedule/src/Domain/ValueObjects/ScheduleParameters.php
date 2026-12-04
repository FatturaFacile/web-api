<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\ValueObjects;

use Modules\MasterProductionSchedule\Domain\Enums\LotSizingPolicy;

/**
 * Lot sizing and stock parameters of one item schedule.
 */
final readonly class ScheduleParameters
{
    public function __construct(
        public LotSizingPolicy $policy,
        public float $initialOnHand,
        public float $safetyStock,
        public float $fixedOrderQty = 0.0,
        public float $eoqQty = 0.0,
        public int $periodOrderBuckets = 1,
        public float $minimumOrderQty = 0.0,
        public float $orderMultipleQty = 0.0,
    ) {}
}
