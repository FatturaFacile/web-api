<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Carbon\CarbonImmutable;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\Procurement\DTOs\GrIrAccountSet;
use Modules\Procurement\DTOs\GrIrAccrualLine;
use Modules\Procurement\Exceptions\ProcurementRuleViolation;
use Modules\Procurement\Models\GrIrClosingLine;
use Modules\Procurement\Models\GrIrClosingRun;
use Modules\Procurement\Support\Decimal;
use Throwable;

/**
 * Month-end closing of GR/IR (fatture da ricevere): the goods received not invoiced at the period end are accrued
 * (debit the clearing account, credit the accrued liability account of the accounting standard of the company) and the
 * accrual is reversed on the first day of the next period, where the supplier invoice posts against the clearing account
 * as usual. One closing per tenant and period: running it again returns the existing one.
 */
final class GrIrPeriodClosingService
{
    public const string SourceDocumentType = 'grir_period_closing';

    public function __construct(
        private readonly GrIrOpenItemReader $reader,
        private readonly GrIrAccrualCalculator $calculator,
        private readonly GrIrAccountMappingResolver $mappings,
        private readonly DoubleEntryPostingServiceInterface $posting,
        private readonly FiscalPeriodResolver $periods,
        private readonly ProcurementAuditLedgerService $auditLedger,
    ) {}

    /**
     * The last day of the month of a date: the period end of a closing.
     */
    public function periodEnd(CarbonImmutable $date): CarbonImmutable
    {
        return $date->endOfMonth()->startOfDay();
    }

    /**
     * What the closing of the period would accrue, without writing anything.
     *
     * @return array{
     *     period_key: string,
     *     period_end: string,
     *     reversal_date: string,
     *     accounts: GrIrAccountSet,
     *     currency: string,
     *     total_amount: string,
     *     line_count: int,
     *     lines: list<GrIrAccrualLine>,
     *     existing_run: GrIrClosingRun|null
     * }
     */
    public function preview(string $tenantId, CarbonImmutable $period): array
    {
        $end = $this->periodEnd($period);
        $lines = $this->calculator->calculate($this->reader->read($tenantId, $end));

        return [
            'period_key' => $end->format('Y-m'),
            'period_end' => $end->toDateString(),
            'reversal_date' => $end->addDay()->toDateString(),
            'accounts' => $this->mappings->resolve($tenantId),
            'currency' => TenantAccountingCurrency::of($tenantId),
            'total_amount' => $this->calculator->total($lines),
            'line_count' => count($lines),
            'lines' => $lines,
            'existing_run' => $this->existing($tenantId, $end->format('Y-m')),
        ];
    }

    /**
     * Closes the period: persists the run and its lines and posts the accrual. Idempotent per tenant and period.
     * When the first day of the next period has come, the reversal is posted too.
     *
     * @return array{run: GrIrClosingRun, created: bool}
     */
    public function run(string $tenantId, CarbonImmutable $period, ?string $actorId = null): array
    {
        $end = $this->periodEnd($period);
        $key = $end->format('Y-m');
        $existing = $this->existing($tenantId, $key);

        if ($existing !== null) {
            return ['run' => $existing, 'created' => false];
        }

        try {
            $run = DB::transaction(fn (): GrIrClosingRun => $this->close($tenantId, $end, $actorId));
        } catch (UniqueConstraintViolationException) {
            // A concurrent closing of the same period won the race: its result is the closing of the period.
            return ['run' => $this->existing($tenantId, $key) ?? throw new ProcurementRuleViolation('The period is being closed.', 'period'), 'created' => false];
        }

        $run = $this->reverseWhenDue($run, CarbonImmutable::today(), $actorId);

        return ['run' => $run->fresh(['lines']) ?? $run, 'created' => true];
    }

