<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\F24;

use Illuminate\Support\Collection;
use Illuminate\Validation\ValidationException;
use Modules\GeneralLedger\Contracts\VatSettlementServiceInterface;
use Modules\GeneralLedger\Exceptions\VatSettlementException;
use Modules\GeneralLedger\Exceptions\WithholdingSettlementException;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Services\WithholdingSettlementService;
use Modules\Treasury\Models\BankAccount;
use Modules\Treasury\Models\F24Delegation;
use Modules\Treasury\Models\F24DelegationLine;
use Modules\Treasury\Services\TreasuryLedgerAccounts;
use Modules\Treasury\Services\TreasuryLedgerPoster;

/**
 * Closes the ledger when the quietanza of an F24 confirms the payment (prima nota):
 *
 * 1. the VAT and withholding settlements the form pays are marked paid by their own services, which post their payment;
 * 2. every other debit line (INPS, IRES / IRAP, regional and local taxes, payroll taxes, ravvedimento) is posted as
 *    debit of the liability account of its tax family against the bank account, interest and penalty to expense;
 * 3. the credits compensated by the form leave the credit account of the company and are returned to the bank movement,
 *    so that the bank account moves by the payable balance only.
 *
 * The accounts come from `banking.ledger_defaults` (`f24_*_account_code`); a missing account refuses the settlement.
 */
