<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Carbon\CarbonImmutable;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\AccountMap;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoLedger;

/**
 * Twelve months of purchases: supplier invoices (passive_invoices with lines), the accounts payable open items, supplier payments and their journal entries.
 *
 * Recurring invoices (rent, energy, IT services, insurance every quarter, professional fees) and variable ones (steel and tools, consumables, transport).
 * Swiss company: MWST 8.1 % input tax, a EUR supplier invoiced in EUR (exchange difference at payment). Italian company: IVA 22 %, an intra-EU purchase from
 * Germany with reverse charge integration (TD18), and the invoices of the professional with 20 % ritenuta d'acconto, withheld at payment and paid with the
 * F24 on the 16th of the following month. The bag receives "purchases.invoices" and "purchases.payments".
 */
final class PurchasingDemoSeeder implements DemoDomainSeeder
{
    public function code(): string
    {
        return 'purchasing';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $ledger = DemoLedger::of($context);
        $random = $context->random();
        $ch = $context->isSwiss();
        $tenantId = $context->tenantId();
        $start = $context->historyStart();
        $anchor = $context->anchorDate;

        /** @var list<array<string, mixed>> $suppliers */
        $suppliers = (array) $context->get('suppliers', []);
        $byTag = [];
        foreach ($suppliers as $s) {
            $byTag[$s['tag']][] = $s;
        }
        $vatCodes = (array) $context->get('vat_codes', []);
        $stdRate = $ch ? 8.1 : 22.0;
        $stdVat = $vatCodes[$ch ? 'CH_MWST_81' : 'IVA22']['id'] ?? null;

        $invoiceRows = [];
        $lineRows = [];
        $openRows = [];
        $paymentRows = [];
        $withholdingByMonth = [];
        $docs = [];
        $paymentsLog = [];
        $seq = 0;

        $month = $start;
        $monthIndex = 0;
        while ($month <= $anchor) {
            $monthEnd = $month->endOfMonth() < $anchor ? $month->endOfMonth() : $anchor;
            $plan = [];
            $plan[] = ['rent', 1, $ch ? 6200.0 : 4800.0, $ch ? 0.0 : 22.0, 'rent', 'Canone di locazione'];
            $plan[] = ['energy', 1, $random->money(900, 2400), $stdRate, 'energy', 'Fornitura energia elettrica'];
            $plan[] = ['services', 1, 1250.0, $stdRate, 'admin', 'Assistenza informatica e licenze'];
            for ($i = 0, $n = $random->int(2, 3); $i < $n; $i++) {
                $plan[] = ['steel', 1, $random->money(3000, 14000), $stdRate, 'purchases_materials', 'Fornitura materiale di lavorazione'];
            }
            if ($monthIndex % 2 === 0) {
                $plan[] = ['tools', 1, $random->money(400, 2500), $stdRate, 'purchases_materials', 'Utensili e attrezzature di consumo'];
            }
            $plan[] = ['consumables', 1, $random->money(300, 1500), $stdRate, 'purchases_materials', 'Materiali di consumo e lubrificanti'];
            for ($i = 0, $n = $random->int(1, 2); $i < $n; $i++) {
                $plan[] = ['transport', 1, $random->money(150, 800), $stdRate, 'transport', 'Trasporti e spedizioni'];
            }
            if ((int) $month->format('n') % 3 === 1) {
                $plan[] = ['insurance', 1, $ch ? 4200.0 : 3400.0, 0.0, 'insurance', 'Premio assicurativo trimestrale'];
            }
            $plan[] = ['professional', 1, $ch ? $random->money(1500, 3000) : $random->money(1200, 2800), $stdRate, 'consulting', $ch ? 'Consulenza fiduciaria e contabile' : 'Consulenza professionale e contabile'];

            foreach ($plan as [$tag, $unused, $netBase, $taxRate, $role, $description]) {
                $supplier = $byTag[$tag][$random->int(0, count($byTag[$tag]) - 1)] ?? null;
                if ($supplier === null) {
                    continue;
                }
                $day = in_array($tag, ['rent'], true) ? 1 : $random->int(1, max(1, (int) $monthEnd->format('j')));
                $date = $month->setDay(min($day, (int) $monthEnd->format('j')));
                while ($date->isWeekend()) {
                    $date = $date->subDay();
                }
                if ($date < $start) {
                    $date = $start->addWeekdays(0);
                }
                $seq++;
                $year = (int) $date->format('Y');
                $id = $context->id('passive-invoice-'.$seq);
                $currency = $supplier['currency'];
                $dayIndex = (int) $start->diffInDays($date);
                $rate = $ch && $currency === 'EUR' ? FoundationDemoSeeder::eurChf($dayIndex) : 1.0;

                $intraEu = ! $ch && $supplier['country'] === 'DE';
                $foreignGoods = $ch && $currency === 'EUR';
                $net = $foreignGoods ? round($netBase / 0.94, 2) : $netBase;
                $taxRateApplied = ($intraEu || $foreignGoods) ? 0.0 : $taxRate;
                $tax = round($net * $taxRateApplied / 100, 2);
                $gross = round($net + $tax, 2);
                $withholding = (! $ch && $tag === 'professional') ? round($net * 0.20, 2) : 0.0;
                $integration = $intraEu ? round($net * 0.22, 2) : 0.0;

                $due = $date->addDays((int) $supplier['terms_days']);
                $number = strtoupper(substr(preg_replace('/[^A-Za-z]/', '', $supplier['name']), 0, 3)).'-'.$year.'/'.str_pad((string) (100 + $seq), 4, '0', STR_PAD_LEFT);

                // Payment
                $payDate = $date->addDays((int) $supplier['terms_days'] + $random->int(-5, 10));
                while ($payDate->isWeekend()) {
                    $payDate = $payDate->addDay();
                }
                $isPaid = $payDate <= $anchor;
                $payable = round($gross - $withholding, 2);

                // Journal entry of the invoice
                $costAccount = AccountMap::code($context, $role);
                $costBase = round($net * $rate, 2);
                $taxBase = round($tax * $rate, 2);
                $grossBase = round($gross * $rate, 2);
                $lines = [['account' => $costAccount, 'debit' => $costBase, 'description' => $description.' '.$number]];
                if ($taxBase > 0) {
                    $lines[] = ['account' => AccountMap::code($context, 'vat_in'), 'debit' => $taxBase, 'description' => 'IVA/MWST '.$number, 'vat_code_id' => $stdVat, 'vat_base' => $costBase, 'vat_tax' => $taxBase, 'vat_rate' => $taxRateApplied, 'vat_treatment' => 'standard'];
                }
                if ($integration > 0) {
                    $lines[] = ['account' => AccountMap::code($context, 'vat_in'), 'debit' => $integration, 'description' => 'IVA acquisto intra-UE (integrazione) '.$number, 'vat_code_id' => $vatCodes['REVERSE_CHARGE']['id'] ?? null, 'vat_base' => $costBase, 'vat_tax' => $integration, 'vat_rate' => 22.0, 'vat_treatment' => 'reverse_charge'];
                    $lines[] = ['account' => AccountMap::code($context, 'vat_out'), 'credit' => $integration, 'description' => 'IVA acquisto intra-UE (integrazione) '.$number, 'vat_code_id' => $vatCodes['REVERSE_CHARGE']['id'] ?? null, 'vat_base' => $costBase, 'vat_tax' => $integration, 'vat_rate' => 22.0, 'vat_treatment' => 'reverse_charge'];
                }
                $lines[] = ['account' => AccountMap::code($context, 'ap'), 'credit' => $grossBase, 'description' => $number.' '.$supplier['name'], 'partner_type' => 'supplier', 'partner_id' => $supplier['id']];
                $entryId = $ledger->post($date, 'Fattura fornitore '.$number.' - '.$supplier['name'], $lines, 'vendor_invoice', $id, $number);

                $paid = 0.0;
                $payment = null;
                if ($isPaid) {
                    $paid = $gross;
                    $paymentId = $context->id('supplier-payment-'.$seq);
                    $payRate = $ch && $currency === 'EUR' ? FoundationDemoSeeder::eurChf((int) $start->diffInDays($payDate)) : 1.0;
                    $bankRole = $ch && $currency === 'EUR' ? 'bank_fx' : 'bank';
                    $bankBase = round($payable * $payRate, 2);
                    $payLines = [['account' => AccountMap::code($context, 'ap'), 'debit' => $grossBase, 'description' => 'Pagamento '.$number, 'partner_type' => 'supplier', 'partner_id' => $supplier['id']]];
                    $payLines[] = ['account' => AccountMap::code($context, $bankRole), 'credit' => $bankBase, 'description' => 'Bonifico '.$number.' '.$supplier['name']];
                    $whBase = round($withholding * $payRate, 2);
                    if ($whBase > 0) {
                        $payLines[] = ['account' => AccountMap::code($context, 'withholding_payable'), 'credit' => $whBase, 'description' => 'Ritenuta d\'acconto 20% '.$number];
                    }
                    $fx = round($grossBase - $bankBase - $whBase, 2);
                    if (abs($fx) > 0.001) {
                        $payLines[] = $fx > 0
                            ? ['account' => AccountMap::code($context, 'fx_gain'), 'credit' => $fx, 'description' => 'Differenza cambio '.$number]
                            : ['account' => AccountMap::code($context, 'fx_loss'), 'debit' => -$fx, 'description' => 'Differenza cambio '.$number];
                    }
                    $payEntry = $ledger->post($payDate, 'Pagamento fornitore '.$number, $payLines, 'supplier_payment', $paymentId, $number);
                    $payment = ['id' => $paymentId, 'date' => $payDate, 'amount' => $payable, 'amount_base' => $bankBase, 'entry_id' => $payEntry, 'bank_role' => $bankRole, 'reference' => 'Bonifico '.$number, 'supplier' => $supplier['name'], 'iban' => $supplier['iban']];
                    $paymentRows[] = [
                        'id' => $paymentId,
                        'tenant_id' => $tenantId,
                        'passive_invoice_id' => $id,
                        'amount' => $payable,
                        'paid_at' => $payDate->toDateString(),
                        'type' => 'payment',
                        'reference' => 'Bonifico '.$number,
                        'currency' => $currency,
                    ];
                    $paymentsLog[] = $payment + ['invoice_number' => $number, 'currency' => $currency];
                    if ($withholding > 0) {
                        $key = $payDate->addMonthNoOverflow()->format('Y-m');
                        $withholdingByMonth[$key] = ($withholdingByMonth[$key] ?? 0.0) + $withholding;
                    }
                }

                $invoiceRows[] = [
                    'id' => $id,
                    'tenant_id' => $tenantId,
                    'supplier_id' => $supplier['id'],
                    'invoice_number' => $number,
                    'date' => $date->toDateString(),
                    'due_date' => $due->toDateString(),
                    'total_amount' => $gross,
                    'currency' => $currency,
                    'is_reconciled' => $isPaid,
                    'document_type' => $intraEu ? 'TD18' : 'TD01',
                    'total_net' => $net,
                    'total_tax' => $tax,
                    'payment_status' => $isPaid ? 'paid' : ($due < $anchor ? 'overdue' : 'unpaid'),
                    'document_hash' => hash('sha256', $tenantId.$number),
                    'sdi_file_name' => $ch ? null : 'IT'.substr($supplier['vat_number'] ?? '00000000000', -11).'_'.str_pad((string) $seq, 5, '0', STR_PAD_LEFT).'.xml',
                    'total_paid' => $paid,
                    'gl_journal_entry_id' => $entryId,
                    'exchange_rate' => $rate,
                    'withholding_tax_amount' => $withholding,
                    'withholdings' => $withholding > 0 ? [['type' => 'RT01', 'rate' => 20.0, 'amount' => $withholding, 'reason' => 'A']] : null,
                    'cost_account_id' => $ledger->account($costAccount),
                    'approval_status' => 'not_required',
                    'cost_center_id' => $context->get('cost_center.ADM'),
                ];
                $lineRows[] = [
                    'id' => $context->id('passive-invoice-line-'.$seq),
                    'tenant_id' => $tenantId,
                    'passive_invoice_id' => $id,
                    'line_number' => 1,
                    'description' => $description,
                    'quantity' => 1,
                    'unit_of_measure' => 'PZ',
                    'unit_price' => $net,
                    'line_total' => $net,
                    'tax_rate' => $taxRateApplied,
                    'vat_nature' => $taxRateApplied == 0.0 ? ($intraEu ? 'N6.9' : ($ch ? null : 'N4')) : null,
                    'cost_account_id' => $ledger->account($costAccount),
                ];
                $openRows[] = [
                    'id' => $context->id('ap-open-item-'.$seq),
                    'tenant_id' => $tenantId,
                    'supplier_id' => $supplier['id'],
                    'passive_invoice_id' => $id,
                    'source' => $ch ? 'swiss_qr' : 'electronic_xml',
                    'kind' => 'invoice',
                    'document_number' => $number,
                    'document_date' => $date->toDateString(),
                    'due_date' => $due->toDateString(),
                    'currency' => $currency,
                    'original_amount' => $gross,
                    'paid_amount' => $paid,
                    'open_amount' => round($gross - $paid, 2),
                    'creditor_iban' => $supplier['iban'],
                    'status' => $isPaid ? 'paid' : 'open',
                ];
                $docs[] = ['id' => $id, 'number' => $number, 'date' => $date, 'net' => $net, 'tax' => $tax, 'gross' => $gross, 'supplier' => $supplier, 'currency' => $currency, 'rate' => $rate, 'tax_rate' => $taxRateApplied, 'integration' => $integration, 'withholding' => $withholding, 'type' => $intraEu ? 'TD18' : 'TD01', 'payment' => $payment, 'cost_account' => $costAccount];
            }

            $monthIndex++;
            $month = $month->addMonthNoOverflow()->startOfMonth();
        }

        // F24 payment of the withheld ritenute on the 16th of the month after the payment.
        $f24Rows = 0;
        ksort($withholdingByMonth);
        foreach ($withholdingByMonth as $key => $amount) {
            $date = CarbonImmutable::parse($key.'-16');
            while ($date->isWeekend()) {
                $date = $date->addDay();
            }
            if ($date > $anchor) {
                continue;
            }
            $ledger->post($date, 'Versamento F24 ritenute (codice tributo 1040) '.$key, [
                ['account' => AccountMap::code($context, 'withholding_payable'), 'debit' => round($amount, 2), 'description' => 'Ritenute d\'acconto professionisti'],
                ['account' => AccountMap::code($context, 'bank'), 'credit' => round($amount, 2), 'description' => 'F24 ritenute 1040'],
            ], 'withholding_f24', $context->id('f24-'.$key), 'F24-'.$key);
            $f24Rows++;
        }

        $context->put('purchases.invoices', $docs);
        $context->put('purchases.payments', $paymentsLog);

        return DemoDb::insert($context, 'passive_invoices', $invoiceRows)
            + DemoDb::insert($context, 'passive_invoice_lines', $lineRows)
            + DemoDb::insert($context, 'ap_open_items', $openRows)
            + DemoDb::insert($context, 'supplier_payments', $paymentRows)
            + $f24Rows;
    }
}
