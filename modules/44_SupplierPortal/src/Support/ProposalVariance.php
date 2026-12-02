<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Support;

use Carbon\CarbonImmutable;
use Modules\Procurement\Support\Decimal;

/**
 * Variances between an order line and what the supplier proposes, in exact decimals (never floats): percent change of a
 * quantity or a price, and the shift of a delivery date in days.
 */
final class ProposalVariance
{
    /**
     * Percent change from the original to the proposed value (four decimals, half away from zero); null when the original
     * is not positive, because a percent of zero is meaningless.
     */
    public static function percent(string $original, string $proposed): ?string
    {
        if (! Decimal::isPositive($original)) {
            return null;
        }

        return Decimal::round(bcmul(bcdiv(Decimal::sub($proposed, $original, 8), $original, 12), '100', 12), 4);
    }

    /**
     * Days the proposed date is later (positive) or earlier (negative) than the original one; null when one is missing.
     */
    public static function days(?string $original, ?string $proposed): ?int
    {
        if ($original === null || $proposed === null) {
            return null;
        }

        return (int) CarbonImmutable::parse($original)->startOfDay()->diffInDays(CarbonImmutable::parse($proposed)->startOfDay(), false);
    }
}
