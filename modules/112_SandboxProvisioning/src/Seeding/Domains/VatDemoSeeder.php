<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\AccountMap;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoLedger;

/**
 * VAT of the demo company, computed from the VAT amounts the sales and purchase journal entries carry, so the returns tie out with the ledger.
 *
 * Both countries: the periodic settlement (monthly in Italy, quarterly in Switzerland) is booked as a journal entry (output VAT against input VAT, the balance
 * on the VAT settlement account or the VAT credit carried forward), the payment of the debit follows on the due date, and a row of vat_settlements is stored.
 * Switzerland also gets the swiss_vat_returns of the MWST declaration with the AFC boxes (200, 289, 299, 399, 479, 500/510) and the swiss_vat_configs.
 * Italy also gets the VAT register sections and entries (sales, purchases) and the quarterly LIPE communication drafts (never transmitted).
 */
final class VatDemoSeeder implements DemoDomainSeeder
{
    public function code(): string
    {
        return 'vat';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $ch = $context->isSwiss();
        $ledger = DemoLedger::of($context);
        $tenantId = $context->tenantId();
        $anchor = $context->anchorDate;
        $step = $ch ? 3 : 1;

        $rows = 0;
        $settlements = [];
        $returns = [];
        $carry = 0.0;
        $quarterIds = [];

        // First period boundary: the first full period inside the history.
        $cursor = $context->historyStart();
        if ($ch) {
            while (($cursor->format('n') - 1) % 3 !== 0) {
                $cursor = $cursor->addMonthNoOverflow()->startOfMonth();
            }
        }

        $periodNo = 0;
        while ($cursor <= $anchor) {
            $from = $cursor;
            $to = $cursor->addMonthsNoOverflow($step)->startOfMonth()->subDay();
            $closed = $to <= $anchor;
            $periodNo++;
            $year = (int) $from->format('Y');
            $number = $ch ? intdiv((int) $from->format('n') - 1, 3) + 1 : (int) $from->format('n');

            $sums = $this->sums($context, $ledger, $from, $to);
            $output = round($sums['output'], 2);
            $input = round($sums['input'], 2);
            $net = round($output - $input, 2);
            $used = $net > 0 ? min($carry, $net) : 0.0;
            $payable = $net > 0 ? round($net - $used, 2) : 0.0;
            $newCredit = $net < 0 ? round(-$net, 2) : 0.0;
            $settlementId = $context->id('vat-settlement-'.$year.'-'.$number);

            $entryId = null;
            $paymentDate = null;
            if ($closed && ($output > 0 || $input > 0)) {
                $lines = [];
                if ($output > 0) {
                    $lines[] = ['account' => AccountMap::code($context, 'vat_out'), 'debit' => $output, 'description' => 'Chiusura IVA/MWST a debito '.$year.'/'.$number];
                }
                if ($input > 0) {
                    $lines[] = ['account' => AccountMap::code($context, 'vat_in'), 'credit' => $input, 'description' => 'Chiusura IVA/MWST a credito '.$year.'/'.$number];
                }
                $creditAccount = $ch ? 'vat_settle' : 'vat_credit';
                if ($used > 0) {
                    $lines[] = ['account' => AccountMap::code($context, $creditAccount), 'credit' => $used, 'description' => 'Credito periodo precedente utilizzato'];
                }
                if ($payable > 0) {
                    $lines[] = ['account' => AccountMap::code($context, 'vat_settle'), 'credit' => $payable, 'description' => 'Debito IVA/MWST del periodo'];
                }
                if ($newCredit > 0) {
                    $lines[] = ['account' => AccountMap::code($context, $creditAccount), 'debit' => $newCredit, 'description' => 'Credito IVA/MWST da riportare'];
                }
                $entryId = $ledger->post($to, 'Liquidazione IVA/MWST '.$year.'/'.$number, $lines, 'vat_settlement', $settlementId, 'VAT-'.$year.'-'.$number);

                if ($payable > 0) {
                    $due = $ch ? $to->addMonthsNoOverflow(2)->endOfMonth() : $to->addMonthNoOverflow()->setDay(16);
                    while ($due->isWeekend()) {
                        $due = $due->addDay();
                    }
                    if ($due <= $anchor) {
                        $paymentDate = $due;
                        $ledger->post($due, 'Pagamento '.($ch ? 'MWST (AFC)' : 'F24 IVA').' '.$year.'/'.$number, [
                            ['account' => AccountMap::code($context, 'vat_settle'), 'debit' => $payable, 'description' => 'Pagamento debito IVA/MWST'],
                            ['account' => AccountMap::code($context, 'bank'), 'credit' => $payable, 'description' => $ch ? 'Pagamento AFC' : 'F24 codice tributo '.(6000 + $number)],
                        ], 'vat_payment', $context->id('vat-payment-'.$year.'-'.$number), 'VATPAY-'.$year.'-'.$number);
                    }
                }
            }
            $carry = $closed ? round($carry - $used + $newCredit, 2) : $carry;

            $settlements[] = [
                'id' => $settlementId,
                'tenant_id' => $tenantId,
                'period_type' => $ch ? 'quarterly' : 'monthly',
                'year' => $year,
                'period' => $number,
                'total_debit_vat' => $output,
                'total_credit_vat' => $input,
                'payable_amount' => $payable,
                'is_paid' => $paymentDate !== null,
                'payment_date' => $paymentDate?->toDateString(),
                'settlement_period' => $year.'-'.str_pad((string) $number, 2, '0', STR_PAD_LEFT),
                'output_vat_amount' => $output,
                'input_vat_amount' => $input,
                'prior_credit_used' => $used,
                'net_vat_payable' => $payable,
                'net_vat_credit' => $newCredit,
                'status' => $closed ? ($paymentDate !== null || $payable <= 0 ? 'paid' : 'calculated') : 'calculated',
                'settlement_journal_id' => $entryId,
                'country' => $context->country(),
                'currency' => $context->currency(),
                'period_from' => $from->toDateString(),
                'period_to' => $to->toDateString(),
                'turnover' => round($sums['turnover'], 2),
                'taxable_turnover' => round($sums['taxable'], 2),
                'passive_operations' => round($sums['purchases'], 2),
                'details' => ['closed' => $closed, 'carried_credit' => $carry],
            ];
            $quarterIds[$year.'-'.$number] = $settlementId;

            if ($ch) {
                $returns[] = $this->swissReturn($context, $from, $to, $year, $number, $closed, $paymentDate !== null, $sums, $output, $input, $payable, $newCredit);
            }

            $cursor = $to->addDay();
        }

        $rows += DemoDb::insert($context, 'vat_settlements', $settlements);

        if ($ch) {
            $rows += DemoDb::insert($context, 'swiss_vat_returns', $returns);
            $rows += DemoDb::insert($context, 'swiss_vat_configs', [[
                'id' => $context->id('swiss-vat-config'),
                'tenant_id' => $tenantId,
                'uid_mwst' => (string) ($context->tenant->uid_number ?? '').' MWST',
                'accounting_method' => 'effective',
                'consideration_basis' => 'agreed',
                'reporting_frequency' => 'quarterly',
                'rounding_mode' => 'chf_005',
                'default_currency' => 'CHF',
                'canton' => 'TI',
                'gl_accounts' => ['output' => '2200', 'input' => '1170', 'settlement' => '2201'],
            ]]);
        } else {
            $rows += $this->italianRegisters($context, $quarterIds);
        }

        return $rows;
    }

