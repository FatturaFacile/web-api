<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Services;

use Modules\SoftwareMspOperations\Domain\Support\Decimal;

/**
 * Formulas of the executive MSP indicators, on exact decimals.
 */
final class KpiCalculator
{
    /**
     * Monthly recurring revenue: each recurring amount spread over the months of its billing cycle.
     *
     * @param  list<array{amount: string, months: int}>  $recurring
     */
    public function mrr(array $recurring): string
    {
        $total = '0';

        foreach ($recurring as $item) {
            $total = Decimal::add($total, Decimal::div($item['amount'], (string) max(1, $item['months']), 8), 8);
        }

        return Decimal::money($total);
    }

    public function arr(string $mrr): string
    {
        return Decimal::money(Decimal::mul($mrr, '12', 8));
    }

    /**
     * Logo churn: customers lost in the window over the customers at its start, as a percentage.
     */
    public function logoChurnPercent(int $customersAtStart, int $customersLost): string
    {
        return $customersAtStart <= 0 ? '0.00' : Decimal::round(Decimal::mul(Decimal::div((string) $customersLost, (string) $customersAtStart, 8), '100', 6), 2);
    }

    /**
     * Net revenue churn: (MRR lost + contraction - expansion) over the MRR at the start; negative when the expansion beats the losses.
     */
    public function netRevenueChurnPercent(string $mrrAtStart, string $churnedMrr, string $contractionMrr, string $expansionMrr): string
    {
        if (! Decimal::isPositive($mrrAtStart)) {
            return '0.00';
        }

        $net = Decimal::sub(Decimal::add($churnedMrr, $contractionMrr, 8), $expansionMrr, 8);

        return Decimal::round(Decimal::mul(Decimal::div($net, $mrrAtStart, 8), '100', 6), 2);
    }

    /**
     * Share of the measured SLA targets that were met, as a percentage (100 when nothing was measured).
     */
    public function slaCompliancePercent(int $met, int $measured): string
    {
        return $measured <= 0 ? '100.00' : Decimal::round(Decimal::mul(Decimal::div((string) $met, (string) $measured, 8), '100', 6), 2);
    }

    /**
     * Hours consumed per 30 days, from the hours consumed in a window of days.
     */
    public function burnRatePer30Days(string $consumedHours, int $windowDays): string
    {
        return $windowDays <= 0 ? '0.00' : Decimal::round(Decimal::mul(Decimal::div($consumedHours, (string) $windowDays, 8), '30', 6), 2);
    }

    /**
     * Days the balance lasts at the current burn rate, null when nothing is consumed.
     */
    public function daysToDepletion(string $balanceHours, string $burnPer30Days): ?int
    {
        if (! Decimal::isPositive($burnPer30Days)) {
            return null;
        }

        return (int) floor((float) Decimal::div(Decimal::mul($balanceHours, '30', 8), $burnPer30Days, 4));
    }
}
