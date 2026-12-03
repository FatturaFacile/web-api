<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Services;

/**
 * Standard versus actual decomposition of a cost center (positive = unfavorable, negative = favorable):
 *  - price / spending  = (actual rate − standard rate) × actual hours
 *  - efficiency        = (actual hours − standard hours allowed) × standard rate
 *  - volume absorption = (normal capacity hours − actual hours) × standard fixed rate  (the cost of the idle capacity)
 */
final class VarianceCalculator
{
    /**
     * @return array{price: float, efficiency: float, volume: float, total: float, actual_rate: float, standard_fixed_rate: float}
     */
    public static function decompose(
        float $actualCost,
        float $actualHours,
        float $standardHoursAllowed,
        float $normalHours,
        float $standardRate,
        float $fixedPool,
    ): array {
        $actualRate = $actualHours > 0.0 ? $actualCost / $actualHours : 0.0;
        $standardFixedRate = $normalHours > 0.0 ? $fixedPool / $normalHours : 0.0;

        $price = ($actualRate - $standardRate) * $actualHours;
        $efficiency = ($actualHours - $standardHoursAllowed) * $standardRate;
        $volume = ($normalHours - $actualHours) * $standardFixedRate;

        return [
            'price' => round($price, 4),
            'efficiency' => round($efficiency, 4),
            'volume' => round($volume, 4),
            'total' => round($price + $efficiency + $volume, 4),
            'actual_rate' => round($actualRate, 6),
            'standard_fixed_rate' => round($standardFixedRate, 6),
        ];
    }
}