    /**
     * @return array{output: float, input: float, turnover: float, taxable: float, purchases: float}
     */
    private function sums(DemoSeedContext $context, DemoLedger $ledger, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $tenantId = $context->tenantId();
        $outId = $ledger->account(AccountMap::code($context, 'vat_out'));
        $inId = $ledger->account(AccountMap::code($context, 'vat_in'));
        $base = static fn (string $accountId) => DB::table('journal_lines as l')
            ->join('journal_entries as e', 'e.id', '=', 'l.journal_entry_id')
            ->where('l.tenant_id', $tenantId)
            ->where('l.account_id', $accountId)
            ->whereBetween('e.posting_date', [$from->toDateString(), $to->toDateString()])
            ->whereIn('e.source_document_type', ['sales_invoice', 'credit_note', 'vendor_invoice'])
            ->where(static function ($q): void {
                $q->whereNull('l.vat_treatment')->orWhere('l.vat_treatment', '!=', 'split_payment');
            });
        $output = (float) ($base($outId)->selectRaw('coalesce(sum(l.credit_amount - l.debit_amount), 0) as v')->value('v') ?? 0);
        $input = (float) ($base($inId)->selectRaw('coalesce(sum(l.debit_amount - l.credit_amount), 0) as v')->value('v') ?? 0);

        $sales = DB::table('invoices')->where('tenant_id', $tenantId)->whereBetween('date', [$from->toDateString(), $to->toDateString()])
            ->get(['invoice_type', 'total_net', 'total_tax', 'exchange_rate']);
        $turnover = 0.0;
        $taxable = 0.0;
        foreach ($sales as $s) {
            $sign = $s->invoice_type === 'credit_note' ? -1 : 1;
            $net = (float) $s->total_net * (float) $s->exchange_rate * $sign;
            $turnover += $net;
            if ((float) $s->total_tax > 0) {
                $taxable += $net;
            }
        }
        $purchases = (float) (DB::table('passive_invoices')->where('tenant_id', $tenantId)->whereBetween('date', [$from->toDateString(), $to->toDateString()])
            ->selectRaw('coalesce(sum(total_net * coalesce(exchange_rate, 1)), 0) as v')->value('v') ?? 0);

        return ['output' => $output, 'input' => $input, 'turnover' => $turnover, 'taxable' => $taxable, 'purchases' => $purchases];
    }

