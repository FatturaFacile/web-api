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
 * Twelve months of sales: invoices with lines, VAT, receivable items, customer payments, credit notes, and the balanced journal entries of each document.
 *
 * Swiss company: CHF invoices with MWST 8.1 % and the Swiss 5 cent rounding, EUR export invoices at the daily rate (MWST exempt, exchange difference
 * booked at payment). Italian company: IVA 22 %, split payment for the public administration, a non-taxable EU sale, TD01 invoices and TD04 credit notes.
 * Roughly 5 % of the invoices stay overdue, 5 % are partially paid and the most recent ones are still open. The bag receives "sales.invoices" for the
 * country seeders (QR bills, SDI, VAT registers, bank statements).
 */
final class SalesDemoSeeder implements DemoDomainSeeder
{
    public function code(): string
    {
        return 'sales';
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

        /** @var list<array<string, mixed>> $customers */
        $customers = (array) $context->get('customers', []);
        /** @var list<array<string, mixed>> $products */
        $products = (array) $context->get('products', []);
        $finished = array_values(array_filter($products, static fn (array $p): bool => $p['kind'] === 'finished'));
        $services = array_values(array_filter($products, static fn (array $p): bool => $p['kind'] === 'service'));
        $vat = (array) $context->get('vat_codes', []);

        $reps = $this->salesReps($context);
        $rows = DemoDb::insert($context, 'sales_representatives', $reps['rows']);

        $invoiceRows = [];
        $itemRows = [];
        $receivableRows = [];
        $allocationRows = [];
        $paymentRows = [];
        $creditApplications = [];
        $docs = [];

        $sequence = [];
        $start = $context->historyStart();
        $anchor = $context->anchorDate;
        $month = $start;
        $monthIndex = 0;
        $stuckCandidates = [];

        while ($month <= $anchor) {
            $monthEnd = $month->endOfMonth() < $anchor ? $month->endOfMonth() : $anchor;
            $count = $ch ? $random->int(14, 18) : $random->int(12, 15);

            for ($k = 0; $k < $count; $k++) {
                $date = $this->weekday($month->addDays($random->int(0, max(0, (int) $month->diffInDays($monthEnd)))), $monthEnd);
                $customer = $this->pickCustomer($customers, $random->int(0, 1000) / 1000);
                $year = (int) $date->format('Y');
                $sequence[$year] = ($sequence[$year] ?? 0) + 1;
                $seq = $sequence[$year];

                $isExport = $ch ? $customer['currency'] === 'EUR' : $customer['country'] === 'DE';
                $isPa = (bool) $customer['is_pa'];
                $serviceHeavy = $isPa || $random->chance(25);

                // Lines
                $lines = [];
                if (! $serviceHeavy || $random->chance(40)) {
                    $lineCount = $random->int(1, 3);
                    for ($l = 0; $l < $lineCount; $l++) {
                        $product = $finished[$random->int(0, count($finished) - 1)];
                        $targetValue = $ch ? $random->int(3500, 10000) : $random->int(2500, 7500);
                        $quantity = max(2, (int) round($targetValue / max(1.0, (float) $product['price'])));
                        $lines[] = [$product, $quantity, $random->chance(20) ? 5.0 : 0.0];
                    }
                }
                if ($serviceHeavy || $random->chance(20)) {
                    $product = $services[$random->int(0, count($services) - 1)];
                    $lines[] = [$product, $product['unit'] === 'H' ? $random->int(4, 32) : $random->int(1, 3), 0.0];
                }

                $dayIndex = (int) $start->diffInDays($date);
                $rate = $ch && $isExport ? FoundationDemoSeeder::eurChf($dayIndex) : 1.0;
                $currency = $ch && $isExport ? 'EUR' : $context->currency();
                if ($ch) {
                    $vatCode = $isExport ? 'CH_EXEMPT_EXPORT_0' : 'CH_MWST_81';
                } else {
                    $vatCode = $isExport ? 'EXEMPT' : ($isPa ? 'SPLIT_PAYMENT' : 'IVA22');
                }
                $taxRate = $isExport ? 0.0 : (float) ($vat[$vatCode]['rate'] ?? ($ch ? 8.1 : 22.0));

                $invoiceId = $context->id('invoice-'.$year.'-'.$seq);
                $number = $ch ? sprintf('FA-%d-%04d', $year, $seq) : sprintf('FV/%d/%04d', $year, $seq);

                $net = 0.0;
                $firstAccount = null;
                $netByAccount = [];
                $lineRows = [];
                foreach ($lines as $n => [$product, $quantity, $discount]) {
                    $unitPrice = $currency === 'EUR' && $ch ? round((float) $product['price'] / 0.94, 1) : (float) $product['price'];
                    $lineTotal = round($quantity * $unitPrice * (1 - $discount / 100), 2);
                    $net += $lineTotal;
                    $role = $product['kind'] === 'service' ? 'rev_services' : 'rev_production';
                    $account = AccountMap::code($context, $role);
                    $netByAccount[$account] = ($netByAccount[$account] ?? 0.0) + $lineTotal;
                    $firstAccount ??= $account;
                    $lineRows[] = [
                        'id' => $context->id('invoice-item-'.$year.'-'.$seq.'-'.($n + 1)),
                        'invoice_id' => $invoiceId,
                        'tenant_id' => $tenantId,
                        'product_id' => $product['id'],
                        'description' => $product['name'],
                        'quantity' => $quantity,
                        'unit_price' => $unitPrice,
                        'tax_rate' => $taxRate,
                        'discount_percentage' => $discount,
                        'line_total' => $lineTotal,
                        'revenue_account_id' => $ledger->account($account),
                        'tax_code_id' => $vat[$vatCode]['id'] ?? null,
                        'uom' => $product['unit'],
                        'natura' => $isExport && ! $ch ? 'N3.2' : null,
                        'cost_center_id' => $this->costCenter($context, $customer, $product['kind']),
                    ];
                }
                $net = round($net, 2);
                $tax = round($net * $taxRate / 100, 2);
                $gross = round($net + $tax, 2);
                $rounded = $ch && ! $isExport ? round(round($gross * 20) / 20, 2) : $gross;
                $rounding = round($rounded - $gross, 2);

                $due = $this->dueDate($context, $date, $customer);

                // Payment plan
                $roll = $random->int(1, 100);
                $payments = [];
                $payableNow = $isPa && ! $ch ? round($gross - $tax, 2) : $rounded;
                if ($roll <= 2) {
                    $outcome = 'stuck';
                } elseif ($roll <= 6) {
                    $outcome = 'partial';
                } else {
                    $outcome = 'paid';
                }
                $payDate = $this->weekday($due->addDays($random->int(-10, 18)), $due->addDays(40));
                if ($outcome !== 'stuck' && $payDate <= $anchor) {
                    $amount = $outcome === 'partial' ? round($payableNow / 2, 2) : $payableNow;
                    $payments[] = ['date' => $payDate, 'amount' => $amount];
                } else {
                    $outcome = $outcome === 'stuck' ? 'stuck' : 'open';
                }
                $paid = round(array_sum(array_map(static fn (array $p): float => $p['amount'], $payments)), 2);

                $doc = [
                    'id' => $invoiceId,
                    'number' => $number,
                    'year' => $year,
                    'seq' => $seq,
                    'date' => $date,
                    'due' => $due,
                    'customer' => $customer,
                    'currency' => $currency,
                    'rate' => $rate,
                    'net' => $net,
                    'tax' => $tax,
                    'gross' => $gross,
                    'rounded' => $rounded,
                    'rounding' => $rounding,
                    'is_export' => $isExport,
                    'is_pa' => $isPa,
                    'vat_code' => $vatCode,
                    'tax_rate' => $taxRate,
                    'paid' => $paid,
                    'payments' => [],
                    'outcome' => $outcome,
                    'kind' => 'invoice',
                    'first_account' => $firstAccount,
                    'lines' => count($lineRows),
                    'rep' => $reps['ids'][$monthIndex % count($reps['ids'])],
                ];

                // Journal entry of the invoice
                $revenueLines = [];
                $netBase = 0.0;
                $accounts = array_keys($netByAccount);
                foreach ($accounts as $i => $account) {
                    $base = round($netByAccount[$account] * $rate, 2);
                    $netBase += $base;
                    $revenueLines[] = ['account' => $account, 'credit' => $base, 'description' => 'Ricavi '.$number];
                }
                $taxBase = round($tax * $rate, 2);
                $totalBase = round($rounded * $rate, 2);
                $diff = round($totalBase - $netBase - $taxBase, 2);
                $lines = [['account' => AccountMap::code($context, 'ar'), 'debit' => $totalBase, 'description' => 'Fattura '.$number, 'partner_type' => 'customer', 'partner_id' => $customer['id']]];
                $lines = array_merge($lines, $revenueLines);
                if ($taxBase > 0) {
                    $lines[] = [
                        'account' => AccountMap::code($context, 'vat_out'), 'credit' => $taxBase, 'description' => 'IVA/MWST '.$number,
                        'vat_code_id' => $vat[$vatCode]['id'] ?? null, 'vat_base' => round($net * $rate, 2), 'vat_tax' => $taxBase, 'vat_rate' => $taxRate, 'vat_treatment' => $isPa && ! $ch ? 'split_payment' : 'standard',
                    ];
                }
                if (abs($diff) > 0.001) {
                    // Swiss rounding difference (or an FX rounding cent) goes to the revenue deductions / first revenue account.
                    $roundingAccount = $ch ? '3800' : $accounts[0];
                    $lines[] = $diff > 0
                        ? ['account' => $roundingAccount, 'credit' => $diff, 'description' => 'Arrotondamento '.$number]
                        : ['account' => $roundingAccount, 'debit' => -$diff, 'description' => 'Arrotondamento '.$number];
                }
                $entryId = $ledger->post($date, 'Fattura cliente '.$number.' - '.$customer['name'], $lines, 'sales_invoice', $invoiceId, $number);

                $invoiceRows[] = $this->invoiceRow($context, $doc, $entryId, $outcome, $paid);
                foreach ($lineRows as $lr) {
                    $itemRows[] = $lr;
                }

                // Payments
                $cleared = 0.0;
                foreach ($payments as $p => $payment) {
                    $paymentId = $context->id('payment-'.$year.'-'.$seq.'-'.($p + 1));
                    $payRate = $ch && $isExport ? FoundationDemoSeeder::eurChf((int) $start->diffInDays($payment['date'])) : 1.0;
                    $bankRole = $ch && $isExport ? 'bank_fx' : 'bank';
                    $arBase = round($payment['amount'] * $rate, 2);
                    $bankBase = round($payment['amount'] * $payRate, 2);
                    $reference = $ch ? 'Pagamento '.$number : 'Bonifico '.$number.' '.$customer['name'];
                    $payLines = [
                        ['account' => AccountMap::code($context, $bankRole), 'debit' => $bankBase, 'description' => $reference],
                    ];
                    $arCredit = $arBase;
                    if ($isPa && ! $ch) {
                        // Split payment: the public body pays the net amount and settles the VAT with the tax authority.
                        $vatPart = round($tax * $payment['amount'] / max(0.01, $payableNow), 2);
                        $payLines[] = ['account' => AccountMap::code($context, 'vat_out'), 'debit' => $vatPart, 'description' => 'IVA split payment '.$number, 'vat_tax' => $vatPart, 'vat_treatment' => 'split_payment'];
                        $arCredit = round($payment['amount'] + $vatPart, 2);
                    }
                    $cleared += $isPa && ! $ch ? $arCredit : $payment['amount'];
                    $fx = round($arCredit - $bankBase - ($isPa && ! $ch ? $vatPart : 0), 2);
                    if (abs($fx) > 0.001) {
                        $payLines[] = $fx > 0
                            ? ['account' => AccountMap::code($context, 'fx_loss'), 'debit' => $fx, 'description' => 'Differenza cambio '.$number]
                            : ['account' => AccountMap::code($context, 'fx_gain'), 'credit' => -$fx, 'description' => 'Differenza cambio '.$number];
                    }
                    $payLines[] = ['account' => AccountMap::code($context, 'ar'), 'credit' => $arCredit, 'description' => $reference, 'partner_type' => 'customer', 'partner_id' => $customer['id']];
                    $payEntry = $ledger->post($payment['date'], 'Incasso fattura '.$number, $payLines, 'customer_payment', $paymentId, $number);

                    $paymentRows[] = [
                        'id' => $paymentId,
                        'tenant_id' => $tenantId,
                        'invoice_id' => $invoiceId,
                        'amount' => $payment['amount'],
                        'paid_at' => $payment['date']->toDateString(),
                        'payment_method' => $ch ? 'bank_transfer' : 'MP05',
                        'reference' => $reference,
                        'type' => 'payment',
                        'bank_account_id' => $context->get($ch && $isExport ? 'bank.eur' : 'bank.main'),
                    ];
                    $allocationRows[] = [
                        'id' => $context->id('receivable-allocation-'.$paymentId),
                        'tenant_id' => $tenantId,
                        'receivable_item_id' => $context->id('receivable-'.$invoiceId),
                        'source_type' => 'payment',
                        'origin' => 'sync',
                        'source_id' => $paymentId,
                        'source_reference' => $reference,
                        'amount' => $isPa && ! $ch ? $arCredit : $payment['amount'],
                        'value_date' => $payment['date']->toDateString(),
                    ];
                    $doc['payments'][] = ['id' => $paymentId, 'date' => $payment['date'], 'amount' => $payment['amount'], 'amount_base' => $bankBase, 'entry_id' => $payEntry, 'bank_role' => $bankRole, 'reference' => $reference];
                }

                $openAmount = round($rounded - $cleared, 2);
                $doc['open'] = $openAmount;
                $receivableRows[] = [
                    'id' => $context->id('receivable-'.$invoiceId),
                    'tenant_id' => $tenantId,
                    'customer_id' => $customer['id'],
                    'invoice_id' => $invoiceId,
                    'sequence' => 1,
                    'document_type' => 'invoice',
                    'document_number' => $number,
                    'currency' => $currency,
                    'original_amount' => $rounded,
                    'open_amount' => $openAmount,
                    'issue_date' => $date->toDateString(),
                    'due_date' => $due->toDateString(),
                    'value_date' => $payments === [] ? null : end($payments)['date']->toDateString(),
                    'status' => $openAmount <= 0.004 ? 'paid' : ($paid > 0 ? 'partially_paid' : ($due < $anchor ? 'overdue' : 'open')),
                ];

                if ($outcome === 'stuck' && $date < $anchor->subDays(60)) {
                    $stuckCandidates[] = $doc;
                }
                $docs[] = $doc;
            }

            $monthIndex++;
            $month = $month->addMonthNoOverflow()->startOfMonth();
        }

        // Credit notes against some of the long overdue invoices: the first line of the invoice is credited.
        $creditNotes = 0;
        foreach (array_slice($stuckCandidates, 0, $ch ? 3 : 4) as $i => $original) {
            $creditNotes++;
            $this->creditNote($context, $ledger, $original, $i + 1, $docs, $invoiceRows, $itemRows, $receivableRows, $creditApplications, $allocationRows, $vat);
        }

        $rows += DemoDb::insert($context, 'invoices', $invoiceRows);
        $rows += DemoDb::insert($context, 'invoice_items', $itemRows);
        $rows += DemoDb::insert($context, 'receivable_items', $receivableRows);
        $rows += DemoDb::insert($context, 'payments', $paymentRows);
        $rows += DemoDb::insert($context, 'receivable_allocations', $allocationRows);
        $rows += DemoDb::insert($context, 'invoice_credit_applications', $creditApplications);

        $context->put('sales.invoices', $docs);

        return $rows;
    }

