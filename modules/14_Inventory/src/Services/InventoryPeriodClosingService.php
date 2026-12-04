<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use Carbon\CarbonImmutable;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Contracts\InventoryLedgerGatewayInterface;
use Modules\Inventory\Contracts\StockValuationServiceInterface;
use Modules\Inventory\Events\InventoryRevaluedEvent;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\InventoryPeriodClosing;
use Modules\Inventory\Models\InventoryPeriodClosingLine;
use Modules\Inventory\Models\InventoryRevaluation;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Support\Decimal;
use Modules\Inventory\Support\InventoryClosingAccounts;
use Modules\Inventory\Support\JournalLegs;

/**
 * The monthly inventory closing, per warehouse and period (YYYY-MM).
 *
 * Closing freezes the valuation of every item the warehouse holds (StockValuationService, at the unit cost of the item's
 * valuation method) into the closing lines and, once every active warehouse of the tenant is closed for the period,
 * reconciles the inventory accounts of the general ledger with the total of those valuations: the difference is
 * posted as one closing journal dated at the period end (Dr inventory / Cr variation account, or the reverse), on the
 * accounts of the tenant's standard (Swiss KMU, Italian OIC, or its count policy accounts, InventoryClosingAccounts),
 * through the InventoryRevaluedEvent the General Ledger turns into a journal. Posting the difference against the ledger
 * balance of the moment makes a closing after a reopening post only what changed. From then on the
 * InventoryPeriodClosingGuard refuses movements and valuation changes dated inside the period. Reopening needs a reason
 * and is recorded, with the closing, in the audit ledger.
 *
 * The valuation is the one of the moment of the run, which is why the period end must have passed and the closing is run
 * at the start of the following month.
 */
final class InventoryPeriodClosingService
{
    private const string MODULE_CODE = 'MODULE_14_INVENTORY';

    public function __construct(
        private readonly StockValuationServiceInterface $valuation,
        private readonly InventoryLedgerGatewayInterface $ledger,
        private readonly AuditLedgerInterface $audit,
    ) {}

    /**
     * The first and last day of a period.
     *
     * @return array{0: CarbonImmutable, 1: CarbonImmutable}
     *
     * @throws StockRuleViolation when the period is not a YYYY-MM month
     */
    public static function bounds(string $period): array
    {
        if (preg_match('/^(\d{4})-(0[1-9]|1[0-2])$/', $period, $parts) !== 1) {
            throw new StockRuleViolation("Period [{$period}] is not a month in the format YYYY-MM.");
        }

        $start = CarbonImmutable::create((int) $parts[1], (int) $parts[2], 1)->startOfDay();

        return [$start, $start->endOfMonth()->startOfDay()];
    }

    /**
     * The month before the one containing $today.
     */
    public static function previousPeriod(?CarbonImmutable $today = null): string
    {
        return ($today ?? CarbonImmutable::today())->startOfMonth()->subMonth()->format('Y-m');
    }

    /**
     * Closes one warehouse for the period.
     *
     * @throws StockRuleViolation when the period has not ended, is already closed, or the closing journal cannot be posted
     */
    public function close(string $warehouseId, string $period, ?string $userId): InventoryPeriodClosing
    {
        [$start, $end] = self::bounds($period);

        if ($end->greaterThan(CarbonImmutable::today())) {
            throw new StockRuleViolation("Period {$period} has not ended yet and cannot be closed.");
        }

        return DB::transaction(function () use ($warehouseId, $period, $userId, $start, $end): InventoryPeriodClosing {
            /** @var Warehouse $warehouse */
            $warehouse = Warehouse::query()->whereKey($warehouseId)->lockForUpdate()->firstOrFail();
            $tenantId = (string) $warehouse->tenant_id;
            $closing = InventoryPeriodClosing::query()->where('warehouse_id', $warehouse->id)->where('period', $period)->lockForUpdate()->first();

            if ($closing !== null && $closing->isClosed()) {
                throw new StockRuleViolation("Inventory period {$period} of warehouse [{$warehouse->name}] is already closed.");
            }

            $before = $closing?->toArray();
            $version = $closing === null ? 1 : $closing->version + 1;

            if ($closing === null) {
                $closing = new InventoryPeriodClosing(['tenant_id' => $tenantId, 'warehouse_id' => $warehouse->id, 'period' => $period]);
            } else {
                InventoryPeriodClosingLine::query()->where('inventory_period_closing_id', $closing->id)->forceDelete();
            }

            $lines = $this->valueWarehouse($warehouse);
            $quantity = '0';
            $valuation = '0';

            foreach ($lines as $line) {
                $quantity = Decimal::add($quantity, $line['quantity_on_hand']);
                $valuation = Decimal::add($valuation, $line['total_valuation']);
            }

            $closing->forceFill([
                'company_id' => $warehouse->company_id,
                'period_start' => $start->toDateString(),
                'period_end' => $end->toDateString(),
                'status' => InventoryPeriodClosing::CLOSED,
                'accounting_standard' => InventoryClosingAccounts::standardOf($tenantId),
                'items_count' => count($lines),
                'total_quantity' => Decimal::quantity($quantity),
                'total_valuation' => Decimal::money($valuation),
                'gl_inventory_balance' => null,
                'gl_adjustment' => '0.00',
                'version' => $version,
                'closed_by' => $this->uuidOrNull($userId),
                'closed_at' => Carbon::now(),
                'reopened_by' => null,
                'reopened_at' => null,
                'reopen_reason' => null,
            ])->save();

            foreach ($lines as $line) {
                InventoryPeriodClosingLine::create($line + ['tenant_id' => $tenantId, 'inventory_period_closing_id' => $closing->id]);
            }

            $this->reconcileLedger($closing);

            $this->audit->record(
                action: 'closed',
                model: $closing,
                payloadBefore: $before,
                payloadAfter: $closing->refresh()->toArray(),
                moduleCode: self::MODULE_CODE,
            );

            return $closing;
        });
    }

