<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Services;

use Modules\MasterProductionSchedule\Domain\Enums\LotSizingPolicy;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ScheduleParameters;

/**
 * Sizes an MPS receipt for a requirement.
 *
 * - LotForLot: exactly the requirement.
 * - FixedOrderQty: whole multiples of the fixed quantity.
 * - EconomicOrderQty_EOQ: whole multiples of the economic order quantity.
 * - PeriodOrderQty: exactly the requirement, which the projection widens to cover several buckets (see coverBuckets()).
 * The minimum order quantity and the order multiple apply to every policy afterwards.
 */
final class LotSizingEngine
{
    public function size(float $requirement, ScheduleParameters $parameters): float
    {
        if ($requirement <= 0.0) {
            return 0.0;
        }

        $quantity = match ($parameters->policy) {
            LotSizingPolicy::LotForLot, LotSizingPolicy::PeriodOrderQty => $requirement,
            LotSizingPolicy::FixedOrderQty => $this->wholeMultiples($requirement, $parameters->fixedOrderQty),
            LotSizingPolicy::EconomicOrderQty => $this->wholeMultiples($requirement, $parameters->eoqQty),
        };

        $quantity = max($quantity, $parameters->minimumOrderQty);
        $quantity = $this->wholeMultiples($quantity, $parameters->orderMultipleQty);

        return round($quantity, 4);
    }

    /**
     * Number of buckets one order covers: only PeriodOrderQty looks beyond the current bucket.
     */
    public function coverBuckets(ScheduleParameters $parameters): int
    {
        return $parameters->policy === LotSizingPolicy::PeriodOrderQty ? max(1, $parameters->periodOrderBuckets) : 1;
    }

    private function wholeMultiples(float $quantity, float $step): float
    {
        if ($step <= 0.0) {
            return $quantity;
        }

        // The epsilon keeps 0.3 / 0.1 from rounding up to 4 steps.
        return ceil(round($quantity / $step, 6)) * $step;
    }
}