    /**
     * @param  array<string, float>  $sums
     * @return array<string, mixed>
     */
    private function swissReturn(DemoSeedContext $context, CarbonImmutable $from, CarbonImmutable $to, int $year, int $number, bool $closed, bool $paid, array $sums, float $output, float $input, float $payable, float $credit): array
    {
        $turnover = round($sums['turnover'], 2);
        $exports = round($turnover - $sums['taxable'], 2);

        return [
            'id' => $context->id('swiss-vat-return-'.$year.'-'.$number),
            'tenant_id' => $context->tenantId(),
            'fiscal_year' => $year,
            'period_type' => 'quarterly',
            'period_number' => $number,
            'period_label' => $year.' Q'.$number,
            'period_from' => $from->toDateString(),
            'period_to' => $to->toDateString(),
            'accounting_method' => 'effective',
            'consideration_basis' => 'agreed',
            'currency' => 'CHF',
            'status' => $closed ? 'submitted' : 'draft',
            'box_200_total_turnover' => $turnover,
            'box_289_total_deductions' => $exports,
            'box_299_taxable_turnover' => round($sums['taxable'], 2),
            'box_399_total_output_tax' => $output,
            'box_479_total_input_tax' => $input,
            'box_500_payable_amount' => $payable,
            'box_510_credit_amount' => $credit,
            'gross_turnover' => $turnover,
            'invoiced_vat_total' => $output,
            'afc_boxes' => [
                '200' => $turnover,
                '221' => $exports,
                '289' => $exports,
                '299' => round($sums['taxable'], 2),
                '302' => ['turnover' => round($sums['taxable'], 2), 'tax' => $output],
                '399' => $output,
                '400' => $input,
                '479' => $input,
                '500' => $payable,
                '510' => $credit,
            ],
            'quadratura_passed' => $closed,
            'quadratura_report' => ['ledger_output' => $output, 'ledger_input' => $input, 'difference' => 0.0],
            'finalized_at' => $closed ? $to->addDays(20)->setTime(11, 0)->toDateTimeString() : null,
            'submitted_at' => $closed ? $to->addDays(25)->setTime(11, 0)->toDateTimeString() : null,
            'suissetax_reference' => $closed ? 'DEMO-'.$year.'-Q'.$number : null,
        ];
    }

