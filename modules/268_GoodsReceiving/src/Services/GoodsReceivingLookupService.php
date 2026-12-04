<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use Illuminate\Database\Eloquent\Builder;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Procurement\Models\Supplier;

/**
 * Small lookups of the receiving workbench: warehouses, storage locations of a warehouse, suppliers and stock items.
 */
final class GoodsReceivingLookupService
{
    private const int Limit = 25;

    /**
     * @return list<array{id: string, code: string, name: string}>
     */
    public function warehouses(): array
    {
        return Warehouse::query()->where('is_active', true)->orderBy('code')->get(['id', 'code', 'name'])
            ->map(static fn (Warehouse $warehouse): array => ['id' => (string) $warehouse->id, 'code' => (string) $warehouse->code, 'name' => (string) $warehouse->name])
            ->values()->all();
    }

    /**
     * @return list<array{id: string, code: string, path: string, zone_type: string|null, is_quarantine: bool}>
     */
    public function locations(string $warehouseId): array
    {
        return WarehouseBin::query()
            ->with('rack.aisle.zone')
            ->whereHas('rack.aisle.zone', static fn (Builder $zone) => $zone->where('warehouse_id', $warehouseId))
            ->orderBy('code')
            ->limit(1000)
            ->get()
            ->map(static function (WarehouseBin $bin): array {
                $zone = $bin->rack?->aisle?->zone;
                $type = $zone?->zone_type !== null ? (string) $zone->zone_type : null;

                return [
                    'id' => (string) $bin->id,
                    'code' => (string) $bin->code,
                    'path' => (string) ($bin->full_path_code ?? $bin->code),
                    'zone_type' => $type,
                    'is_quarantine' => $type === 'quarantine',
                ];
            })
            ->values()->all();
    }

    /**
     * @return list<array{id: string, code: string, name: string}>
     */
    public function suppliers(?string $query): array
    {
        $like = '%'.mb_strtolower(trim((string) $query)).'%';

        return Supplier::query()
            ->when(trim((string) $query) !== '', static fn (Builder $builder) => $builder->where(static fn (Builder $group) => $group->whereRaw('LOWER(company_name) LIKE ?', [$like])->orWhereRaw('LOWER(supplier_code) LIKE ?', [$like])))
            ->orderBy('company_name')->limit(self::Limit)->get(['id', 'supplier_code', 'company_name'])
            ->map(static fn (Supplier $supplier): array => ['id' => (string) $supplier->id, 'code' => (string) $supplier->supplier_code, 'name' => (string) $supplier->company_name])
            ->values()->all();
    }

    /**
     * @return list<array{id: string, sku: string, name: string, barcode: string|null}>
     */
    public function items(?string $query): array
    {
        $like = '%'.mb_strtolower(trim((string) $query)).'%';

        return StockItem::query()
            ->when(trim((string) $query) !== '', static fn (Builder $builder) => $builder->where(static fn (Builder $group) => $group->whereRaw('LOWER(sku) LIKE ?', [$like])->orWhereRaw('LOWER(name) LIKE ?', [$like])->orWhere('barcode_ean13', trim((string) $query))->orWhere('barcode_custom', trim((string) $query))))
            ->orderBy('sku')->limit(self::Limit)->get(['id', 'sku', 'name', 'barcode_ean13', 'barcode_custom'])
            ->map(static fn (StockItem $item): array => ['id' => (string) $item->id, 'sku' => (string) $item->sku, 'name' => (string) $item->name, 'barcode' => $item->barcode_ean13 ?? $item->barcode_custom])
            ->values()->all();
    }
}
