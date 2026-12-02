<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Services;

use DateTimeImmutable;
use DomainException;
use Modules\DebtAndLeasing\Domain\ValueObjects\LeaseTerms;

/**
 * Lease maths shared by both jurisdictions: implicit-rate liability schedule (financial method / IFRS 16 /
 * FER 13), straight-line depreciation, pro-rata temporis deferral of the initial down payment
 * (maxicanone) and the fiscal-year reconciliation between patrimonial and financial method.
 */
final readonly class LeaseFinancialMethodCalculator
{
    public function __construct(private FinancialActuarialEngine $engine = new FinancialActuarialEngine) {}

    /**
     * Total days of the contract, both ends included (the denominator of the maxicanone deferral).
     */
    public function totalContractDays(DateTimeImmutable $start, DateTimeImmutable $end): int
    {
        if ($end < $start) {
            throw new DomainException('invalid_contract_dates');
        }

        return $this->engine->calendarDays($start, $end) + 1;
    }

    /**
     * Pro-rata temporis deferral of the maxicanone by fiscal year (exact contract days).
     *
     * @return list<array{fiscal_year: int, days: int, competence_amount: string, cumulative_competence: string, deferred_asset_end_of_year: string}>
     */
    public function maxicanoneDeferral(LeaseTerms $terms, FiscalYearCalendar $calendar): array
    {
        $total = $this->totalContractDays($terms->startDate, $terms->endDate);
        $amount = $this->engine->round($terms->initialDownPayment);
        $rows = [];
        $cumulative = '0.00';
        $years = $calendar->yearsBetween($terms->startDate, $terms->endDate);
        $lastYear = $years[array_key_last($years)];
        foreach ($years as $year) {
            $days = $calendar->overlapDays($year, $terms->startDate, $terms->endDate);
            $competence = $year === $lastYear
                ? bcsub($amount, $cumulative, FinancialActuarialEngine::MONEY_SCALE)
                : $this->engine->round(bcdiv(bcmul($amount, (string) $days, FinancialActuarialEngine::CALC_SCALE), (string) $total, FinancialActuarialEngine::CALC_SCALE));
            $cumulative = bcadd($cumulative, $competence, FinancialActuarialEngine::MONEY_SCALE);
            $rows[] = [
                'fiscal_year' => $year,
                'days' => $days,
                'competence_amount' => $competence,
                'cumulative_competence' => $cumulative,
                'deferred_asset_end_of_year' => bcsub($amount, $cumulative, FinancialActuarialEngine::MONEY_SCALE),
            ];
        }

        return $rows;
    }

    /**
     * Lease liability measured at the implicit rate.
     *
     * @return array{
     *     periodic_rate: string, annual_rate_percent: string, financed_amount: string,
     *     rows: list<array{installment_number: int, due_date: string, period_start_date: string, opening_liability: string, payment: string, interest: string, principal_reduction: string, closing_liability: string}>
     * }
     */
    public function liabilitySchedule(LeaseTerms $terms): array
    {
        $rate = $this->engine->leaseImplicitRate(
            $terms->assetValue,
            $terms->initialDownPayment,
            $terms->periodicInstallment,
            $terms->installments,
            $terms->redemptionAmount,
            $terms->frequency,
        );
        $periodic = $rate['periodic_rate'];
        $months = $terms->frequency->monthsPerPeriod();
        $opening = $rate['financed_amount'];
        $rows = [];
        $periodStart = $terms->startDate->setTime(0, 0);
        for ($number = 1; $number <= $terms->installments; $number++) {
            $due = $this->engine->addMonthsClamped($terms->startDate, $number * $months);
            $isLast = $number === $terms->installments;
            $payment = $isLast
                ? bcadd($terms->periodicInstallment, $terms->redemptionAmount, FinancialActuarialEngine::MONEY_SCALE)
                : $this->engine->round($terms->periodicInstallment);
            $interest = $this->engine->round(bcmul($opening, $periodic, FinancialActuarialEngine::CALC_SCALE));
            $reduction = bcsub($payment, $interest, FinancialActuarialEngine::MONEY_SCALE);
            if ($isLast) {
                $reduction = $opening;
                $interest = bcsub($payment, $opening, FinancialActuarialEngine::MONEY_SCALE);
            }
            $closing = bcsub($opening, $reduction, FinancialActuarialEngine::MONEY_SCALE);
            $rows[] = [
                'installment_number' => $number,
                'due_date' => $due->format('Y-m-d'),
                'period_start_date' => $periodStart->format('Y-m-d'),
                'opening_liability' => $opening,
                'payment' => $payment,
                'interest' => $interest,
                'principal_reduction' => $reduction,
                'closing_liability' => $closing,
            ];
            $opening = $closing;
            $periodStart = $due;
        }

        return [
            'periodic_rate' => $periodic,
            'annual_rate_percent' => $rate['annual_rate_percent'],
            'financed_amount' => $rate['financed_amount'],
            'rows' => $rows,
        ];
    }

    /**
     * Straight-line depreciation window (first and last day) of the leased asset.
     *
     * @return array{0: DateTimeImmutable, 1: DateTimeImmutable, 2: int}
     */
    public function depreciationWindow(LeaseTerms $terms): array
    {
        $months = $terms->usefulLifeMonths ?? $terms->installments * $terms->frequency->monthsPerPeriod();
        $start = $terms->startDate->setTime(0, 0);
        $end = $start->modify(sprintf('+%d months', $months))->modify('-1 day');

        return [$start, $end, (int) $start->diff($end)->days + 1];
    }

    /**
     * Art. 2427 n. 22 c.c. reconciliation: patrimonial method (what is booked) against the financial method.
     *
     * Per fiscal year: present value of the installments not yet due, effective financial charge,
     * net book value the asset would have, patrimonial costs (installments + maxicanone competence),
     * financial-method costs (depreciation + interest), pre-tax result delta and equity effect.
     *
     * @return list<array<string, int|string>>
     */
    public function notaIntegrativaTable(LeaseTerms $terms, FiscalYearCalendar $calendar, string $taxRatePercent = '0'): array
    {
        $liability = $this->liabilitySchedule($terms);
        $deferral = $this->maxicanoneDeferral($terms, $calendar);
        $deferralByYear = [];
        foreach ($deferral as $row) {
            $deferralByYear[$row['fiscal_year']] = $row;
        }
        [$depStart, $depEnd, $depDays] = $this->depreciationWindow($terms);
        $assetValue = $this->engine->round($terms->assetValue);
        $lastDue = new DateTimeImmutable($liability['rows'][array_key_last($liability['rows'])]['due_date']);
        $horizonEnd = max($terms->endDate, $depEnd, $lastDue);
        $taxRate = bcdiv($taxRatePercent, '100', FinancialActuarialEngine::CALC_SCALE);

        $result = [];
        $cumDepreciation = '0.00';
        $cumulativeDelta = '0.00';
        foreach ($calendar->yearsBetween($terms->startDate, $horizonEnd) as $year) {
            $yearStart = $calendar->start($year);
            $yearEnd = $calendar->end($year);

            // Canoni of the year (installments + redemption are not a period cost: only the periodic part).
            $installmentsPaid = '0.00';
            $interest = '0.00';
            $liabilityAtEnd = $liability['financed_amount'];
            if ($yearEnd < $terms->startDate) {
                $liabilityAtEnd = '0.00';
            }
            foreach ($liability['rows'] as $row) {
                $due = new DateTimeImmutable($row['due_date']);
                $start = new DateTimeImmutable($row['period_start_date']);
                if ($due >= $yearStart && $due <= $yearEnd) {
                    $periodic = $this->engine->round($terms->periodicInstallment);
                    $installmentsPaid = bcadd($installmentsPaid, $periodic, FinancialActuarialEngine::MONEY_SCALE);
                }
                $periodDays = max(1, $this->engine->calendarDays($start, $due));
                $overlap = $this->overlap($start, $due, $yearStart, $yearEnd);
                if ($overlap > 0) {
                    $interest = bcadd($interest, $this->engine->round(bcdiv(bcmul($row['interest'], (string) $overlap, FinancialActuarialEngine::CALC_SCALE), (string) $periodDays, FinancialActuarialEngine::CALC_SCALE)), FinancialActuarialEngine::MONEY_SCALE);
                }
                if ($due <= $yearEnd) {
                    $liabilityAtEnd = $row['closing_liability'];
                } elseif ($start <= $yearEnd && $yearEnd >= $terms->startDate) {
                    // Inside a running period: closing of the previous period plus the interest accrued so far.
                    $accruedDays = $this->engine->calendarDays($start, $yearEnd->modify('+1 day'));
                    $accrued = $this->engine->round(bcdiv(bcmul($row['interest'], (string) $accruedDays, FinancialActuarialEngine::CALC_SCALE), (string) $periodDays, FinancialActuarialEngine::CALC_SCALE));
                    $liabilityAtEnd = bcadd($row['opening_liability'], $accrued, FinancialActuarialEngine::MONEY_SCALE);
                }
            }

            $depDaysInYear = $calendar->overlapDays($year, $depStart, $depEnd);
            $depreciation = $depDaysInYear === 0
                ? '0.00'
                : $this->engine->round(bcdiv(bcmul($assetValue, (string) $depDaysInYear, FinancialActuarialEngine::CALC_SCALE), (string) $depDays, FinancialActuarialEngine::CALC_SCALE));
            $cumDepreciation = bcadd($cumDepreciation, $depreciation, FinancialActuarialEngine::MONEY_SCALE);
            if ($depEnd <= $yearEnd && bccomp($cumDepreciation, $assetValue, FinancialActuarialEngine::MONEY_SCALE) !== 0) {
                $depreciation = bcadd($depreciation, bcsub($assetValue, $cumDepreciation, FinancialActuarialEngine::MONEY_SCALE), FinancialActuarialEngine::MONEY_SCALE);
                $cumDepreciation = $assetValue;
            }
            $netBookValue = $yearEnd < $terms->startDate ? '0.00' : bcsub($assetValue, $cumDepreciation, FinancialActuarialEngine::MONEY_SCALE);

            $maxicanoneCompetence = $deferralByYear[$year]['competence_amount'] ?? '0.00';
            $deferredAsset = $deferralByYear[$year]['deferred_asset_end_of_year'] ?? (isset($deferral[0]) && $year > $calendar->yearOf($terms->endDate) ? '0.00' : $this->engine->round($terms->initialDownPayment));

            $patrimonialCost = bcadd($installmentsPaid, $maxicanoneCompetence, FinancialActuarialEngine::MONEY_SCALE);
            $financialCost = bcadd($depreciation, $interest, FinancialActuarialEngine::MONEY_SCALE);
            $delta = bcsub($patrimonialCost, $financialCost, FinancialActuarialEngine::MONEY_SCALE);
            $cumulativeDelta = bcadd($cumulativeDelta, $delta, FinancialActuarialEngine::MONEY_SCALE);

            $equityGross = bcsub(bcsub($netBookValue, $liabilityAtEnd, FinancialActuarialEngine::MONEY_SCALE), $deferredAsset, FinancialActuarialEngine::MONEY_SCALE);
            $tax = $this->engine->round(bcmul($equityGross, $taxRate, FinancialActuarialEngine::CALC_SCALE));

            $result[] = [
                'fiscal_year' => $year,
                'implicit_asset_value' => $assetValue,
                'depreciation_of_year' => $depreciation,
                'cumulative_depreciation' => $cumDepreciation,
                'net_book_value' => $netBookValue,
                'implicit_liability' => $liabilityAtEnd,
                'financial_charges' => $interest,
                'installments_paid' => $installmentsPaid,
                'maxicanone_competence' => $maxicanoneCompetence,
                'deferred_maxicanone' => $deferredAsset,
                'patrimonial_cost' => $patrimonialCost,
                'financial_method_cost' => $financialCost,
                'pre_tax_result_delta' => $delta,
                'cumulative_result_delta' => $cumulativeDelta,
                'equity_effect_gross' => $equityGross,
                'tax_effect' => $tax,
                'equity_effect_net' => bcsub($equityGross, $tax, FinancialActuarialEngine::MONEY_SCALE),
            ];
        }

        return $result;
    }

    /**
     * Days of the half-open period [start, end) falling inside the closed fiscal year [yearStart, yearEnd].
     */
    private function overlap(DateTimeImmutable $start, DateTimeImmutable $end, DateTimeImmutable $yearStart, DateTimeImmutable $yearEnd): int
    {
        $from = max($start, $yearStart);
        $to = min($end, $yearEnd->modify('+1 day'));

        return $to > $from ? $this->engine->calendarDays($from, $to) : 0;
    }
}