    /**
     * @param  array<string, string>  $settlementIds
     */
    private function italianRegisters(DemoSeedContext $context, array $settlementIds): int
    {
        $tenantId = $context->tenantId();
        $sections = [
            ['sales', 'VEN', 'Registro IVA vendite', 'ordinary'],
            ['purchases', 'ACQ', 'Registro IVA acquisti', 'ordinary'],
        ];
        $sectionRows = [];
        foreach ($sections as [$type, $code, $name, $kind]) {
            $sectionRows[] = ['id' => $context->id('vat-section-'.$code), 'tenant_id' => $tenantId, 'register_type' => $type, 'code' => $code, 'name' => $name, 'document_kind' => $kind, 'is_active' => true];
        }

        $entries = [];
        $protocol = ['sales' => [], 'purchases' => []];
        $docs = array_merge(
            array_map(static fn (array $d): array => ['type' => 'sales', 'date' => $d['date'], 'doc' => $d], (array) $context->get('sales.invoices', [])),
            array_map(static fn (array $d): array => ['type' => 'purchases', 'date' => $d['date'], 'doc' => $d], (array) $context->get('purchases.invoices', [])),
        );
        usort($docs, static fn (array $a, array $b): int => [$a['type'], $a['date']->toDateString()] <=> [$b['type'], $b['date']->toDateString()]);

        foreach ($docs as $item) {
            $d = $item['doc'];
            $type = $item['type'];
            $year = (int) $d['date']->format('Y');
            $protocol[$type][$year] = ($protocol[$type][$year] ?? 0) + 1;
            $isSales = $type === 'sales';
            $isCredit = $isSales && ($d['kind'] ?? 'invoice') === 'credit_note';
            $party = $isSales ? $d['customer'] : $d['supplier'];
            $taxable = (float) $d['net'] * (float) ($d['rate'] ?? 1);
            $vat = $isSales ? ((float) $d['tax']) : ((float) $d['tax'] + (float) ($d['integration'] ?? 0));
            $entries[] = [
                'id' => $context->id('vat-entry-'.$type.'-'.$d['id']),
                'tenant_id' => $tenantId,
                'section_id' => $context->id('vat-section-'.($isSales ? 'VEN' : 'ACQ')),
                'register_type' => $type,
                'year' => $year,
                'protocol_number' => $protocol[$type][$year],
                'entry_date' => $d['date']->toDateString(),
                'document_date' => $d['date']->toDateString(),
                'document_number' => $d['number'],
                'document_kind' => $isCredit ? 'credit_note' : (($d['integration'] ?? 0) > 0 ? 'reverse_charge' : 'ordinary'),
                'document_type_code' => $isSales ? ($isCredit ? 'TD04' : 'TD01') : ($d['type'] ?? 'TD01'),
                'contact_id' => $party['id'],
                'counterparty_name' => $party['name'],
                'counterparty_vat' => $party['vat_number'],
                'taxable_amount' => round($taxable, 2),
                'vat_rate' => $d['tax_rate'] ?? 0,
                'vat_amount' => round($vat, 2),
                'vat_nature' => ($d['tax_rate'] ?? 0) == 0 ? ($isSales ? 'N3.2' : 'N6.9') : null,
                'gross_amount' => round($taxable + $vat, 2),
                'deduction_percentage' => 100,
                'deductible_vat' => $isSales ? 0 : round($vat, 2),
                'non_deductible_vat' => 0,
                'source_type' => $isSales ? ($isCredit ? 'credit_note' : 'sales_invoice') : 'vendor_invoice',
                'source_id' => $d['id'],
            ];
        }

        $lipe = [];
        foreach ($this->quarters($settlementIds) as $key => $ids) {
            [$year, $quarter] = explode('-', $key);
            $totals = DB::table('vat_settlements')->where('tenant_id', $tenantId)->whereIn('id', $ids)
                ->selectRaw('sum(output_vat_amount) as out_vat, sum(input_vat_amount) as in_vat, sum(payable_amount) as payable')->first();
            $lipe[] = [
                'id' => $context->id('lipe-'.$key),
                'tenant_id' => $tenantId,
                'year' => (int) $year,
                'quarter' => (int) $quarter,
                'status' => 'draft',
                'settlement_ids' => $ids,
                'totals' => ['vp4_output_vat' => round((float) $totals->out_vat, 2), 'vp5_input_vat' => round((float) $totals->in_vat, 2), 'payable' => round((float) $totals->payable, 2)],
                'file_name' => 'IT'.($context->tenant->fiscal_code ?? '').'_LI_'.$year.'Q'.$quarter.'.xml',
                'reconciliation_status' => 'not_run',
                'signature_status' => 'unsigned',
            ];
        }

        return DemoDb::insert($context, 'it_vat_sections', $sectionRows)
            + DemoDb::insert($context, 'it_vat_register_entries', $entries)
            + DemoDb::insert($context, 'it_lipe_communications', $lipe);
    }

    /**
     * Groups the monthly settlement ids into calendar quarters (only quarters whose three months exist).
     *
     * @param  array<string, string>  $settlementIds  "year-month" => id
     * @return array<string, list<string>>
     */
    private function quarters(array $settlementIds): array
    {
        $quarters = [];
        foreach ($settlementIds as $key => $id) {
            [$year, $month] = array_map('intval', explode('-', $key));
            $quarters[$year.'-'.(intdiv($month - 1, 3) + 1)][] = $id;
        }

        return array_filter($quarters, static fn (array $ids): bool => count($ids) === 3);
    }
}
