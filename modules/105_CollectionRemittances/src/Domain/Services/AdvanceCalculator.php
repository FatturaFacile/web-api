<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

use Carbon\CarbonImmutable;

/**
 * Exact decimal arithmetic (bcmath) of the advance on a remittance: the advance amount, the estimated passive interest on the advance account
 * (conto anticipi SBF) from the execution date to each due date, and the traffic light percentages of a credit line.
 */
final class AdvanceCalculator
{
    private const int SCALE = 8;

    /** Half up rounding to 2 decimals. */
    public static function halfUp(string $value): string
    {
        $negative = str_starts_with($value, '-');
        $abs = ltrim($value, '-');
        $rounded = bcadd(bcadd($abs, '0.005', self::SCALE), '0', 2);

        return ($negative && bccomp($rounded, '0', 2) !== 0 ? '-' : '').$rounded;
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

    /** The advance on an amount: amount x percentage / 100. */
    public static function advance(string $amount, string $percentage): string
    {
        return self::halfUp(bcdiv(bcmul($amount, $percentage, self::SCALE), '100', self::SCALE));
    }

    /**
     * Passive interest of an advance: advance x annual rate / 100 x days / year basis (360 for EUR, 365 for CHF).
     */
    public static function interest(string $advance, string $annualRatePercentage, string $fromDate, string $dueDate, string $currency = 'EUR'): string
    {
        $days = max(0, CarbonImmutable::parse($fromDate)->diffInDays(CarbonImmutable::parse($dueDate), false));
        $basis = strtoupper($currency) === 'CHF' ? '365' : '360';
        $yearly = bcdiv(bcmul($advance, $annualRatePercentage, self::SCALE), '100', self::SCALE);

        return self::halfUp(bcdiv(bcmul($yearly, (string) (int) $days, self::SCALE), $basis, self::SCALE));
    }

    /** Utilisation of a line in percent with one decimal (0 when nothing is granted). */
    public static function utilizationPercentage(string $utilized, string $granted): float
    {
        if (bccomp($granted, '0', 2) <= 0) {
            return 0.0;
        }

        return round((float) bcdiv(bcmul($utilized, '100', self::SCALE), $granted, 4), 1);
    }
}
