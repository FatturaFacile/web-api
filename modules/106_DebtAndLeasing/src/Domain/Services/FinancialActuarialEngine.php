<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Services;

use DateTimeImmutable;
use DomainException;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMode;
use Modules\DebtAndLeasing\Domain\Enums\DayCountConvention;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;
use Modules\DebtAndLeasing\Domain\ValueObjects\ScheduleSpec;

/**
 * Pure, arbitrary-precision (bcmath) actuarial engine for loans, mortgages and leases.
 *
 * Every amount and rate is a numeric string. Rates are annual percentages ("3.2500"), amounts are
 * rounded half-up to 2 decimals per installment row and the last row absorbs every rounding residual,
 * so the principal shares always add up to the financed principal.
 *
 * It has no framework dependency: persistence, tenancy and the ledger live in the application layer.
 */
final class FinancialActuarialEngine
{
    public const CALC_SCALE = 24;

    public const MONEY_SCALE = 2;

    public const RATE_SCALE = 6;

    // ------------------------------------------------------------------
    // Numeric helpers
    // ------------------------------------------------------------------

    /**
     * Half-up (away from zero) rounding of a decimal string.
     */
    public function round(string $value, int $scale = self::MONEY_SCALE): string
    {
        $half = '0.'.str_repeat('0', $scale).'5';
        $rounded = bccomp($value, '0', self::CALC_SCALE) >= 0
            ? bcadd($value, $half, $scale)
            : bcsub($value, $half, $scale);

        // Avoid "-0.00".
        return bccomp($rounded, '0', $scale) === 0 ? bcadd('0', '0', $scale) : $rounded;
    }

    // ------------------------------------------------------------------
    // Day count conventions
    // ------------------------------------------------------------------

    /**
     * Calendar days between two dates (end exclusive).
     */
    public function calendarDays(DateTimeImmutable $from, DateTimeImmutable $to): int
    {
        $from = $from->setTime(0, 0);
        $to = $to->setTime(0, 0);

        return (int) $from->diff($to)->format('%r%a');
    }

    /**
     * Numerator of the accrual fraction: actual days for ACT conventions, 30E/360 (Eurobond) days otherwise.
     */
    public function accrualDays(DateTimeImmutable $from, DateTimeImmutable $to, DayCountConvention $convention): int
    {
        if ($convention !== DayCountConvention::THIRTY_E_360) {
            return $this->calendarDays($from, $to);
        }

        $d1 = min((int) $from->format('j'), 30);
        $d2 = min((int) $to->format('j'), 30);

        return 360 * ((int) $to->format('Y') - (int) $from->format('Y'))
            + 30 * ((int) $to->format('n') - (int) $from->format('n'))
            + ($d2 - $d1);
    }

    public function yearBasis(DayCountConvention $convention): int
    {
        return $convention === DayCountConvention::ACT_365 ? 365 : 360;
    }

    /**
     * Year fraction of the accrual period.
     */
    public function yearFraction(DateTimeImmutable $from, DateTimeImmutable $to, DayCountConvention $convention): string
    {
        return bcdiv((string) $this->accrualDays($from, $to, $convention), (string) $this->yearBasis($convention), self::CALC_SCALE);
    }

    /**
     * Interest accrued by a principal over a period at an annual percentage rate.
     */
    public function accruedInterest(string $principal, string $annualRatePercent, DateTimeImmutable $from, DateTimeImmutable $to, DayCountConvention $convention): string
    {
        $rate = bcdiv($annualRatePercent, '100', self::CALC_SCALE);
        $interest = bcmul(bcmul($principal, $rate, self::CALC_SCALE), $this->yearFraction($from, $to, $convention), self::CALC_SCALE);

        return $this->round($interest);
    }

    /**
     * Adds months keeping the day-of-month anchor, clamped to the length of the target month.
     */
    public function addMonthsClamped(DateTimeImmutable $anchor, int $months): DateTimeImmutable
    {
        $firstOfMonth = $anchor->modify('first day of this month')->modify(sprintf('%+d months', $months));
        $day = min((int) $anchor->format('j'), (int) $firstOfMonth->format('t'));

        return $firstOfMonth->setDate((int) $firstOfMonth->format('Y'), (int) $firstOfMonth->format('n'), $day)->setTime(0, 0);
    }

    // ------------------------------------------------------------------
    // Amortization schedules
    // ------------------------------------------------------------------

