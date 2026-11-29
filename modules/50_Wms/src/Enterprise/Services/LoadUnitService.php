<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use App\Exceptions\BusinessRuleException;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Contracts\DoubleEntryMovementServiceInterface;
use Modules\Inventory\DTOs\StockTransferDTO;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Enterprise\Enums\LoadUnitStatus;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Models\WmsLoadUnitItem;

/**
 * Operations on load units (LPN / SSCC-18): create, pack and unpack stock, nest and unnest, seal, split, merge and the
 * atomic move of a whole unit with everything nested in it. The stock of a unit stays in the quants of its bin; a move
 * posts one double-entry movement per content line, so the ledger remains the only writer of quantities.
 */
final class LoadUnitService
{
    public const string MOVEMENT_TYPE = 'load_unit_move';

    public function __construct(
        private readonly SsccAllocator $identifiers,
        private readonly LoadUnitMetrics $metrics,
        private readonly LoadUnitPlacementGuard $placement,
        private readonly DoubleEntryMovementServiceInterface $movements,
    ) {}

    /**
     * @param  array<string, mixed>  $data  warehouse_id, container_type, optional lpn, bin_id, dimensions, tare, max weight, hazmat, notes
     */
    public function create(string $tenantId, array $data): WmsLoadUnit
    {
        return DB::transaction(function () use ($tenantId, $data): WmsLoadUnit {
            $type = ContainerType::from((string) ($data['container_type'] ?? ContainerType::EuroPallet->value));
            $footprint = $type->footprint();
            $bin = isset($data['bin_id']) ? $this->bin((string) $data['bin_id']) : null;

            if ($bin !== null) {
                $this->assertSameWarehouse($bin, (string) $data['warehouse_id']);
            }

            $unit = WmsLoadUnit::query()->create([
                'tenant_id' => $tenantId,
                'warehouse_id' => $data['warehouse_id'],
                'bin_id' => $bin?->id,
                'lpn' => $data['lpn'] ?? $this->identifiers->nextLpn($tenantId),
                'sscc' => $this->identifiers->nextSscc($tenantId),
                'container_type' => $type->value,
                'status' => LoadUnitStatus::Created->value,
                'tare_weight_kg' => $data['tare_weight_kg'] ?? $type->tareKg(),
                'max_weight_kg' => $data['max_weight_kg'] ?? null,
                'length_cm' => $data['length_cm'] ?? $footprint['length_cm'] ?? null,
                'width_cm' => $data['width_cm'] ?? $footprint['width_cm'] ?? null,
                'height_cm' => $data['height_cm'] ?? null,
                'is_hazmat' => (bool) ($data['is_hazmat'] ?? false),
                'notes' => $data['notes'] ?? null,
            ]);

            return $unit;
        });
    }

    /**
     * Packs a quantity of stock that sits in the bin of the unit and is not yet packed in another unit of that bin.
     */
    public function pack(WmsLoadUnit $unit, string $stockItemId, ?string $lotId, string $quantity): WmsLoadUnit
    {
        return DB::transaction(function () use ($unit, $stockItemId, $lotId, $quantity): WmsLoadUnit {
            $unit = $this->lock($unit);
            $this->assertEditable($unit);
            $quantity = Quantity::of($quantity);

            if (! Quantity::isPositive($quantity)) {
                throw new BusinessRuleException(__('wms_enterprise.errors.quantity_positive'));
            }

            if ($unit->bin_id === null) {
                throw new BusinessRuleException(__('wms_enterprise.errors.unit_without_bin'));
            }

            $free = $this->unpackedInBin((string) $unit->bin_id, $stockItemId, $lotId);

            if (Quantity::compare($free, $quantity) < 0) {
                throw new BusinessRuleException(__('wms_enterprise.errors.stock_not_available', ['available' => $free, 'required' => $quantity]));
            }

            $line = $this->line($unit, $stockItemId, $lotId);
            $line = $line ?? new WmsLoadUnitItem(['tenant_id' => $unit->tenant_id, 'load_unit_id' => $unit->id, 'stock_item_id' => $stockItemId, 'lot_id' => $lotId, 'quantity' => '0']);
            $line->quantity = Quantity::add((string) $line->quantity, $quantity);
            $line->save();

            if ($unit->max_weight_kg !== null && Quantity::compare($this->metrics->rollup($unit)['gross_weight_kg'], (string) $unit->max_weight_kg) > 0) {
                throw new BusinessRuleException(__('wms_enterprise.errors.unit_overweight', ['max' => (string) $unit->max_weight_kg]));
            }

            if ($unit->status === LoadUnitStatus::Created->value) {
                $unit->update(['status' => LoadUnitStatus::Open->value]);
            }

            return $unit->refresh();
        });
    }

