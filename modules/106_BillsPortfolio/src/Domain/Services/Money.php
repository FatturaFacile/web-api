<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Services;

/**
 * Exact decimal arithmetic (bcmath) on amounts with two decimals, half up rounding.
 */
final class Money
{
    private const int SCALE = 8;

    public static function halfUp(string $value): string
    {
        $negative = str_starts_with($value, '-');
        $abs = ltrim($value, '-');
        $rounded = bcadd(bcadd($abs, '0.005', self::SCALE), '0', 2);

        return ($negative && bccomp($rounded, '0', 2) !== 0 ? '-' : '').$rounded;
    }

    public static function norm(string|int|float|null $value): string
    {
        return self::halfUp(number_format((float) $value, 8, '.', ''));
    }

    public static function add(string $left, string $right): string
    {
        return bcadd($left, $right, 2);
    }

    public static function sub(string $left, string $right): string
    {
        return bcsub($left, $right, 2);
    }

    public static function compare(string $left, string $right): int
    {
        return bccomp($left, $right, 2);
    }

    public static function isPositive(string $value): bool
    {
        return bccomp($value, '0', 2) > 0;
    }

    public static function isZero(string $value): bool
    {
        return bccomp($value, '0', 2) === 0;
    }

    /** `amount x percentage / 100`, rounded. */
    public static function percent(string $amount, string $percentage): string
    {
        return self::halfUp(bcdiv(bcmul($amount, $percentage, self::SCALE), '100', self::SCALE));
    }

    /** `amount x rate / 1000`, rounded. */
    public static function perMille(string $amount, string $rate): string
    {
        return self::halfUp(bcdiv(bcmul($amount, $rate, self::SCALE), '1000', self::SCALE));
    }

    /**
     * Annual rate on an amount for a number of days: amount x rate / 100 x days / basis.
     */
    public static function interest(string $amount, string $annualRatePercentage, int $days, int $basis = 360): string
    {
        $yearly = bcdiv(bcmul($amount, $annualRatePercentage, self::SCALE), '100', self::SCALE);

        return self::halfUp(bcdiv(bcmul($yearly, (string) max(0, $days), self::SCALE), (string) $basis, self::SCALE));
    }

    /**
     * @param  list<string>  $values
     */
    public static function sum(array $values): string
    {
        $total = '0.00';

        foreach ($values as $value) {
            $total = self::add($total, $value);
        }

        return $total;
    }
}
