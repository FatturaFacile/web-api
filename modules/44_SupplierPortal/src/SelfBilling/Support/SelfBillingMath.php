<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Support;

use Modules\GeneralLedger\Services\Tax\Decimal;

/**
 * Exact decimal helpers of the self-billing: quantities at four decimals, rates at two, amounts rounded half away from
 * zero to two decimals, as the invoices of the company are. Floats never enter.
 */
final class SelfBillingMath
{
    public static function quantity(string $value): string
    {
        return bcadd(Decimal::normalize($value), '0', 4);
    }

    public static function rate(string $value): string
    {
        return bcadd(Decimal::normalize($value), '0', 2);
    }

    public static function amount(string $value): string
    {
        return Decimal::round2($value);
    }

    /**
     * Net amount of a line: quantity times unit price, rounded to two decimals.
     */
    public static function lineNet(string $quantity, string $unitPrice): string
    {
        return Decimal::round2(Decimal::mul($quantity, $unitPrice));
    }

    /**
     * VAT on a taxable amount at a rate in percent, rounded to two decimals.
     */
    public static function tax(string $taxable, string $ratePercent): string
    {
        return Decimal::round2(Decimal::div(Decimal::mul($taxable, $ratePercent), '100'));
    }

    public static function sum(string ...$values): string
    {
        $total = '0';

        foreach ($values as $value) {
            $total = Decimal::add($total, $value);
        }

        return Decimal::round2($total);
    }

    /**
     * Format of a decimal with $scale decimals and no grouping, for XML.
     */
    public static function plain(string $value, int $scale): string
    {
        return bcadd(Decimal::normalize($value), '0', $scale);
    }
}