    public function unpack(WmsLoadUnit $unit, string $stockItemId, ?string $lotId, string $quantity): WmsLoadUnit
    {
        return DB::transaction(function () use ($unit, $stockItemId, $lotId, $quantity): WmsLoadUnit {
            $unit = $this->lock($unit);
            $this->assertEditable($unit);
            $quantity = Quantity::of($quantity);
            $line = $this->line($unit, $stockItemId, $lotId);

            if ($line === null || Quantity::compare((string) $line->quantity, $quantity) < 0 || ! Quantity::isPositive($quantity)) {
                throw new BusinessRuleException(__('wms_enterprise.errors.unpack_exceeds'));
            }

            $remaining = Quantity::sub((string) $line->quantity, $quantity);

            if (Quantity::isZero($remaining)) {
                $line->delete();
            } else {
                $line->update(['quantity' => $remaining]);
            }

            return $unit->refresh();
        });
    }

    /**
     * Puts a unit inside a carrier unit (a pallet that holds cartons). Both must sit in the same bin; the nesting may not
     * loop and a carton cannot hold anything.
     */
    public function nest(WmsLoadUnit $child, WmsLoadUnit $parent): WmsLoadUnit
    {
        return DB::transaction(function () use ($child, $parent): WmsLoadUnit {
            $child = $this->lock($child);
            $parent = $this->lock($parent);
            $this->assertEditable($child);
            $this->assertEditable($parent);

            if ((string) $child->id === (string) $parent->id || in_array((string) $parent->id, $this->metrics->family($child), true)) {
                throw new BusinessRuleException(__('wms_enterprise.errors.nest_loop'));
            }

            if (! ContainerType::from($parent->container_type)->isCarrier()) {
                throw new BusinessRuleException(__('wms_enterprise.errors.parent_not_carrier', ['type' => $parent->container_type]));
            }

            if ((string) $child->warehouse_id !== (string) $parent->warehouse_id || $child->bin_id === null || (string) $child->bin_id !== (string) $parent->bin_id) {
                throw new BusinessRuleException(__('wms_enterprise.errors.nest_same_bin'));
            }

            $child->update(['parent_load_unit_id' => $parent->id]);

            if ($parent->status === LoadUnitStatus::Created->value) {
                $parent->update(['status' => LoadUnitStatus::Open->value]);
            }

            return $child->refresh();
        });
    }

    public function unnest(WmsLoadUnit $child): WmsLoadUnit
    {
        $child = $this->lock($child);
        $this->assertEditable($child);
        $child->update(['parent_load_unit_id' => null]);

        return $child->refresh();
    }

    public function seal(WmsLoadUnit $unit, ?string $sealNumber): WmsLoadUnit
    {
        return DB::transaction(function () use ($unit, $sealNumber): WmsLoadUnit {
            $unit = $this->lock($unit);

            if (! in_array($unit->status, [LoadUnitStatus::Open->value, LoadUnitStatus::Stored->value], true) || $this->metrics->rollup($unit)['item_lines'] === 0) {
                throw new BusinessRuleException(__('wms_enterprise.errors.seal_needs_content'));
            }

            $unit->update(['status' => LoadUnitStatus::Sealed->value, 'seal_number' => $sealNumber, 'sealed_at' => Carbon::now()]);

            return $unit->refresh();
        });
    }

    public function reopen(WmsLoadUnit $unit): WmsLoadUnit
    {
        $unit = $this->lock($unit);

        if ($unit->status !== LoadUnitStatus::Sealed->value) {
            throw new BusinessRuleException(__('wms_enterprise.errors.status_not_allowed', ['status' => $unit->status]));
        }

        $unit->update(['status' => LoadUnitStatus::Open->value, 'sealed_at' => null, 'seal_number' => null]);

        return $unit->refresh();
    }

    public function markDamaged(WmsLoadUnit $unit, ?string $notes): WmsLoadUnit
    {
        $unit = $this->lock($unit);
        $this->assertNotTerminal($unit);
        $unit->update(['status' => LoadUnitStatus::Damaged->value, 'notes' => $notes ?? $unit->notes]);

        return $unit->refresh();
    }