    /**
     * @param  list<array<string, mixed>>  $docs
     * @param  list<array<string, mixed>>  $invoiceRows
     * @param  list<array<string, mixed>>  $itemRows
     * @param  list<array<string, mixed>>  $receivableRows
     * @param  list<array<string, mixed>>  $creditApplications
     * @param  list<array<string, mixed>>  $allocationRows
     * @param  array<string, mixed>  $vat
     */
    private function creditNote(DemoSeedContext $context, DemoLedger $ledger, array $original, int $n, array &$docs, array &$invoiceRows, array &$itemRows, array &$receivableRows, array &$creditApplications, array &$allocationRows, array $vat): void
    {
        $ch = $context->isSwiss();
        $tenantId = $context->tenantId();
        $first = null;
        foreach ($itemRows as $item) {
            if ($item['invoice_id'] === $original['id']) {
                $first = $item;
                break;
            }
        }
        if ($first === null) {
            return;
        }

        $date = $this->weekday($original['due']->addDays(15), $context->anchorDate);
        if ($date > $context->anchorDate) {
            $date = $context->anchorDate;
        }
        $year = (int) $date->format('Y');
        $number = $ch ? sprintf('NC-%d-%04d', $year, $n) : sprintf('NC/%d/%04d', $year, $n);
        $creditId = $context->id('credit-note-'.$year.'-'.$n);
        $net = round((float) $first['line_total'], 2);
        $tax = round($net * (float) $original['tax_rate'] / 100, 2);
        $gross = round($net + $tax, 2);
        $rate = (float) $original['rate'];
        $vatCode = $original['vat_code'];
        $revenueAccountCode = $original['first_account'];

        $netBase = round($net * $rate, 2);
        $taxBase = round($tax * $rate, 2);
        $lines = [['account' => (string) $revenueAccountCode, 'debit' => $netBase, 'description' => 'Nota di credito '.$number]];
        if ($taxBase > 0) {
            $lines[] = ['account' => AccountMap::code($context, 'vat_out'), 'debit' => $taxBase, 'description' => 'IVA/MWST '.$number, 'vat_code_id' => $vat[$vatCode]['id'] ?? null, 'vat_base' => $netBase, 'vat_tax' => $taxBase, 'vat_rate' => $original['tax_rate'], 'vat_treatment' => 'credit_note'];
        }
        $lines[] = ['account' => AccountMap::code($context, 'ar'), 'credit' => round($netBase + $taxBase, 2), 'description' => 'Nota di credito '.$number, 'partner_type' => 'customer', 'partner_id' => $original['customer']['id']];
        $entryId = $ledger->post($date, 'Nota di credito '.$number.' - '.$original['customer']['name'], $lines, 'credit_note', $creditId, $number);

        $credit = [
            'id' => $creditId, 'number' => $number, 'year' => $year, 'seq' => $n, 'date' => $date, 'due' => $date, 'customer' => $original['customer'],
            'currency' => $original['currency'], 'rate' => $rate, 'net' => $net, 'tax' => $tax, 'gross' => $gross, 'rounded' => $gross, 'rounding' => 0.0,
            'is_export' => $original['is_export'], 'is_pa' => $original['is_pa'], 'vat_code' => $vatCode, 'tax_rate' => $original['tax_rate'], 'paid' => 0.0,
            'payments' => [], 'outcome' => 'credit_note', 'kind' => 'credit_note', 'lines' => 1, 'original' => $original['id'], 'rep' => $original['rep'], 'open' => 0.0,
        ];
        $row = $this->invoiceRow($context, $credit, $entryId, 'credit_note', 0.0);
        $row['invoice_type'] = 'credit_note';
        $row['related_invoice_id'] = $original['id'];
        $row['payment_status'] = 'paid';
        $row['document_type'] = $ch ? null : 'TD04';
        $row['linked_document_number'] = $original['number'];
        $row['linked_document_date'] = $original['date']->toDateString();
        $row['notes'] = 'Nota di credito a storno parziale della fattura '.$original['number'];
        $invoiceRows[] = $row;
        $itemRows[] = [
            'id' => $context->id('invoice-item-'.$creditId.'-1'), 'invoice_id' => $creditId, 'tenant_id' => $tenantId, 'product_id' => $first['product_id'],
            'description' => $first['description'], 'quantity' => $first['quantity'], 'unit_price' => $first['unit_price'], 'tax_rate' => $first['tax_rate'],
            'discount_percentage' => $first['discount_percentage'], 'line_total' => $first['line_total'], 'revenue_account_id' => $first['revenue_account_id'],
            'tax_code_id' => $first['tax_code_id'], 'uom' => $first['uom'], 'natura' => $first['natura'], 'cost_center_id' => $first['cost_center_id'],
        ];
        $creditApplications[] = [
            'id' => $context->id('credit-application-'.$creditId), 'tenant_id' => $tenantId, 'credit_note_id' => $creditId, 'original_invoice_id' => $original['id'],
            'applied_amount' => $gross, 'application_date' => $date->toDateString(), 'notes' => 'Storno parziale',
        ];
        $allocationRows[] = [
            'id' => $context->id('receivable-allocation-'.$creditId), 'tenant_id' => $tenantId, 'receivable_item_id' => $context->id('receivable-'.$original['id']),
            'source_type' => 'credit_note', 'origin' => 'sync', 'source_id' => $creditId, 'source_reference' => $number, 'amount' => $gross, 'value_date' => $date->toDateString(),
        ];
        foreach ($receivableRows as $i => $r) {
            if ($r['invoice_id'] === $original['id']) {
                $open = round((float) $r['open_amount'] - $gross, 2);
                $receivableRows[$i]['open_amount'] = max(0.0, $open);
                $receivableRows[$i]['status'] = $open <= 0.004 ? 'paid' : ($r['due_date'] < $context->anchorDate->toDateString() ? 'overdue' : 'open');
            }
        }
        foreach ($invoiceRows as $i => $r) {
            if ($r['id'] === $original['id']) {
                $invoiceRows[$i]['notes'] = 'Parzialmente stornata dalla nota di credito '.$number;
            }
        }
        $docs[] = $credit;
    }

