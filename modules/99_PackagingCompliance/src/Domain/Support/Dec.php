<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Support;

use InvalidArgumentException;

/**
 * Arbitrary precision decimal helpers (bcmath) for weights, rates and money. Every value is a numeric string; rounding is half-up (away from zero).
 */
final class Dec
{
    public const int SCALE = 10;

    public static function of(string|int|float|null $value): string
    {
        if ($value === null || $value === '') {
            return '0';
        }

        if (is_float($value)) {
            return rtrim(rtrim(number_format($value, self::SCALE, '.', ''), '0'), '.') ?: '0';
        }

        $text = trim((string) $value);

        if (! is_numeric($text)) {
            throw new InvalidArgumentException("Value [{$text}] is not numeric.");
        }

        if (stripos($text, 'e') !== false) {
            return self::of((float) $text);
        }

        return $text;
    }

    public static function add(string $a, string $b): string
    {
        return bcadd($a, $b, self::SCALE);
    }

    public static function sub(string $a, string $b): string
    {
        return bcsub($a, $b, self::SCALE);
    }

    public static function mul(string $a, string $b): string
    {
        return bcmul($a, $b, self::SCALE);
    }

    public static function div(string $a, string $b): string
    {
        if (bccomp($b, '0', self::SCALE) === 0) {
            throw new InvalidArgumentException('Division by zero.');
        }

        return bcdiv($a, $b, self::SCALE);
    }

    public static function cmp(string $a, string $b): int
    {
        return bccomp($a, $b, self::SCALE);
    }

    public static function isPositive(string $value): bool
    {
        return self::cmp($value, '0') > 0;
    }

    public static function isZero(string $value): bool
    {
        return self::cmp($value, '0') === 0;
    }

    public static function min(string $a, string $b): string
    {
        return self::cmp($a, $b) <= 0 ? $a : $b;
    }

    public static function max(string $a, string $b): string
    {
        return self::cmp($a, $b) >= 0 ? $a : $b;
    }

    /** Rounds half-up to $scale decimals. */
    public static function round(string $value, int $scale): string
    {
        $offset = '0.'.str_repeat('0', $scale).'5';
        $shifted = self::cmp($value, '0') >= 0 ? bcadd($value, $offset, $scale + 1) : bcsub($value, $offset, $scale + 1);

        return bcadd($shifted, '0', $scale);
    }

    /** Smallest integer not below the value (values are never negative here). */
    public static function ceil(string $value): string
    {
        $integer = bcadd($value, '0', 0);

        return self::cmp($value, $integer) > 0 ? bcadd($integer, '1', 0) : $integer;
    }

    /** Percentage of an amount: $amount * $percent / 100. */
    public static function percent(string $amount, string $percent): string
    {
        return self::div(self::mul($amount, $percent), '100');
    }
}
