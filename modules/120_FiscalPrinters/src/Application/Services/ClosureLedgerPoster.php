<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;
use Modules\GeneralLedger\Services\LedgerAccountResolver;

/**
 * Posts a Z closure to the ledger (Prima Nota, Mod 012) as one entry for the day of the device: the cash and the electronic takings are debited
 * (cash account and bank clearing account), the sales net and the output VAT are credited, and whatever separates the tender from the receipts total
 * (the Swiss 5 Rappen rounding) goes to the rounding account. A day whose voids and returns cancel the sales posts nothing.
 */
final readonly class ClosureLedgerPoster
{
    public function __construct(
        private DoubleEntryPostingServiceInterface $posting,
        private FiscalPeriodResolver $periods,
        private LedgerAccountResolver $accounts,
    ) {}

    /**
     * @return string|null the id of the journal entry, null when there was nothing to post
     */
    public function post(DailyCorrispettiviClosure $closure, ?string $userId): ?string
    {
        if ($closure->journal_entry_id !== null) {
            return $closure->journal_entry_id;
        }

        $tenantId = (string) $closure->tenant_id;
        $net = '0.00';
        $vat = '0.00';

        foreach ($closure->total_vat_breakdown_json ?? [] as $row) {
            $net = bcadd($net, $row['net'], 2);
            $vat = bcadd($vat, $row['vat'], 2);
        }

        $cash = (string) $closure->total_cash;
        $electronic = (string) $closure->total_electronic_payment;
        $gross = bcadd($net, $vat, 2);
        $rounding = bcsub($gross, bcadd($cash, $electronic, 2), 2);

        // Debit positive, credit negative.
        $entries = [
            [$this->accounts->cash($tenantId)->id, $cash],
            [$this->accounts->bank($tenantId)->id, $electronic],
            [$this->accounts->salesRevenue($tenantId)->id, bcmul($net, '-1', 2)],
            [$this->accounts->outputVat($tenantId)->id, bcmul($vat, '-1', 2)],
            [$this->accounts->rounding($tenantId)->id, $rounding],
        ];

        $lines = [];

        foreach ($entries as [$accountId, $signed]) {
            if (bccomp($signed, '0', 2) === 0) {
                continue;
            }

            $lines[] = [
                'account_id' => $accountId,
                'debit_amount' => bccomp($signed, '0', 2) > 0 ? (float) $signed : 0.0,
                'credit_amount' => bccomp($signed, '0', 2) < 0 ? (float) bcmul($signed, '-1', 2) : 0.0,
                'description' => __('fiscal_printers.ledger.line', ['z' => $closure->z_report_number]),
            ];
        }

        if ($lines === []) {
            return null;
        }

        $date = $closure->closure_date->toDateString();

        $journal = $this->posting->createAndPost([
            'tenant_id' => $tenantId,
            'company_id' => $tenantId,
            'fiscal_period_id' => $this->periods->forDate($tenantId, $date)->id,
            'posting_date' => $date,
            'document_date' => $date,
            'entry_number' => 'FPZ-'.strtoupper(substr(str_replace('-', '', (string) $closure->id), -12)),
            'source_document_type' => 'fiscal_z_closure',
            'source_document_id' => $closure->id,
            'journal_type' => 'standard',
            'description' => __('fiscal_printers.ledger.entry', ['z' => $closure->z_report_number, 'date' => $date]),
            'lines' => $lines,
        ], $userId);

        return (string) $journal->id;
    }
}
