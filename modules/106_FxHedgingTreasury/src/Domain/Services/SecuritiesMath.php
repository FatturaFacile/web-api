<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\Enums\AssetClass;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Valuation maths of the securities portfolio. Bonds and time deposits are quoted in percent of the nominal (price 100 = par), funds and equities
 * per unit. Accrued interest (rateo) of a bond runs from the last coupon date: the coupon schedule is walked back from the maturity date in steps
 * of 12/frequency months; a time deposit accrues simple interest ACT/365 from the purchase date.
 */
final class SecuritiesMath
{
    public const array FREQUENCIES = ['none' => 0, 'at_maturity' => 0, 'annual' => 1, 'semiannual' => 2, 'quarterly' => 4, 'monthly' => 12];

    public static function isQuotedInPercent(AssetClass $class): bool
    {
        return in_array($class, [AssetClass::TimeDeposit, AssetClass::GovernmentBond, AssetClass::CorporateBond], true);
    }

    /** Amount of a quantity at a price: quantity x price / 100 for percent-quoted classes, quantity x price otherwise. */
    public static function amount(AssetClass $class, string $quantity, string $price): string
    {
        $gross = Dec::mul($quantity, $price);

        return Dec::money(self::isQuotedInPercent($class) ? Dec::div($gross, '100') : $gross);
    }

    public static function unrealizedPnl(AssetClass $class, string $quantity, string $averagePrice, string $marketPrice): string
    {
        return Dec::money(Dec::sub(self::amount($class, $quantity, $marketPrice), self::amount($class, $quantity, $averagePrice)));
    }

    public static function accruedInterest(AssetClass $class, string $nominal, ?string $couponRate, string $frequency, ?CarbonImmutable $purchaseDate, ?CarbonImmutable $maturityDate, CarbonImmutable $asOf): string
    {
        if ($couponRate === null || Dec::isZero($couponRate) || ! in_array($class, [AssetClass::TimeDeposit, AssetClass::GovernmentBond, AssetClass::CorporateBond], true)) {
            return '0.00';
        }

        $asOf = $asOf->startOfDay();

        if ($class === AssetClass::TimeDeposit) {
            if ($purchaseDate === null || $asOf->lessThanOrEqualTo($purchaseDate->startOfDay())) {
                return '0.00';
            }

            $end = $maturityDate !== null && $asOf->greaterThan($maturityDate->startOfDay()) ? $maturityDate->startOfDay() : $asOf;
            $days = (string) (int) $purchaseDate->startOfDay()->diffInDays($end);

            return Dec::money(Dec::div(Dec::mul(Dec::mul($nominal, Dec::div($couponRate, '100')), $days), '365'));
        }

        $perYear = self::FREQUENCIES[$frequency] ?? 0;

        if ($perYear === 0) {
            return '0.00';
        }

        $step = intdiv(12, $perYear);
        $anchor = $maturityDate?->startOfDay() ?? $purchaseDate?->startOfDay();

        if ($anchor === null) {
            return '0.00';
        }

        if ($maturityDate !== null && $asOf->greaterThanOrEqualTo($maturityDate->startOfDay())) {
            return '0.00';
        }

        // Walk the schedule to the coupon period that contains the as-of date.
        if ($maturityDate !== null) {
            $next = $anchor;
            $last = $next->subMonthsNoOverflow($step);

            while ($last->greaterThan($asOf)) {
                $next = $last;
                $last = $next->subMonthsNoOverflow($step);
            }
        } else {
            $last = $anchor;
            $next = $last->addMonthsNoOverflow($step);

            while ($next->lessThanOrEqualTo($asOf)) {
                $last = $next;
                $next = $last->addMonthsNoOverflow($step);
            }
        }

        $period = (int) $last->diffInDays($next);
        $elapsed = (int) $last->diffInDays($asOf);

        if ($period <= 0 || $elapsed <= 0) {
            return '0.00';
        }

        $coupon = Dec::div(Dec::mul($nominal, Dec::div($couponRate, '100')), (string) $perYear);

        return Dec::money(Dec::mul($coupon, Dec::div((string) $elapsed, (string) $period)));
    }

    /** Annual interest income of a holding at the coupon: nominal x coupon rate. */
    public static function annualIncome(AssetClass $class, string $nominal, ?string $couponRate): string
    {
        if ($couponRate === null || ! in_array($class, [AssetClass::TimeDeposit, AssetClass::GovernmentBond, AssetClass::CorporateBond], true)) {
            return '0.00';
        }

        return Dec::money(Dec::mul($nominal, Dec::div($couponRate, '100')));
    }

    /** Weighted average price after a purchase of $quantity at $price on top of an existing position. */
    public static function averagePrice(string $heldQuantity, string $heldAveragePrice, string $boughtQuantity, string $price): string
    {
        $total = Dec::add($heldQuantity, $boughtQuantity);

        if (Dec::isZero($total)) {
            return Dec::round($price, 6);
        }

        $weighted = Dec::add(Dec::mul($heldQuantity, $heldAveragePrice), Dec::mul($boughtQuantity, $price));

        return Dec::round(Dec::div($weighted, $total), 6);
    }

    /** Approximate yield to maturity (percent) of a percent-quoted bond: (coupon + (100 - price) / years) / ((100 + price) / 2). */
    public static function approximateYieldToMaturity(string $couponRate, string $pricePercent, CarbonImmutable $asOf, ?CarbonImmutable $maturityDate): ?string
    {
        if ($maturityDate === null || ! $maturityDate->greaterThan($asOf) || Dec::isZero($pricePercent)) {
            return null;
        }

        $years = Dec::div((string) (int) $asOf->startOfDay()->diffInDays($maturityDate->startOfDay()), '365');

        if (Dec::isZero($years)) {
            return null;
        }

        $numerator = Dec::add($couponRate, Dec::div(Dec::sub('100', $pricePercent), $years));
        $denominator = Dec::div(Dec::add('100', $pricePercent), '2');

        return Dec::round(Dec::mul(Dec::div($numerator, $denominator), '100'), 4);
    }
}
