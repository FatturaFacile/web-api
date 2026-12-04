<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Domain\Services;

/**
 * Decimal-string arithmetic of the till (bcmath): amounts have 2 decimals, quantities and unit prices up to 4. No float ever touches a total.
 */
final class PosMoney
{
    public static function norm(string|int|float|null $value, int $scale = 2): string
    {
        if ($value === null || $value === '') {
            return bcadd('0', '0', $scale);
        }

        return bcround(self::plain($value), $scale);
    }

    public static function add(string $a, string $b, int $scale = 2): string
    {
        return bcadd($a, $b, $scale);
    }

    public static function sub(string $a, string $b, int $scale = 2): string
    {
        return bcsub($a, $b, $scale);
    }

    public static function mul(string $a, string $b, int $scale = 2): string
    {
        return bcround(bcmul($a, $b, 8), $scale);
    }

    public static function cmp(string $a, string $b, int $scale = 2): int
    {
        return bccomp($a, $b, $scale);
    }

    public static function isPositive(string $a, int $scale = 2): bool
    {
        return bccomp($a, '0', $scale) > 0;
    }

    public static function isZero(string $a, int $scale = 2): bool
    {
        return bccomp($a, '0', $scale) === 0;
    }

    public static function min(string $a, string $b, int $scale = 2): string
    {
        return bccomp($a, $b, $scale) <= 0 ? $a : $b;
    }

    /**
     * Swiss cash rounding: to the nearest 0.05, halves away from zero.
     */
    public static function roundToFiveCentimes(string $amount): string
    {
        return bcdiv(bcround(bcmul($amount, '20', 6), 0), '20', 2);
    }

    /**
     * Float-safe string for a number that may arrive as a float from JSON.
     */
    private static function plain(string|int|float $value): string
    {
        if (is_float($value)) {
            return number_format($value, 8, '.', '');
        }

        return (string) $value;
    }
}
