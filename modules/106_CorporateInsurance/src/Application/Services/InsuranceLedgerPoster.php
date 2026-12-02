<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Application\Services;

use Illuminate\Support\Str;
use Modules\CorporateInsurance\Domain\Exceptions\InsuranceException;
use Modules\CorporateInsurance\Domain\Services\Money;
use Modules\CorporateInsurance\Models\CorporateClaim;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use Modules\CorporateInsurance\Models\DeferralSchedule;
use Modules\CorporateInsurance\Models\PremiumAdjustment;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Exceptions\FiscalPeriodException;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\Treasury\Models\BankAccount;

/**
 * Prima Nota of the corporate insurance module, posted through the double-entry posting service. The accounts come from config
 * `corporate_insurance.accounts` and are created on first use (like the other posting listeners do):
 *
 * - premium booked on the prepaid account (risconti attivi) at inception, released to cost month by month by the competence plan;
 * - year-end adjustment: cost against "fatture da ricevere" (premium to pay) or "note di credito da ricevere" (premium to get back);
 * - claim: receivable against "risarcimenti assicurativi" once, then the receipt against the bank.
 */
final readonly class InsuranceLedgerPoster
{
    public function __construct(
        private DoubleEntryPostingServiceInterface $postingService,
        private FiscalPeriodResolver $periods,
    ) {}

    /**
     * The premium of the whole term on the prepaid account, against the insurer payable, at the effective date.
     */
    public function postInception(CorporatePolicy $policy, string $amount, ?string $userId): JournalEntry
    {
        $tenantId = (string) $policy->tenant_id;
        $date = $policy->effective_date->toDateString();

        return $this->post($tenantId, (string) ($policy->company_id ?? $tenantId), $date, 'INC', 'corporate_insurance_policy', (string) $policy->id, "Premium {$policy->policy_number}: prepaid (risconti attivi)", [
            $this->debit($this->account($tenantId, 'prepaid'), $amount, "Dr prepaid insurance {$policy->policy_number}"),
            $this->credit($this->account($tenantId, 'payable'), $amount, "Cr insurer payable {$policy->policy_number}"),
        ], $userId);
    }

    /**
     * One month of competence: the part of the premium that belongs to the period moves from the prepaid account to cost.
     */
    public function postDeferral(DeferralSchedule $row, CorporatePolicy $policy, ?string $userId): JournalEntry
    {
        $tenantId = (string) $policy->tenant_id;
        $date = $row->period_end->toDateString();
        $amount = Money::round((string) $row->amount);

        return $this->post($tenantId, (string) ($policy->company_id ?? $tenantId), $date, 'DEF', 'corporate_insurance_deferral', (string) $row->id, "Insurance competence {$row->period_start->toDateString()} / {$date}: {$policy->policy_number}", [
            $this->debit($this->account($tenantId, 'expense'), $amount, "Dr insurance cost {$policy->policy_number}"),
            $this->credit($this->account($tenantId, 'prepaid'), $amount, "Cr prepaid insurance {$policy->policy_number}"),
        ], $userId);
    }

    /**
     * The adjustment (net plus tax) booked at the posting date: a premium to pay is an invoice to receive, a premium to get back a credit note to receive.
     */
    public function postAdjustmentAccrual(PremiumAdjustment $adjustment, CorporatePolicy $policy, string $date, ?string $userId): JournalEntry
    {
        $tenantId = (string) $policy->tenant_id;
        $gross = Money::round((string) $adjustment->gross_delta);
        $amount = ltrim($gross, '-');

        if (! Money::isPositive($amount)) {
            throw InsuranceException::because('adjustment_without_delta');
        }

        $label = "Premium adjustment {$adjustment->fiscal_year} {$policy->policy_number}";
        $lines = bccomp($gross, '0', 2) > 0
            ? [
                $this->debit($this->account($tenantId, 'expense'), $amount, "Dr insurance cost: {$label}"),
                $this->credit($this->account($tenantId, 'accrued_invoices'), $amount, "Cr invoices to receive: {$label}"),
            ]
            : [
                $this->debit($this->account($tenantId, 'credit_notes_to_receive'), $amount, "Dr credit notes to receive: {$label}"),
                $this->credit($this->account($tenantId, 'expense'), $amount, "Cr insurance cost: {$label}"),
            ];

        return $this->post($tenantId, (string) ($policy->company_id ?? $tenantId), $date, 'ADJ', 'corporate_insurance_adjustment', (string) $adjustment->id, $label, $lines, $userId);
    }

    /**
     * The indemnity the insurer owes: receivable against the insurance reimbursements account (not taxable, outside VAT).
     */
    public function postClaimReceivable(CorporateClaim $claim, string $amount, string $date, ?string $userId): JournalEntry
    {
        $tenantId = (string) $claim->tenant_id;

        return $this->post($tenantId, (string) ($claim->company_id ?? $tenantId), $date, 'CLM', 'corporate_insurance_claim', (string) $claim->id, "Indemnity {$claim->dossier_code}", [
            $this->debit($this->account($tenantId, 'claims_receivable'), $amount, "Dr insurer receivable {$claim->dossier_code}"),
            $this->credit($this->account($tenantId, 'reimbursements'), $amount, "Cr insurance reimbursements {$claim->dossier_code}"),
        ], $userId);
    }

    /**
     * The bank receipt of an indemnity: the receivable closes against the bank account.
     */
    public function postClaimReceipt(CorporateClaim $claim, string $amount, string $date, ?string $bankAccountId, ?string $userId): JournalEntry
    {
        $tenantId = (string) $claim->tenant_id;

        return $this->post($tenantId, (string) ($claim->company_id ?? $tenantId), $date, 'RCT', 'corporate_insurance_claim_receipt', (string) $claim->id, "Indemnity receipt {$claim->dossier_code}", [
            $this->debit($this->bank($tenantId, $bankAccountId), $amount, "Dr bank {$claim->dossier_code}"),
            $this->credit($this->account($tenantId, 'claims_receivable'), $amount, "Cr insurer receivable {$claim->dossier_code}"),
        ], $userId);
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    private function post(string $tenantId, string $companyId, string $date, string $prefix, string $sourceType, string $sourceId, string $description, array $lines, ?string $userId): JournalEntry
    {
        try {
            $period = $this->periods->forDate($tenantId, $date);
        } catch (FiscalPeriodException $exception) {
            throw InsuranceException::because('fiscal_period', ['detail' => $exception->getMessage()]);
        }

        return $this->postingService->createAndPost([
            'tenant_id' => $tenantId,
            'company_id' => $companyId,
            'fiscal_period_id' => $period->id,
            'entry_number' => 'INS-'.$prefix.'-'.strtoupper(Str::random(8)),
            'posting_date' => $date,
            'document_date' => $date,
            'source_document_type' => $sourceType,
            'source_document_id' => $sourceId,
            'journal_type' => 'standard',
            'description' => $description,
            'lines' => $lines,
        ], $userId);
    }

    /**
     * @return array<string, mixed>
     */
    private function debit(ChartOfAccount $account, string $amount, string $description): array
    {
        return ['account_id' => $account->id, 'debit_amount' => $amount, 'credit_amount' => '0.00', 'description' => $description];
    }

    /**
     * @return array<string, mixed>
     */
    private function credit(ChartOfAccount $account, string $amount, string $description): array
    {
        return ['account_id' => $account->id, 'debit_amount' => '0.00', 'credit_amount' => $amount, 'description' => $description];
    }

    private function bank(string $tenantId, ?string $bankAccountId): ChartOfAccount
    {
        if ($bankAccountId !== null) {
            $bank = BankAccount::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($bankAccountId);

            if ($bank?->gl_account_id !== null) {
                $account = ChartOfAccount::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($bank->gl_account_id);

                if ($account !== null) {
                    return $account;
                }
            }
        }

        return $this->account($tenantId, 'bank');
    }

    /**
     * The ledger account of a role of config `corporate_insurance.accounts`, created on first use.
     */
    private function account(string $tenantId, string $role): ChartOfAccount
    {
        /** @var array{code: string, name: string, type: string, normal_balance: string} $definition */
        $definition = config('corporate_insurance.accounts.'.$role);

        return ChartOfAccount::withoutGlobalScopes()->firstOrCreate(
            ['tenant_id' => $tenantId, 'account_code' => $definition['code']],
            [
                'id' => (string) Str::uuid7(),
                'code' => $definition['code'],
                'name' => $definition['name'],
                'type' => $definition['type'],
                'account_class' => $definition['type'],
                'account_type' => $definition['type'],
                'normal_balance' => $definition['normal_balance'],
                'currency' => TenantAccountingCurrency::of($tenantId),
                'is_active' => true,
            ]
        );
    }
}