    /**
     * @param  array<string, mixed>  $doc
     * @return array<string, mixed>
     */
    private function invoiceRow(DemoSeedContext $context, array $doc, string $entryId, string $outcome, float $paid): array
    {
        $ch = $context->isSwiss();
        $customer = $doc['customer'];
        $isPa = (bool) $doc['is_pa'] && ! $ch;
        $date = $doc['date'];
        $overdue = in_array($outcome, ['stuck', 'open', 'partial'], true) && $doc['due'] < $context->anchorDate && $paid < $doc['rounded'];
        $status = $paid >= ($isPa ? $doc['gross'] - $doc['tax'] : $doc['rounded']) - 0.004 && $paid > 0 ? 'paid' : ($paid > 0 ? 'partial' : ($overdue ? 'overdue' : 'unpaid'));

        return [
            'id' => $doc['id'],
            'tenant_id' => $context->tenantId(),
            'contact_id' => $customer['id'],
            'invoice_type' => $ch ? ($doc['is_export'] ? 'standard' : 'ch_qr_bill') : ($doc['is_export'] ? 'standard' : 'sdi_electronic'),
            'invoice_number' => $doc['number'],
            'date' => $date->toDateString(),
            'due_date' => $doc['due']->toDateString(),
            'currency' => $doc['currency'],
            'exchange_rate' => $doc['rate'],
            'total_net' => $doc['net'],
            'total_tax' => $doc['tax'],
            'total_gross' => $doc['rounded'],
            'rounding_amount' => $doc['rounding'],
            'payment_status' => $status,
            'jurisdiction' => $context->country(),
            'split_payment' => $isPa,
            'reverse_charge' => false,
            'fiscal_year' => $doc['year'],
            'sequential_number' => $doc['seq'],
            'total_paid' => $paid,
            'payment_method' => $ch ? 'bank_transfer' : 'MP05',
            'payment_terms' => $customer['terms_days'].' giorni',
            'bank_name' => $ch ? 'Banca dello Stato del Cantone Ticino (demo)' : 'Banca Meneghina S.p.A. (demo)',
            'bank_iban' => $context->get($ch && $doc['is_export'] ? 'bank.eur.iban' : 'bank.main.iban'),
            'vat_payability' => $isPa ? 'S' : 'I',
            'status' => 'posted',
            'subtotal' => $doc['net'],
            'discount_amount' => 0,
            'gl_journal_entry_id' => $entryId,
            'posted_at' => $date->setTime(10, 0)->toDateTimeString(),
            'receivable_amount' => $isPa ? round($doc['gross'] - $doc['tax'], 2) : $doc['rounded'],
            'sales_rep_id' => $doc['rep'],
            'document_type' => $ch ? null : 'TD01',
            'vat_nature' => $doc['is_export'] && ! $ch ? 'N3.2' : null,
            'payment_term_id' => $customer['term_id'],
            'total_due' => $doc['rounded'],
            'vat_summary' => [['rate' => $doc['tax_rate'], 'taxable' => $doc['net'], 'tax' => $doc['tax'], 'code' => $doc['vat_code']]],
            'locale' => $customer['language'].'-'.$customer['country'],
            'sdi_simplified' => false,
            'stamp_duty_charged' => false,
        ];
    }