    /**
     * Annuity (French) installment for a principal, a periodic rate (decimal, not percent) and a number of periods.
     */
    public function annuityInstallment(string $principal, string $periodicRate, int $periods): string
    {
        if ($periods <= 0) {
            throw new DomainException('invalid_installments');
        }
        if (bccomp($periodicRate, '0', self::CALC_SCALE) === 0) {
            return $this->round(bcdiv($principal, (string) $periods, self::CALC_SCALE));
        }
        $growth = bcpow(bcadd('1', $periodicRate, self::CALC_SCALE), (string) $periods, self::CALC_SCALE);
        // P * i * g / (g - 1)
        $numerator = bcmul(bcmul($principal, $periodicRate, self::CALC_SCALE), $growth, self::CALC_SCALE);
        $denominator = bcsub($growth, '1', self::CALC_SCALE);

        return $this->round(bcdiv($numerator, $denominator, self::CALC_SCALE));
    }

    /**
     * Builds the full schedule. The rate of every period comes from `$rateProvider` (floating loans) or
     * from the fixed rate of the spec.
     *
     * @param  null|callable(DateTimeImmutable, DateTimeImmutable, int): string  $rateProvider  (periodStart, periodEnd, number) => annual percent
     * @return list<array{
     *     installment_number: int, due_date: string, period_start_date: string, period_end_date: string,
     *     day_count_days: int, applied_annual_rate_percent: string, opening_principal: string,
     *     principal_share: string, interest_share: string, ancillary_fees: string,
     *     total_installment_amount: string, closing_principal: string, indirect_amortization_contribution: string
     * }>
     */
    public function buildSchedule(ScheduleSpec $spec, ?callable $rateProvider = null): array
    {
        if ($spec->installments < 1) {
            throw new DomainException('invalid_installments');
        }
        if (bccomp($spec->principal, '0', self::CALC_SCALE) <= 0) {
            throw new DomainException('invalid_principal');
        }

        $months = $spec->frequency->monthsPerPeriod();
        $periodsPerYear = $spec->frequency->periodsPerYear();
        $rows = [];
        $opening = $this->round($spec->principal);
        $previousRate = null;
        $installment = '0.00';
        $periodStart = $spec->disbursementDate->setTime(0, 0);
        $swiss = $this->swissPlan($spec);

        for ($number = 1; $number <= $spec->installments; $number++) {
            $due = $this->addMonthsClamped($spec->anchorDate ?? $spec->firstInstallmentDate, ($spec->installmentOffset + $number - 1) * $months);
            $rate = $rateProvider !== null ? $rateProvider($periodStart, $due, $number) : $spec->fixedAnnualRatePercent;
            $days = $this->accrualDays($periodStart, $due, $spec->dayCount);
            $interest = $this->accruedInterest($opening, $rate, $periodStart, $due, $spec->dayCount);
            $isLast = $number === $spec->installments;
            $indirect = '0.00';

            if ($spec->method === AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT) {
                if ($previousRate === null || bccomp($previousRate, $rate, self::CALC_SCALE) !== 0) {
                    $periodic = bcdiv(bcdiv($rate, '100', self::CALC_SCALE), (string) $periodsPerYear, self::CALC_SCALE);
                    $installment = $this->annuityInstallment($opening, $periodic, $spec->installments - $number + 1);
                }
                $principalShare = bcsub($installment, $interest, self::MONEY_SCALE);
            } elseif ($spec->method === AmortizationMethod::ITALIAN_CONSTANT_PRINCIPAL) {
                $principalShare = $this->round(bcdiv($opening, (string) ($spec->installments - $number + 1), self::CALC_SCALE));
            } else {
                $scheduled = $swiss[$number] ?? '0.00';
                if ($spec->amortizationMode === AmortizationMode::INDIRECT) {
                    $indirect = $scheduled;
                    $principalShare = '0.00';
                } else {
                    $principalShare = $scheduled;
                }
            }

            if ($isLast || bccomp($principalShare, $opening, self::MONEY_SCALE) > 0) {
                $principalShare = $opening;
            }
            if (bccomp($principalShare, '0', self::MONEY_SCALE) < 0) {
                $principalShare = '0.00';
            }

            $fees = $this->round($spec->feesPerInstallment);
            $closing = bcsub($opening, $principalShare, self::MONEY_SCALE);
            $rows[] = [
                'installment_number' => $spec->installmentOffset + $number,
                'due_date' => $due->format('Y-m-d'),
                'period_start_date' => $periodStart->format('Y-m-d'),
                'period_end_date' => $due->format('Y-m-d'),
                'day_count_days' => $days,
                'applied_annual_rate_percent' => $this->round($rate, self::RATE_SCALE),
                'opening_principal' => $opening,
                'principal_share' => $principalShare,
                'interest_share' => $interest,
                'ancillary_fees' => $fees,
                'total_installment_amount' => bcadd(bcadd($principalShare, $interest, self::MONEY_SCALE), $fees, self::MONEY_SCALE),
                'closing_principal' => $closing,
                'indirect_amortization_contribution' => $indirect,
            ];

            $opening = $closing;
            $previousRate = $rate;
            $periodStart = $due;
        }

        return $rows;
    }