    /**
     * Moves the unit and every unit nested in it to a bin, as one transaction: one ledger movement per content line,
     * then the new location of all of them. The destination must accept the whole load (see LoadUnitPlacementGuard).
     */
    public function move(WmsLoadUnit $unit, WarehouseBin $destination, ?string $userId): WmsLoadUnit
    {
        return DB::transaction(function () use ($unit, $destination, $userId): WmsLoadUnit {
            $unit = $this->lock($unit);
            $this->assertNotTerminal($unit);

            if ($unit->parent_load_unit_id !== null) {
                throw new BusinessRuleException(__('wms_enterprise.errors.move_nested'));
            }

            if ($unit->bin_id === null) {
                throw new BusinessRuleException(__('wms_enterprise.errors.unit_without_bin'));
            }

            if ((string) $unit->bin_id === (string) $destination->id) {
                return $unit;
            }

            $rejection = $this->placement->rejection($unit, $destination);

            if ($rejection !== null) {
                throw new BusinessRuleException(__('wms_enterprise.errors.'.$rejection['key'], $rejection['replace']));
            }

            $family = $this->metrics->family($unit);

            foreach (WmsLoadUnitItem::query()->whereIn('load_unit_id', $family)->get() as $line) {
                $this->movements->executeTransfer(new StockTransferDTO(
                    stockItemId: (string) $line->stock_item_id,
                    sourceBinId: (string) $unit->bin_id,
                    destinationBinId: (string) $destination->id,
                    quantity: (float) $line->quantity,
                    movementType: self::MOVEMENT_TYPE,
                    lotId: $line->lot_id !== null ? (string) $line->lot_id : null,
                    originDocumentType: 'wms_load_unit',
                    originDocumentId: (string) $unit->id,
                    userId: $userId,
                ));
            }

            $status = $this->statusAtBin($destination, $unit->status);
            WmsLoadUnit::query()->whereIn('id', $family)->update(['bin_id' => $destination->id]);
            WmsLoadUnit::query()->whereIn('id', $family)->whereIn('status', [LoadUnitStatus::Created->value, LoadUnitStatus::Open->value, LoadUnitStatus::Stored->value, LoadUnitStatus::InTransit->value, LoadUnitStatus::Staged->value, LoadUnitStatus::Sealed->value])->update(['status' => $status]);

            return $unit->refresh();
        });
    }

    /**
     * Splits quantities off a unit into a new unit of the same bin and parent.
     *
     * @param  list<array{stock_item_id: string, lot_id?: ?string, quantity: string}>  $lines
     * @param  array<string, mixed>  $data  Overrides of the new unit (container_type, dimensions...).
     */
    public function split(WmsLoadUnit $source, array $lines, array $data = []): WmsLoadUnit
    {
        return DB::transaction(function () use ($source, $lines, $data): WmsLoadUnit {
            $source = $this->lock($source);
            $this->assertEditable($source);

            $new = $this->create((string) $source->tenant_id, [
                ...$data,
                'warehouse_id' => $source->warehouse_id,
                'bin_id' => $source->bin_id,
            ]);
            $new->update(['parent_load_unit_id' => $source->parent_load_unit_id, 'is_hazmat' => $source->is_hazmat]);

            foreach ($lines as $line) {
                $lotId = $line['lot_id'] ?? null;
                $this->unpack($source, $line['stock_item_id'], $lotId, $line['quantity']);
                $this->pack($new, $line['stock_item_id'], $lotId, $line['quantity']);
            }

            return $new->refresh();
        });
    }

    /**
     * Merges the source unit into the target: content lines add up, nested units follow, the source is consumed.
     */
    public function merge(WmsLoadUnit $source, WmsLoadUnit $target): WmsLoadUnit
    {
        return DB::transaction(function () use ($source, $target): WmsLoadUnit {
            $source = $this->lock($source);
            $target = $this->lock($target);
            $this->assertEditable($source);
            $this->assertEditable($target);

            if ((string) $source->id === (string) $target->id || in_array((string) $target->id, $this->metrics->family($source), true)) {
                throw new BusinessRuleException(__('wms_enterprise.errors.nest_loop'));
            }

            if ($source->bin_id === null || (string) $source->bin_id !== (string) $target->bin_id) {
                throw new BusinessRuleException(__('wms_enterprise.errors.merge_same_bin'));
            }

            foreach (WmsLoadUnitItem::query()->where('load_unit_id', $source->id)->get() as $line) {
                $existing = $this->line($target, (string) $line->stock_item_id, $line->lot_id !== null ? (string) $line->lot_id : null);

                if ($existing !== null) {
                    $existing->update(['quantity' => Quantity::add((string) $existing->quantity, (string) $line->quantity)]);
                    $line->delete();
                } else {
                    $line->update(['load_unit_id' => $target->id]);
                }
            }

            WmsLoadUnit::query()->where('parent_load_unit_id', $source->id)->update(['parent_load_unit_id' => $target->id]);
            $source->update(['status' => LoadUnitStatus::Consumed->value, 'bin_id' => null, 'parent_load_unit_id' => null]);

            if ($target->status === LoadUnitStatus::Created->value) {
                $target->update(['status' => LoadUnitStatus::Open->value]);
            }

            return $target->refresh();
        });
    }

