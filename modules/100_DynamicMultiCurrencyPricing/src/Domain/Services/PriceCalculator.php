<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Services;

/**
 * Price arithmetic of a pegged price list, on exact decimals: the raw price is the base amount times the pegged FX rate times the markup;
 * the commercial price is that raw amount after the rounding profile.
 */
final class PriceCalculator
{
    /** Precision of the unrounded results, so the rounding profile never rounds a rounded number twice. */
    public const int RAW_SCALE = 8;

    /**
     * `base * fxRate * (1 + markup / 100)`: 1 unit of the base currency is `fxRate` units of the target currency.
     */
    public function rawPrice(string $basePrice, string $fxRate, string $markupPercentage): string
    {
        $converted = Decimal::mul($basePrice, $fxRate, self::RAW_SCALE);
        $factor = Decimal::add('1', Decimal::div($markupPercentage, '100', self::RAW_SCALE), self::RAW_SCALE);

        return Decimal::mul($converted, $factor, self::RAW_SCALE);
    }

    /**
     * Amount in another currency: `amount * rate` with `rate` units of the target per unit of the source.
     */
    public function convert(string $amount, string $rate, int $scale = self::RAW_SCALE): string
    {
        return Decimal::mul($amount, $rate, $scale);
    }

    /**
     * Unit price after the line discount: `unit * (1 - discount / 100)`.
     */
    public function netUnitPrice(string $unitPrice, string $discountPercentage): string
    {
        $factor = Decimal::sub('1', Decimal::div($discountPercentage, '100', self::RAW_SCALE), self::RAW_SCALE);

        return Decimal::mul($unitPrice, $factor, self::RAW_SCALE);
    }

    /**
     * Lowest net price that still earns `$marginPercentage` on `$cost`: `cost / (1 - margin / 100)`; null when the margin is 100 % or more.
     */
    public function priceForMargin(string $cost, string $marginPercentage): ?string
    {
        $divisor = Decimal::sub('1', Decimal::div($marginPercentage, '100', self::RAW_SCALE), self::RAW_SCALE);

        return Decimal::isPositive($divisor) ? Decimal::div($cost, $divisor, self::RAW_SCALE) : null;
    }
}