    /**
     * Scheduled amortization amounts of the Swiss plan (1st rank: bullet, 2nd rank: linear within the horizon).
     *
     * @return array<int, string> installment number => amount to amortize (direct) or to pay into the pillar (indirect)
     */
    private function swissPlan(ScheduleSpec $spec): array
    {
        if ($spec->method !== AmortizationMethod::SWISS_DIRECT_INDIRECT) {
            return [];
        }
        $amount = $spec->amortizingAmount ?? '0';
        $count = $spec->amortizationInstallments ?? 0;
        if ($count < 1 || bccomp($amount, '0', self::CALC_SCALE) <= 0) {
            return [];
        }
        $count = min($count, $spec->installments);
        $plan = [];
        $left = $this->round($amount);
        for ($number = 1; $number <= $count; $number++) {
            $share = $number === $count ? $left : $this->round(bcdiv($amount, (string) $count, self::CALC_SCALE));
            if (bccomp($share, $left, self::MONEY_SCALE) > 0) {
                $share = $left;
            }
            $plan[$number] = $share;
            $left = bcsub($left, $share, self::MONEY_SCALE);
        }

        return $plan;
    }

    // ------------------------------------------------------------------
    // Reference rates
    // ------------------------------------------------------------------

    /**
     * Annualized SARON compounded in arrears (ACT/360) over [from, to).
     *
     * Business days are the Monday to Friday days (the fixings table carries the published days; weekends
     * carry the previous business day, as SNB does).
     * - Lookback: every day of the interest period is weighted with its own days, but takes the fixing
     *   `$lookbackBusinessDays` business days earlier.
     * - Observation shift: the whole observation period is shifted back, so both the fixings and the
     *   weights come from the shifted period.
     * Fixings after the last published one are projected flat (forward estimate) when allowed.
     *
     * @param  array<string, string>  $fixings  'Y-m-d' => SARON percent
     * @return array{compounded_rate_percent: string, compound_factor: string, days: int}
     */
    public function compoundedSaron(array $fixings, DateTimeImmutable $from, DateTimeImmutable $to, int $lookbackBusinessDays = 5, bool $observationShift = false, bool $projectBeyondLastFixing = true): array
    {
        $days = $this->calendarDays($from, $to);
        if ($days <= 0) {
            return ['compounded_rate_percent' => $this->round('0', self::RATE_SCALE), 'compound_factor' => '1', 'days' => 0];
        }
        if ($fixings === []) {
            throw new DomainException('missing_fixing');
        }
        ksort($fixings);
        $keys = array_keys($fixings);

        $rangeStart = $from->setTime(0, 0);
        $rangeEnd = $to->setTime(0, 0);
        if ($observationShift) {
            $rangeStart = $this->shiftBusinessDays($this->businessDayOnOrBefore($rangeStart), -$lookbackBusinessDays);
            $rangeEnd = $this->shiftBusinessDays($this->businessDayOnOrBefore($rangeEnd), -$lookbackBusinessDays);
            if ($rangeEnd <= $rangeStart) {
                $rangeEnd = $rangeStart->modify('+1 day');
            }
        }

        $factor = '1';
        $cursor = $rangeStart;
        while ($cursor < $rangeEnd) {
            $business = $this->businessDayOnOrBefore($cursor);
            $fixingDate = $observationShift ? $business : $this->shiftBusinessDays($business, -$lookbackBusinessDays);
            $rate = $this->fixingOnOrBefore($fixings, $keys, $fixingDate, $projectBeyondLastFixing);

            $next = $cursor->modify('+1 day');
            while (! $this->isBusinessDay($next)) {
                $next = $next->modify('+1 day');
            }
            $segmentEnd = $next < $rangeEnd ? $next : $rangeEnd;
            $segmentDays = $this->calendarDays($cursor, $segmentEnd);

            $increment = bcdiv(bcmul(bcdiv($rate, '100', self::CALC_SCALE), (string) $segmentDays, self::CALC_SCALE), '360', self::CALC_SCALE);
            $factor = bcmul($factor, bcadd('1', $increment, self::CALC_SCALE), self::CALC_SCALE);
            $cursor = $segmentEnd;
        }

        // Observation shift compounds over the shifted period: annualize on its own length.
        $basisDays = $observationShift ? max(1, $this->calendarDays($rangeStart, $rangeEnd)) : $days;
        $annualized = bcmul(bcdiv(bcmul(bcsub($factor, '1', self::CALC_SCALE), '360', self::CALC_SCALE), (string) $basisDays, self::CALC_SCALE), '100', self::CALC_SCALE);

        return [
            'compounded_rate_percent' => $this->round($annualized, self::RATE_SCALE),
            'compound_factor' => $this->round($factor, 12),
            'days' => $days,
        ];
    }