    /**
     * Reverses the accrual of a closing, by default on its reversal date (first day of the next period).
     *
     * @throws ProcurementRuleViolation when the closing has no accrual to reverse or was already reversed
     */
    public function reverse(GrIrClosingRun $run, ?string $reason = null, ?string $actorId = null, ?string $reversalDate = null): GrIrClosingRun
    {
        return DB::transaction(function () use ($run, $reason, $actorId, $reversalDate): GrIrClosingRun {
            $locked = GrIrClosingRun::query()->whereKey($run->id)->lockForUpdate()->firstOrFail();

            if ($locked->journal_entry_id === null || $locked->reversal_status === GrIrClosingRun::ReversalNotRequired) {
                throw new ProcurementRuleViolation('This closing has no accrual to reverse.', 'status');
            }

            if ($locked->reversal_status === GrIrClosingRun::ReversalPosted) {
                throw new ProcurementRuleViolation('This closing was already reversed.', 'status');
            }

            $date = $reversalDate ?? $locked->reversal_date->toDateString();

            if (CarbonImmutable::parse($date)->lessThanOrEqualTo($locked->period_end)) {
                throw new ProcurementRuleViolation('The reversal must be dated after the end of the period.', 'reversal_date');
            }

            $entry = $this->posting->reverseJournal((string) $locked->journal_entry_id, $date, $reason ?? "GR/IR accrual {$locked->period_key}", $actorId);

            $locked->update([
                'status' => GrIrClosingRun::StatusReversed,
                'reversal_status' => GrIrClosingRun::ReversalPosted,
                'reversal_date' => $date,
                'reversal_journal_entry_id' => (string) $entry->id,
                'reversed_at' => now(),
                'reversed_by' => $actorId,
                'reversal_reason' => $reason,
            ]);

            $this->auditLedger->record(action: 'GRIR_PERIOD_REVERSED', model: $locked, payloadBefore: ['status' => GrIrClosingRun::StatusPosted], payloadAfter: ['period_key' => $locked->period_key, 'reversal_journal_entry_id' => (string) $entry->id, 'reversal_date' => $date]);

            return $locked->fresh(['lines']) ?? $locked;
        });
    }

    /**
     * Posts the reversals whose date has come (first day of the next period reached) and that are still pending, e.g.
     * the accrual of a closing run before the period ended or one whose next fiscal period was not open yet.
     *
     * @return int number of reversals posted
     */
    public function reverseAllDue(string $tenantId, CarbonImmutable $today, ?string $actorId = null): int
    {
        $posted = 0;

        GrIrClosingRun::query()
            ->where('tenant_id', $tenantId)
            ->where('reversal_status', GrIrClosingRun::ReversalPending)
            ->whereDate('reversal_date', '<=', $today->toDateString())
            ->orderBy('period_key')
            ->get()
            ->each(function (GrIrClosingRun $run) use ($today, $actorId, &$posted): void {
                if ($this->reverseWhenDue($run, $today, $actorId)->reversal_status === GrIrClosingRun::ReversalPosted) {
                    $posted++;
                }
            });

        return $posted;
    }

    private function existing(string $tenantId, string $key): ?GrIrClosingRun
    {
        return GrIrClosingRun::query()->where('tenant_id', $tenantId)->where('period_key', $key)->with('lines')->first();
    }