    /**
     * Deletes an empty unit that is not nested and holds nothing.
     */
    public function delete(WmsLoadUnit $unit): void
    {
        $unit = $this->lock($unit);

        if (WmsLoadUnitItem::query()->where('load_unit_id', $unit->id)->exists() || WmsLoadUnit::query()->where('parent_load_unit_id', $unit->id)->exists() || in_array($unit->status, [LoadUnitStatus::Staged->value, LoadUnitStatus::Shipped->value], true)) {
            throw new BusinessRuleException(__('wms_enterprise.errors.delete_not_empty'));
        }

        $unit->delete();
    }

    /**
     * The unit with its content and the units nested in it, as a tree with the rolled-up weights.
     *
     * @return array<string, mixed>
     */
    public function tree(WmsLoadUnit $unit): array
    {
        $unit->loadMissing(['bin:id,code,barcode', 'items.item:id,sku,name,uom', 'items.lot:id,lot_number']);
        $children = WmsLoadUnit::query()->where('parent_load_unit_id', $unit->id)->orderBy('lpn')->get();

        return [
            'id' => (string) $unit->id,
            'lpn' => $unit->lpn,
            'sscc' => $unit->sscc,
            'container_type' => $unit->container_type,
            'status' => $unit->status,
            'bin' => $unit->bin !== null ? ['id' => (string) $unit->bin->id, 'code' => $unit->bin->code, 'barcode' => $unit->bin->barcode] : null,
            'metrics' => $this->metrics->rollup($unit),
            'items' => $unit->items->map(static fn (WmsLoadUnitItem $line): array => [
                'stock_item_id' => (string) $line->stock_item_id,
                'sku' => $line->item?->sku,
                'name' => $line->item?->name,
                'lot_id' => $line->lot_id,
                'lot_number' => $line->lot?->lot_number,
                'quantity' => (string) $line->quantity,
            ])->all(),
            'children' => $children->map(fn (WmsLoadUnit $child): array => $this->tree($child))->all(),
        ];
    }

    private function statusAtBin(WarehouseBin $bin, string $current): string
    {
        return match ((string) $bin->bin_type) {
            'staging', 'shipping' => LoadUnitStatus::Staged->value,
            'transit' => LoadUnitStatus::InTransit->value,
            default => in_array($current, [LoadUnitStatus::Sealed->value, LoadUnitStatus::Damaged->value], true) ? $current : LoadUnitStatus::Stored->value,
        };
    }

    private function unpackedInBin(string $binId, string $stockItemId, ?string $lotId): string
    {
        $onHand = (string) StockQuant::query()
            ->where('warehouse_bin_id', $binId)
            ->where('stock_item_id', $stockItemId)
            ->when($lotId !== null, static fn ($query) => $query->where('lot_id', $lotId), static fn ($query) => $query->whereNull('lot_id'))
            ->sum('quantity_on_hand');
        $packed = (string) WmsLoadUnitItem::query()
            ->whereIn('load_unit_id', WmsLoadUnit::query()->where('bin_id', $binId)->select('id'))
            ->where('stock_item_id', $stockItemId)
            ->when($lotId !== null, static fn ($query) => $query->where('lot_id', $lotId), static fn ($query) => $query->whereNull('lot_id'))
            ->sum('quantity');

        return Quantity::max(Quantity::sub($onHand, $packed), '0');
    }

    private function line(WmsLoadUnit $unit, string $stockItemId, ?string $lotId): ?WmsLoadUnitItem
    {
        return WmsLoadUnitItem::query()
            ->where('load_unit_id', $unit->id)
            ->where('stock_item_id', $stockItemId)
            ->when($lotId !== null, static fn ($query) => $query->where('lot_id', $lotId), static fn ($query) => $query->whereNull('lot_id'))
            ->first();
    }

    private function lock(WmsLoadUnit $unit): WmsLoadUnit
    {
        return WmsLoadUnit::query()->whereKey($unit->id)->lockForUpdate()->firstOrFail();
    }

    private function assertEditable(WmsLoadUnit $unit): void
    {
        if (! in_array($unit->status, LoadUnitStatus::editable(), true)) {
            throw new BusinessRuleException(__('wms_enterprise.errors.status_not_allowed', ['status' => $unit->status]));
        }
    }

    private function assertNotTerminal(WmsLoadUnit $unit): void
    {
        if (in_array($unit->status, LoadUnitStatus::terminal(), true)) {
            throw new BusinessRuleException(__('wms_enterprise.errors.status_not_allowed', ['status' => $unit->status]));
        }
    }

    private function bin(string $binId): WarehouseBin
    {
        return WarehouseBin::query()->with('rack.aisle.zone')->findOrFail($binId);
    }

    private function assertSameWarehouse(WarehouseBin $bin, string $warehouseId): void
    {
        Warehouse::query()->findOrFail($warehouseId);

        if ((string) $bin->rack?->aisle?->zone?->warehouse_id !== $warehouseId) {
            throw new BusinessRuleException(__('wms_enterprise.errors.bin_other_warehouse', ['bin' => (string) $bin->code]));
        }
    }
}
