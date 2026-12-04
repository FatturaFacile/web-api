<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;

/**
 * Pure arithmetic of the Swiss Verrechnungssteuer (withholding tax on dividends and similar benefits, 35%): the tax on a gross
 * benefit rounded to the cent, the date by which it must be declared and paid (30 days after the due date of the benefit, art. 16 VStG),
 * the date after which a refund claim expires (three years after the end of the calendar year of the due date, art. 32 VStG) and the
 * state of a deadline against today. The rate and the periods are values of the rule table, passed in.
 */
final class VerrechnungssteuerCalculator
{
    /**
     * @return array{gross: string, rate: string, tax: string, net: string}
     */
    public function compute(string $grossAmount, string $ratePercent): array
    {
        $grossCents = Cents::from($grossAmount);
        $basisPoints = (int) round(((float) $ratePercent) * 100);
        $taxCents = intdiv($grossCents * $basisPoints + 5000, 10000);

        return [
            'gross' => Cents::format($grossCents),
            'rate' => number_format((float) $ratePercent, 2, '.', ''),
            'tax' => Cents::format($taxCents),
            'net' => Cents::format($grossCents - $taxCents),
        ];
    }

    public function paymentDeadline(CarbonImmutable $dueDate, int $days): CarbonImmutable
    {
        return $dueDate->startOfDay()->addDays($days);
    }

    public function claimDeadline(CarbonImmutable $dueDate, int $years): CarbonImmutable
    {
        return CarbonImmutable::create($dueDate->year + $years, 12, 31)->startOfDay();
    }

    /**
     * @return array{days_remaining: int, overdue: bool}
     */
    public function deadlineState(CarbonImmutable $deadline, CarbonImmutable $today): array
    {
        $days = (int) $today->startOfDay()->diffInDays($deadline->startOfDay(), false);

        return ['days_remaining' => $days, 'overdue' => $days < 0];
    }
}