    /**
     * All-in annual rate: floor on the index, spread in bps added, cap on the all-in rate.
     */
    public function allInRate(string $indexPercent, string $spreadBps, ?string $floorPercent = null, ?string $capPercent = null): string
    {
        $index = $indexPercent;
        if ($floorPercent !== null && bccomp($index, $floorPercent, self::CALC_SCALE) < 0) {
            $index = $floorPercent;
        }
        $allIn = bcadd($index, bcdiv($spreadBps, '100', self::CALC_SCALE), self::CALC_SCALE);
        if ($capPercent !== null && bccomp($allIn, $capPercent, self::CALC_SCALE) > 0) {
            $allIn = $capPercent;
        }

        return $this->round($allIn, self::RATE_SCALE);
    }

    /**
     * @param  array<string, string>  $fixings
     * @param  list<string>  $sortedKeys
     */
    private function fixingOnOrBefore(array $fixings, array $sortedKeys, DateTimeImmutable $date, bool $project): string
    {
        $target = $date->format('Y-m-d');
        $low = 0;
        $high = count($sortedKeys) - 1;
        $found = -1;
        while ($low <= $high) {
            $mid = intdiv($low + $high, 2);
            if ($sortedKeys[$mid] <= $target) {
                $found = $mid;
                $low = $mid + 1;
            } else {
                $high = $mid - 1;
            }
        }
        if ($found < 0) {
            throw new DomainException('missing_fixing');
        }
        if ($found === count($sortedKeys) - 1 && $sortedKeys[$found] < $target && ! $project) {
            throw new DomainException('missing_fixing');
        }

        return (string) $fixings[$sortedKeys[$found]];
    }

    private function isBusinessDay(DateTimeImmutable $date): bool
    {
        return (int) $date->format('N') < 6;
    }

    private function businessDayOnOrBefore(DateTimeImmutable $date): DateTimeImmutable
    {
        while (! $this->isBusinessDay($date)) {
            $date = $date->modify('-1 day');
        }

        return $date;
    }

    private function shiftBusinessDays(DateTimeImmutable $date, int $shift): DateTimeImmutable
    {
        $step = $shift < 0 ? '-1 day' : '+1 day';
        $left = abs($shift);
        while ($left > 0) {
            $date = $date->modify($step);
            if ($this->isBusinessDay($date)) {
                $left--;
            }
        }

        return $date;
    }

    // ------------------------------------------------------------------
    // IRR / TIR
    // ------------------------------------------------------------------