    /**
     * Closes every active, non virtual warehouse that is not closed yet for the period; returns the closings made. Warehouses that
     * fail are not skipped silently: the first failure aborts the run, the ones already closed stay closed.
     *
     * @return list<InventoryPeriodClosing>
     */
    public function closeAll(string $period, ?string $userId): array
    {
        self::bounds($period);

        $closed = [];
        $already = InventoryPeriodClosing::query()->where('period', $period)->where('status', InventoryPeriodClosing::CLOSED)->pluck('warehouse_id')->all();

        foreach (Warehouse::query()->where('is_active', true)->where('is_virtual', false)->whereNotIn('id', $already)->orderBy('code')->orderBy('id')->get() as $warehouse) {
            $closed[] = $this->close((string) $warehouse->id, $period, $userId);
        }

        return $closed;
    }

    /**
     * Reopens a closed period so that backdated movements and valuation changes can be booked again. Only the latest
     * closed period of the warehouse can be reopened (the later ones were closed on top of it).
     *
     * @throws StockRuleViolation when the period is not closed or a later period of the warehouse is still closed
     */
    public function reopen(InventoryPeriodClosing $closing, string $reason, ?string $userId): InventoryPeriodClosing
    {
        return DB::transaction(function () use ($closing, $reason, $userId): InventoryPeriodClosing {
            $locked = InventoryPeriodClosing::query()->whereKey($closing->id)->lockForUpdate()->firstOrFail();

            if (! $locked->isClosed()) {
                throw new StockRuleViolation("Inventory period {$locked->period} is not closed.");
            }

            $later = InventoryPeriodClosing::query()
                ->where('warehouse_id', $locked->warehouse_id)
                ->where('status', InventoryPeriodClosing::CLOSED)
                ->whereDate('period_end', '>', $locked->period_end)
                ->orderBy('period_end')
                ->value('period');

            if ($later !== null) {
                throw new StockRuleViolation("Period {$later} of the same warehouse is closed after {$locked->period}: reopen it first.");
            }

            $before = $locked->toArray();

            $locked->forceFill([
                'status' => InventoryPeriodClosing::REOPENED,
                'reopened_by' => $this->uuidOrNull($userId),
                'reopened_at' => Carbon::now(),
                'reopen_reason' => $reason,
            ])->save();

            $this->audit->record(
                action: 'reopened',
                model: $locked,
                payloadBefore: $before,
                payloadAfter: $locked->refresh()->toArray(),
                moduleCode: self::MODULE_CODE,
            );

            return $locked;
        });
    }

    /**
     * The valuation lines of a warehouse: one per item with stock there, from a fresh valuation snapshot.
     *
     * @return list<array{stock_item_id: string, snapshot_id: string, valuation_method: string, quantity_on_hand: string, unit_cost: string, total_valuation: string}>
     */
    private function valueWarehouse(Warehouse $warehouse): array
    {
        $itemIds = StockQuant::query()
            ->whereHas('bin.rack.aisle.zone', static fn ($zone) => $zone->where('warehouse_id', $warehouse->id))
            ->where('quantity_on_hand', '<>', 0)
            ->distinct()
            ->pluck('stock_item_id')
            ->all();

        $lines = [];

        foreach (StockItem::query()->whereIn('id', $itemIds)->orderBy('sku')->orderBy('id')->get() as $item) {
            $snapshot = $this->valuation->capturePeriodicSnapshot($item, (string) $warehouse->id);

            $lines[] = [
                'stock_item_id' => (string) $item->id,
                'snapshot_id' => (string) $snapshot->id,
                'valuation_method' => (string) $snapshot->valuation_method,
                'quantity_on_hand' => Decimal::quantity((string) $snapshot->quantity_on_hand),
                'unit_cost' => Decimal::unitCost((string) $snapshot->unit_cost),
                'total_valuation' => Decimal::money((string) $snapshot->total_valuation),
            ];
        }

        return $lines;
    }

