<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use Illuminate\Support\Str;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\BankGuaranteeCommission;
use Modules\DebtAndLeasing\Models\BankGuaranteeSurety;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Exceptions\FiscalPeriodException;
use Modules\GeneralLedger\Exceptions\LedgerPostingException;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;

/**
 * Prima Nota of loans, leases and guarantee commissions through the double-entry posting service. Idempotency is the
 * caller's job (the journal entry id is stored on the schedule row, the maxicanone posting or the commission).
 */
final readonly class DebtLedgerPoster
{
    public function __construct(
        private DoubleEntryPostingServiceInterface $postingService,
        private FiscalPeriodResolver $periods,
        private DebtAccountResolver $accounts,
    ) {}

    /**
     * Loan installment: debt reduction (principal) and interest expense (and fees) against the bank.
     */
    public function postLoanInstallment(FinancialLoanOrMortgage $loan, AmortizationInstallment $row, string $postingDate, ?string $userId): JournalEntry
    {
        $tenantId = (string) $loan->tenant_id;
        $label = $loan->code.' #'.$row->installment_number;
        $lines = [
            $this->line($this->accounts->account($tenantId, 'loan_debt', $loan->ledger_account_id), (string) $row->principal_share, '0', $label.' principal'),
            $this->line($this->accounts->account($tenantId, 'interest_expense', $loan->interest_expense_account_id), (string) $row->interest_share, '0', $label.' interest'),
            $this->line($this->accounts->account($tenantId, 'fees_expense', $loan->fees_expense_account_id), (string) $row->ancillary_fees, '0', $label.' fees'),
            $this->line($this->accounts->bank($tenantId, $loan->payment_bank_account_id), '0', (string) $row->total_installment_amount, $label.' bank'),
        ];

        return $this->post($tenantId, $postingDate, 'LON-', 'Loan installment '.$label, 'loan_installment', (string) $row->id, $lines, $userId);
    }

    /**
     * Lease installment. IFRS 16 / FER 13: liability reduction + interest. OIC 12: the rental is a cost (the redemption price of the
     * last installment capitalizes the asset).
     */
    public function postLeaseInstallment(LeasingContractSchedule $lease, AmortizationInstallment $row, string $postingDate, bool $isLast, ?string $userId): JournalEntry
    {
        $tenantId = (string) $lease->tenant_id;
        $label = $lease->contract_number.' #'.$row->installment_number;
        $bank = $this->line($this->accounts->bank($tenantId, $lease->payment_bank_account_id), '0', (string) $row->total_installment_amount, $label.' bank');

        if ($lease->accounting_method === LeasingAccountingMethod::PATRIMONIAL_IFRS16_SWISS_GAAP) {
            $lines = [
                $this->line($this->accounts->account($tenantId, 'lease_liability', $lease->lease_liability_account_id), (string) $row->principal_share, '0', $label.' liability'),
                $this->line($this->accounts->account($tenantId, 'lease_interest_expense', $lease->interest_expense_account_id), (string) $row->interest_share, '0', $label.' interest'),
                $bank,
            ];
        } else {
            $redemption = $isLast ? (string) $lease->final_redemption_buyout_amount : '0';
            $rental = bcsub((string) $row->total_installment_amount, $redemption, 4);
            $lines = [
                $this->line($this->accounts->account($tenantId, 'lease_cost', $lease->lease_cost_account_id), $rental, '0', $label.' rental'),
                $this->line($this->accounts->account($tenantId, 'asset_acquisition', $lease->asset_acquisition_account_id), $redemption, '0', $label.' redemption'),
                $bank,
            ];
        }

        return $this->post($tenantId, $postingDate, 'LSG-', 'Lease installment '.$label, 'leasing_installment', (string) $row->id, $lines, $userId);
    }

    /**
     * Year-end movement of the risconto attivo on the maxicanone (positive: defer more cost, negative: release).
     */
    public function postMaxicanoneMovement(LeasingContractSchedule $lease, int $fiscalYear, string $postingDate, string $movement, string $deferredEndOfYear, ?string $userId): JournalEntry
    {
        $tenantId = (string) $lease->tenant_id;
        $prepaid = $this->accounts->account($tenantId, 'prepaid_maxicanone', $lease->prepaid_account_id);
        $cost = $this->accounts->account($tenantId, 'lease_cost', $lease->lease_cost_account_id);
        $amount = ltrim($movement, '-');
        $label = $lease->contract_number.' maxicanone FY'.$fiscalYear;
        $lines = bccomp($movement, '0', 4) >= 0
            ? [$this->line($prepaid, $amount, '0', $label.' deferral'), $this->line($cost, '0', $amount, $label.' deferral')]
            : [$this->line($cost, $amount, '0', $label.' release'), $this->line($prepaid, '0', $amount, $label.' release')];

        return $this->post($tenantId, $postingDate, 'LMX-', 'Maxicanone risconto FY'.$fiscalYear.' '.$label.' (deferred '.$deferredEndOfYear.')', 'leasing_maxicanone', (string) $lease->id.':'.$fiscalYear, $lines, $userId);
    }

    /**
     * Early payoff of a loan: debt, accrued interest and penalty against the bank.
     */
    public function postLoanPayoff(FinancialLoanOrMortgage $loan, string $postingDate, string $residual, string $accruedInterest, string $penalty, ?string $userId): JournalEntry
    {
        $tenantId = (string) $loan->tenant_id;
        $label = $loan->code.' early settlement';
        $total = bcadd(bcadd($residual, $accruedInterest, 4), $penalty, 4);
        $lines = [
            $this->line($this->accounts->account($tenantId, 'loan_debt', $loan->ledger_account_id), $residual, '0', $label.' principal'),
            $this->line($this->accounts->account($tenantId, 'interest_expense', $loan->interest_expense_account_id), $accruedInterest, '0', $label.' accrued interest'),
            $this->line($this->accounts->account($tenantId, 'fees_expense', $loan->fees_expense_account_id), $penalty, '0', $label.' penalty'),
            $this->line($this->accounts->bank($tenantId, $loan->payment_bank_account_id), '0', $total, $label.' bank'),
        ];

        return $this->post($tenantId, $postingDate, 'LON-', $label, 'loan_payoff', (string) $loan->id, $lines, $userId);
    }

    /**
     * Cost of a renegotiation (bank fees) against the bank.
     */
    public function postLoanRenegotiationCost(FinancialLoanOrMortgage $loan, string $postingDate, string $amount, ?string $userId): JournalEntry
    {
        $tenantId = (string) $loan->tenant_id;
        $label = $loan->code.' renegotiation cost';
        $lines = [
            $this->line($this->accounts->account($tenantId, 'fees_expense', $loan->fees_expense_account_id), $amount, '0', $label),
            $this->line($this->accounts->bank($tenantId, $loan->payment_bank_account_id), '0', $amount, $label.' bank'),
        ];

        return $this->post($tenantId, $postingDate, 'LON-', $label, 'loan_renegotiation', (string) $loan->id, $lines, $userId);
    }

    public function postGuaranteeCommission(BankGuaranteeSurety $guarantee, BankGuaranteeCommission $commission, string $postingDate, ?string $userId): JournalEntry
    {
        $tenantId = (string) $guarantee->tenant_id;
        $label = $guarantee->guarantee_number.' commission '.$commission->period_start_date->toDateString();
        $lines = [
            $this->line($this->accounts->account($tenantId, 'guarantee_commission', $guarantee->commission_expense_account_id), (string) $commission->commission_amount, '0', $label),
            $this->line($this->accounts->bank($tenantId, null), '0', (string) $commission->commission_amount, $label.' bank'),
        ];

        return $this->post($tenantId, $postingDate, 'BGC-', $label, 'guarantee_commission', (string) $commission->id, $lines, $userId);
    }

    /**
     * @return array{account_id: string, debit_amount: string, credit_amount: string, description: string}
     */
    private function line(ChartOfAccount $account, string $debit, string $credit, string $description): array
    {
        return ['account_id' => (string) $account->id, 'debit_amount' => $debit, 'credit_amount' => $credit, 'description' => $description];
    }

    /**
     * @param  list<array{account_id: string, debit_amount: string, credit_amount: string, description: string}>  $lines
     */
    private function post(string $tenantId, string $postingDate, string $prefix, string $description, string $sourceType, string $sourceId, array $lines, ?string $userId): JournalEntry
    {
        $lines = array_values(array_filter($lines, static fn (array $line): bool => bccomp($line['debit_amount'], '0', 4) > 0 || bccomp($line['credit_amount'], '0', 4) > 0));
        if ($lines === []) {
            throw DebtLeasingException::because('nothing_to_post');
        }

        try {
            $period = $this->periods->forDate($tenantId, $postingDate);

            return $this->postingService->createAndPost([
                'tenant_id' => $tenantId,
                'company_id' => $tenantId,
                'fiscal_period_id' => $period->id,
                'entry_number' => $prefix.strtoupper(Str::random(10)),
                'posting_date' => $postingDate,
                'document_date' => $postingDate,
                'journal_type' => 'standard',
                'description' => $description,
                'source_document_type' => $sourceType,
                'source_document_id' => $sourceId,
                'lines' => $lines,
            ], $userId);
        } catch (FiscalPeriodException $exception) {
            throw DebtLeasingException::because('fiscal_period', ['date' => $postingDate, 'reason' => $exception->getMessage()]);
        } catch (LedgerPostingException $exception) {
            throw DebtLeasingException::because('posting_failed', ['reason' => $exception->getMessage()]);
        }
    }
}
