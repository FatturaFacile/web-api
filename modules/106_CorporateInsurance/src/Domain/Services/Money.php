<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Services;

/**
 * Decimal-string money helpers (bcmath): amounts never pass through floats.
 */
final class Money
{
    /**
     * Half-up rounding to 2 decimals, symmetric for negative amounts.
     */
    public static function round(string|int|float $value): string
    {
        $value = self::normalize($value);
        $negative = bccomp($value, '0', 8) < 0;
        $rounded = bcdiv(bcadd(ltrim($value, '-'), '0.005', 8), '1', 2);

        return $negative && bccomp($rounded, '0', 2) > 0 ? '-'.$rounded : $rounded;
    }

    /**
     * A plain decimal string for a number, an integer, a numeric string or null (as zero).
     */
    public static function normalize(string|int|float|null $value): string
    {
        if ($value === null || $value === '') {
            return '0';
        }

        if (is_float($value)) {
            return rtrim(rtrim(number_format($value, 8, '.', ''), '0'), '.') ?: '0';
        }

        return (string) $value;
    }

    public static function add(string $left, string $right): string
    {
        return bcadd($left, $right, 6);
    }

    public static function sub(string $left, string $right): string
    {
        return bcsub($left, $right, 6);
    }

    public static function mul(string $left, string $right): string
    {
        return bcmul($left, $right, 6);
    }

    public static function compare(string $left, string $right): int
    {
        return bccomp($left, $right, 6);
    }

    public static function max(string $left, string $right): string
    {
        return self::compare($left, $right) >= 0 ? $left : $right;
    }

    public static function min(string $left, string $right): string
    {
        return self::compare($left, $right) <= 0 ? $left : $right;
    }

    public static function isPositive(string $value): bool
    {
        return bccomp($value, '0', 2) > 0;
    }
}
