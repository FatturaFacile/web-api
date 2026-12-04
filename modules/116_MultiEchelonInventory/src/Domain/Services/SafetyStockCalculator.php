<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Services;

/**
 * Safety stock, reorder point and economic order quantity.
 *
 * - Combined uncertainty: SS = Z * sqrt(LT * sigma_D^2 + D_seasonal^2 * sigma_LT^2), the demand variability over the lead time plus the lead time
 *   variability at the seasonal daily demand.
 * - Reorder point: ROP = D_seasonal * LT + SS.
 * - Wilson: EOQ = sqrt(2 * D_annual * S / H), rounded up to a whole unit, then to the minimum order quantity and the pack multiple. With H <= 0
 *   or no annual demand there is no economic quantity (0).
 */
final class SafetyStockCalculator
{
    /**
     * sqrt(LT * sigma_D^2 + D_seasonal^2 * sigma_LT^2): the safety stock at a z-score of 1.
     */
    public static function uncertainty(float $leadTimeDays, float $demandStdDev, float $seasonalDailyDemand, float $leadTimeStdDev): float
    {
        $variance = max(0.0, $leadTimeDays) * $demandStdDev ** 2 + $seasonalDailyDemand ** 2 * $leadTimeStdDev ** 2;

        return sqrt(max(0.0, $variance));
    }

    public static function safetyStock(float $zScore, float $leadTimeDays, float $demandStdDev, float $seasonalDailyDemand, float $leadTimeStdDev): float
    {
        return max(0.0, $zScore) * self::uncertainty($leadTimeDays, $demandStdDev, $seasonalDailyDemand, $leadTimeStdDev);
    }

    public static function reorderPoint(float $seasonalDailyDemand, float $leadTimeDays, float $safetyStock): float
    {
        return max(0.0, $seasonalDailyDemand) * max(0.0, $leadTimeDays) + max(0.0, $safetyStock);
    }

    public static function unitHoldingCost(float $unitCost, float $holdingCostRatePct): float
    {
        return max(0.0, $unitCost) * max(0.0, $holdingCostRatePct) / 100.0;
    }

    public static function economicOrderQuantity(float $annualDemand, float $orderingCost, float $unitHoldingCost, float $minimumOrderQuantity = 0.0, float $packMultiple = 0.0): float
    {
        if ($unitHoldingCost <= 0.0 || $annualDemand <= 0.0) {
            return 0.0;
        }

        $quantity = ceil(sqrt(2.0 * $annualDemand * max(0.0, $orderingCost) / $unitHoldingCost));
        $quantity = max($quantity, $minimumOrderQuantity);

        if ($packMultiple > 0.0) {
            $quantity = ceil($quantity / $packMultiple) * $packMultiple;
        }

        return $quantity;
    }
}
