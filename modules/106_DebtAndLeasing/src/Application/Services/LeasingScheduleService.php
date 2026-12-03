<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use DateTimeImmutable;
use DomainException;
use Illuminate\Support\Facades\DB;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentPaymentStatus;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Domain\Services\LeaseFinancialMethodCalculator;
use Modules\DebtAndLeasing\Domain\ValueObjects\LeaseTerms;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;

/**
 * Computes the implicit rate (TIR) and the installment schedule of a lease, with the exact-day maxicanone quota of every
 * period (OIC 12). Once an installment is posted the financial terms are frozen.
 */
final readonly class LeasingScheduleService
{
    private LeaseFinancialMethodCalculator $calculator;

    public function __construct(private FinancialActuarialEngine $engine)
    {
        $this->calculator = new LeaseFinancialMethodCalculator($engine);
    }

    public function terms(LeasingContractSchedule $lease): LeaseTerms
    {
        return new LeaseTerms(
            assetValue: $this->engine->round((string) $lease->asset_value),
            initialDownPayment: $this->engine->round((string) $lease->initial_down_payment_maxicanone),
            periodicInstallment: $this->engine->round((string) $lease->periodic_installment_amount),
            installments: $lease->monthly_installments_count,
            redemptionAmount: $this->engine->round((string) $lease->final_redemption_buyout_amount),
            startDate: new DateTimeImmutable($lease->start_date->toDateString()),
            endDate: new DateTimeImmutable($lease->end_date->toDateString()),
            frequency: $lease->installment_frequency,
            usefulLifeMonths: $lease->useful_life_months,
        );
    }

    /**
     * Implicit rate preview without persisting.
     *
     * @return array{periodic_rate: string, annual_rate_percent: string, financed_amount: string}
     */
    public function implicitRate(LeasingContractSchedule $lease): array
    {
        try {
            $terms = $this->terms($lease);

            return $this->engine->leaseImplicitRate($terms->assetValue, $terms->initialDownPayment, $terms->periodicInstallment, $terms->installments, $terms->redemptionAmount, $terms->frequency);
        } catch (DomainException $exception) {
            throw DebtLeasingException::because($exception->getMessage() === 'irr_not_solvable' ? 'irr_not_solvable' : 'invalid_lease_terms');
        }
    }

    public function hasPostedRows(LeasingContractSchedule $lease): bool
    {
        return $lease->installments()
            ->whereIn('payment_status', [InstallmentPaymentStatus::POSTED_TO_LEDGER->value, InstallmentPaymentStatus::PAID->value])
            ->exists();
    }

    public function generate(LeasingContractSchedule $lease, ?string $userId = null): LeasingContractSchedule
    {
        if ($this->hasPostedRows($lease)) {
            throw DebtLeasingException::because('schedule_locked');
        }

        $terms = $this->terms($lease);
        try {
            $schedule = $this->calculator->liabilitySchedule($terms);
        } catch (DomainException $exception) {
            throw DebtLeasingException::because($exception->getMessage() === 'irr_not_solvable' ? 'irr_not_solvable' : 'invalid_lease_terms');
        }

        $isOic = $lease->accounting_method === LeasingAccountingMethod::FINANCIAL_COMMITMENT_OIC12;
        $totalDays = $this->calculator->totalContractDays($terms->startDate, $terms->endDate);
        $maxicanone = $terms->initialDownPayment;

        return DB::transaction(function () use ($lease, $schedule, $isOic, $totalDays, $maxicanone, $userId): LeasingContractSchedule {
            AmortizationInstallment::query()
                ->where('owner_type', ScheduleOwnerType::LEASING->value)
                ->where('owner_id', $lease->id)
                ->forceDelete();

            $allocated = '0.00';
            $rows = $schedule['rows'];
            $lastKey = array_key_last($rows);
            foreach ($rows as $key => $row) {
                $periodStart = new DateTimeImmutable($row['period_start_date']);
                $due = new DateTimeImmutable($row['due_date']);
                $days = $this->engine->calendarDays($periodStart, $due);
                // Exact days: the first period also carries the start day (the contract runs start..end inclusive).
                $quotaDays = $days + ($row['installment_number'] === 1 ? 1 : 0);
                $quota = '0.00';
                if ($isOic) {
                    $quota = $key === $lastKey
                        ? bcsub($maxicanone, $allocated, 2)
                        : $this->engine->round(bcdiv(bcmul($maxicanone, (string) $quotaDays, FinancialActuarialEngine::CALC_SCALE), (string) $totalDays, FinancialActuarialEngine::CALC_SCALE));
                    $allocated = bcadd($allocated, $quota, 2);
                }

                AmortizationInstallment::query()->create([
                    'tenant_id' => $lease->tenant_id,
                    'company_id' => $lease->company_id,
                    'owner_type' => ScheduleOwnerType::LEASING->value,
                    'owner_id' => $lease->id,
                    'installment_number' => $row['installment_number'],
                    'due_date' => $row['due_date'],
                    'period_start_date' => $row['period_start_date'],
                    'period_end_date' => $row['due_date'],
                    'day_count_days' => $days,
                    'applied_annual_rate_percent' => $schedule['annual_rate_percent'],
                    'opening_principal' => $row['opening_liability'],
                    'principal_share' => $row['principal_reduction'],
                    'interest_share' => $row['interest'],
                    'ancillary_fees' => '0',
                    'total_installment_amount' => $row['payment'],
                    'closing_principal' => $row['closing_liability'],
                    'indirect_amortization_contribution' => '0',
                    'maxicanone_deferral_quota' => $quota,
                    'is_recalculated' => $lease->schedule_generated_at !== null,
                    'payment_status' => InstallmentPaymentStatus::SCHEDULED->value,
                    'cashflow_synced_at' => now(),
                    'created_by' => $userId,
                ]);
            }

            $lease->implicit_interest_rate_tir = $schedule['annual_rate_percent'];
            $lease->total_contract_days = $totalDays;
            $lease->schedule_generated_at = now();
            $lease->updated_by = $userId;
            $lease->save();

            return $lease->refresh();
        });
    }
}
