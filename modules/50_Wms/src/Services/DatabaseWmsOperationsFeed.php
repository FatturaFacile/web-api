<?php

declare(strict_types=1);

namespace Modules\Wms\Services;

use Carbon\Carbon;
use Carbon\CarbonInterface;
use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Contracts\WmsOperationsFeed;

/**
 * Reads the tables of the inventory, goods receiving, supplier portal and transfer data for the WMS dashboard. Read-only; a table
 * of a module that is not installed simply contributes nothing. Quantities are exact decimal strings, dates ISO 8601.
 */
final class DatabaseWmsOperationsFeed implements WmsOperationsFeed
{
    /** Statuses of an ASN that is on its way (submitted) or being received. */
    private const array AsnOpen = ['SUBMITTED', 'RECEIVING'];

    /** Statuses of a goods receipt that has not been posted yet. */
    private const array ReceiptOpen = ['draft', 'pending_tolerance_approval', 'in_quality_inspection'];

    /** Statuses of a transfer order with goods on the road. */
    private const array TransferOpen = ['in_transit', 'partially_received'];

    public function stockAlerts(string $tenantId, ?string $warehouseId, CarbonInterface $now, int $expiryHorizonDays, int $limit): array
    {
        $low = $this->lowStock($tenantId, $warehouseId);
        $expiring = $this->expiringLots($tenantId, $warehouseId, $now, $expiryHorizonDays);
        $quarantined = $this->quarantined($tenantId, $warehouseId);

        return [
            'totals' => [
                'low_stock' => count($low),
                'critical' => count(array_filter($low, static fn (array $row): bool => $row['level'] === 'critical')),
                'expiring_lots' => count(array_filter($expiring, static fn (array $row): bool => $row['days_left'] >= 0)),
                'expired_lots' => count(array_filter($expiring, static fn (array $row): bool => $row['days_left'] < 0)),
                'quarantined' => count($quarantined),
            ],
            'low_stock' => array_slice($low, 0, $limit),
            'expiring_lots' => array_slice($expiring, 0, $limit),
            'quarantined' => array_slice($quarantined, 0, $limit),
        ];
    }

    public function inboundQueue(string $tenantId, ?string $warehouseId, CarbonInterface $now, int $horizonDays, int $limit): array
    {
        $asns = $this->asns($tenantId, $now, $horizonDays);
        $receipts = $this->receipts($tenantId, $warehouseId);
        $transfers = $this->transfers($tenantId, $warehouseId);

        return [
            'totals' => [
                'asns' => count($asns),
                'asns_overdue' => count(array_filter($asns, static fn (array $row): bool => $row['is_overdue'])),
                'receipts' => count($receipts),
                'in_transit' => count($transfers),
                'units_in_transit' => $this->unitsInTransit($tenantId, $warehouseId),
            ],
            'asns' => array_slice($asns, 0, $limit),
            'receipts' => array_slice($receipts, 0, $limit),
            'in_transit' => array_slice($transfers, 0, $limit),
        ];
    }

