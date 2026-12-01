<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\F24;

use Carbon\CarbonImmutable;
use Modules\Treasury\Models\F24DelegationLine;

/**
 * Ravvedimento operoso of a late F24 payment: the reduced penalty and the daily legal interest, as extra lines of the
 * form (kind `ravvedimento_penalty` and `ravvedimento_interest`) next to the tax itself.
 *
 * The reduced penalty follows the usual tiers (0.1% per day of delay up to 14 days, then fixed percentages for the
 * short, intermediate and long ravvedimento). The percentages and the legal interest rate are parameters of the call so
 * that a change of law or of the yearly rate never needs a code change; the tributo codes of interest and penalty are the
 * ones of the reference table of the form, by family of tax.
 */
final class F24RavvedimentoCalculator
{
    /** Reduced penalty, as percent of the tax, per day of delay up to 14 days. */
    public const string SPRINT_DAILY_PERCENT = '0.1';

    /** @var array<int, string> reduced penalty (percent of the tax) of the other tiers, by upper bound in days */
    public const array TIERS = [30 => '1.5', 90 => '1.67', 365 => '3.75', 730 => '4.29'];

    /**
     * @return list<array<string, mixed>> the penalty and interest lines, empty when the payment is not late
     */
    public function lines(F24DelegationLine $taxLine, CarbonImmutable $dueDate, CarbonImmutable $paymentDate, string $legalInterestPercent): array
    {
        $days = (int) $dueDate->startOfDay()->diffInDays($paymentDate->startOfDay(), false);
        $tax = (string) $taxLine->debit_amount;

        if ($days <= 0 || bccomp($tax, '0', 2) !== 1) {
            return [];
        }

        [$interestCode, $penaltyCode] = $this->codes((string) $taxLine->section, (string) $taxLine->tax_code);
        $penalty = bcdiv(bcmul($tax, $this->penaltyPercent($days), 6), '100', 2);
        $interest = $this->interest($tax, $days, $dueDate, $legalInterestPercent);
        $lines = [];

        foreach ([[$penaltyCode, $penalty, F24DelegationLine::KIND_RAV_PENALTY], [$interestCode, $interest, F24DelegationLine::KIND_RAV_INTEREST]] as [$code, $amount, $kind]) {
            if (bccomp($amount, '0', 2) !== 1) {
                continue;
            }

            $lines[] = [
                'section' => F24DelegationLine::SECTION_ERARIO,
                'tax_code' => $code,
                'installment' => $taxLine->installment,
                'reference_year' => $taxLine->reference_year,
                'debit_amount' => $amount,
                'credit_amount' => '0.00',
                'line_kind' => $kind,
                'description' => $kind,
                'source_type' => $taxLine->source_type,
                'source_id' => $taxLine->source_id,
            ];
        }

        return $lines;
    }

    public function penaltyPercent(int $daysLate): string
    {
        if ($daysLate <= 14) {
            return bcmul(self::SPRINT_DAILY_PERCENT, (string) $daysLate, 4);
        }

        foreach (self::TIERS as $bound => $percent) {
            if ($daysLate <= $bound) {
                return $percent;
            }
        }

        return self::TIERS[730];
    }

    /**
     * Legal interest: tax x rate x days / (100 x days in the year); the days of a delay that crosses a year end are split.
     */
    private function interest(string $tax, int $days, CarbonImmutable $dueDate, string $percent): string
    {
        $total = '0';
        $cursor = $dueDate->startOfDay();
        $remaining = $days;

        while ($remaining > 0) {
            $yearEnd = $cursor->endOfYear()->startOfDay();
            $inYear = min($remaining, (int) $cursor->diffInDays($yearEnd->addDay()));
            $yearDays = $cursor->isLeapYear() ? 366 : 365;
            $total = bcadd($total, bcdiv(bcmul(bcmul($tax, $percent, 8), (string) $inYear, 8), (string) ($yearDays * 100), 8), 8);
            $cursor = $cursor->addDays($inYear);
            $remaining -= $inYear;
        }

        return $this->round($total);
    }

    private function round(string $value): string
    {
        return bcadd($value, '0.005', 2);
    }

    /**
     * @return array{0: string, 1: string} interest and penalty tributo codes
     */
    private function codes(string $section, string $taxCode): array
    {
        if ($section === F24DelegationLine::SECTION_ERARIO && preg_match('/^60\d{2}$/', $taxCode) === 1) {
            return ['1991', '8904'];
        }

        if ($section === F24DelegationLine::SECTION_ERARIO && preg_match('/^200\d$/', $taxCode) === 1) {
            return ['1989', '8918'];
        }

        return ['1989', '8901'];
    }
}