    /**
     * Periodic internal rate of return of equally spaced cash flows (index = period), solved with a
     * bracketed Newton-Raphson that falls back to bisection (never leaves the bracket).
     *
     * @param  list<string>  $flows
     * @return string periodic rate as a decimal (0.0125 = 1.25 % per period)
     */
    public function periodicIrr(array $flows, string $guess = '0.01'): string
    {
        $count = count($flows);
        if ($count < 2) {
            throw new DomainException('irr_not_solvable');
        }
        $low = '-0.99';
        $high = '10';
        $fLow = $this->npv($flows, $low);
        $fHigh = $this->npv($flows, $high);
        if (bccomp($fLow, '0', self::CALC_SCALE) === 0) {
            return $low;
        }
        if (bccomp($fHigh, '0', self::CALC_SCALE) === 0) {
            return $high;
        }
        if (bccomp($fLow, '0', self::CALC_SCALE) === bccomp($fHigh, '0', self::CALC_SCALE)) {
            throw new DomainException('irr_not_solvable');
        }
        $lowPositive = bccomp($fLow, '0', self::CALC_SCALE) > 0;

        $x = $guess;
        $tolerance = '0.00000000000001';
        for ($i = 0; $i < 200; $i++) {
            $fx = $this->npv($flows, $x);
            if (bccomp($this->abs($fx), '0.0000000001', self::CALC_SCALE) < 0) {
                $derivative = $this->npvDerivative($flows, $x);
                $step = bccomp($derivative, '0', self::CALC_SCALE) === 0 ? '0' : bcdiv($fx, $derivative, self::CALC_SCALE);
                if (bccomp($this->abs($step), $tolerance, self::CALC_SCALE) < 0) {
                    return $this->round($x, 14);
                }
            }
            // Shrink the bracket with the sign of f(x).
            $positive = bccomp($fx, '0', self::CALC_SCALE) > 0;
            if ($positive === $lowPositive) {
                $low = $x;
            } else {
                $high = $x;
            }

            $derivative = $this->npvDerivative($flows, $x);
            $next = null;
            if (bccomp($derivative, '0', self::CALC_SCALE) !== 0) {
                $candidate = bcsub($x, bcdiv($fx, $derivative, self::CALC_SCALE), self::CALC_SCALE);
                if (bccomp($candidate, $low, self::CALC_SCALE) > 0 && bccomp($candidate, $high, self::CALC_SCALE) < 0) {
                    $next = $candidate;
                }
            }
            $x = $next ?? bcdiv(bcadd($low, $high, self::CALC_SCALE), '2', self::CALC_SCALE);
            if (bccomp($this->abs(bcsub($high, $low, self::CALC_SCALE)), $tolerance, self::CALC_SCALE) < 0) {
                return $this->round($x, 14);
            }
        }

        return $this->round($x, 14);
    }

    /**
     * Annual effective rate (percent) from a periodic rate.
     */
    public function annualizeRate(string $periodicRate, int $periodsPerYear): string
    {
        $growth = bcpow(bcadd('1', $periodicRate, self::CALC_SCALE), (string) $periodsPerYear, self::CALC_SCALE);

        return $this->round(bcmul(bcsub($growth, '1', self::CALC_SCALE), '100', self::CALC_SCALE), self::RATE_SCALE);
    }

    /**
     * Implicit rate (TIR) of a lease: financed amount = asset value - initial down payment (maxicanone),
     * repaid with the periodic installments plus the redemption price at the end.
     *
     * @return array{periodic_rate: string, annual_rate_percent: string, financed_amount: string}
     */
    public function leaseImplicitRate(string $assetValue, string $initialDownPayment, string $installment, int $count, string $buyout, InstallmentFrequency $frequency = InstallmentFrequency::MONTHLY): array
    {
        if ($count < 1) {
            throw new DomainException('invalid_installments');
        }
        $financed = bcsub($assetValue, $initialDownPayment, self::MONEY_SCALE);
        if (bccomp($financed, '0', self::MONEY_SCALE) <= 0) {
            throw new DomainException('invalid_principal');
        }
        $flows = [bcsub('0', $financed, self::MONEY_SCALE)];
        for ($k = 1; $k <= $count; $k++) {
            $flows[] = $k === $count ? bcadd($installment, $buyout, self::MONEY_SCALE) : $installment;
        }
        $periodic = $this->periodicIrr($flows);

        return [
            'periodic_rate' => $periodic,
            'annual_rate_percent' => $this->annualizeRate($periodic, $frequency->periodsPerYear()),
            'financed_amount' => $financed,
        ];
    }

    /**
     * TAEG / ISC: annual effective rate of the net disbursed amount against the installments paid.
     *
     * @param  list<string>  $installmentTotals  every installment (principal + interest + fees)
     */
    public function effectiveAnnualRate(string $principal, string $upfrontCosts, array $installmentTotals, InstallmentFrequency $frequency): string
    {
        $net = bcsub($principal, $upfrontCosts, self::MONEY_SCALE);
        $flows = [bcsub('0', $net, self::MONEY_SCALE), ...$installmentTotals];

        return $this->annualizeRate($this->periodicIrr($flows), $frequency->periodsPerYear());
    }

