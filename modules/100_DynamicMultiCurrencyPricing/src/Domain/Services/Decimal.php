<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Services;

/**
 * Exact decimal arithmetic over bcmath strings. Money, FX rates and percentages never touch a float: every operation works on
 * strings and a result is rounded half up (away from zero) only where `round()` says so.
 */
final class Decimal
{
    /** Working precision of the intermediate results. */
    public const int WORK_SCALE = 10;

    public static function of(string|int|float|null $value, int $scale = self::WORK_SCALE): string
    {
        $text = $value === null || $value === '' ? '0' : self::plain((string) $value);

        return self::round($text, $scale);
    }

    public static function add(string $a, string $b, int $scale = self::WORK_SCALE): string
    {
        return bcadd(self::plain($a), self::plain($b), $scale);
    }

    public static function sub(string $a, string $b, int $scale = self::WORK_SCALE): string
    {
        return bcsub(self::plain($a), self::plain($b), $scale);
    }

    public static function mul(string $a, string $b, int $scale = self::WORK_SCALE): string
    {
        return bcmul(self::plain($a), self::plain($b), $scale);
    }

    public static function div(string $a, string $b, int $scale = self::WORK_SCALE): string
    {
        return bcdiv(self::plain($a), self::plain($b), $scale);
    }

    public static function cmp(string $a, string $b, int $scale = self::WORK_SCALE): int
    {
        return bccomp(self::plain($a), self::plain($b), $scale);
    }

    public static function isPositive(string $value): bool
    {
        return self::cmp($value, '0') > 0;
    }

    public static function isNegative(string $value): bool
    {
        return self::cmp($value, '0') < 0;
    }

    public static function abs(string $value): string
    {
        $plain = self::plain($value);

        return str_starts_with($plain, '-') ? substr($plain, 1) : $plain;
    }

    /**
     * Round half up (away from zero) to `$places` decimals.
     */
    public static function round(string $value, int $places): string
    {
        $plain = self::plain($value);
        $half = '0.'.str_repeat('0', $places).'5';

        return str_starts_with($plain, '-')
            ? bcsub($plain, $half, $places)
            : bcadd($plain, $half, $places);
    }

    /**
     * Largest multiple of `$step` that is not above `$value` (value and step positive).
     */
    public static function floorToStep(string $value, string $step, int $scale): string
    {
        $quotient = bcdiv(self::plain($value), self::plain($step), 0);

        return bcmul($quotient, self::plain($step), $scale);
    }

    /**
     * Smallest multiple of `$step` that is not below `$value` (value and step positive).
     */
    public static function ceilToStep(string $value, string $step, int $scale): string
    {
        $floor = self::floorToStep($value, $step, $scale);

        // Compared at the working precision: a value 47.0004 is above the grid point 47.00 even at two decimals.
        return bccomp($floor, self::plain($value), self::WORK_SCALE) === 0 ? $floor : bcadd($floor, self::plain($step), $scale);
    }

    /**
     * Pull a number written by PHP (scientific notation, padded zeros) into a plain decimal string bcmath accepts.
     */
    public static function plain(string $value): string
    {
        $value = trim($value);

        if ($value === '' || ! is_numeric($value)) {
            return '0';
        }

        if (stripos($value, 'e') !== false) {
            $value = rtrim(rtrim(sprintf('%.12F', (float) $value), '0'), '.');
        }

        return str_starts_with($value, '+') ? substr($value, 1) : $value;
    }
}
