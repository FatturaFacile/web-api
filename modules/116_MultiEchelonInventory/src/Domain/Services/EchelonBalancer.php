<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Services;

/**
 * Horizontal balancing of the warehouses of a company: transfer vs. buy.
 *
 * A (item, destination) is in need when its projected available stock is at or below its reorder point (and it has one): the quantity needed
 * is max(EOQ, ROP + SS - projected). The other warehouses lend their excess stock, Available - max(ROP, D_seasonal * N excess days), the central
 * hub (primary warehouse) first, then the largest excess; one need can be served by several donors, and a donor's excess is shared by all the needs
 * (the largest deficit is served first). Whole units only. What the transfers do not cover is the purchase order suggestion.
 *
 * A transfer is suggested when it is cheaper than buying: the cost of a transfer (a share of the ordering cost plus a handling rate on the value
 * moved) must not exceed what it saves (the ordering cost of the purchase avoided, pro rata to the quantity covered, plus the holding cost of the
 * excess stock for the N days).
 */
final class EchelonBalancer
{
    /**
     * @param  list<array{key: string, stock_item_id: string, warehouse_id: string, projected_available: float, rop: float, safety_stock: float, eoq: float, ordering_cost: float, unit_cost: float, unit_holding_cost: float}>  $needs
     * @param  list<array{stock_item_id: string, warehouse_id: string, is_hub: bool, available: float, rop: float, seasonal_daily_demand: float, excess_days?: int}>  $donors  the stock of every warehouse, needs included (excess_days: the donor warehouse policy, default the argument)
     * @return array<string, array{needed_qty: float, transferred_qty: float, po_qty: float, transfers: list<array{source_warehouse_id: string, qty: float, source_available_qty: float, source_excess_qty: float, estimated_transfer_cost: float, estimated_po_savings: float}>}>
     */
    public static function balance(array $needs, array $donors, int $excessDays, float $transferFixedCostRatio = 0.25, float $transferHandlingRatePct = 1.0): array
    {
        $remainingExcess = [];
        $donorRows = [];
        foreach ($donors as $donor) {
            $excess = self::excess($donor['available'], $donor['rop'], $donor['seasonal_daily_demand'], $donor['excess_days'] ?? $excessDays);
            $slot = $donor['stock_item_id'].'|'.$donor['warehouse_id'];
            $remainingExcess[$slot] = $excess;
            $donorRows[$donor['stock_item_id']][] = $donor + ['slot' => $slot, 'excess' => $excess];
        }

        $inNeed = array_values(array_filter($needs, static fn (array $need): bool => $need['rop'] > 0.0 && $need['projected_available'] <= $need['rop']));
        usort($inNeed, static fn (array $left, array $right): int => ($right['rop'] - $right['projected_available']) <=> ($left['rop'] - $left['projected_available']) ?: strcmp($left['key'], $right['key']));

        $result = [];
        foreach ($inNeed as $need) {
            $needed = max($need['eoq'], $need['rop'] + $need['safety_stock'] - $need['projected_available']);
            $candidates = array_values(array_filter(
                $donorRows[$need['stock_item_id']] ?? [],
                static fn (array $donor): bool => $donor['warehouse_id'] !== $need['warehouse_id'] && floor($remainingExcess[$donor['slot']]) >= 1.0
            ));
            usort($candidates, static fn (array $left, array $right): int => ($right['is_hub'] <=> $left['is_hub'])
                ?: ($remainingExcess[$right['slot']] <=> $remainingExcess[$left['slot']])
                ?: strcmp($left['warehouse_id'], $right['warehouse_id']));

            $remaining = $needed;
            $transfers = [];
            foreach ($candidates as $donor) {
                if ($remaining <= 0.0) {
                    break;
                }

                $quantity = min(ceil($remaining), floor($remainingExcess[$donor['slot']]));
                if ($quantity < 1.0) {
                    continue;
                }

                $cost = round($transferFixedCostRatio * $need['ordering_cost'] + $transferHandlingRatePct / 100.0 * $quantity * $need['unit_cost'], 2);
                $coveredShare = $needed > 0.0 ? min(1.0, $quantity / $needed) : 0.0;
                $savings = round($need['ordering_cost'] * $coveredShare + $quantity * $need['unit_holding_cost'] * $excessDays / 365.0, 2);
                if ($savings < $cost) {
                    continue;
                }

                $transfers[] = [
                    'source_warehouse_id' => $donor['warehouse_id'],
                    'qty' => $quantity,
                    'source_available_qty' => $donor['available'],
                    'source_excess_qty' => $donor['excess'],
                    'estimated_transfer_cost' => $cost,
                    'estimated_po_savings' => $savings,
                ];
                $remainingExcess[$donor['slot']] -= $quantity;
                $remaining -= $quantity;
            }

            $transferred = array_sum(array_column($transfers, 'qty'));
            $result[$need['key']] = [
                'needed_qty' => $needed,
                'transferred_qty' => (float) $transferred,
                'po_qty' => max(0.0, $needed - $transferred),
                'transfers' => $transfers,
            ];
        }

        return $result;
    }

    /**
     * Excess stock of a warehouse: Available - max(ROP, D_seasonal * N), never negative.
     */
    public static function excess(float $available, float $rop, float $seasonalDailyDemand, int $excessDays): float
    {
        return max(0.0, $available - max($rop, $seasonalDailyDemand * $excessDays));
    }
}