    private function close(string $tenantId, CarbonImmutable $end, ?string $actorId): GrIrClosingRun
    {
        $accounts = $this->mappings->resolve($tenantId);
        $lines = $this->calculator->calculate($this->reader->read($tenantId, $end));
        $total = $this->calculator->total($lines);
        $accrues = Decimal::isPositive($total);

        $run = GrIrClosingRun::create([
            'tenant_id' => $tenantId,
            'period_key' => $end->format('Y-m'),
            'period_end' => $end->toDateString(),
            'status' => $accrues ? GrIrClosingRun::StatusPosted : GrIrClosingRun::StatusNoAccrual,
            'reversal_status' => $accrues ? GrIrClosingRun::ReversalPending : GrIrClosingRun::ReversalNotRequired,
            'reversal_date' => $end->addDay()->toDateString(),
            'accounting_standard' => $accounts->accountingStandard,
            'clearing_account_code' => $accounts->clearingAccountCode,
            'accrued_account_code' => $accounts->accruedAccountCode,
            'currency' => TenantAccountingCurrency::of($tenantId),
            'total_amount' => $total,
            'line_count' => count($lines),
            'posted_at' => now(),
            'run_by' => $actorId,
        ]);

        foreach ($lines as $line) {
            GrIrClosingLine::create([
                'tenant_id' => $tenantId,
                'run_id' => $run->id,
                'purchase_order_id' => $line->purchaseOrderId,
                'purchase_order_line_id' => $line->purchaseOrderLineId,
                'supplier_id' => $line->supplierId,
                'currency' => $line->currency,
                'exchange_rate' => $line->exchangeRate,
                'ordered_quantity' => $line->orderedQuantity,
                'received_quantity' => $line->receivedQuantity,
                'returned_quantity' => $line->returnedQuantity,
                'invoiced_quantity' => $line->invoicedQuantity,
                'open_quantity' => $line->openQuantity,
                'over_invoiced_quantity' => $line->overInvoicedQuantity,
                'unit_price' => $line->unitPrice,
                'amount' => $line->amount,
                'amount_base' => $line->amountBase,
            ]);
        }

        if ($accrues) {
            $entry = $this->postAccrual($tenantId, $run, $accounts, $total, $actorId);
            $run->update(['journal_entry_id' => (string) $entry->id]);
        }

        $this->auditLedger->record(action: 'GRIR_PERIOD_CLOSED', model: $run, payloadBefore: null, payloadAfter: ['period_key' => $run->period_key, 'total_amount' => $total, 'line_count' => count($lines), 'accounting_standard' => $accounts->accountingStandard, 'journal_entry_id' => $run->journal_entry_id]);

        return $run;
    }

    private function postAccrual(string $tenantId, GrIrClosingRun $run, GrIrAccountSet $accounts, string $total, ?string $actorId): JournalEntry
    {
        $clearing = $this->mappings->liabilityAccount($tenantId, $accounts->clearingAccountCode, $accounts->clearingAccountName);
        $accrued = $this->mappings->liabilityAccount($tenantId, $accounts->accruedAccountCode, $accounts->accruedAccountName);
        $period = $this->periods->forDate($tenantId, $run->period_end);
        $day = $run->period_end->toDateString();

        return $this->posting->createAndPost([
            'tenant_id' => $tenantId,
            'company_id' => $tenantId,
            'fiscal_period_id' => $period->id,
            'posting_date' => $day,
            'document_date' => $day,
            'entry_number' => 'GRIR-ACC-'.$run->period_key,
            'source_document_type' => self::SourceDocumentType,
            'source_document_id' => (string) $run->id,
            'journal_type' => 'standard',
            'description' => "GR/IR accrual (goods received not invoiced) {$run->period_key}",
            'lines' => [
                [
                    'account_id' => $clearing->id,
                    'debit_amount' => $total,
                    'credit_amount' => '0',
                    'description' => "GR/IR clearing moved to {$accounts->accruedAccountCode}",
                ],
                [
                    'account_id' => $accrued->id,
                    'debit_amount' => '0',
                    'credit_amount' => $total,
                    'description' => "Goods received not invoiced at {$day}",
                ],
            ],
        ], $actorId);
    }

    /**
     * Posts the automatic reversal when its date has come. A reversal that cannot be posted yet (fiscal period of the next
     * month missing or locked) stays pending and is retried by the next closing command.
     */
    private function reverseWhenDue(GrIrClosingRun $run, CarbonImmutable $today, ?string $actorId): GrIrClosingRun
    {
        if ($run->reversal_status !== GrIrClosingRun::ReversalPending || $run->reversal_date->greaterThan($today)) {
            return $run;
        }

        try {
            return $this->reverse($run, null, $actorId);
        } catch (Throwable $exception) {
            Log::warning('GR/IR accrual not reversed yet.', ['run_id' => (string) $run->id, 'period' => $run->period_key, 'reason' => $exception->getMessage()]);

            return $run;
        }
    }
}