final readonly class F24SettlementPoster
{
    public const string SOURCE_SETTLEMENT = 'f24_delegation';

    public const string SOURCE_COMPENSATION = 'f24_delegation_compensation';

    private const array FAMILY_SETTINGS = [
        'vat' => 'f24_vat_payable_account_code',
        'withholding' => 'f24_withholding_payable_account_code',
        'income_tax' => 'f24_income_tax_payable_account_code',
        'social_security' => 'f24_social_security_payable_account_code',
        'local_tax' => 'f24_local_tax_payable_account_code',
        'interest' => 'f24_interest_expense_account_code',
        'penalty' => 'f24_penalty_expense_account_code',
    ];

    public function __construct(
        private TreasuryLedgerPoster $poster,
        private TreasuryLedgerAccounts $accounts,
        private VatSettlementServiceInterface $vat,
        private WithholdingSettlementService $withholdings,
    ) {}

    /**
     * @param  Collection<int, F24DelegationLine>  $lines
     * @return array{settlement_journal_id: string|null, compensation_journal_id: string|null}
     *
     * @throws ValidationException when a settlement the form pays cannot be marked paid
     */
    public function settle(F24Delegation $delegation, Collection $lines, string $paymentDate, ?string $userId): array
    {
        $tenantId = (string) $delegation->tenant_id;
        $bank = $this->bank($delegation);
        $postable = [];
        $credits = '0.00';

        foreach ($lines as $line) {
            $credits = bcadd($credits, (string) $line->credit_amount, 2);

            if (bccomp((string) $line->debit_amount, '0', 2) !== 1) {
                continue;
            }

            if ($line->line_kind === F24DelegationLine::KIND_TAX && $this->paySource($tenantId, $line, $paymentDate, $bank, $userId)) {
                continue;
            }

            $postable[] = $line;
        }

        $settlement = $this->postDebits($delegation, $postable, $bank, $paymentDate, $userId);
        $compensation = $this->postCompensation($delegation, $credits, $bank, $paymentDate, $userId);

        return ['settlement_journal_id' => $settlement, 'compensation_journal_id' => $compensation];
    }

    /**
     * Marks the VAT or withholding settlement of a line as paid; false when the line has no such source.
     *
     * @throws ValidationException
     */
    private function paySource(string $tenantId, F24DelegationLine $line, string $paymentDate, ChartOfAccount $bank, ?string $userId): bool
    {
        if ($line->source_id === null) {
            return false;
        }

        try {
            if ($line->source_type === F24PrefillService::SOURCE_VAT) {
                $this->vat->markPaid($tenantId, (string) $line->source_id, $paymentDate, (string) $bank->id, $userId);

                return true;
            }

            if ($line->source_type === F24PrefillService::SOURCE_WITHHOLDING) {
                $this->withholdings->markPaid($tenantId, (string) $line->source_id, $paymentDate, (string) $bank->id, $userId);

                return true;
            }
        } catch (VatSettlementException|WithholdingSettlementException $exception) {
            // A settlement that is already paid (by hand, before the quietanza) is not paid twice.
            if (str_contains(strtolower($exception->getMessage()), 'already')) {
                return true;
            }

            throw ValidationException::withMessages(['lines' => $exception->getMessage()]);
        }

        return false;
    }

    /**
     * @param  list<F24DelegationLine>  $lines
     */
    private function postDebits(F24Delegation $delegation, array $lines, ChartOfAccount $bank, string $paymentDate, ?string $userId): ?string
    {
        if ($lines === []) {
            return null;
        }

        $tenantId = (string) $delegation->tenant_id;
        $entry = [];
        $total = '0.00';

        foreach ($lines as $line) {
            $account = $this->accounts->configured($tenantId, self::FAMILY_SETTINGS[$this->family($line)], 'lines');
            $key = (string) $account->id;
            $entry[$key] ??= ['account' => $account, 'debit' => '0.00'];
            $entry[$key]['debit'] = bcadd($entry[$key]['debit'], (string) $line->debit_amount, 2);
            $total = bcadd($total, (string) $line->debit_amount, 2);
        }

        $description = __('treasury_flows.f24.posting.settlement', ['date' => $paymentDate, 'protocol' => (string) $delegation->quietanza_protocol]);
        $journal = array_map(static fn (array $row): array => ['account' => $row['account'], 'debit' => $row['debit'], 'credit' => '0.00', 'description' => $description], array_values($entry));
        $journal[] = ['account' => $bank, 'debit' => '0.00', 'credit' => $total, 'description' => $description];

        return (string) $this->poster->post($tenantId, self::SOURCE_SETTLEMENT, (string) $delegation->id, $paymentDate, 'F24 '.$delegation->quietanza_protocol, $description, $journal, false, $userId)->id;
    }

    private function postCompensation(F24Delegation $delegation, string $credits, ChartOfAccount $bank, string $paymentDate, ?string $userId): ?string
    {
        if (bccomp($credits, '0', 2) !== 1) {
            return null;
        }

        $tenantId = (string) $delegation->tenant_id;
        $creditAccount = $this->accounts->configured($tenantId, 'f24_tax_credit_account_code', 'lines');
        $description = __('treasury_flows.f24.posting.compensation', ['date' => $paymentDate, 'protocol' => (string) $delegation->quietanza_protocol]);
        $journal = [
            ['account' => $bank, 'debit' => $credits, 'credit' => '0.00', 'description' => $description],
            ['account' => $creditAccount, 'debit' => '0.00', 'credit' => $credits, 'description' => $description],
        ];

        return (string) $this->poster->post($tenantId, self::SOURCE_COMPENSATION, (string) $delegation->id, $paymentDate, 'F24 '.$delegation->quietanza_protocol, $description, $journal, false, $userId)->id;
    }

    /**
     * The ledger account family of a line: where its debit is booked.
     */
    public function family(F24DelegationLine $line): string
    {
        if ($line->line_kind === F24DelegationLine::KIND_RAV_INTEREST) {
            return 'interest';
        }

        if ($line->line_kind === F24DelegationLine::KIND_RAV_PENALTY) {
            return 'penalty';
        }

        return match ($line->section) {
            F24DelegationLine::SECTION_INPS, F24DelegationLine::SECTION_INAIL => 'social_security',
            F24DelegationLine::SECTION_IMU => 'local_tax',
            F24DelegationLine::SECTION_REGIONI => 'income_tax',
            default => $this->erarioFamily((string) $line->tax_code),
        };
    }

    private function erarioFamily(string $code): string
    {
        return match (true) {
            preg_match('/^60\d{2}$/', $code) === 1 => 'vat',
            preg_match('/^10\d{2}$/', $code) === 1 => 'withholding',
            default => 'income_tax',
        };
    }

    /**
     * @throws ValidationException when the form has no debit account
     */
    private function bank(F24Delegation $delegation): ChartOfAccount
    {
        $account = $delegation->bank_account_id === null ? null : BankAccount::query()->find($delegation->bank_account_id);

        if ($account === null) {
            throw ValidationException::withMessages(['bank_account_id' => __('treasury_flows.f24.issue.bank_account_required')]);
        }

        return $this->accounts->bank($account, 'bank_account_id');
    }
}
