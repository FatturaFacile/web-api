<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Services;

/**
 * Money as integer cents: every amount of the module is computed in cents and written back with two decimals, so the totals reconcile to the cent.
 */
final class Cents
{
    public static function from(mixed $amount): int
    {
        $value = (float) $amount;

        return (int) round($value * 100 + ($value <=> 0.0) * 1e-7);
    }

    public static function format(int $cents): string
    {
        return ($cents < 0 ? '-' : '').intdiv(abs($cents), 100).'.'.str_pad((string) (abs($cents) % 100), 2, '0', STR_PAD_LEFT);
    }

    /**
     * Percentage of an amount, rounded half away from zero to the cent.
     */
    public static function percent(int $cents, float|string $percent): int
    {
        $value = $cents * (float) $percent / 100;

        return (int) round($value + ($value <=> 0.0) * 1e-7);
    }

    /**
     * Ratio a / b in percent with the given decimals, null when b is zero.
     */
    public static function ratioPercent(int $numerator, int $denominator, int $decimals = 4): ?float
    {
        return $denominator === 0 ? null : round($numerator / $denominator * 100, $decimals);
    }
}
