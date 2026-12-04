<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Gateways;

use App\Services\Inventory\StockService;
use Illuminate\Database\Eloquent\Collection;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Models\WarehouseZone;
use Modules\Inventory\Services\LocationTopologyService;
use Modules\WorkshopTireShop\Domain\Contracts\TireBinGateway;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Domain\ValueObjects\BinSlot;
use Modules\WorkshopTireShop\Models\TireDeposit;

/**
 * The tire hotel bins are the bins of the inventory module (warehouse_bins under zones, aisles and racks). Occupancy is counted from the deposits that are
 * in the warehouse; a bin holds max_handling_units sets (the configured default when the bin has none).
 */
final readonly class InventoryBinGateway implements TireBinGateway
{
    /** Bin types a tire set can be put away in. */
    private const array StorageBinTypes = ['storage', 'bulk', 'picking'];

    public function __construct(private LocationTopologyService $topology, private StockService $stock)
    {
    }

    public function bins(): array
    {
        return $this->slots($this->query()->get());
    }

    public function find(string $binId): ?BinSlot
    {
        $bin = $this->query()->whereKey($binId)->first();

        return $bin === null ? null : $this->slot($bin);
    }

    public function allocate(SeasonType $season): ?BinSlot
    {
        $occupancy = $this->occupancy();
        $preferred = array_map('strtoupper', (array) config('workshop_tire_shop.deposit.preferred_zone_codes', []));
        $best = null;
        $bestRank = PHP_INT_MAX;

        foreach ($this->bins() as $index => $slot) {
            if ($slot->isLocked || ($occupancy[$slot->id] ?? 0) >= $slot->capacitySets) {
                continue;
            }

            $rank = (in_array(strtoupper((string) $slot->zoneCode), $preferred, true) ? 0 : 1_000_000) + $index;

            if ($rank < $bestRank) {
                $best = $slot;
                $bestRank = $rank;
            }
        }

        return $best;
    }

    public function hasRoom(string $binId): bool
    {
        $slot = $this->find($binId);

        return $slot !== null && ! $slot->isLocked && ($this->occupancy()[$slot->id] ?? 0) < $slot->capacitySets;
    }

    public function provisionRack(string $zoneCode, int $aisles, int $racks, int $shelves, int $bins): int
    {
        $default = $this->stock->defaultWarehouse();
        $warehouse = $default !== null ? Warehouse::query()->find($default->id) : null;

        if ($warehouse === null || WarehouseZone::query()->where('warehouse_id', $warehouse->id)->where('code', $zoneCode)->exists()) {
            return 0;
        }

        return count($this->topology->bulkGenerate($warehouse, [
            'zone_code' => $zoneCode, 'zone_name' => 'Tire hotel', 'zone_type' => 'storage', 'aisles' => $aisles, 'racks' => $racks, 'shelves' => $shelves,
            'bins' => $bins, 'storage_type' => 'pallet_rack', 'max_handling_units' => (int) config('workshop_tire_shop.deposit.default_bin_capacity_sets', 2),
        ]));
    }

    /**
     * Sets in each bin: the deposits that are still in the warehouse.
     *
     * @return array<string, int>
     */
    public function occupancy(): array
    {
        $counts = [];

        foreach (TireDeposit::query()->whereIn('status', DepositStatus::occupyingValues())->whereNotNull('warehouse_location_bin_id')->get(['warehouse_location_bin_id']) as $deposit) {
            $key = (string) $deposit->warehouse_location_bin_id;
            $counts[$key] = ($counts[$key] ?? 0) + 1;
        }

        return $counts;
    }

    /**
     * @return \Illuminate\Database\Eloquent\Builder<WarehouseBin>
     */
    private function query(): \Illuminate\Database\Eloquent\Builder
    {
        return WarehouseBin::query()->with('rack.aisle.zone')->whereIn('bin_type', self::StorageBinTypes);
    }

    /**
     * @param  Collection<int, WarehouseBin>  $bins
     * @return list<BinSlot>
     */
    private function slots(Collection $bins): array
    {
        $slots = $bins->map(fn (WarehouseBin $bin): BinSlot => $this->slot($bin))->all();

        usort($slots, static fn (BinSlot $a, BinSlot $b): int => [$a->zoneCode, $a->aisleCode, $a->rackCode, $a->shelfCode, $a->code] <=> [$b->zoneCode, $b->aisleCode, $b->rackCode, $b->shelfCode, $b->code]);

        return array_values($slots);
    }

    private function slot(WarehouseBin $bin): BinSlot
    {
        $rack = $bin->rack;
        $aisle = $rack?->aisle;
        $zone = $aisle?->zone;

        return new BinSlot(
            (string) $bin->id,
            (string) $bin->code,
            (string) $bin->barcode,
            $zone?->code,
            $aisle?->code,
            $rack?->code,
            $bin->shelf_code,
            max(1, (int) ($bin->max_handling_units ?? config('workshop_tire_shop.deposit.default_bin_capacity_sets', 2))),
            (bool) $bin->is_locked,
            $bin->coord_x !== null ? (float) $bin->coord_x : null,
            $bin->coord_y !== null ? (float) $bin->coord_y : null,
        );
    }
}