    /**
     * Items whose available stock (on hand less reserved, quarantine excluded) is at or under the reorder point of a rule.
     *
     * @return list<array<string, mixed>>
     */
    private function lowStock(string $tenantId, ?string $warehouseId): array
    {
        if (! Schema::hasTable('stock_reorder_rules')) {
            return [];
        }

        $rules = DB::table('stock_reorder_rules as r')
            ->join('stock_items as i', 'i.id', '=', 'r.stock_item_id')
            ->where('r.tenant_id', $tenantId)
            ->whereNull('r.deleted_at')
            ->whereNull('i.deleted_at')
            ->when($warehouseId !== null, static fn (Builder $query) => $query->where('r.warehouse_id', $warehouseId))
            ->get(['r.warehouse_id', 'r.stock_item_id', 'r.reorder_point', 'r.min_stock_level', 'i.sku', 'i.name']);

        if ($rules->isEmpty()) {
            return [];
        }

        $available = [];

        foreach ($this->quants($tenantId, $warehouseId)
            ->where(static fn (Builder $query) => $query->whereNull('b.bin_type')->orWhere('b.bin_type', '!=', 'quarantine'))
            ->where(static fn (Builder $query) => $query->whereNull('l.id')->orWhere('l.is_quarantined', false))
            ->whereIn('q.stock_item_id', $rules->pluck('stock_item_id')->unique()->all())
            ->groupBy('z.warehouse_id', 'q.stock_item_id')
            ->get(['z.warehouse_id', 'q.stock_item_id', DB::raw('SUM(q.quantity_on_hand) as on_hand'), DB::raw('SUM(q.quantity_reserved) as reserved')]) as $row) {
            $available[$row->warehouse_id.'|'.$row->stock_item_id] = Quantity::sub((string) $row->on_hand, (string) $row->reserved);
        }

        $warehouses = DB::table('warehouses')->where('tenant_id', $tenantId)->pluck('name', 'id');
        $rows = [];

        foreach ($rules as $rule) {
            $stock = $available[$rule->warehouse_id.'|'.$rule->stock_item_id] ?? '0.0000';

            if (Quantity::compare($stock, (string) $rule->reorder_point) > 0) {
                continue;
            }

            $rows[] = [
                'stock_item_id' => (string) $rule->stock_item_id,
                'sku' => (string) $rule->sku,
                'name' => (string) $rule->name,
                'warehouse_id' => (string) $rule->warehouse_id,
                'warehouse_name' => $warehouses->get($rule->warehouse_id),
                'available' => $stock,
                'reorder_point' => Quantity::of((string) $rule->reorder_point),
                'min_stock_level' => Quantity::of((string) $rule->min_stock_level),
                'level' => Quantity::compare($stock, (string) $rule->min_stock_level) <= 0 ? 'critical' : 'low',
            ];
        }

        usort($rows, static fn (array $a, array $b): int => [$a['level'] === 'critical' ? 0 : 1, Quantity::compare($a['available'], $b['available']), $a['sku']] <=> [$b['level'] === 'critical' ? 0 : 1, 0, $b['sku']]);

        return $rows;
    }

    /**
     * Lots with stock on hand that expire (best-before date when there is no expiration date) within the horizon, expired ones first.
     *
     * @return list<array<string, mixed>>
     */
    private function expiringLots(string $tenantId, ?string $warehouseId, CarbonInterface $now, int $horizonDays): array
    {
        $limit = $now->copy()->startOfDay()->addDays($horizonDays)->toDateString();
        $expiry = 'COALESCE(l.expiration_date, l.best_before_date)';
        $rows = $this->quants($tenantId, $warehouseId)
            ->join('stock_items as i', 'i.id', '=', 'q.stock_item_id')
            ->whereNotNull('q.lot_id')
            ->whereRaw("{$expiry} IS NOT NULL")
            ->whereRaw("{$expiry} <= ?", [$limit])
            ->groupBy('l.id', 'l.lot_number', 'l.expiration_date', 'l.best_before_date', 'l.is_quarantined', 'i.id', 'i.sku', 'i.name')
            ->havingRaw('SUM(q.quantity_on_hand) > 0')
            ->orderByRaw("{$expiry}")
            ->orderBy('i.sku')
            ->get(['l.id as lot_id', 'l.lot_number', DB::raw("{$expiry} as expires_on"), 'l.is_quarantined', 'i.id as stock_item_id', 'i.sku', 'i.name', DB::raw('SUM(q.quantity_on_hand) as quantity')]);
        $today = $now->copy()->startOfDay();

        return $rows->map(static fn (object $row): array => [
            'lot_id' => (string) $row->lot_id,
            'lot_number' => (string) $row->lot_number,
            'stock_item_id' => (string) $row->stock_item_id,
            'sku' => (string) $row->sku,
            'name' => (string) $row->name,
            'expires_on' => substr((string) $row->expires_on, 0, 10),
            'days_left' => (int) round($today->diffInDays(Carbon::parse(substr((string) $row->expires_on, 0, 10))->startOfDay(), false)),
            'quantity' => Quantity::of((string) $row->quantity),
            'is_quarantined' => (bool) $row->is_quarantined,
        ])->all();
    }

