<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Support;

/**
 * Exact decimal arithmetic on numeric strings (bcmath), rounding half away from zero. Money and hours never go through floats.
 */
final class Decimal
{
    public static function norm(string|int|float|null $value): string
    {
        if ($value === null || $value === '') {
            return '0';
        }

        $text = is_float($value) ? rtrim(rtrim(number_format($value, 10, '.', ''), '0'), '.') : (string) $value;

        return is_numeric($text) ? $text : '0';
    }

    public static function add(string $a, string $b, int $scale = 10): string
    {
        return bcadd(self::norm($a), self::norm($b), $scale);
    }

    public static function sub(string $a, string $b, int $scale = 10): string
    {
        return bcsub(self::norm($a), self::norm($b), $scale);
    }

    public static function mul(string $a, string $b, int $scale = 10): string
    {
        return bcmul(self::norm($a), self::norm($b), $scale);
    }

    public static function div(string $a, string $b, int $scale = 10): string
    {
        return bccomp(self::norm($b), '0', $scale) === 0 ? '0' : bcdiv(self::norm($a), self::norm($b), $scale);
    }

    public static function cmp(string $a, string $b, int $scale = 10): int
    {
        return bccomp(self::norm($a), self::norm($b), $scale);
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
        return ltrim(self::norm($value), '-') === '' ? '0' : ltrim(self::norm($value), '-');
    }

    public static function min(string $a, string $b): string
    {
        return self::cmp($a, $b) <= 0 ? $a : $b;
    }

    public static function max(string $a, string $b): string
    {
        return self::cmp($a, $b) >= 0 ? $a : $b;
    }

    /**
     * Rounds half away from zero to the given number of decimals.
     */
    public static function round(string $value, int $scale): string
    {
        $value = self::norm($value);
        $half = '0.'.str_repeat('0', $scale).'5';

        return bccomp($value, '0', 12) >= 0
            ? bcadd(bcadd($value, $half, $scale + 1), '0', $scale)
            : bcsub(bcsub($value, $half, $scale + 1), '0', $scale);
    }

    public static function money(string $value): string
    {
        return self::round($value, 2);
    }

    public static function hours(string $value): string
    {
        return self::round($value, 4);
    }
}
