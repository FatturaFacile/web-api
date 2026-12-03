<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use Illuminate\Support\Str;
use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;
use Modules\CollectionRemittances\Models\CollectionRemittanceItem;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Enums\PostingAccountRole;
use Modules\GeneralLedger\Exceptions\FiscalPeriodException;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;
use Modules\GeneralLedger\Services\PostingAccountResolver;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\Treasury\Models\BankAccount;

/**
 * Prima Nota of the collection remittances, posted through the double-entry posting service. The transitory accounts are created on first use
 * (like the other posting listeners do) with these codes:
 *
 * - 1250 Effetti attivi al dopo incasso, 1260 Effetti attivi SBF, 1270 Crediti ceduti pro solvendo, 1280 Crediti vs factor (asset);
 * - 2250 Banca c/ anticipi SBF, 2260 Debiti vs factor per anticipi (liability);
 * - 6510 Oneri e commissioni bancarie insoluti, 6520 Commissioni su incassi e anticipi, 6530 Interessi passivi su anticipi, 6540 Costi di factoring (expense).
 *
 * Receivables use the default posting account of the role, else 1200; the bank account uses its own ledger account, else 1100.
 */
final readonly class CollectionLedgerPoster
{
    public function __construct(
        private DoubleEntryPostingServiceInterface $postingService,
        private FiscalPeriodResolver $periods,
        private PostingAccountResolver $postingAccounts,
    ) {}

    /**
     * Presentation of a batch: the receivables leave the customer ledger for the transitory account of the mode and the advance reaches the bank.
     *
     * @param  string  $costs  Interest estimate and commission deducted by the factor (pro soluto)
     */
    public function postPresentation(CollectionRemittanceBatch $batch, string $costs, ?string $userId): JournalEntry
    {
        $tenantId = (string) $batch->tenant_id;
        $total = (string) $batch->total_amount;
        $advance = (string) $batch->advance_amount;
        $commission = (string) $batch->commission_amount;
        $receivable = $this->receivable($tenantId);
        $bank = $this->bank($batch);
        $lines = [];

        switch ($batch->accounting_mode) {
            case AccountingMode::AFTER_COLLECTION:
                $lines[] = $this->debit($this->account($tenantId, '1250', 'Effetti attivi al dopo incasso', 'asset', 'debit'), $total, 'Effetti attivi al dopo incasso');
                $lines[] = $this->credit($receivable, $total, 'Crediti vs clienti');
                break;
            case AccountingMode::SUBJECT_TO_COLLECTION:
                $lines[] = $this->debit($this->account($tenantId, '1260', 'Effetti attivi SBF', 'asset', 'debit'), $total, 'Effetti attivi SBF');
                $lines[] = $this->credit($receivable, $total, 'Crediti vs clienti');
                $lines[] = $this->debit($bank, $advance, 'Anticipo SBF accreditato');
                $lines[] = $this->credit($this->account($tenantId, '2250', 'Banca c/ anticipi SBF', 'liability', 'credit'), $advance, 'Banca c/ anticipi SBF');
                break;
            case AccountingMode::PRO_SOLVENDO:
                $lines[] = $this->debit($this->account($tenantId, '1270', 'Crediti ceduti pro solvendo', 'asset', 'debit'), $total, 'Crediti ceduti pro solvendo');
                $lines[] = $this->credit($receivable, $total, 'Crediti vs clienti');
                $lines[] = $this->debit($bank, $advance, 'Anticipo factor accreditato');
                $lines[] = $this->credit($this->account($tenantId, '2260', 'Debiti vs factor per anticipi', 'liability', 'credit'), $advance, 'Debiti vs factor per anticipi');
                break;
            case AccountingMode::PRO_SOLUTO:
                $residual = Calc::sub(Calc::sub($total, $advance), $costs);

                if (Calc::compare($residual, '0.00') < 0) {
                    throw CollectionException::because('costs_exceed_residual');
                }

                $lines[] = $this->credit($receivable, $total, 'Cessione pro soluto: eliminazione crediti');
                $lines[] = $this->debit($bank, $advance, 'Anticipo factor accreditato');
                $lines[] = $this->debit($this->account($tenantId, '6540', 'Costi di factoring', 'expense', 'debit'), $costs, 'Commissioni e interessi di factoring');
                $lines[] = $this->debit($this->account($tenantId, '1280', 'Crediti vs factor', 'asset', 'debit'), $residual, 'Residuo da incassare dal factor');
                break;
        }

        // The commission of the bank is charged at the presentation (not for the pro soluto, whose costs are already in the entry).
        if ($batch->accounting_mode !== AccountingMode::PRO_SOLUTO && Calc::compare($commission, '0.00') > 0) {
            $lines[] = $this->debit($this->account($tenantId, '6520', 'Commissioni su incassi e anticipi', 'expense', 'debit'), $commission, 'Commissioni di presentazione');
            $lines[] = $this->credit($bank, $commission, 'Commissioni di presentazione');
        }

        return $this->post($batch, (string) $batch->remittance_date->toDateString(), 'PRE', $batch->id, "Distinta incassi n. {$batch->batch_number}: presentazione", $lines, $userId);
    }

    /**
     * Maturity of the items: the transitory accounts close and the money reaches the bank account.
     *
     * @param  list<CollectionRemittanceItem>  $items
     */
    public function postSettlement(CollectionRemittanceBatch $batch, array $items, string $interest, string $date, ?string $userId): JournalEntry
    {
        $tenantId = (string) $batch->tenant_id;
        $total = '0.00';
        $advance = '0.00';
        $fees = '0.00';

        foreach ($items as $item) {
            $total = Calc::add($total, (string) $item->amount);
            $advance = Calc::add($advance, (string) $item->advance_amount);
            $fees = Calc::add($fees, (string) $item->fee_amount);
        }

        $bank = $this->bank($batch);
        $lines = [];

        switch ($batch->accounting_mode) {
            case AccountingMode::AFTER_COLLECTION:
                $lines[] = $this->debit($bank, $total, 'Incasso effetti');
                $lines[] = $this->credit($this->account($tenantId, '1250', 'Effetti attivi al dopo incasso', 'asset', 'debit'), $total, 'Effetti attivi al dopo incasso');
                break;
            case AccountingMode::SUBJECT_TO_COLLECTION:
                $lines[] = $this->debit($this->account($tenantId, '2250', 'Banca c/ anticipi SBF', 'liability', 'credit'), $advance, 'Chiusura anticipi SBF');
                $lines[] = $this->debit($bank, Calc::sub($total, $advance), 'Saldo incasso effetti SBF');
                $lines[] = $this->credit($this->account($tenantId, '1260', 'Effetti attivi SBF', 'asset', 'debit'), $total, 'Effetti attivi SBF');
                break;
            case AccountingMode::PRO_SOLVENDO:
                $lines[] = $this->debit($this->account($tenantId, '2260', 'Debiti vs factor per anticipi', 'liability', 'credit'), $advance, 'Chiusura anticipi factor');
                $lines[] = $this->debit($bank, Calc::sub($total, $advance), 'Saldo incasso crediti ceduti');
                $lines[] = $this->credit($this->account($tenantId, '1270', 'Crediti ceduti pro solvendo', 'asset', 'debit'), $total, 'Crediti ceduti pro solvendo');
                break;
            case AccountingMode::PRO_SOLUTO:
                $residual = Calc::sub(Calc::sub($total, $advance), $fees);
                $lines[] = $this->debit($bank, $residual, 'Saldo incassato dal factor');
                $lines[] = $this->credit($this->account($tenantId, '1280', 'Crediti vs factor', 'asset', 'debit'), $residual, 'Crediti vs factor');
                break;
        }

        if ($batch->accounting_mode !== AccountingMode::PRO_SOLUTO && Calc::compare($interest, '0.00') > 0) {
            $lines[] = $this->debit($this->account($tenantId, '6530', 'Interessi passivi su anticipi', 'expense', 'debit'), $interest, 'Interessi passivi sugli anticipi');
            $lines[] = $this->credit($bank, $interest, 'Interessi passivi sugli anticipi');
        }

        return $this->post($batch, $date, 'SET', $batch->id.'-'.$date, "Distinta incassi n. {$batch->batch_number}: scadenza", $lines, $userId);
    }

    /**
     * Unpaid item: the transitory account is reversed, the advance returns to the bank and the receivable reopens, plus the bank charges.
     */
    public function postUnpaid(CollectionRemittanceBatch $batch, CollectionRemittanceItem $item, string $charges, string $date, ?string $userId, bool $afterSettlement = false): JournalEntry
    {
        $tenantId = (string) $batch->tenant_id;
        $amount = (string) $item->amount;
        $advance = (string) $item->advance_amount;
        $receivable = $this->receivable($tenantId);
        $bank = $this->bank($batch);
        $lines = [];

        if ($batch->accounting_mode === AccountingMode::PRO_SOLUTO) {
            throw CollectionException::because('pro_soluto_no_recourse');
        }

        // A refund or return after the maturity: the transitory accounts are already closed, the bank takes the money back from the bank account.
        if ($afterSettlement) {
            $lines[] = $this->debit($receivable, $amount, 'Rimborso o storno dopo la scadenza: riapertura credito');
            $lines[] = $this->credit($bank, $amount, 'Addebito banca per rimborso o storno');

            return $this->post($batch, $date, 'RET', (string) $item->id, "Distinta incassi n. {$batch->batch_number}: rimborso o storno", [...$lines, ...$this->chargeLines($tenantId, $bank, $charges)], $userId);
        }

        switch ($batch->accounting_mode) {
            case AccountingMode::AFTER_COLLECTION:
                $lines[] = $this->debit($receivable, $amount, 'Insoluto: riapertura credito');
                $lines[] = $this->credit($this->account($tenantId, '1250', 'Effetti attivi al dopo incasso', 'asset', 'debit'), $amount, 'Storno effetti attivi');
                break;
            case AccountingMode::SUBJECT_TO_COLLECTION:
                $lines[] = $this->debit($receivable, $amount, 'Insoluto: riapertura credito');
                $lines[] = $this->credit($this->account($tenantId, '1260', 'Effetti attivi SBF', 'asset', 'debit'), $amount, 'Storno effetti attivi SBF');
                $lines[] = $this->debit($this->account($tenantId, '2250', 'Banca c/ anticipi SBF', 'liability', 'credit'), $advance, 'Storno anticipo SBF');
                $lines[] = $this->credit($bank, $advance, 'Addebito banca per insoluto');
                break;
            case AccountingMode::PRO_SOLVENDO:
                $lines[] = $this->debit($receivable, $amount, 'Insoluto: riapertura credito');
                $lines[] = $this->credit($this->account($tenantId, '1270', 'Crediti ceduti pro solvendo', 'asset', 'debit'), $amount, 'Storno crediti ceduti');
                $lines[] = $this->debit($this->account($tenantId, '2260', 'Debiti vs factor per anticipi', 'liability', 'credit'), $advance, 'Rimborso anticipo al factor');
                $lines[] = $this->credit($bank, $advance, 'Addebito banca per rivalsa');
                break;
            case AccountingMode::PRO_SOLUTO:
                break;
        }

        return $this->post($batch, $date, 'UNP', (string) $item->id, "Distinta incassi n. {$batch->batch_number}: insoluto", [...$lines, ...$this->chargeLines($tenantId, $bank, $charges)], $userId);
    }

    /**
     * The bank charges of an unpaid: expense against the bank account.
     *
     * @return list<array<string, mixed>>
     */
    private function chargeLines(string $tenantId, ChartOfAccount $bank, string $charges): array
    {
        if (Calc::compare($charges, '0.00') <= 0) {
            return [];
        }

        return [
            $this->debit($this->account($tenantId, '6510', 'Oneri e commissioni bancarie insoluti', 'expense', 'debit'), $charges, 'Oneri e commissioni bancarie insoluto'),
            $this->credit($bank, $charges, 'Oneri e commissioni bancarie insoluto'),
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    private function post(CollectionRemittanceBatch $batch, string $date, string $prefix, string $sourceId, string $description, array $lines, ?string $userId): JournalEntry
    {
        $tenantId = (string) $batch->tenant_id;
        $lines = array_values(array_filter($lines, static fn (array $line): bool => bccomp((string) $line['debit_amount'], '0', 2) > 0 || bccomp((string) $line['credit_amount'], '0', 2) > 0));

        try {
            $period = $this->periods->forDate($tenantId, $date);
        } catch (FiscalPeriodException $exception) {
            throw CollectionException::because('fiscal_period', ['detail' => $exception->getMessage()]);
        }

        return $this->postingService->createAndPost([
            'tenant_id' => $tenantId,
            'company_id' => (string) ($batch->company_id ?? $tenantId),
            'fiscal_period_id' => $period->id,
            'entry_number' => 'COL-'.$prefix.'-'.strtoupper(Str::random(8)),
            'posting_date' => $date,
            'document_date' => $date,
            'source_document_type' => 'collection_remittance',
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

    private function receivable(string $tenantId): ChartOfAccount
    {
        return $this->postingAccounts->account($tenantId, PostingAccountRole::Receivables)
            ?? $this->account($tenantId, '1200', 'Crediti vs clienti', 'asset', 'debit');
    }

    private function bank(CollectionRemittanceBatch $batch): ChartOfAccount
    {
        $tenantId = (string) $batch->tenant_id;
        $bank = BankAccount::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($batch->company_bank_account_id);

        if ($bank?->gl_account_id !== null) {
            $account = ChartOfAccount::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($bank->gl_account_id);

            if ($account !== null) {
                return $account;
            }
        }

        return $this->account($tenantId, '1100', 'Banca c/c', 'asset', 'debit');
    }

    private function account(string $tenantId, string $code, string $name, string $type, string $normalBalance): ChartOfAccount
    {
        return ChartOfAccount::withoutGlobalScopes()->firstOrCreate(
            ['tenant_id' => $tenantId, 'account_code' => $code],
            [
                'id' => (string) Str::uuid7(),
                'code' => $code,
                'name' => $name,
                'type' => $type,
                'account_class' => $type,
                'account_type' => $type,
                'normal_balance' => $normalBalance,
                'currency' => TenantAccountingCurrency::of($tenantId),
                'is_active' => true,
            ]
        );
    }
}
