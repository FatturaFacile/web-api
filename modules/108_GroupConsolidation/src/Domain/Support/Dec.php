<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Support;

use RoundingMode;

/**
 * Decimal-string arithmetic of the consolidation at the 4 decimals of the ledger amounts. Products are rounded half away from zero; rates keep 8 decimals.
 */
final class Dec
{
    public const int Scale = 4;

    public const int RateScale = 8;

    public static function zero(): string
    {
        return '0.0000';
    }

    public static function norm(string $value): string
    {
        return bcadd($value, '0', self::Scale);
    }

    public static function add(string $left, string $right): string
    {
        return bcadd($left, $right, self::Scale);
    }

    public static function sub(string $left, string $right): string
    {
        return bcsub($left, $right, self::Scale);
    }

    public static function neg(string $value): string
    {
        return bcmul($value, '-1', self::Scale);
    }

    public static function abs(string $value): string
    {
        return bccomp($value, '0', self::Scale) < 0 ? self::neg($value) : self::norm($value);
    }

    /**
     * Product of an amount and a factor (a rate or a share on a 0..1 scale), rounded to the scale of the amounts.
     */
    public static function mul(string $amount, string $factor): string
    {
        return bcadd(bcround(bcmul($amount, $factor, 12), self::Scale, RoundingMode::HalfAwayFromZero), '0', self::Scale);
    }

    /**
     * A share of an amount: the percentage is on a 0 to 100 scale.
     */
    public static function percentOf(string $amount, string $percentage): string
    {
        return self::mul($amount, bcdiv($percentage, '100', 12));
    }

    /**
     * Quotient rounded to the scale of the amounts; a zero divisor gives zero.
     */
    public static function div(string $amount, string $divisor): string
    {
        if (bccomp($divisor, '0', 12) === 0) {
            return self::zero();
        }

        return bcadd(bcround(bcdiv($amount, $divisor, 12), self::Scale, RoundingMode::HalfAwayFromZero), '0', self::Scale);
    }

    public static function cmp(string $left, string $right): int
    {
        return bccomp($left, $right, self::Scale);
    }

    public static function isZero(string $value): bool
    {
        return bccomp($value, '0', self::Scale) === 0;
    }

    public static function isPositive(string $value): bool
    {
        return bccomp($value, '0', self::Scale) > 0;
    }

    public static function isNegative(string $value): bool
    {
        return bccomp($value, '0', self::Scale) < 0;
    }

    public static function min(string $left, string $right): string
    {
        return self::cmp($left, $right) <= 0 ? self::norm($left) : self::norm($right);
    }

    public static function max(string $left, string $right): string
    {
        return self::cmp($left, $right) >= 0 ? self::norm($left) : self::norm($right);
    }

    /**
     * @param  iterable<string>  $values
     */
    public static function sum(iterable $values): string
    {
        $total = self::zero();

        foreach ($values as $value) {
            $total = self::add($total, $value);
        }

        return $total;
    }

    public static function rate(string $value): string
    {
        return bcadd($value, '0', self::RateScale);
    }

    /**
     * 1 for a positive amount, -1 for a negative one, 0 for zero.
     */
    public static function sign(string $value): int
    {
        return bccomp($value, '0', self::Scale);
    }
}