    /**
     * @return array{rows: list<array<string, mixed>>, ids: list<string>}
     */
    private function salesReps(DemoSeedContext $context): array
    {
        $ch = $context->isSwiss();
        $rows = [
            [
                'id' => $context->id('sales-rep-1'),
                'tenant_id' => $context->tenantId(),
                'user_id' => $context->personaUserId('SalesAgent'),
                'rep_code' => 'AG01',
                'name' => $ch ? 'Agente vendite Ticino' : 'Agente vendite Lombardia',
                'email' => 'agente01@sandbox.invalid',
                'territory' => $ch ? 'Ticino e Svizzera italiana' : 'Lombardia',
                'default_commission_rate' => 3.0,
                'is_active' => true,
            ],
            [
                'id' => $context->id('sales-rep-2'),
                'tenant_id' => $context->tenantId(),
                'user_id' => null,
                'rep_code' => 'AG02',
                'name' => $ch ? 'Agente vendite Svizzera tedesca' : 'Agente vendite Nord-Ovest',
                'email' => 'agente02@sandbox.invalid',
                'territory' => $ch ? 'Zurigo e Svizzera tedesca' : 'Piemonte e Liguria',
                'default_commission_rate' => 2.5,
                'is_active' => true,
            ],
        ];

        return ['rows' => $rows, 'ids' => [$rows[0]['id'], $rows[1]['id']]];
    }

