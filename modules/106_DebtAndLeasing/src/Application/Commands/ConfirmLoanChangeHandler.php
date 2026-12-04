<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Commands;

use DateTimeImmutable;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\DebtAndLeasing\Application\Services\DebtLedgerPoster;
use Modules\DebtAndLeasing\Application\Services\LoanScheduleService;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentPaymentStatus;
use Modules\DebtAndLeasing\Domain\Enums\InterestType;
use Modules\DebtAndLeasing\Domain\Enums\LoanStatus;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;

/**
 * Applies an early settlement or a renegotiation. Both need the schedule to be settled up to the effective date: every
 * installment due on or before it posted, none posted after it.
 */
final readonly class ConfirmLoanChangeHandler
{
    public function __construct(
        private LoanScheduleService $schedules,
        private DebtLedgerPoster $poster,
        private FinancialActuarialEngine $engine,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function settle(ConfirmLoanChangeCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $loan = $this->outstanding($command->loanId);
            $payoff = $this->payoff($loan, $command, (string) ($command->penaltyPercent ?? $loan->early_settlement_penalty_percent));

            if (bccomp($payoff['residual_principal'], '0', 2) > 0) {
                $this->poster->postLoanPayoff($loan, $command->effectiveDate, $payoff['residual_principal'], $payoff['accrued_interest'], $payoff['penalty_amount'], $command->userId);
            }
            $this->dropFutureRows($loan);

            $loan->residual_principal = '0';
            $loan->status = LoanStatus::EARLY_SETTLED;
            $loan->settled_at = Carbon::parse($command->effectiveDate);
            $loan->updated_by = $command->userId;
            $loan->save();

            return ['loan' => $loan->refresh(), 'payoff' => $payoff];
        });
    }

    /**
     * @return array<string, mixed>
     */
    public function renegotiate(ConfirmLoanChangeCommand $command): array
    {
        if ($command->newRatePercent === null) {
            throw DebtLeasingException::because('new_rate_required');
        }

        return DB::transaction(function () use ($command): array {
            $loan = $this->outstanding($command->loanId);
            $payoff = $this->payoff($loan, $command, '0');
            if (bccomp($payoff['residual_principal'], '0', 2) <= 0) {
                throw DebtLeasingException::because('nothing_to_renegotiate');
            }

            $months = $loan->installment_frequency->monthsPerPeriod();
            $behind = $payoff['last_paid_installment'];
            $remaining = $command->newRemainingInstallments ?? $payoff['remaining_installments'];
            $cost = $this->engine->round($command->renegotiationCost);
            if (bccomp($cost, '0', 2) > 0) {
                $this->poster->postLoanRenegotiationCost($loan, $command->effectiveDate, $cost, $command->userId);
            }

            $anchor = new DateTimeImmutable($loan->first_installment_date->toDateString());
            $loan->interest_type = InterestType::FIXED;
            $loan->base_rate_percent = $command->newRatePercent;
            $loan->spread_bps = '0';
            $loan->floor_rate_percent = null;
            $loan->cap_rate_percent = null;
            $loan->duration_months = ($behind + $remaining) * $months;
            $loan->maturity_date = Carbon::instance($this->engine->addMonthsClamped($anchor, ($behind + $remaining - 1) * $months));
            $loan->status = LoanStatus::RENEGOTIATED;
            $loan->updated_by = $command->userId;
            $loan->save();

            return ['loan' => $this->schedules->generate($loan->refresh(), $command->userId), 'payoff' => $payoff];
        });
    }

    private function outstanding(string $loanId): FinancialLoanOrMortgage
    {
        $loan = FinancialLoanOrMortgage::query()->lockForUpdate()->findOrFail($loanId);
        if (! in_array($loan->status, [LoanStatus::ACTIVE, LoanStatus::RENEGOTIATED], true)) {
            throw DebtLeasingException::because('loan_not_active');
        }

        return $loan;
    }

    /**
     * @return array{target_date: string, last_paid_installment: int, residual_principal: string, accrued_interest: string, penalty_amount: string, total_payoff: string, future_interest_avoided: string, remaining_installments: int}
     */
    private function payoff(FinancialLoanOrMortgage $loan, ConfirmLoanChangeCommand $command, string $penaltyPercent): array
    {
        $rows = $loan->installments()->get();
        if ($rows->isEmpty()) {
            throw DebtLeasingException::because('schedule_missing');
        }
        foreach ($rows as $row) {
            $locked = in_array($row->payment_status, [InstallmentPaymentStatus::POSTED_TO_LEDGER, InstallmentPaymentStatus::PAID], true);
            $due = $row->due_date->toDateString();
            if ($due <= $command->effectiveDate && ! $locked) {
                throw DebtLeasingException::because('unposted_installments_before_date', ['number' => $row->installment_number]);
            }
            if ($due > $command->effectiveDate && $locked) {
                throw DebtLeasingException::because('posted_installments_after_date', ['number' => $row->installment_number]);
            }
        }

        $schedule = $this->schedules->currentSchedule($loan);
        $rate = (string) $schedule[array_key_last($schedule)]['applied_annual_rate_percent'];
        foreach ($schedule as $row) {
            if ((string) $row['due_date'] > $command->effectiveDate) {
                $rate = (string) $row['applied_annual_rate_percent'];
                break;
            }
        }

        return $this->engine->earlyPayoff($schedule, new DateTimeImmutable($command->effectiveDate), $penaltyPercent, $rate, $loan->day_count_convention);
    }

    private function dropFutureRows(FinancialLoanOrMortgage $loan): void
    {
        AmortizationInstallment::query()
            ->where('owner_id', $loan->id)
            ->whereIn('payment_status', [InstallmentPaymentStatus::SCHEDULED->value, InstallmentPaymentStatus::OVERDUE->value])
            ->forceDelete();
    }
}
