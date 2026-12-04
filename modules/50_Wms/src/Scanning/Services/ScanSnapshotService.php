<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use App\Models\Product;
use Carbon\CarbonImmutable;
use Modules\Inventory\Models\InventoryCountLine;
use Modules\Inventory\Models\InventoryCountSession;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Wms\Contracts\TransferScanGateway;
use Modules\Wms\Scanning\Gs1\AicCode;
use Modules\Wms\Scanning\Gs1\Gs1Catalog;
use Modules\Wms\Scanning\Models\WmsScannerDevice;

/**
 * The master data a terminal downloads to keep scanning without a connection: item barcodes, bins, the GS1 rules, the open
 * pick lines and count sessions and the profile of the device. `since` returns only what changed after the last pull.
 */
final class ScanSnapshotService
{
    public function __construct(
        private readonly TransferScanGateway $transfers,
        private readonly ScanConflictPolicyService $policies,
    ) {}

    /**
     * @param  array{warehouse_id?: ?string, since?: ?string, device_uid?: ?string, limit?: int, offset?: int}  $filters
     * @return array<string, mixed>
     */
    public function pull(string $tenantId, array $filters): array
    {
        $now = CarbonImmutable::now();
        $since = isset($filters['since']) ? CarbonImmutable::parse($filters['since']) : null;
        $warehouseId = $filters['warehouse_id'] ?? null;
        $limit = max(1, min(5000, (int) ($filters['limit'] ?? 1000)));
        $offset = max(0, (int) ($filters['offset'] ?? 0));

        $items = StockItem::query()
            ->when($since !== null, static fn ($query) => $query->where('updated_at', '>=', $since))
            ->orderBy('id')
            ->offset($offset)
            ->limit($limit + 1)
            ->get();
        $hasMore = $items->count() > $limit;
        $items = $items->take($limit);
        $productBarcodes = Product::query()->whereIn('id', $items->pluck('product_id')->filter()->all())->pluck('barcode', 'id');

        $bins = WarehouseBin::query()
            ->with('rack.aisle.zone')
            ->when($warehouseId !== null, static fn ($query) => $query->whereHas('rack.aisle.zone', static fn ($zone) => $zone->where('warehouse_id', $warehouseId)))
            ->when($since !== null, static fn ($query) => $query->where('updated_at', '>=', $since))
            ->orderBy('code')
            ->limit(10000)
            ->get();

        $device = isset($filters['device_uid']) ? WmsScannerDevice::query()->with('profile')->where('device_uid', $filters['device_uid'])->first() : null;

        return [
            'server_time' => $now->toIso8601String(),
            'cursor' => $now->toIso8601String(),
            'full' => $since === null,
            'has_more' => $hasMore,
            'next_offset' => $hasMore ? $offset + $limit : null,
            'items' => $items->map(static fn (StockItem $item): array => [
                'id' => (string) $item->id,
                'sku' => $item->sku,
                'name' => $item->name,
                'uom' => $item->uom,
                'tracking_type' => $item->tracking_type,
                'gtin' => $item->barcode_ean13,
                'barcode_custom' => $item->barcode_custom,
                'product_barcode' => $item->product_id !== null ? ($productBarcodes[$item->product_id] ?? null) : null,
            ])->values()->all(),
            'bins' => $bins->map(static fn (WarehouseBin $bin): array => [
                'id' => (string) $bin->id,
                'code' => $bin->code,
                'barcode' => $bin->barcode,
                'warehouse_id' => $bin->rack?->aisle?->zone?->warehouse_id,
                'zone_type' => $bin->rack?->aisle?->zone?->zone_type,
                'bin_type' => $bin->bin_type,
                'is_locked' => (bool) $bin->is_locked,
            ])->values()->all(),
            'gs1_rules' => [
                'near_expiry_days' => (int) config('wms_scanning.near_expiry_days', 30),
                'group_separator_ascii' => 29,
                'internal_roles' => Gs1Catalog::INTERNAL_ROLES,
                'application_identifiers' => collect(Gs1Catalog::all())->map(static fn (array $definition, string $ai): array => ['ai' => $ai] + $definition)->values()->all(),
                // Italian pharmaceutical code: Code 39 "A" + 9 digits, GTIN "380" + AIC + check (EAN-13) or "0380" + AIC + check (GTIN-14).
                'pharma_aic' => ['length' => AicCode::LENGTH, 'code39_prefix' => 'A', 'gtin13_prefix' => Gs1Catalog::PHARMA_GTIN_PREFIX, 'gtin14_prefix' => '0'.Gs1Catalog::PHARMA_GTIN_PREFIX],
            ],
            'sync' => [
                'conflict_policy' => (isset($filters['device_uid']) ? $this->policies->forDevice($tenantId, (string) $filters['device_uid']) : $this->policies->forTenant($tenantId))->value,
            ],
            'tasks' => [
                'pick_lines' => $this->pickLines($warehouseId),
                'count_sessions' => $this->countSessions($warehouseId),
                'transfer_orders' => $this->transfers->openOrders($warehouseId),
            ],
            'device' => $device !== null ? [
                'id' => (string) $device->id,
                'device_uid' => $device->device_uid,
                'vendor_driver' => $device->vendor_driver,
                'warehouse_id' => $device->warehouse_id,
                'profile' => $device->profile !== null ? [
                    'code' => $device->profile->code,
                    'config' => $device->profile->config,
                    'symbologies' => $device->profile->symbologies,
                    'feedback_rules' => $device->profile->feedback_rules,
                    'wedge' => $device->profile->wedge,
                ] : null,
            ] : null,
        ];
    }

