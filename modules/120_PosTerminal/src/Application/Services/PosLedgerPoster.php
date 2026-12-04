<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Models\PosSession;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;
use Modules\GeneralLedger\Services\LedgerAccountResolver;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\PosTerminal\Domain\Enums\OrderStatus;
use Modules\PosTerminal\Domain\Enums\TenderType;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Models\PosOrder;

/**
 * Prima nota of a closed session (Mod 012): one balanced entry per Z closure.
 *
 * Debits: what each tender collected (cash, card/EFT and TWINT clearing, gift card and loyalty liabilities, customer account). Credits: the sales
 * revenue and the output VAT by VAT rate of the orders paid at the till, the customer receivable settled by the orders that became an invoice
 * (the invoice already booked its own revenue), and the cash rounding. The cash movements of the shift go through a clearing account, and
 * the difference between the counted and the expected cash goes to the cash over/short account (abbuoni e differenze di cassa).
 */
final readonly class PosLedgerPoster
{
    public const string SOURCE = 'pos_session';

    public function __construct(
        private DoubleEntryPostingServiceInterface $posting,
        private FiscalPeriodResolver $periods,
        private LedgerAccountResolver $accounts,
        private PosSessionService $sessions,
    ) {}

    public function post(PosSession $session, string $reportNumber, string $cashDifference, ?string $userId): ?JournalEntry
    {
        $tenantId = (string) $session->tenant_id;
        $existing = JournalEntry::withoutGlobalScopes()->where('tenant_id', $tenantId)->where('source_document_type', self::SOURCE)->where('source_document_id', (string) $session->id)->first();

        if ($existing instanceof JournalEntry) {
            return $existing;
        }

        $currency = TenantAccountingCurrency::of($tenantId);
        $day = ($session->closed_at ?? now())->toDateString();
        $lines = [];
        $debit = function (ChartOfAccount $account, string $amount, string $description) use (&$lines, $currency): void {
            if (PosMoney::isPositive($amount)) {
                $lines[] = ['account_id' => (string) $account->id, 'debit_amount' => $amount, 'credit_amount' => '0', 'currency' => $currency, 'description' => $description];
            }
        };
        $credit = function (ChartOfAccount $account, string $amount, string $description) use (&$lines, $currency): void {
            if (PosMoney::isPositive($amount)) {
                $lines[] = ['account_id' => (string) $account->id, 'debit_amount' => '0', 'credit_amount' => $amount, 'currency' => $currency, 'description' => $description];
            }
        };

        $tenders = [];
        $revenueByRate = [];
        $receivableSettled = '0.00';
        $rounding = '0.00';

        $orders = PosOrder::query()
            ->where('pos_session_id', $session->id)
            ->whereIn('status', [OrderStatus::PAID->value, OrderStatus::INVOICED->value])
            ->with(['lines', 'payments'])
            ->get();

        foreach ($orders as $order) {
            $invoiced = $order->status === OrderStatus::INVOICED;
            $rounding = PosMoney::add($rounding, (string) $order->getRawOriginal('cash_rounding_adjustment'));
            $nonAccount = '0.00';

            foreach ($order->payments as $payment) {
                $amount = (string) $payment->getRawOriginal('amount');

                if ($payment->tender_type === TenderType::CUSTOMER_ACCOUNT && $invoiced) {
                    // The invoice already holds this receivable open.
                    continue;
                }

                $tenders[$payment->tender_type->value] = PosMoney::add($tenders[$payment->tender_type->value] ?? '0.00', $amount);
                $nonAccount = $payment->tender_type === TenderType::CUSTOMER_ACCOUNT ? $nonAccount : PosMoney::add($nonAccount, $amount);
            }

            if ($invoiced) {
                $receivableSettled = PosMoney::add($receivableSettled, PosMoney::sub($nonAccount, (string) $order->getRawOriginal('cash_rounding_adjustment')));

                continue;
            }

            foreach ($order->lines as $line) {
                $rate = PosMoney::norm((string) $line->getRawOriginal('vat_rate'));
                $revenueByRate[$rate]['net'] = PosMoney::add($revenueByRate[$rate]['net'] ?? '0.00', (string) $line->getRawOriginal('net_amount'));
                $revenueByRate[$rate]['vat'] = PosMoney::add($revenueByRate[$rate]['vat'] ?? '0.00', (string) $line->getRawOriginal('vat_amount'));
            }
        }

        $accountOf = [
            TenderType::CASH->value => $this->accounts->cash($tenantId),
            TenderType::CARD_EFT->value => $this->account($tenantId, '1090', 'POS card clearing (Incassi carte POS)', 'asset', 'debit'),
            TenderType::TWINT->value => $this->account($tenantId, '1091', 'TWINT clearing (Incassi TWINT)', 'asset', 'debit'),
            TenderType::GIFT_CARD->value => $this->account($tenantId, '2310', 'Gift cards and vouchers liability (Buoni regalo)', 'liability', 'credit'),
            TenderType::LOYALTY_POINTS->value => $this->account($tenantId, '2320', 'Loyalty points liability (Punti fedeltà)', 'liability', 'credit'),
            TenderType::CUSTOMER_ACCOUNT->value => $this->accounts->receivables($tenantId),
        ];

        foreach ($tenders as $tender => $amount) {
            $debit($accountOf[$tender], $amount, __('pos_terminal.ledger.tender.'.$tender));
        }

        ksort($revenueByRate, SORT_NUMERIC);

        foreach ($revenueByRate as $rate => $parts) {
            $credit($this->accounts->salesRevenue($tenantId), $parts['net'], __('pos_terminal.ledger.revenue', ['rate' => $rate]));
            $credit($this->accounts->outputVat($tenantId), $parts['vat'], __('pos_terminal.ledger.vat', ['rate' => $rate]));
        }

        $credit($this->accounts->receivables($tenantId), $receivableSettled, __('pos_terminal.ledger.invoice_settlement'));

        // Rounding is signed: a positive adjustment is income, a negative one a cost.
        if (PosMoney::isPositive($rounding)) {
            $credit($this->accounts->rounding($tenantId), $rounding, __('pos_terminal.ledger.rounding'));
        } elseif (PosMoney::cmp($rounding, '0.00') < 0) {
            $debit($this->accounts->rounding($tenantId), ltrim($rounding, '-'), __('pos_terminal.ledger.rounding'));
        }

        $this->postMovements($session, $tenantId, $debit, $credit);
        $this->postDifference($tenantId, $cashDifference, $debit, $credit);

        // A session without sales, movements or difference leaves nothing to book.
        if ($lines === []) {
            return null;
        }

        return $this->posting->createAndPost([
            'tenant_id' => $tenantId,
            'company_id' => $tenantId,
            'fiscal_period_id' => $this->periods->forDate($tenantId, $day)->id,
            'entry_number' => 'POS-'.strtoupper(Str::random(8)),
            'source_document_type' => self::SOURCE,
            'source_document_id' => (string) $session->id,
            'document_number' => $reportNumber,
            'posting_date' => $day,
            'document_date' => $day,
            'journal_type' => 'standard',
            'description' => __('pos_terminal.ledger.description', ['number' => $reportNumber]),
            'lines' => $lines,
        ], $userId);
    }

    /**
     * Cash in, cash out and safe drops of the shift against the POS cash clearing account.
     *
     * @param  callable(ChartOfAccount, string, string): void  $debit
     * @param  callable(ChartOfAccount, string, string): void  $credit
     */
    private function postMovements(PosSession $session, string $tenantId, callable $debit, callable $credit): void
    {
        $parts = $this->sessions->cashParts($session);
        $cash = $this->accounts->cash($tenantId);
        $clearing = $this->account($tenantId, '1092', 'POS cash movements clearing (Movimenti di cassa)', 'asset', 'debit');

        $debit($cash, $parts['cash_in'], __('pos_terminal.ledger.cash_in'));
        $credit($clearing, $parts['cash_in'], __('pos_terminal.ledger.cash_in'));
        $debit($clearing, $parts['cash_out'], __('pos_terminal.ledger.cash_out'));
        $credit($cash, $parts['cash_out'], __('pos_terminal.ledger.cash_out'));
        $debit($clearing, $parts['safe_drops'], __('pos_terminal.ledger.safe_drop'));
        $credit($cash, $parts['safe_drops'], __('pos_terminal.ledger.safe_drop'));
    }

    /**
     * @param  callable(ChartOfAccount, string, string): void  $debit
     * @param  callable(ChartOfAccount, string, string): void  $credit
     */
    private function postDifference(string $tenantId, string $difference, callable $debit, callable $credit): void
    {
        if (PosMoney::isZero($difference)) {
            return;
        }

        $cash = $this->accounts->cash($tenantId);
        $overShort = $this->account($tenantId, '6890', 'Cash over/short (Abbuoni e differenze di cassa)', 'expense', 'debit');

        if (PosMoney::cmp($difference, '0.00') < 0) {
            $shortage = ltrim($difference, '-');
            $debit($overShort, $shortage, __('pos_terminal.ledger.cash_short'));
            $credit($cash, $shortage, __('pos_terminal.ledger.cash_short'));

            return;
        }

        $debit($cash, $difference, __('pos_terminal.ledger.cash_over'));
        $credit($overShort, $difference, __('pos_terminal.ledger.cash_over'));
    }

    private function account(string $tenantId, string $code, string $name, string $type, string $normalBalance): ChartOfAccount
    {
        return ChartOfAccount::withoutGlobalScopes()->firstOrCreate(
            ['tenant_id' => $tenantId, 'account_code' => $code],
            [
                'id' => (string) Str::uuid7(),
                'name' => $name,
                'account_class' => $type,
                'account_type' => $type,
                'normal_balance' => $normalBalance,
                'currency' => TenantAccountingCurrency::of($tenantId),
                'is_active' => true,
            ],
        );
    }
}
