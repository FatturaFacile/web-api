<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Services;

use Modules\BillsPortfolio\Domain\Enums\StampStatus;

/**
 * Proportional stamp duty of the bills of exchange (imposta di bollo cambiaria): a rate per mille on each started block of the rounding unit of the
 * amount (Italy: 12 per mille on the pagherò, 11 per mille on the accepted drafts, on every 100 euro or fraction). The rates come from the stamp
 * rules table, so a country can change them (Switzerland, Art. 990 ff. CO) without a release.
 */
final class StampDutyCalculator
{
    /**
     * The statutory duty of a bill.
     */
    public static function expected(string $amount, string $ratePerMille, string $roundingUnit = '100.00', string $minimum = '0.00'): string
    {
        if (! Money::isPositive($amount) || ! Money::isPositive($ratePerMille)) {
            return '0.00';
        }

        $base = $amount;

        if (Money::isPositive($roundingUnit)) {
            $blocks = bcdiv($amount, $roundingUnit, 0);

            if (bccomp(bcmul($blocks, $roundingUnit, 2), $amount, 2) < 0) {
                $blocks = bcadd($blocks, '1', 0);
            }

            $base = bcmul($blocks, $roundingUnit, 2);
        }

        $duty = Money::perMille($base, $ratePerMille);

        return Money::compare($duty, $minimum) < 0 ? Money::halfUp($minimum) : $duty;
    }

    /**
     * Regular when the declared duty covers the statutory amount; a bill that owes nothing is not due.
     */
    public static function assess(string $expected, ?string $declared): StampStatus
    {
        if (! Money::isPositive($expected)) {
            return StampStatus::NON_DOVUTO;
        }

        return $declared !== null && Money::compare(Money::halfUp($declared), $expected) >= 0 ? StampStatus::REGOLARE : StampStatus::INSUFFICIENTE;
    }

    /** What is missing on the instrument (zero when regular). */
    public static function shortfall(string $expected, ?string $declared): string
    {
        $missing = Money::sub($expected, Money::halfUp($declared ?? '0'));

        return Money::isPositive($missing) ? $missing : '0.00';
    }
}