    /**
     * Present value of the flows at a periodic rate (flow 0 at t = 0).
     *
     * @param  list<string>  $flows
     */
    public function presentValue(array $flows, string $periodicRate): string
    {
        return $this->npv($flows, $periodicRate);
    }

    /**
     * @param  list<string>  $flows
     */
    private function npv(array $flows, string $rate): string
    {
        // Multiply by v^t (v = 1 / (1 + rate)) instead of dividing by a possibly tiny (1 + rate)^t.
        $v = bcdiv('1', bcadd('1', $rate, self::CALC_SCALE), self::CALC_SCALE);
        $sum = '0';
        $discount = '1';
        foreach ($flows as $flow) {
            $sum = bcadd($sum, bcmul($flow, $discount, self::CALC_SCALE), self::CALC_SCALE);
            $discount = bcmul($discount, $v, self::CALC_SCALE);
        }

        return $sum;
    }

    /**
     * @param  list<string>  $flows
     */
    private function npvDerivative(array $flows, string $rate): string
    {
        $v = bcdiv('1', bcadd('1', $rate, self::CALC_SCALE), self::CALC_SCALE);
        $sum = '0';
        $discount = $v; // v^(t+1) for t = 1
        $discount = bcmul($discount, $v, self::CALC_SCALE);
        foreach ($flows as $t => $flow) {
            if ($t > 0) {
                $sum = bcsub($sum, bcmul(bcmul((string) $t, $flow, self::CALC_SCALE), $discount, self::CALC_SCALE), self::CALC_SCALE);
                $discount = bcmul($discount, $v, self::CALC_SCALE);
            }
        }

        return $sum;
    }

    private function abs(string $value): string
    {
        return str_starts_with($value, '-') ? substr($value, 1) : $value;
    }

    // ------------------------------------------------------------------
    // Early settlement / renegotiation
    // ------------------------------------------------------------------

    /**
     * Payoff of a loan at a target date, from its schedule rows.
     *
     * @param  list<array<string, mixed>>  $schedule  rows of buildSchedule()
     * @return array{
     *     target_date: string, last_paid_installment: int, residual_principal: string, accrued_interest: string,
     *     penalty_amount: string, total_payoff: string, future_interest_avoided: string, remaining_installments: int
     * }
     */
    public function earlyPayoff(array $schedule, DateTimeImmutable $targetDate, string $penaltyPercent, string $currentAnnualRatePercent, DayCountConvention $convention): array
    {
        if ($schedule === []) {
            throw new DomainException('empty_schedule');
        }
        $target = $targetDate->format('Y-m-d');
        $lastPaid = 0;
        $residual = (string) $schedule[0]['opening_principal'];
        $periodStart = new DateTimeImmutable((string) $schedule[0]['period_start_date']);
        $avoided = '0';
        $remaining = 0;
        foreach ($schedule as $row) {
            if ((string) $row['due_date'] <= $target) {
                $lastPaid = (int) $row['installment_number'];
                $residual = (string) $row['closing_principal'];
                $periodStart = new DateTimeImmutable((string) $row['due_date']);
            } else {
                $avoided = bcadd($avoided, (string) $row['interest_share'], self::MONEY_SCALE);
                $remaining++;
            }
        }
        $accrued = bccomp($residual, '0', self::MONEY_SCALE) === 0
            ? '0.00'
            : $this->accruedInterest($residual, $currentAnnualRatePercent, $periodStart, $targetDate, $convention);
        $penalty = $this->round(bcmul($residual, bcdiv($penaltyPercent, '100', self::CALC_SCALE), self::CALC_SCALE));
        $avoidedNet = bcsub($avoided, $accrued, self::MONEY_SCALE);

        return [
            'target_date' => $target,
            'last_paid_installment' => $lastPaid,
            'residual_principal' => $residual,
            'accrued_interest' => $accrued,
            'penalty_amount' => $penalty,
            'total_payoff' => bcadd(bcadd($residual, $accrued, self::MONEY_SCALE), $penalty, self::MONEY_SCALE),
            'future_interest_avoided' => bccomp($avoidedNet, '0', self::MONEY_SCALE) < 0 ? '0.00' : $avoidedNet,
            'remaining_installments' => $remaining,
        ];
    }

