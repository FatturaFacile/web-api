<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\BillsPortfolio\Domain\Enums\PortfolioListType;

/**
 * Bank terms of a presentation list. Bank days are the days from the presentation to the maturity plus the value days the bank applies. By type:
 *
 * - discount: interest on the nominal for the bank days, commissions, the net proceeds are credited at once;
 * - SBF: the advance is a percentage of the nominal, interest runs on the advance, the net is the advance less interest and commissions;
 * - after collection: nothing is credited until the maturity, no interest, the commissions are charged at collection;
 * - cheque deposit: nothing is financed, the cheque is credited at the value date.
 */
final class BillDiscountCalculator
{
    public static function bankDays(string $presentationDate, string $dueDate, int $valueDays): int
    {
        $days = (int) CarbonImmutable::parse($presentationDate)->diffInDays(CarbonImmutable::parse($dueDate), false);

        return max(0, $days) + max(0, $valueDays);
    }

    public static function dayBasis(string $currency): int
    {
        return strtoupper($currency) === 'CHF' ? 365 : 360;
    }

    /**
     * The terms of one effect of the list.
     *
     * @return array{exposure: string, bank_days: int, interest: string, commission: string, net: string}
     */
    public static function quote(
        PortfolioListType $type,
        string $nominal,
        string $dueDate,
        string $presentationDate,
        string $ratePercentage,
        string $advancePercentage,
        int $valueDays,
        string $commissionPercentage,
        string $commissionFixed,
        string $currency = 'EUR',
    ): array {
        $days = self::bankDays($presentationDate, $dueDate, $valueDays);
        $commission = Money::add(Money::percent($nominal, $commissionPercentage), Money::halfUp($commissionFixed));

        return match ($type) {
            PortfolioListType::DISTINTA_SCONTO => self::discount($nominal, $nominal, $days, $ratePercentage, $commission, $currency),
            PortfolioListType::DISTINTA_SBF => self::discount($nominal, Money::percent($nominal, $advancePercentage), $days, $ratePercentage, $commission, $currency),
            PortfolioListType::DISTINTA_DOPO_INCASSO => ['exposure' => '0.00', 'bank_days' => $days, 'interest' => '0.00', 'commission' => $commission, 'net' => '0.00'],
            PortfolioListType::DISTINTA_VERSAMENTO_ASSEGNI => ['exposure' => '0.00', 'bank_days' => max(0, $valueDays), 'interest' => '0.00', 'commission' => $commission, 'net' => Money::sub($nominal, $commission)],
        };
    }

    /**
     * @return array{exposure: string, bank_days: int, interest: string, commission: string, net: string}
     */
    private static function discount(string $nominal, string $base, int $days, string $rate, string $commission, string $currency): array
    {
        $interest = Money::interest($base, $rate, $days, self::dayBasis($currency));
        $net = Money::sub(Money::sub($base, $interest), $commission);

        return ['exposure' => $base, 'bank_days' => $days, 'interest' => $interest, 'commission' => $commission, 'net' => $net];
    }

    /** The value date of a cheque deposit: the deposit date plus the bank value days. */
    public static function valueDate(string $depositDate, int $valueDays): string
    {
        return CarbonImmutable::parse($depositDate)->addDays(max(0, $valueDays))->toDateString();
    }
}