    /**
     * Open pick lines, in the order of the route (list, then stop sequence).
     *
     * @return list<array<string, mixed>>
     */
    private function pickLines(?string $warehouseId): array
    {
        return StockPickLine::query()
            ->with(['pickList', 'bin', 'item', 'lot'])
            ->where('status', 'pending')
            ->whereHas('pickList', static fn ($list) => $list->whereNotIn('status', ['completed', 'cancelled', 'shipped'])->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId)))
            ->orderBy('stock_pick_list_id')
            ->orderBy('sequence_number')
            ->limit(500)
            ->get()
            ->map(static fn (StockPickLine $line): array => [
                'pick_line_id' => (string) $line->id,
                'pick_list_id' => (string) $line->stock_pick_list_id,
                'pick_list_number' => $line->pickList?->pick_list_number,
                'sequence' => $line->sequence_number,
                'bin_id' => (string) $line->warehouse_bin_id,
                'bin_code' => $line->bin?->code,
                'bin_barcode' => $line->bin?->barcode,
                'stock_item_id' => (string) $line->stock_item_id,
                'sku' => $line->item?->sku,
                'lot_id' => $line->lot_id,
                'lot_number' => $line->lot?->lot_number,
                'quantity_to_pick' => (string) $line->quantity_to_pick,
            ])->values()->all();
    }

    /**
     * Count sessions in progress with their lines (the system quantity only for sessions that are not blind).
     *
     * @return list<array<string, mixed>>
     */
    private function countSessions(?string $warehouseId): array
    {
        return InventoryCountSession::query()
            ->with(['lines.bin', 'lines.item'])
            ->where('status', 'in_progress')
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->orderBy('id')
            ->limit(20)
            ->get()
            ->map(static fn (InventoryCountSession $session): array => [
                'id' => (string) $session->id,
                'session_number' => $session->session_number,
                'warehouse_id' => $session->warehouse_id,
                'is_blind' => (bool) $session->is_blind,
                'lines' => $session->lines->take(500)->map(static fn (InventoryCountLine $line): array => [
                    'line_id' => (string) $line->id,
                    'bin_code' => $line->bin?->code,
                    'sku' => $line->item?->sku,
                    'lot_id' => $line->lot_id,
                    'system_quantity' => $session->is_blind ? null : (string) $line->system_quantity,
                    'counted_quantity' => $line->counted_quantity !== null ? (string) $line->counted_quantity : null,
                ])->values()->all(),
            ])->values()->all();
    }
}