    /**
     * @param  list<array<string, mixed>>  $customers
     * @return array<string, mixed>
     */
    private function pickCustomer(array $customers, float $unit): array
    {
        $index = (int) floor(($unit ** 1.6) * count($customers));

        return $customers[min($index, count($customers) - 1)];
    }

    private function weekday(CarbonImmutable $date, CarbonImmutable $limit): CarbonImmutable
    {
        while ($date->isWeekend()) {
            $date = $date->subDay();
        }

        return $date > $limit && $limit->isWeekday() ? $limit : $date;
    }

    /**
     * @param  array<string, mixed>  $customer
     */
    private function dueDate(DemoSeedContext $context, CarbonImmutable $date, array $customer): CarbonImmutable
    {
        $term = $context->get('payment_term.'.($customer['term_code'] ?? ''));
        if ($term === null) {
            return $date->addDays((int) $customer['terms_days']);
        }
        $due = $date->addDays((int) $term['days']);

        return $term['eom'] ? $due->endOfMonth()->startOfDay() : $due;
    }

    /**
     * @param  array<string, mixed>  $customer
     */
    private function costCenter(DemoSeedContext $context, array $customer, string $kind): ?string
    {
        if ($context->isSwiss()) {
            if ($customer['zip'] >= '8000' && $customer['zip'] < '9000') {
                return $context->get('cost_center.ZH');
            }

            return $context->get($kind === 'service' ? 'cost_center.PSA' : 'cost_center.PROD');
        }

        return $context->get($kind === 'service' ? 'cost_center.COMM' : 'cost_center.PROD');
    }
}
