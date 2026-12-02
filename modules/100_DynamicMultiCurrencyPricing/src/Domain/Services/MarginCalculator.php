<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Services;

/**
 * Gross margin of a sales line against its purchase cost: `(net selling price - cost) / net selling price * 100`, with the cost already
 * converted into the selling currency.
 */
final class MarginCalculator
{
    /**
     * The margin in percent (4 decimals), or null when the net price is not positive (free goods have no meaningful margin).
     */
    public function marginPercent(string $netSellingPrice, string $convertedCost): ?string
    {
        if (! Decimal::isPositive($netSellingPrice)) {
            return null;
        }

        $ratio = Decimal::div(Decimal::sub($netSellingPrice, $convertedCost, 8), $netSellingPrice, 10);

        return Decimal::round(Decimal::mul($ratio, '100', 8), 4);
    }

    /**
     * Whether the margin is below the required minimum; a line sold for nothing against a real cost is below any minimum.
     */
    public function isBelow(?string $marginPercent, string $requiredMinPercent, string $convertedCost): bool
    {
        if ($marginPercent === null) {
            return Decimal::isPositive($convertedCost);
        }

        return Decimal::cmp($marginPercent, $requiredMinPercent, 4) < 0;
    }
}
