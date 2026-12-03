<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Services;

use Modules\SupplierCatalog\Domain\Values\DiscountRule;

/**
 * Net unit price of an article. The price of a supplier file refers to `multiplier` articles (1, 10, 100 or 1000: METEL, ELDAS and
 * DATANORM price units), so the unit list price is the file price divided by the multiplier; the discount chain then applies in cascade:
 * net = unit list x (1 - S1/100) x (1 - S2/100) x (1 - S3/100), or the fixed net price of the rule.
 */
final class PriceCalculator
{
    public static function unitList(float $listPrice, int $multiplier): float
    {
        return $multiplier > 1 ? $listPrice / $multiplier : $listPrice;
    }

    /**
     * @param  array{0: float, 1: float, 2: float}  $discounts  percentages
     */
    public static function cascade(float $unitList, array $discounts): float
    {
        $net = $unitList;

        foreach ($discounts as $percent) {
            $net *= 1 - max(0.0, min(100.0, $percent)) / 100;
        }

        return $net;
    }

    /**
     * Net price per unit: the fixed net price of the rule (per article) wins over any cascade; a net price list ignores the discounts.
     */
    public static function net(float $listPrice, int $multiplier, bool $isNetPrice, ?DiscountRule $rule): float
    {
        $multiplier = $rule->multiplierOverride ?? $multiplier;

        if ($rule?->netOverridePrice !== null) {
            return round($rule->netOverridePrice, 4);
        }

        $unit = self::unitList($listPrice, max(1, $multiplier));

        return round($isNetPrice || $rule === null ? $unit : self::cascade($unit, $rule->chain()), 4);
    }

    /**
     * Relative change in percent; a new article priced from zero counts as +100 %.
     */
    public static function deltaPercent(float $old, float $new): float
    {
        if ($old <= 0.0) {
            return $new > 0.0 ? 100.0 : 0.0;
        }

        return round(($new - $old) / $old * 100, 3);
    }

    /**
     * Sale price that keeps the margin on sales (profit / sale price) when the cost moves to `$newCost`.
     */
    public static function salePreservingMargin(float $oldCost, float $oldSale, float $newCost): ?float
    {
        if ($oldSale <= 0.0) {
            return null;
        }

        $margin = ($oldSale - $oldCost) / $oldSale;

        return $margin >= 1.0 ? null : round($newCost / (1 - $margin), 2);
    }

    /**
     * Sale price that keeps the absolute profit per unit (sale price minus cost) when the cost moves to `$newCost`.
     */
    public static function salePreservingAmount(float $oldCost, float $oldSale, float $newCost): ?float
    {
        if ($oldSale <= 0.0) {
            return null;
        }

        return round($oldSale + ($newCost - $oldCost), 2);
    }
}