    /**
     * Stock in a quarantine bin or in a quarantined lot, by item and lot.
     *
     * @return list<array<string, mixed>>
     */
    private function quarantined(string $tenantId, ?string $warehouseId): array
    {
        $rows = $this->quants($tenantId, $warehouseId)
            ->join('stock_items as i', 'i.id', '=', 'q.stock_item_id')
            ->where(static fn (Builder $query) => $query->where('b.bin_type', 'quarantine')->orWhere('l.is_quarantined', true))
            ->where('q.quantity_on_hand', '>', 0)
            ->orderBy('i.sku')
            ->get(['i.id as stock_item_id', 'i.sku', 'i.name', 'l.id as lot_id', 'l.lot_number', 'l.quarantine_reason', 'l.quarantined_at', 'b.code as bin_code', 'q.quantity_on_hand']);
        $grouped = [];

        foreach ($rows as $row) {
            $key = $row->stock_item_id.'|'.($row->lot_id ?? '');
            $grouped[$key] ??= [
                'stock_item_id' => (string) $row->stock_item_id,
                'sku' => (string) $row->sku,
                'name' => (string) $row->name,
                'lot_id' => $row->lot_id !== null ? (string) $row->lot_id : null,
                'lot_number' => $row->lot_number,
                'reason' => $row->quarantine_reason,
                'since' => $row->quarantined_at !== null ? Carbon::parse((string) $row->quarantined_at)->toIso8601String() : null,
                'bins' => [],
                'quantity' => '0.0000',
            ];
            $grouped[$key]['quantity'] = Quantity::add($grouped[$key]['quantity'], (string) $row->quantity_on_hand);
            $grouped[$key]['bins'] = array_values(array_unique([...$grouped[$key]['bins'], (string) $row->bin_code]));
        }

        return array_values($grouped);
    }

    /**
     * Submitted advance shipping notices that are overdue or due within the horizon (an ASN without a date counts as due).
     *
     * @return list<array<string, mixed>>
     */
    private function asns(string $tenantId, CarbonInterface $now, int $horizonDays): array
    {
        if (! Schema::hasTable('sp_asns')) {
            return [];
        }

        $today = $now->copy()->startOfDay();
        $limit = $today->copy()->addDays($horizonDays)->toDateString();

        return DB::table('sp_asns')
            ->where('tenant_id', $tenantId)
            ->whereNull('deleted_at')
            ->whereIn('status', self::AsnOpen)
            ->where(static fn (Builder $query) => $query->whereNull('expected_arrival_date')->orWhere('expected_arrival_date', '<=', $limit))
            ->orderByRaw('CASE WHEN expected_arrival_date IS NULL THEN 1 ELSE 0 END')
            ->orderBy('expected_arrival_date')
            ->orderBy('asn_number')
            ->get(['id', 'asn_number', 'supplier_ddt_number', 'carrier_name', 'tracking_number', 'expected_arrival_date', 'packages_count', 'status'])
            ->map(static fn (object $row): array => [
                'id' => (string) $row->id,
                'asn_number' => (string) $row->asn_number,
                'supplier_ddt_number' => (string) $row->supplier_ddt_number,
                'carrier_name' => $row->carrier_name,
                'tracking_number' => $row->tracking_number,
                'expected_arrival_date' => $row->expected_arrival_date !== null ? substr((string) $row->expected_arrival_date, 0, 10) : null,
                'packages_count' => $row->packages_count !== null ? (int) $row->packages_count : null,
                'status' => strtolower((string) $row->status),
                'is_overdue' => $row->expected_arrival_date !== null && substr((string) $row->expected_arrival_date, 0, 10) < $today->toDateString(),
            ])->all();
    }

