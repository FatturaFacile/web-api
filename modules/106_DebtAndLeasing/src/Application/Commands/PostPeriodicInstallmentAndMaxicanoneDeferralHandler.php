<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Commands;

use DateTimeImmutable;
use Illuminate\Support\Facades\DB;
use Modules\DebtAndLeasing\Application\Services\DebtLedgerPoster;
use Modules\DebtAndLeasing\Application\Services\LeasingScheduleService;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentPaymentStatus;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Domain\Enums\LeasingStatus;
use Modules\DebtAndLeasing\Domain\Enums\LoanStatus;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Domain\Services\FiscalYearCalendar;
use Modules\DebtAndLeasing\Domain\Services\LeaseFinancialMethodCalculator;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;
use Modules\DebtAndLeasing\Models\MaxicanonePosting;

/**
 * Posts one installment (in order: an installment cannot be posted before the previous one) and the yearly maxicanone
 * deferral. Both are idempotent: the journal entry id is stored on the installment / the maxicanone posting.
 */
final readonly class PostPeriodicInstallmentAndMaxicanoneDeferralHandler
{
    private LeaseFinancialMethodCalculator $calculator;

    public function __construct(
        private DebtLedgerPoster $poster,
        private LeasingScheduleService $leases,
        private FinancialActuarialEngine $engine,
    ) {
        $this->calculator = new LeaseFinancialMethodCalculator($engine);
    }

    /**
     * @return array{installment: AmortizationInstallment|null, maxicanone: MaxicanonePosting|null}
     */
    public function handle(PostPeriodicInstallmentAndMaxicanoneDeferralCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $installment = null;
            $maxicanone = null;

            if ($command->ownerType === ScheduleOwnerType::LOAN) {
                $loan = FinancialLoanOrMortgage::query()->lockForUpdate()->findOrFail($command->ownerId);
                if ($command->postInstallment) {
                    $installment = $this->postLoan($loan, $command);
                }
            } else {
                $lease = LeasingContractSchedule::query()->lockForUpdate()->findOrFail($command->ownerId);
                if ($lease->status !== LeasingStatus::ACTIVE) {
                    throw DebtLeasingException::because('lease_not_active');
                }
                if ($command->postInstallment) {
                    $installment = $this->postLease($lease, $command);
                }
                if ($command->postMaxicanoneDeferral) {
                    $maxicanone = $this->postMaxicanone($lease, $command);
                }
            }

            return ['installment' => $installment, 'maxicanone' => $maxicanone];
        });
    }

    private function postLoan(FinancialLoanOrMortgage $loan, PostPeriodicInstallmentAndMaxicanoneDeferralCommand $command): AmortizationInstallment
    {
        if (! in_array($loan->status, [LoanStatus::ACTIVE, LoanStatus::RENEGOTIATED], true)) {
            throw DebtLeasingException::because('loan_not_active');
        }
        $row = $this->nextRow($loan->installments()->get()->all(), $command->installmentNumber);
        $date = $command->postingDate ?? $row->due_date->toDateString();
        $entry = $this->poster->postLoanInstallment($loan, $row, $date, $command->userId);

        $row->journal_entry_id = (string) $entry->id;
        $row->posted_at = now();
        $row->payment_status = InstallmentPaymentStatus::POSTED_TO_LEDGER;
        $row->updated_by = $command->userId;
        $row->save();

        $loan->residual_principal = (string) $row->closing_principal;
        if (bccomp((string) $row->closing_principal, '0', 4) === 0 && ! $loan->installments()->whereIn('payment_status', [InstallmentPaymentStatus::SCHEDULED->value, InstallmentPaymentStatus::OVERDUE->value])->exists()) {
            $loan->status = LoanStatus::CLOSED;
        }
        $loan->save();

        return $row;
    }

    private function postLease(LeasingContractSchedule $lease, PostPeriodicInstallmentAndMaxicanoneDeferralCommand $command): AmortizationInstallment
    {
        $rows = $lease->installments()->get()->all();
        $row = $this->nextRow($rows, $command->installmentNumber);
        $isLast = $row->installment_number === $lease->monthly_installments_count;
        $date = $command->postingDate ?? $row->due_date->toDateString();
        $entry = $this->poster->postLeaseInstallment($lease, $row, $date, $isLast, $command->userId);

        $row->journal_entry_id = (string) $entry->id;
        $row->posted_at = now();
        $row->payment_status = InstallmentPaymentStatus::POSTED_TO_LEDGER;
        $row->updated_by = $command->userId;
        $row->save();

        if ($isLast) {
            $lease->status = LeasingStatus::REDEEMED;
            $lease->save();
        }

        return $row;
    }

    /**
     * @param  list<AmortizationInstallment>  $rows  ascending
     */
    private function nextRow(array $rows, ?int $number): AmortizationInstallment
    {
        if ($rows === []) {
            throw DebtLeasingException::because('schedule_missing');
        }
        foreach ($rows as $row) {
            if ($row->journal_entry_id !== null || $row->isLocked()) {
                if ($number !== null && $row->installment_number === $number) {
                    throw DebtLeasingException::because('installment_already_posted', ['number' => $number]);
                }

                continue;
            }
            if ($number !== null && $row->installment_number !== $number) {
                throw DebtLeasingException::because('previous_installments_unposted', ['number' => $number, 'expected' => $row->installment_number]);
            }

            return $row;
        }

        throw DebtLeasingException::because('no_installment_to_post');
    }

    private function postMaxicanone(LeasingContractSchedule $lease, PostPeriodicInstallmentAndMaxicanoneDeferralCommand $command): MaxicanonePosting
    {
        if ($lease->accounting_method !== LeasingAccountingMethod::FINANCIAL_COMMITMENT_OIC12) {
            throw DebtLeasingException::because('maxicanone_not_applicable');
        }
        $terms = $this->leases->terms($lease);
        $calendar = new FiscalYearCalendar;
        $deferral = $this->calculator->maxicanoneDeferral($terms, $calendar);
        $year = $command->fiscalYear ?? $calendar->yearOf(new DateTimeImmutable($command->postingDate ?? now()->toDateString()));

        $index = null;
        foreach ($deferral as $position => $row) {
            if ($row['fiscal_year'] === $year) {
                $index = $position;
            }
        }
        if ($index === null) {
            throw DebtLeasingException::because('fiscal_year_outside_contract', ['year' => $year]);
        }
        if (MaxicanonePosting::query()->where('leasing_contract_id', $lease->id)->where('fiscal_year', $year)->exists()) {
            throw DebtLeasingException::because('maxicanone_already_posted', ['year' => $year]);
        }
        if ($index > 0 && ! MaxicanonePosting::query()->where('leasing_contract_id', $lease->id)->where('fiscal_year', $deferral[$index - 1]['fiscal_year'])->exists()) {
            throw DebtLeasingException::because('maxicanone_previous_year_missing', ['year' => $deferral[$index - 1]['fiscal_year']]);
        }

        $row = $deferral[$index];
        $previous = $index === 0 ? '0.00' : $deferral[$index - 1]['deferred_asset_end_of_year'];
        // The maxicanone invoice is expensed in full when received: the yearly entry moves the deferred part to the risconto.
        $movement = $index === 0
            ? $row['deferred_asset_end_of_year']
            : bcsub($row['deferred_asset_end_of_year'], $previous, FinancialActuarialEngine::MONEY_SCALE);
        $date = $calendar->end($year)->format('Y-m-d');
        $entryId = null;
        if (bccomp($movement, '0', FinancialActuarialEngine::MONEY_SCALE) !== 0) {
            $entryId = (string) $this->poster->postMaxicanoneMovement($lease, $year, $date, $movement, $row['deferred_asset_end_of_year'], $command->userId)->id;
        }

        return MaxicanonePosting::query()->create([
            'tenant_id' => $lease->tenant_id,
            'company_id' => $lease->company_id,
            'leasing_contract_id' => $lease->id,
            'fiscal_year' => $year,
            'days' => $row['days'],
            'competence_amount' => $row['competence_amount'],
            'deferred_end_of_year' => $row['deferred_asset_end_of_year'],
            'movement_amount' => $movement,
            'journal_entry_id' => $entryId,
            'posted_at' => now(),
            'created_by' => $command->userId,
        ]);
    }
}