    /**
     * Compares the remaining part of a schedule with a renegotiated one (new rate and/or new term).
     *
     * @param  list<array<string, mixed>>  $schedule  current rows
     * @return array{
     *     residual_principal: string, current: array{installments: int, total_interest: string, total_paid: string, next_installment: string},
     *     renegotiated: array{installments: int, total_interest: string, total_paid: string, next_installment: string, schedule: list<array<string, mixed>>},
     *     interest_delta: string, installment_delta: string
     * }
     */
    public function renegotiate(array $schedule, DateTimeImmutable $effectiveDate, string $newAnnualRatePercent, ?int $newRemainingInstallments, ScheduleSpec $template, string $renegotiationCost = '0.00'): array
    {
        $payoff = $this->earlyPayoff($schedule, $effectiveDate, '0', $newAnnualRatePercent, $template->dayCount);
        $residual = $payoff['residual_principal'];
        if (bccomp($residual, '0', self::MONEY_SCALE) <= 0) {
            throw new DomainException('nothing_to_renegotiate');
        }

        $currentTotalInterest = '0.00';
        $currentTotalPaid = '0.00';
        $currentCount = 0;
        $currentNext = '0.00';
        $effective = $effectiveDate->format('Y-m-d');
        foreach ($schedule as $row) {
            if ((string) $row['due_date'] > $effective) {
                if ($currentCount === 0) {
                    $currentNext = (string) $row['total_installment_amount'];
                }
                $currentCount++;
                $currentTotalInterest = bcadd($currentTotalInterest, (string) $row['interest_share'], self::MONEY_SCALE);
                $currentTotalPaid = bcadd($currentTotalPaid, (string) $row['total_installment_amount'], self::MONEY_SCALE);
            }
        }

        $remaining = $newRemainingInstallments ?? $currentCount;
        $anchor = $template->anchorDate ?? $template->firstInstallmentDate;
        $lastPaid = $payoff['last_paid_installment'];
        // The first renegotiated period starts at the last installment already behind (it accrues up to its due date).
        $periodStart = $lastPaid > 0 ? new DateTimeImmutable((string) $schedule[$lastPaid - 1]['due_date']) : new DateTimeImmutable((string) $schedule[0]['period_start_date']);
        $new = $this->buildSchedule(new ScheduleSpec(
            principal: $residual,
            disbursementDate: $periodStart,
            firstInstallmentDate: $anchor,
            installmentOffset: $lastPaid,
            anchorDate: $anchor,
            installments: $remaining,
            frequency: $template->frequency,
            method: $template->method,
            dayCount: $template->dayCount,
            fixedAnnualRatePercent: $newAnnualRatePercent,
            amortizationMode: $template->amortizationMode,
            amortizingAmount: $template->amortizingAmount,
            amortizationInstallments: $template->amortizationInstallments !== null ? min($template->amortizationInstallments, $remaining) : null,
            feesPerInstallment: $template->feesPerInstallment,
        ));

        $newInterest = '0.00';
        $newPaid = '0.00';
        foreach ($new as $row) {
            $newInterest = bcadd($newInterest, (string) $row['interest_share'], self::MONEY_SCALE);
            $newPaid = bcadd($newPaid, (string) $row['total_installment_amount'], self::MONEY_SCALE);
        }
        $newPaid = bcadd($newPaid, $renegotiationCost, self::MONEY_SCALE);

        return [
            'residual_principal' => $residual,
            'current' => [
                'installments' => $currentCount,
                'total_interest' => $currentTotalInterest,
                'total_paid' => $currentTotalPaid,
                'next_installment' => $currentNext,
            ],
            'renegotiated' => [
                'installments' => $remaining,
                'total_interest' => $newInterest,
                'total_paid' => $newPaid,
                'next_installment' => (string) ($new[0]['total_installment_amount'] ?? '0.00'),
                'schedule' => $new,
            ],
            'interest_delta' => bcsub($newInterest, $currentTotalInterest, self::MONEY_SCALE),
            'installment_delta' => bcsub((string) ($new[0]['total_installment_amount'] ?? '0.00'), $currentNext, self::MONEY_SCALE),
        ];
    }
}
