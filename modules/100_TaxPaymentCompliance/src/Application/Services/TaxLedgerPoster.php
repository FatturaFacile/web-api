<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;
use Modules\GeneralLedger\Services\LedgerAccountResolver;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\GeneralLedger\Services\Tax\VatAccountResolver;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;
use Modules\Treasury\Models\BankAccount;

/**
 * Double entries of the F24 delegation: the giroconto that moves the tax payables (Erario c/IVA, Erario c/ritenute, enti previdenziali, other tax payables)
 * and the penalties / interest of the ravvedimento to the "Debiti vs Erario per F24" account when the delegation is compiled, and the bank settlement that
 * settles that account when the quietanza is reconciled. Compensated credits reduce the amount payable and are taken from "Crediti tributari".
 */
final readonly class TaxLedgerPoster
{
    public const string F24_PAYABLE_CODE = '2259';

    public const string TAX_CREDITS_CODE = '1480';

    public const string OTHER_TAX_PAYABLE_CODE = '2250';

    public const string PENALTY_EXPENSE_CODE = '6980';

    public const string INTEREST_EXPENSE_CODE = '7040';

    public function __construct(
        private DoubleEntryPostingServiceInterface $posting,
        private FiscalPeriodResolver $periods,
        private LedgerAccountResolver $accounts,
        private VatAccountResolver $vatAccounts,
        private TenantContext $tenantContext,
        private TaxPaymentDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, array<string, mixed>>  $catalog  tax code => catalogue entry
     */
    public function postAccrual(ItalianF24TaxDelegation $f24, array $catalog, ?string $locale): JournalEntry
    {
        $tenantId = (string) $this->tenantContext->getTenantId();
        $debits = [];
        $creditOffsets = 0;
        $payableCents = 0;

        foreach ($f24->lines as $line) {
            $entry = $catalog[(string) $line->tax_code] ?? [];
            $debit = Cents::from($line->debit_amount);
            $creditOffsets += Cents::from($line->credit_amount);
            $payableCents += $debit;

            if ($debit > 0) {
                $accountId = $this->debitAccountId($tenantId, (string) ($entry['tax_group'] ?? 'other'), (string) $line->tax_code);
                $debits[$accountId] = ($debits[$accountId] ?? 0) + $debit;
            }
        }

        $lines = [];

        foreach ($debits as $accountId => $cents) {
            $lines[] = ['account_id' => $accountId, 'debit_amount' => $cents / 100, 'credit_amount' => 0.0, 'description' => $this->dictionary->text($locale, 'TAXPAY.ACCOUNT.ENTRY', ['reference' => $f24->reference])];
        }

        $net = $payableCents - $creditOffsets;
        $lines[] = ['account_id' => $this->account($tenantId, self::F24_PAYABLE_CODE, 'Debiti vs Erario per F24 (F24 Payables)', 'liability', 'credit')->id, 'debit_amount' => 0.0, 'credit_amount' => $net / 100, 'description' => $this->dictionary->text($locale, 'TAXPAY.ACCOUNT.ENTRY', ['reference' => $f24->reference])];

        if ($creditOffsets > 0) {
            $lines[] = ['account_id' => $this->account($tenantId, self::TAX_CREDITS_CODE, 'Crediti tributari (Tax Credits)', 'asset', 'debit')->id, 'debit_amount' => 0.0, 'credit_amount' => $creditOffsets / 100, 'description' => $this->dictionary->text($locale, 'TAXPAY.V.source.credit')];
        }

        return $this->post($tenantId, $f24, $f24->payment_due_date->toDateString(), 'F24A-'.$f24->reference, 'tax_f24_accrual', $this->dictionary->text($locale, 'TAXPAY.ACCOUNT.ENTRY', ['reference' => $f24->reference]), $lines);
    }

    public function postPayment(ItalianF24TaxDelegation $f24, string $paidOn, ?string $locale): JournalEntry
    {
        $tenantId = (string) $this->tenantContext->getTenantId();
        $net = Cents::from($f24->final_net_balance);
        $bank = $this->bankAccountId($tenantId, $f24->bank_account_id);
        $description = $this->dictionary->text($locale, 'TAXPAY.ACCOUNT.PAYMENT', ['reference' => $f24->reference]);

        return $this->post($tenantId, $f24, $paidOn, 'F24P-'.$f24->reference, 'tax_f24_payment', $description, [
            ['account_id' => $this->account($tenantId, self::F24_PAYABLE_CODE, 'Debiti vs Erario per F24 (F24 Payables)', 'liability', 'credit')->id, 'debit_amount' => $net / 100, 'credit_amount' => 0.0, 'description' => $description],
            ['account_id' => $bank, 'debit_amount' => 0.0, 'credit_amount' => $net / 100, 'description' => $description],
        ]);
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    private function post(string $tenantId, ItalianF24TaxDelegation $f24, string $date, string $entryNumber, string $sourceType, string $description, array $lines): JournalEntry
    {
        return $this->posting->createAndPost([
            'tenant_id' => $tenantId,
            'company_id' => $tenantId,
            'fiscal_period_id' => $this->periods->forDate($tenantId, $date)->id,
            'posting_date' => $date,
            'document_date' => $date,
            'entry_number' => $entryNumber,
            'source_document_type' => $sourceType,
            'source_document_id' => $f24->id,
            'journal_type' => 'standard',
            'description' => $description,
            'lines' => $lines,
        ], $f24->created_by);
    }

    private function debitAccountId(string $tenantId, string $group, string $taxCode): string
    {
        if ($group === 'ravvedimento') {
            return str_starts_with($taxCode, '8')
                ? $this->account($tenantId, self::PENALTY_EXPENSE_CODE, 'Sanzioni tributarie (Tax Penalties)', 'expense', 'debit')->id
                : $this->account($tenantId, self::INTEREST_EXPENSE_CODE, 'Interessi passivi tributari (Tax Interest)', 'expense', 'debit')->id;
        }

        return match ($group) {
            'iva' => $this->vatAccounts->settlementAccountId($tenantId),
            'ritenute' => $this->accounts->withholdingPayable($tenantId)->id,
            'inps', 'inail' => $this->accounts->contributionsPayable($tenantId)->id,
            default => $this->account($tenantId, self::OTHER_TAX_PAYABLE_CODE, 'Debiti tributari (Tax Payables)', 'liability', 'credit')->id,
        };
    }

    private function bankAccountId(string $tenantId, ?string $bankAccountId): string
    {
        $glAccountId = $bankAccountId === null ? null : BankAccount::query()->find($bankAccountId)?->gl_account_id;

        return $glAccountId !== null ? (string) $glAccountId : $this->accounts->bank($tenantId)->id;
    }

    private function account(string $tenantId, string $code, string $name, string $type, string $normalBalance): ChartOfAccount
    {
        return ChartOfAccount::withoutGlobalScopes()->firstOrCreate(
            ['tenant_id' => $tenantId, 'account_code' => $code],
            ['id' => (string) Str::uuid7(), 'name' => $name, 'account_class' => $type, 'account_type' => $type, 'normal_balance' => $normalBalance, 'currency' => TenantAccountingCurrency::of($tenantId), 'is_active' => true],
        );
    }
}
