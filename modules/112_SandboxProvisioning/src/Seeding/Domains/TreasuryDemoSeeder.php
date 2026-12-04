<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\AccountMap;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoLedger;

/**
 * The recurring month-end treasury and closing entries of the demo company: depreciation of the fixed assets, bank loan interest and account fees, a
 * quarterly repayment of the loan and, for the Swiss company, the conversion of the EUR collected on the EUR account into CHF (with the exchange
 * difference between the carrying value and the rate of the day). Everything is posted on the last working day of the month.
 */
final class TreasuryDemoSeeder implements DemoDomainSeeder
{
    private const float EUR_KEEP = 20_000.0;

    public function code(): string
    {
        return 'treasury';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $ledger = DemoLedger::of($context);
        $ch = $context->isSwiss();
        $bank = AccountMap::code($context, 'bank');
        $rows = 0;

        $eurEvents = $ch ? $this->eurEvents($context) : [];
        $eurRunning = 33_500.0;
        $eurIndex = 0;
        $start = $context->historyStart();
        $month = $start;
        $monthNo = 0;

        while ($month <= $context->anchorDate) {
            $monthNo++;
            $date = $month->endOfMonth();
            while ($date->isWeekend()) {
                $date = $date->subDay();
            }
            if ($date > $context->anchorDate) {
                break;
            }

            // EUR balance up to the date (EUR units), then conversion of the surplus.
            while ($eurIndex < count($eurEvents) && $eurEvents[$eurIndex]['date'] <= $date) {
                $eurRunning += $eurEvents[$eurIndex]['amount'];
                $eurIndex++;
            }
            if ($ch && $eurRunning > self::EUR_KEEP + 5_000) {
                $convert = round($eurRunning - self::EUR_KEEP, 2);
                $rate = FoundationDemoSeeder::eurChf((int) $start->diffInDays($date));
                $carryingTotal = $this->balance($context, $ledger, AccountMap::code($context, 'bank_fx'), $date);
                $carrying = round($carryingTotal * $convert / $eurRunning, 2);
                $chf = round($convert * $rate, 2);
                $lines = [
                    ['account' => $bank, 'debit' => $chf, 'description' => 'Cambio EUR/CHF '.$date->format('Y-m')],
                    ['account' => AccountMap::code($context, 'bank_fx'), 'credit' => $carrying, 'description' => 'Cambio EUR/CHF '.$date->format('Y-m')],
                ];
                $diff = round($chf - $carrying, 2);
                if (abs($diff) > 0.001) {
                    $lines[] = $diff > 0
                        ? ['account' => AccountMap::code($context, 'fx_gain'), 'credit' => $diff, 'description' => 'Utile su cambi']
                        : ['account' => AccountMap::code($context, 'fx_loss'), 'debit' => -$diff, 'description' => 'Perdita su cambi'];
                }
                $ledger->post($date, 'Conversione EUR in CHF '.$date->format('Y-m'), $lines, 'fx_conversion', $context->id('fx-conversion-'.$date->format('Y-m')), 'FX-'.$date->format('Ym'));
                $eurRunning = self::EUR_KEEP;
                $rows += 1 + count($lines);
            }

            // Depreciation, interest, bank fees.
            $depreciation = $ch ? 4_650.0 : 3_480.0;
            $interest = round(($ch ? 300_000 : 250_000) * 0.035 / 12, 2);
            $fees = $ch ? 38.5 : 52.0;
            $ledger->post($date, 'Ammortamento mensile immobilizzazioni '.$date->format('Y-m'), [
                ['account' => AccountMap::code($context, 'depreciation'), 'debit' => $depreciation, 'description' => 'Quota ammortamento'],
                ['account' => AccountMap::code($context, 'accum_depreciation'), 'credit' => $depreciation, 'description' => 'Fondo ammortamento'],
            ], 'depreciation', $context->id('depreciation-'.$date->format('Y-m')), 'AMM-'.$date->format('Ym'));
            $ledger->post($date, 'Interessi passivi e spese bancarie '.$date->format('Y-m'), [
                ['account' => AccountMap::code($context, 'interest_expense'), 'debit' => $interest, 'description' => 'Interessi sul finanziamento'],
                ['account' => AccountMap::code($context, 'bank_fees'), 'debit' => $fees, 'description' => 'Spese di tenuta conto'],
                ['account' => $bank, 'credit' => round($interest + $fees, 2), 'description' => 'Addebito banca'],
            ], 'bank_charges', $context->id('bank-charges-'.$date->format('Y-m')), 'BANK-'.$date->format('Ym'));
            $rows += 5;

            if ((int) $date->format('n') % 3 === 0) {
                $repayment = $ch ? 12_500.0 : 10_000.0;
                $ledger->post($date, 'Rimborso trimestrale finanziamento '.$date->format('Y-m'), [
                    ['account' => AccountMap::code($context, 'loan'), 'debit' => $repayment, 'description' => 'Quota capitale'],
                    ['account' => $bank, 'credit' => $repayment, 'description' => 'Rimborso finanziamento'],
                ], 'loan_repayment', $context->id('loan-repayment-'.$date->format('Y-m')), 'LOAN-'.$date->format('Ym'));
                $rows += 3;
            }

            $month = $month->addMonthNoOverflow()->startOfMonth();
        }

        return $rows;
    }

    /**
     * EUR movements on the EUR account in order of date: collections of the export invoices and payments to the EUR supplier.
     *
     * @return list<array{date: CarbonImmutable, amount: float}>
     */
    private function eurEvents(DemoSeedContext $context): array
    {
        $events = [];
        foreach ((array) $context->get('sales.invoices', []) as $doc) {
            foreach ($doc['payments'] as $payment) {
                if (($payment['bank_role'] ?? '') === 'bank_fx') {
                    $events[] = ['date' => $payment['date'], 'amount' => (float) $payment['amount']];
                }
            }
        }
        foreach ((array) $context->get('purchases.payments', []) as $payment) {
            if (($payment['bank_role'] ?? '') === 'bank_fx') {
                $events[] = ['date' => $payment['date'], 'amount' => -(float) $payment['amount']];
            }
        }
        usort($events, static fn (array $a, array $b): int => $a['date'] <=> $b['date']);

        return $events;
    }

    private function balance(DemoSeedContext $context, DemoLedger $ledger, string $code, CarbonImmutable $date): float
    {
        return round((float) DB::table('journal_lines')
            ->where('tenant_id', $context->tenantId())
            ->where('account_id', $ledger->account($code))
            ->where('posting_date', '<=', $date->toDateString())
            ->selectRaw('coalesce(sum(debit_amount - credit_amount), 0) as b')
            ->value('b'), 2);
    }
}