    /**
     * Once every active warehouse of the tenant is closed for the period, posts the difference between the valuation of
     * the closings and the ledger balance of the inventory accounts as of the period end.
     */
    private function reconcileLedger(InventoryPeriodClosing $closing): void
    {
        $tenantId = (string) $closing->tenant_id;
        $closings = InventoryPeriodClosing::query()->where('period', $closing->period)->where('status', InventoryPeriodClosing::CLOSED)->get()->keyBy('warehouse_id');
        $closings->put((string) $closing->warehouse_id, $closing);
        $pending = Warehouse::query()->where('is_active', true)->where('is_virtual', false)->whereNotIn('id', $closings->keys()->all())->exists();

        if ($pending) {
            return;
        }

        $accounts = InventoryClosingAccounts::forTenant($tenantId);
        $inventoryAccountId = $this->ledger->ensureAccount($tenantId, $accounts['inventory']['code'], $accounts['inventory']['name'], $accounts['inventory']['type'], $accounts['inventory']['balance']);
        $companyId = $closing->company_id !== null ? (string) $closing->company_id : null;
        $periodEnd = $closing->period_end->toDateString();

        $total = '0';
        foreach ($closings as $each) {
            $total = Decimal::add($total, (string) $each->total_valuation);
        }

        $balance = Decimal::money($this->ledger->inventoryAccountBalance($tenantId, $companyId, $periodEnd, [$inventoryAccountId]));
        $delta = Decimal::money(Decimal::sub($total, $balance));
        $journalEntryId = null;

        if (! Decimal::isZero($delta)) {
            $journalEntryId = $this->postClosingJournal($closing, $accounts, $inventoryAccountId, $delta, $total, $balance);
        }

        foreach ($closings as $each) {
            $each->forceFill([
                'gl_inventory_balance' => $balance,
                'gl_adjustment' => $delta,
                'journal_entry_id' => $journalEntryId ?? $each->journal_entry_id,
            ])->save();
        }
    }

    /**
     * @param  array{standard: string, inventory: array{code: string, name: string, type: string, balance: string}, gain: array{code: string, name: string, type: string, balance: string}, loss: array{code: string, name: string, type: string, balance: string}}  $accounts
     */
    private function postClosingJournal(InventoryPeriodClosing $closing, array $accounts, string $inventoryAccountId, string $delta, string $total, string $balance): string
    {
        $tenantId = (string) $closing->tenant_id;
        $companyId = $closing->company_id !== null ? (string) $closing->company_id : null;
        $date = $closing->period_end->toDateString();
        $posting = $this->ledger->resolvePostingPeriod($tenantId, $companyId, $date);

        if ($posting === null) {
            throw new StockRuleViolation("The fiscal period for {$date} is closed or locked in the general ledger: the inventory closing journal cannot be posted.");
        }

        $counter = Decimal::isPositive($delta) ? $accounts['gain'] : $accounts['loss'];
        $counterAccountId = $this->ledger->ensureAccount($tenantId, $counter['code'], $counter['name'], $counter['type'], $counter['balance']);
        $description = "Inventory closing {$closing->period}: valuation {$total} against ledger {$balance}";

        $legs = (new JournalLegs)
            ->debit(JournalLegs::ROLE_INVENTORY, $inventoryAccountId, $delta, $description)
            ->credit(JournalLegs::ROLE_VARIANCE, $counterAccountId, $delta, $description)
            ->toArray();

        $revaluation = InventoryRevaluation::create([
            'tenant_id' => $tenantId,
            'company_id' => $closing->company_id,
            'source_type' => 'period_closing',
            'source_id' => $closing->id,
            'status' => 'posted',
            'posting_date' => $posting['posting_date'],
            'total_inventory_delta' => $delta,
            'total_cogs_delta' => '0.00',
            'total_variance_delta' => Decimal::money(Decimal::neg($delta)),
            'lines' => [['period' => $closing->period, 'valuation' => $total, 'ledger_balance' => $balance, 'standard' => $accounts['standard']]],
            'created_by' => $this->uuidOrNull($closing->closed_by),
        ]);

        event(new InventoryRevaluedEvent(
            revaluationId: (string) $revaluation->id,
            sourceType: 'period_closing',
            postingDate: $posting['posting_date'],
            totalInventoryDelta: $delta,
            totalCogsDelta: '0.00',
            legs: $legs,
            tenantId: $tenantId,
            companyId: (string) ($closing->company_id ?? $tenantId),
            description: $description,
            eventId: (string) Str::uuid7(),
        ));

        $journalEntryId = $this->ledger->findJournalEntryId($tenantId, 'inventory_revaluation', (string) $revaluation->id);

        if ($journalEntryId === null) {
            throw new StockRuleViolation('The inventory closing journal was not posted by the general ledger.');
        }

        $revaluation->forceFill(['journal_entry_id' => $journalEntryId])->save();

        return $journalEntryId;
    }

    private function uuidOrNull(?string $value): ?string
    {
        return $value !== null && Str::isUuid($value) ? $value : null;
    }
}
