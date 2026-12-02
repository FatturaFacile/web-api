<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use DateTimeImmutable;
use DomainException;
use Illuminate\Support\Facades\DB;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentPaymentStatus;
use Modules\DebtAndLeasing\Domain\Enums\Jurisdiction;
use Modules\DebtAndLeasing\Domain\Enums\LoanType;
use Modules\DebtAndLeasing\Domain\Enums\ReferenceBenchmark;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Domain\Strategies\DebtStrategyResolver;
use Modules\DebtAndLeasing\Domain\ValueObjects\LoanTerms;
use Modules\DebtAndLeasing\Domain\ValueObjects\ScheduleSpec;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;

/**
 * Generates and recalculates the amortization schedule of a loan. Posted and paid installments are never touched: a
 * recalculation (new SARON/EURIBOR fixings, renegotiated terms) only rebuilds the installments that are still ahead.
 */
final readonly class LoanScheduleService
{
    public function __construct(
        private FinancialActuarialEngine $engine,
        private DebtStrategyResolver $strategies,
        private RateFixingRepository $fixings,
    ) {}

    public function totalInstallments(FinancialLoanOrMortgage $loan): int
    {
        return intdiv($loan->duration_months, $loan->installment_frequency->monthsPerPeriod());
    }

    public function terms(FinancialLoanOrMortgage $loan): LoanTerms
    {
        return new LoanTerms(
            loanType: $loan->loan_type,
            mortgageRank: $loan->mortgage_rank,
            method: $loan->amortization_method,
            amortizationMode: $loan->amortization_mode,
            interestType: $loan->interest_type,
            principal: (string) $loan->principal_amount,
            durationMonths: $loan->duration_months,
            amortizationMonths: $loan->amortization_months,
            amortizingAmount: $loan->amortizing_amount === null ? null : (string) $loan->amortizing_amount,
            disbursementDate: $this->date($loan->disbursement_date),
            borrowerRetirementDate: $loan->borrower_retirement_date === null ? null : $this->date($loan->borrower_retirement_date),
        );
    }

    /**
     * Hard constraints of the jurisdiction (Swiss second rank amortization, index coherence...).
     *
     * @return list<string>
     */
    public function violations(FinancialLoanOrMortgage $loan): array
    {
        $violations = $this->strategies->forJurisdiction($loan->jurisdiction)->validateLoan($this->terms($loan));
        $months = $loan->installment_frequency->monthsPerPeriod();
        if ($loan->duration_months % $months !== 0) {
            $violations[] = 'duration_not_multiple_of_frequency';
        }

        return array_values(array_unique($violations));
    }

    public function assertValid(FinancialLoanOrMortgage $loan): void
    {
        $violations = $this->violations($loan);
        if ($violations !== []) {
            throw DebtLeasingException::because('loan_rules_violated', ['violations' => $violations, 'codes' => implode(', ', $violations)]);
        }
    }

    /**
     * The complete schedule (posted rows and the rebuilt future rows) as engine rows, without persisting.
     *
     * @return list<array<string, mixed>>
     */
    public function preview(FinancialLoanOrMortgage $loan): array
    {
        $locked = $this->lockedRows($loan);
        $rebuilt = $this->rebuild($loan, $locked);

        return [...$this->engineRows($locked), ...$rebuilt];
    }

    /**
     * The persisted schedule as engine rows.
     *
     * @return list<array<string, mixed>>
     */
    public function currentSchedule(FinancialLoanOrMortgage $loan): array
    {
        return $this->engineRows($loan->installments()->get()->all());
    }

    /**
     * The terms of the loan as a schedule template (for renegotiation what-ifs).
     */
    public function templateSpec(FinancialLoanOrMortgage $loan): ScheduleSpec
    {
        $months = $loan->installment_frequency->monthsPerPeriod();

        return new ScheduleSpec(
            principal: (string) $loan->principal_amount,
            disbursementDate: $this->date($loan->disbursement_date),
            firstInstallmentDate: $this->date($loan->first_installment_date),
            installments: $this->totalInstallments($loan),
            frequency: $loan->installment_frequency,
            method: $loan->amortization_method,
            dayCount: $loan->day_count_convention,
            fixedAnnualRatePercent: (string) $loan->base_rate_percent,
            amortizationMode: $loan->amortization_mode,
            amortizingAmount: $loan->amortizing_amount === null ? null : (string) $loan->amortizing_amount,
            amortizationInstallments: $loan->amortization_months === null ? null : intdiv($loan->amortization_months, $months),
            feesPerInstallment: $this->engine->round((string) $loan->ancillary_fees_per_installment),
            anchorDate: $this->date($loan->first_installment_date),
        );
    }

    /**
     * Generates (first time) or recalculates (future installments) the schedule and refreshes the cost figures.
     */
    public function generate(FinancialLoanOrMortgage $loan, ?string $userId = null): FinancialLoanOrMortgage
    {
        $this->assertValid($loan);

        return DB::transaction(function () use ($loan, $userId): FinancialLoanOrMortgage {
            $locked = $this->lockedRows($loan);
            $recalculation = $loan->schedule_generated_at !== null;
            $rows = $this->rebuild($loan, $locked);

            AmortizationInstallment::query()
                ->where('owner_type', ScheduleOwnerType::LOAN->value)
                ->where('owner_id', $loan->id)
                ->whereIn('payment_status', [InstallmentPaymentStatus::SCHEDULED->value, InstallmentPaymentStatus::OVERDUE->value])
                ->forceDelete();

            foreach ($rows as $row) {
                AmortizationInstallment::query()->create([
                    'tenant_id' => $loan->tenant_id,
                    'company_id' => $loan->company_id,
                    'owner_type' => ScheduleOwnerType::LOAN->value,
                    'owner_id' => $loan->id,
                    'installment_number' => $row['installment_number'],
                    'due_date' => $row['due_date'],
                    'period_start_date' => $row['period_start_date'],
                    'period_end_date' => $row['period_end_date'],
                    'day_count_days' => $row['day_count_days'],
                    'applied_annual_rate_percent' => $row['applied_annual_rate_percent'],
                    'opening_principal' => $row['opening_principal'],
                    'principal_share' => $row['principal_share'],
                    'interest_share' => $row['interest_share'],
                    'ancillary_fees' => $row['ancillary_fees'],
                    'total_installment_amount' => $row['total_installment_amount'],
                    'closing_principal' => $row['closing_principal'],
                    'indirect_amortization_contribution' => $row['indirect_amortization_contribution'],
                    'maxicanone_deferral_quota' => '0',
                    'is_recalculated' => $recalculation,
                    'payment_status' => InstallmentPaymentStatus::SCHEDULED->value,
                    'cashflow_synced_at' => now(),
                    'created_by' => $userId,
                ]);
            }

            $last = $locked === [] ? null : $locked[array_key_last($locked)];
            $loan->residual_principal = $last === null ? (string) $loan->principal_amount : (string) $last->closing_principal;
            $loan->schedule_generated_at = now();
            $loan->updated_by = $userId;
            $this->refreshCostFigures($loan, [...$this->engineRows($locked), ...$rows]);
            $loan->save();

            return $loan->refresh();
        });
    }

    /**
     * Rows that are not yet posted, rebuilt from the posted ones (or from scratch).
     *
     * @param  list<AmortizationInstallment>  $locked
     * @return list<array<string, mixed>>
     */
    private function rebuild(FinancialLoanOrMortgage $loan, array $locked): array
    {
        $months = $loan->installment_frequency->monthsPerPeriod();
        $total = $this->totalInstallments($loan);
        $offset = count($locked);
        $remaining = $total - $offset;
        if ($remaining <= 0) {
            return [];
        }

        $last = $offset === 0 ? null : $locked[$offset - 1];
        $opening = $last === null ? $this->engine->round((string) $loan->principal_amount) : (string) $last->closing_principal;
        $start = $last === null ? $this->date($loan->disbursement_date) : $this->date($last->due_date);

        $amortizing = $loan->amortizing_amount === null ? null : (string) $loan->amortizing_amount;
        $amortizationInstallments = null;
        if ($loan->amortization_method === AmortizationMethod::SWISS_DIRECT_INDIRECT && $amortizing !== null && $loan->amortization_months !== null) {
            $already = '0';
            foreach ($locked as $row) {
                $already = bcadd($already, bcadd((string) $row->principal_share, (string) $row->indirect_amortization_contribution, 4), 4);
            }
            $amortizing = bcsub($amortizing, $already, 4);
            $amortizationInstallments = max(0, intdiv($loan->amortization_months, $months) - $offset);
        }

        $anchor = $this->date($loan->first_installment_date);
        $fixed = $this->engine->allInRate((string) $loan->base_rate_percent, (string) $loan->spread_bps, null, $loan->cap_rate_percent === null ? null : (string) $loan->cap_rate_percent);
        $spec = new ScheduleSpec(
            principal: $opening,
            disbursementDate: $start,
            firstInstallmentDate: $anchor,
            installments: $remaining,
            frequency: $loan->installment_frequency,
            method: $loan->amortization_method,
            dayCount: $loan->day_count_convention,
            fixedAnnualRatePercent: $fixed,
            amortizationMode: $loan->amortization_mode,
            amortizingAmount: $amortizing,
            amortizationInstallments: $amortizationInstallments,
            feesPerInstallment: $this->engine->round((string) $loan->ancillary_fees_per_installment),
            installmentOffset: $offset,
            anchorDate: $anchor,
        );

        return $this->engine->buildSchedule($spec, $this->rateProvider($loan));
    }

    /**
     * @return null|callable(DateTimeImmutable, DateTimeImmutable, int): string
     */
    private function rateProvider(FinancialLoanOrMortgage $loan): ?callable
    {
        $benchmark = $loan->interest_type->benchmark();
        if (! $loan->interest_type->isFloating() || ! $benchmark instanceof ReferenceBenchmark) {
            return null;
        }

        $strategy = $this->strategies->forJurisdiction($loan->jurisdiction);
        $fixings = $this->fixings->fixings($benchmark, $this->date($loan->maturity_date));
        $base = (string) $loan->base_rate_percent;
        $floor = $loan->floor_rate_percent === null ? null : (string) $loan->floor_rate_percent;
        $cap = $loan->cap_rate_percent === null ? null : (string) $loan->cap_rate_percent;

        return function (DateTimeImmutable $from, DateTimeImmutable $to) use ($loan, $strategy, $fixings, $base, $floor, $cap, $benchmark): string {
            try {
                $index = $strategy->indexRate($loan->interest_type, $fixings, $from, $to, $loan->saron_lookback_days, $loan->saron_observation_shift);
            } catch (DomainException) {
                // No published fixing yet: the manual index of the loan stands in until the fixings are imported.
                if (bccomp($base, '0', 6) <= 0) {
                    throw DebtLeasingException::because('missing_fixing', ['benchmark' => $benchmark->value, 'date' => $from->format('Y-m-d')]);
                }
                $index = $base;
            }

            return $this->engine->allInRate($index, (string) $loan->spread_bps, $floor, $cap);
        };
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     */
    private function refreshCostFigures(FinancialLoanOrMortgage $loan, array $rows): void
    {
        $totals = array_map(static fn (array $row): string => (string) $row['total_installment_amount'], $rows);
        try {
            $loan->taeg_isc_percent = $totals === [] ? null : $this->engine->effectiveAnnualRate((string) $loan->principal_amount, (string) $loan->upfront_costs, $totals, $loan->installment_frequency);
        } catch (DomainException) {
            $loan->taeg_isc_percent = null;
        }

        if ($loan->jurisdiction === Jurisdiction::IT) {
            $category = $loan->loan_type === LoanType::MORTGAGE_IT ? 'mortgage' : 'loan';
            $tegm = $this->fixings->latest(ReferenceBenchmark::TEGM_IT, $this->date($loan->disbursement_date), $category);
            $loan->tegm_usury_threshold_percent = $tegm === null ? null : $this->strategies->italian()->usuryThreshold($tegm);
        }
    }

    /**
     * @return list<AmortizationInstallment>
     */
    private function lockedRows(FinancialLoanOrMortgage $loan): array
    {
        return $loan->installments()
            ->whereIn('payment_status', [InstallmentPaymentStatus::POSTED_TO_LEDGER->value, InstallmentPaymentStatus::PAID->value])
            ->get()
            ->all();
    }

    /**
     * @param  list<AmortizationInstallment>  $rows
     * @return list<array<string, mixed>>
     */
    private function engineRows(array $rows): array
    {
        return array_map(fn (AmortizationInstallment $row): array => [
            'installment_number' => $row->installment_number,
            'due_date' => $row->due_date->toDateString(),
            'period_start_date' => $row->period_start_date->toDateString(),
            'period_end_date' => $row->period_end_date->toDateString(),
            'day_count_days' => $row->day_count_days,
            'applied_annual_rate_percent' => (string) $row->applied_annual_rate_percent,
            'opening_principal' => $this->engine->round((string) $row->opening_principal),
            'principal_share' => $this->engine->round((string) $row->principal_share),
            'interest_share' => $this->engine->round((string) $row->interest_share),
            'ancillary_fees' => $this->engine->round((string) $row->ancillary_fees),
            'total_installment_amount' => $this->engine->round((string) $row->total_installment_amount),
            'closing_principal' => $this->engine->round((string) $row->closing_principal),
            'indirect_amortization_contribution' => $this->engine->round((string) $row->indirect_amortization_contribution),
            'payment_status' => $row->payment_status->value,
        ], $rows);
    }

    private function date(mixed $value): DateTimeImmutable
    {
        return new DateTimeImmutable($value instanceof \DateTimeInterface ? $value->format('Y-m-d') : (string) $value);
    }
}
