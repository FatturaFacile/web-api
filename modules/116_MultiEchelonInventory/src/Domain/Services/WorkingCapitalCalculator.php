<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Services;

/**
 * Working capital arithmetic: inventory turnover (ITR = annual COGS / average inventory value), days sales of inventory (DSI = 365 / ITR), the
 * SLOB (slow-moving and obsolete) ageing and the what-if of the service levels.
 *
 * SLOB: stock with no outbound movement for 90 days or more, in the buckets 90-179, 180-364 and 365+ days. Dead stock of class Z is the value of
 * the Z-class items inside those buckets.
 *
 * What-if: the safety stock is linear in the z-score, SS = z * sqrt(LT * sigma_D^2 + D^2 * sigma_LT^2), so moving a quadrant from one service
 * level to another changes the safety stock of each of its items to z' * sqrt(...); valued at the unit cost that is the working capital delta.
 */
final class WorkingCapitalCalculator
{
    /** @var array<int, int> minimum idle days (also the bucket key), widest first */
    public const array SLOB_BUCKETS = [365 => 365, 180 => 180, 90 => 90];

    public static function inventoryTurnover(float $annualCogs, float $averageInventoryValue): float
    {
        return $averageInventoryValue > 0.0 ? $annualCogs / $averageInventoryValue : 0.0;
    }

    public static function daysSalesOfInventory(float $annualCogs, float $averageInventoryValue): float
    {
        $turnover = self::inventoryTurnover($annualCogs, $averageInventoryValue);

        return $turnover > 0.0 ? 365.0 / $turnover : 0.0;
    }

    /**
     * The SLOB bucket of an idle time: '365', '180', '90' or null when the stock is still moving.
     */
    public static function slobBucket(int $idleDays): ?string
    {
        foreach (self::SLOB_BUCKETS as $key => $minimum) {
            if ($idleDays >= $minimum) {
                return (string) $key;
            }
        }

        return null;
    }

    /**
     * @param  list<array{value: float, idle_days: int, is_class_z: bool}>  $stock  one entry per item and warehouse with stock on hand
     * @return array{total_value: float, share_pct: float, dead_stock_z_value: float, buckets: list<array{key: string, min_days: int, value: float, item_count: int}>}
     */
    public static function slob(array $stock): array
    {
        $buckets = [];
        foreach (array_reverse(self::SLOB_BUCKETS, true) as $key => $minimum) {
            $buckets[(string) $key] = ['key' => (string) $key, 'min_days' => $minimum, 'value' => 0.0, 'item_count' => 0];
        }

        $inventory = 0.0;
        $slob = 0.0;
        $deadZ = 0.0;
        foreach ($stock as $entry) {
            $inventory += $entry['value'];
            $bucket = self::slobBucket($entry['idle_days']);
            if ($bucket === null) {
                continue;
            }

            $buckets[$bucket]['value'] += $entry['value'];
            $buckets[$bucket]['item_count']++;
            $slob += $entry['value'];
            $deadZ += $entry['is_class_z'] ? $entry['value'] : 0.0;
        }

        return [
            'total_value' => round($slob, 2),
            'share_pct' => $inventory > 0.0 ? round($slob / $inventory * 100.0, 2) : 0.0,
            'dead_stock_z_value' => round($deadZ, 2),
            'buckets' => array_values(array_map(static fn (array $bucket): array => ['value' => round($bucket['value'], 2)] + $bucket, $buckets)),
        ];
    }

    /**
     * @param  list<array{quadrant: string, z_score: float, lead_time_days: float, demand_std_dev: float, seasonal_daily_demand: float, lead_time_std_dev_days: float, unit_cost: float}>  $rows
     * @param  array<string, float|int>  $newServiceLevels  percent per quadrant; a quadrant that is not given keeps its current service level
     * @return array{quadrants: list<array{quadrant: string, current_service_level_pct: float|null, new_service_level_pct: float|null, current_safety_stock_value: float, projected_safety_stock_value: float, delta: float}>, current_safety_stock_value: float, projected_safety_stock_value: float, delta: float}
     */
    public static function whatIf(array $rows, array $newServiceLevels, array $currentServiceLevels = []): array
    {
        $perQuadrant = [];
        foreach (AbcXyzClassifier::quadrants() as $quadrant) {
            $perQuadrant[$quadrant] = ['current' => 0.0, 'projected' => 0.0];
        }

        foreach ($rows as $row) {
            $quadrant = $row['quadrant'];
            if (! isset($perQuadrant[$quadrant])) {
                continue;
            }

            $uncertainty = SafetyStockCalculator::uncertainty($row['lead_time_days'], $row['demand_std_dev'], $row['seasonal_daily_demand'], $row['lead_time_std_dev_days']);
            $newZ = isset($newServiceLevels[$quadrant]) ? InverseNormal::zScoreForServiceLevel((float) $newServiceLevels[$quadrant]) : $row['z_score'];

            $perQuadrant[$quadrant]['current'] += max(0.0, $row['z_score']) * $uncertainty * $row['unit_cost'];
            $perQuadrant[$quadrant]['projected'] += max(0.0, $newZ) * $uncertainty * $row['unit_cost'];
        }

        $quadrants = [];
        $current = 0.0;
        $projected = 0.0;
        foreach ($perQuadrant as $quadrant => $values) {
            $current += $values['current'];
            $projected += $values['projected'];
            $quadrants[] = [
                'quadrant' => $quadrant,
                'current_service_level_pct' => isset($currentServiceLevels[$quadrant]) ? (float) $currentServiceLevels[$quadrant] : null,
                'new_service_level_pct' => isset($newServiceLevels[$quadrant]) ? (float) $newServiceLevels[$quadrant] : (isset($currentServiceLevels[$quadrant]) ? (float) $currentServiceLevels[$quadrant] : null),
                'current_safety_stock_value' => round($values['current'], 2),
                'projected_safety_stock_value' => round($values['projected'], 2),
                'delta' => round($values['projected'] - $values['current'], 2),
            ];
        }

        return [
            'quadrants' => $quadrants,
            'current_safety_stock_value' => round($current, 2),
            'projected_safety_stock_value' => round($projected, 2),
            'delta' => round($projected - $current, 2),
        ];
    }
}
