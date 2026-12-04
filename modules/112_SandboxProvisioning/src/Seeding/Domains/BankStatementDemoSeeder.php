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
 * Monthly camt.053 bank statements of the main bank account, parsed into statement records (bank_statements, bank_statement_lines) and reconciled with the
 * open items. The statement lines are the movements of the bank account in the general ledger, so the closing balance of every statement equals the book
 * balance. Customer collections and supplier payments are matched to their documents (with the QR reference where the invoice has one), the other lines
 * (payroll, VAT, bank charges, loan, currency conversion) are matched to their journal entry. The movements of the last days stay unmatched, as they would
 * on the day of an import. Monthly bank_reconciliations with their matches are stored for the closed months.
 *
 * The EUR account of the Swiss company has no statement: its movements are in foreign currency and are not kept in the ledger in that currency.
 */
final class BankStatementDemoSeeder implements DemoDomainSeeder
{
    private const int PENDING_DAYS = 5;

    public function code(): string
    {
        return 'bank_statements';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $ledger = DemoLedger::of($context);
        $tenantId = $context->tenantId();
        $bankAccountId = (string) $context->get('bank.main');
        $iban = (string) $context->get('bank.main.iban');
        $bankCode = AccountMap::code($context, 'bank');
        $bankLedgerId = $ledger->account($bankCode);

        $lines = DB::table('journal_lines as l')
            ->join('journal_entries as e', 'e.id', '=', 'l.journal_entry_id')
            ->where('l.tenant_id', $tenantId)
            ->where('l.account_id', $bankLedgerId)
            ->where(static function ($q): void {
                $q->whereNull('e.source_document_type')->orWhere('e.source_document_type', '!=', 'opening_balance');
            })
            ->orderBy('e.posting_date')
            ->orderBy('e.id')
            ->orderBy('l.line_number')
            ->get(['l.journal_entry_id as entry_id', 'e.posting_date', 'e.description', 'e.source_document_type as source_type', 'e.source_document_id as source_id', 'e.document_number', 'l.debit_amount', 'l.credit_amount']);

        // Counter accounts of the entries.
        $codes = DB::table('chart_of_accounts')->where('tenant_id', $tenantId)->pluck('account_code', 'id')->all();
        $counter = [];
        foreach (DB::table('journal_lines')->where('tenant_id', $tenantId)->whereIn('journal_entry_id', $lines->pluck('entry_id')->unique()->all())->where('account_id', '!=', $bankLedgerId)->orderBy('line_number')->get(['journal_entry_id', 'account_id']) as $row) {
            $counter[$row->journal_entry_id] ??= (string) ($codes[$row->account_id] ?? '');
        }

        // Documents the lines can be matched to.
        $customerPayments = [];
        foreach ((array) $context->get('sales.invoices', []) as $doc) {
            foreach ($doc['payments'] as $payment) {
                $customerPayments[$payment['id']] = ['doc' => $doc, 'payment' => $payment];
            }
        }
        $supplierPayments = [];
        foreach ((array) $context->get('purchases.payments', []) as $payment) {
            $supplierPayments[$payment['id']] = $payment;
        }

        $opening = (float) DB::table('bank_accounts')->where('id', $bankAccountId)->value('opening_balance');
        $byMonth = [];
        foreach ($lines as $line) {
            $byMonth[substr((string) $line->posting_date, 0, 7)][] = $line;
        }
        ksort($byMonth);

        $statementRows = [];
        $lineRows = [];
        $reconRows = [];
        $matchRows = [];
        $matchRowsFlat = [];
        $paymentLinks = [];
        $supplierLinks = [];
        $running = $opening;
        $pendingFrom = $context->anchorDate->subDays(self::PENDING_DAYS)->toDateString();

        foreach ($byMonth as $month => $entries) {
            $statementId = $context->id('bank-statement-'.$month);
            $monthEnd = CarbonImmutable::parse($month.'-01')->endOfMonth();
            $statementDate = $monthEnd > $context->anchorDate ? $context->anchorDate : $monthEnd;
            $monthOpening = $running;
            $debits = 0.0;
            $credits = 0.0;
            $unreconciled = 0;
            $n = 0;

            foreach ($entries as $e) {
                $n++;
                $amount = round((float) $e->debit_amount - (float) $e->credit_amount, 2);
                $running = round($running + $amount, 2);
                $amount > 0 ? $credits += $amount : $debits += -$amount;
                $date = substr((string) $e->posting_date, 0, 10);
                $lineId = $context->id('bank-line-'.$month.'-'.$n);

                $match = $customerPayments[$e->source_id] ?? null;
                $supplier = $supplierPayments[$e->source_id] ?? null;
                $pending = $date >= $pendingFrom && ($match !== null || $supplier !== null);
                $reconciled = ! $pending;
                $unreconciled += $reconciled ? 0 : 1;

                $counterpartName = $match['doc']['customer']['name'] ?? ($supplier['supplier'] ?? null);
                $counterpartIban = $match['doc']['customer']['iban'] ?? ($supplier['iban'] ?? null);
                $qr = $match['doc']['qr_reference'] ?? null;
                $remittance = $match !== null
                    ? ($qr !== null ? 'Riferimento '.$qr.' - ' : '').$match['payment']['reference']
                    : ($supplier['reference'] ?? $e->description);

                $lineRows[] = [
                    'id' => $lineId,
                    'tenant_id' => $tenantId,
                    'bank_statement_id' => $statementId,
                    'bank_account_id' => $bankAccountId,
                    'line_number' => $n,
                    'booking_date' => $date,
                    'value_date' => $date,
                    'amount' => $amount,
                    'fee_amount' => 0,
                    'direction' => $amount >= 0 ? 'credit' : 'debit',
                    'reference' => $e->document_number,
                    'qr_reference' => $qr,
                    'description' => $e->description,
                    'counterpart_name' => $counterpartName,
                    'counterpart_iban' => $counterpartIban,
                    'counterparty_name' => $counterpartName,
                    'counterparty_iban' => $counterpartIban,
                    'remittance_information' => $remittance,
                    'bank_reference' => 'BK'.str_replace('-', '', $month).str_pad((string) $n, 4, '0', STR_PAD_LEFT),
                    'entry_reference' => $e->entry_id,
                    'iso_bank_code' => $match !== null ? 'RCDT' : 'PMNT',
                    'currency' => $context->currency(),
                    'reconciled' => $reconciled,
                    'reconciled_status' => $reconciled ? 'matched' : 'unmatched',
                    'reconciled_amount' => $reconciled ? abs($amount) : 0,
                    'reconciliation_type' => $reconciled ? ($match !== null ? 'invoice_payment' : ($supplier !== null ? 'supplier_payment' : 'ledger_posting')) : null,
                    'matched_document_id' => $reconciled ? ($match['payment']['id'] ?? ($supplier['id'] ?? null)) : null,
                    'ledger_account_code' => $reconciled && $match === null && $supplier === null ? ($counter[$e->entry_id] ?? null) : null,
                    'journal_entry_id' => $reconciled ? $e->entry_id : null,
                    'dedupe_key' => hash('sha256', $tenantId.$month.$n.$amount),
                ];

                if ($reconciled && $match !== null) {
                    $paymentLinks[$match['payment']['id']] = $lineId;
                } elseif ($reconciled && $supplier !== null) {
                    $supplierLinks[$supplier['id']] = $lineId;
                }
                if ($reconciled && ($match !== null || $supplier !== null)) {
                    $matchRows[$month][] = [
                        'line' => $lineId,
                        'type' => $match !== null ? 'customer_payment' : 'supplier_payment',
                        'entity' => $match['payment']['id'] ?? $supplier['id'],
                        'amount' => abs($amount),
                        'entry' => $e->entry_id,
                        'exact' => $match !== null && $qr !== null,
                    ];
                }
            }

            $statementRows[] = [
                'id' => $statementId,
                'tenant_id' => $tenantId,
                'bank_account_id' => $bankAccountId,
                'statement_number' => $month,
                'source_format' => 'CAMT_053',
                'format' => 'CAMT_053',
                'account_iban' => $iban,
                'statement_date' => $statementDate->toDateString(),
                'opening_balance' => $monthOpening,
                'closing_balance' => $running,
                'currency' => $context->currency(),
                'total_entries' => $n,
                'lines_count' => $n,
                'total_debits' => round($debits, 2),
                'total_credits' => round($credits, 2),
                'status' => 'imported',
                'content_hash' => hash('sha256', 'camt053-'.$tenantId.'-'.$month),
                'file_sha256' => hash('sha256', 'camt053-'.$tenantId.'-'.$month),
                'reconciliation_status' => $unreconciled === 0 ? 'reconciled' : 'partially_reconciled',
            ];

            if ($unreconciled === 0) {
                $reconId = $context->id('bank-reconciliation-'.$month);
                $reconRows[] = [
                    'id' => $reconId,
                    'tenant_id' => $tenantId,
                    'bank_account_id' => $bankAccountId,
                    'reconciliation_number' => 'RIC-'.str_replace('-', '', $month),
                    'period_start_date' => $month.'-01',
                    'period_end_date' => $monthEnd->toDateString(),
                    'bank_statement_balance' => $running,
                    'gl_book_balance' => $running,
                    'difference_amount' => 0,
                    'status' => 'completed',
                    'approved_by' => $context->personaUserId('CFO'),
                    'approved_at' => $monthEnd->addDays(3)->setTime(10, 0)->toDateTimeString(),
                ];
                foreach ($matchRows[$month] ?? [] as $i => $m) {
                    $matchRowsFlat[] = [
                        'id' => $context->id('reconciliation-match-'.$month.'-'.$i),
                        'tenant_id' => $tenantId,
                        'bank_reconciliation_id' => $reconId,
                        'bank_statement_line_id' => $m['line'],
                        'matched_entity_type' => $m['type'],
                        'matched_entity_id' => $m['entity'],
                        'match_type' => $m['exact'] ? 'exact_ref' : 'amount_and_party',
                        'allocated_amount' => $m['amount'],
                        'confidence_score' => $m['exact'] ? 100 : 92,
                        'journal_entry_id' => $m['entry'],
                        'reconciled_by' => $context->personaUserId('ExternalAccountant') ?? $context->personaUserId('CFO'),
                    ];
                }
            }
        }

        $rows = DemoDb::insert($context, 'bank_statements', $statementRows)
            + DemoDb::insert($context, 'bank_statement_lines', $lineRows)
            + DemoDb::insert($context, 'bank_reconciliations', $reconRows)
            + DemoDb::insert($context, 'reconciliation_matches', $matchRowsFlat);

        foreach ($paymentLinks as $paymentId => $lineId) {
            DB::table('payments')->where('id', $paymentId)->update(['bank_statement_line_id' => $lineId]);
        }
        foreach ($supplierLinks as $paymentId => $lineId) {
            DB::table('supplier_payments')->where('id', $paymentId)->update(['bank_statement_line_id' => $lineId]);
        }
        DB::table('bank_accounts')->where('id', $bankAccountId)->update(['current_balance' => $running, 'available_balance' => $running]);
        $context->put('bank.main.closing_balance', $running);

        return $rows;
    }
}