    /**
     * Goods receipts waiting to be posted (draft, awaiting tolerance approval or quality inspection).
     *
     * @return list<array<string, mixed>>
     */
    private function receipts(string $tenantId, ?string $warehouseId): array
    {
        if (! Schema::hasTable('goods_receiving_receipts')) {
            return [];
        }

        return DB::table('goods_receiving_receipts')
            ->where('tenant_id', $tenantId)
            ->whereNull('deleted_at')
            ->whereIn('status', self::ReceiptOpen)
            ->when($warehouseId !== null, static fn (Builder $query) => $query->where(static fn (Builder $inner) => $inner->where('warehouse_id', $warehouseId)->orWhereNull('warehouse_id')))
            ->orderBy('physical_arrival_date')
            ->orderBy('receipt_number')
            ->get(['id', 'receipt_number', 'status', 'physical_arrival_date', 'package_count', 'carrier_name'])
            ->map(static fn (object $row): array => [
                'id' => (string) $row->id,
                'receipt_number' => (string) $row->receipt_number,
                'status' => (string) $row->status,
                'arrival_date' => substr((string) $row->physical_arrival_date, 0, 10),
                'package_count' => (int) $row->package_count,
                'carrier_name' => $row->carrier_name,
            ])->all();
    }

    /**
     * Stock transfers with goods on the road, towards the warehouse when one is given.
     *
     * @return list<array<string, mixed>>
     */
    private function transfers(string $tenantId, ?string $warehouseId): array
    {
        if (! Schema::hasTable('transfer_orders')) {
            return [];
        }

        $names = DB::table('warehouses')->where('tenant_id', $tenantId)->pluck('name', 'id');

        return DB::table('transfer_orders')
            ->where('tenant_id', $tenantId)
            ->whereNull('deleted_at')
            ->whereIn('status', self::TransferOpen)
            ->when($warehouseId !== null, static fn (Builder $query) => $query->where('destination_warehouse_id', $warehouseId))
            ->orderBy('shipped_at')
            ->orderBy('transfer_number')
            ->get(['id', 'transfer_number', 'status', 'source_warehouse_id', 'destination_warehouse_id', 'shipped_at'])
            ->map(static fn (object $row): array => [
                'id' => (string) $row->id,
                'transfer_number' => (string) $row->transfer_number,
                'status' => (string) $row->status,
                'source_warehouse' => $names->get($row->source_warehouse_id),
                'destination_warehouse' => $names->get($row->destination_warehouse_id),
                'shipped_at' => $row->shipped_at !== null ? Carbon::parse((string) $row->shipped_at)->toIso8601String() : null,
            ])->all();
    }

    /**
     * Load units that sit in a transit state.
     */
    private function unitsInTransit(string $tenantId, ?string $warehouseId): int
    {
        if (! Schema::hasTable('wms_load_units')) {
            return 0;
        }

        return DB::table('wms_load_units')
            ->where('tenant_id', $tenantId)
            ->whereNull('deleted_at')
            ->where('status', 'in_transit')
            ->when($warehouseId !== null, static fn (Builder $query) => $query->where('warehouse_id', $warehouseId))
            ->count();
    }

    /**
     * Stock quants of the company with their bin, zone (warehouse) and lot.
     */
    private function quants(string $tenantId, ?string $warehouseId): Builder
    {
        return DB::table('stock_quants as q')
            ->join('warehouse_bins as b', 'b.id', '=', 'q.warehouse_bin_id')
            ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
            ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
            ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
            ->leftJoin('stock_lots as l', 'l.id', '=', 'q.lot_id')
            ->where('q.tenant_id', $tenantId)
            ->whereNull('q.deleted_at')
            ->whereNull('b.deleted_at')
            ->when($warehouseId !== null, static fn (Builder $query) => $query->where('z.warehouse_id', $warehouseId));
    }
}
