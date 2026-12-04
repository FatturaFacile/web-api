<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Services;

use Modules\IndustrialCostAccounting\Domain\Contracts\CostAccountingMethodologyStrategyInterface;

/**
 * Arithmetic of the activity based costing: pool rates, the cost of a batch from its actual driver consumption, the three contribution margin levels
 * and the margin erosion test against the traditional volume-based overhead.
 */
final class ActivityCostMath
{
    public static function poolRate(float $totalActivityCost, float $totalDriverVolume): float
    {
        return $totalDriverVolume > 0.0 ? round($totalActivityCost / $totalDriverVolume, 6) : 0.0;
    }

    /**
     * @param  array{quantity: float, selling_price: float, direct_material: float, direct_labor: float, direct_machine: float, sub_activity_cost: float, consumption: array<string, float>}  $item
     * @param  array<string, array{rate: float, name: string, unit: string}>  $pools  by pool code
     * @return array{abc_activities: list<array{pool: string, name: string, driver_volume: float, rate: float, cost: float}>, abc_overhead: float, traditional_overhead: float, structure: array{inventory_cost: float, capitalized_overhead: float, excluded_sub_activity: float, excluded_admin_commercial: float, full_cost: float}, unit_industrial_cost: float, unit_full_cost: float, traditional_unit_cost: float, revenue: float, cm1: float, cm2: float, cm3: float, abc_margin_pct: float, traditional_margin_pct: float, low_volume_margin_erosion: bool}
     */
    public static function costBatch(
        array $item,
        array $pools,
        float $traditionalOverheadPerUnit,
        CostAccountingMethodologyStrategyInterface $strategy,
        float $adminOverheadRatePct,
        float $erosionThresholdPct,
    ): array {
        $quantity = $item['quantity'];
        $activities = [];
        $abcOverhead = 0.0;

        foreach ($item['consumption'] as $code => $volume) {
            $pool = $pools[$code] ?? null;

            if ($pool === null || $volume <= 0.0) {
                continue;
            }

            $cost = round($volume * $pool['rate'], 4);
            $abcOverhead += $cost;
            $activities[] = ['pool' => $code, 'name' => $pool['name'], 'driver_volume' => round($volume, 6), 'rate' => $pool['rate'], 'cost' => $cost];
        }

        $abcOverhead = round($abcOverhead, 4);
        $direct = $item['direct_material'] + $item['direct_labor'] + $item['direct_machine'];
        $admin = round(($direct + $abcOverhead) * $adminOverheadRatePct / 100, 4);
        $structure = $strategy->costStructure($direct, $abcOverhead, $item['sub_activity_cost'], $admin);

        $revenue = round($quantity * $item['selling_price'], 4);
        $cm1 = round($revenue - $item['direct_material'] - $item['direct_labor'], 4);
        $cm2 = round($cm1 - $item['direct_machine'], 4);
        $cm3 = round($cm2 - $abcOverhead, 4);

        $traditionalOverhead = round($traditionalOverheadPerUnit * $quantity, 4);
        $traditionalMargin = $revenue > 0.0 ? round(($revenue - $direct - $traditionalOverhead) / $revenue * 100, 4) : 0.0;
        $abcMargin = $revenue > 0.0 ? round($cm3 / $revenue * 100, 4) : 0.0;

        return [
            'abc_activities' => $activities,
            'abc_overhead' => $abcOverhead,
            'traditional_overhead' => $traditionalOverhead,
            'structure' => $structure,
            'unit_industrial_cost' => $quantity > 0.0 ? round($structure['inventory_cost'] / $quantity, 6) : 0.0,
            'unit_full_cost' => $quantity > 0.0 ? round($structure['full_cost'] / $quantity, 6) : 0.0,
            'traditional_unit_cost' => $quantity > 0.0 ? round(($direct + $traditionalOverhead) / $quantity, 6) : 0.0,
            'revenue' => $revenue,
            'cm1' => $cm1,
            'cm2' => $cm2,
            'cm3' => $cm3,
            'abc_margin_pct' => $abcMargin,
            'traditional_margin_pct' => $traditionalMargin,
            'low_volume_margin_erosion' => $revenue > 0.0 && $abcMargin < $erosionThresholdPct && $abcMargin < $traditionalMargin,
        ];
    }
}
