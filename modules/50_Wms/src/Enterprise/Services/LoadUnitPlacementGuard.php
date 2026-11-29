<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Services\WarehouseCapacityService;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Enterprise\Enums\LoadUnitStatus;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;

/**
 * Whether a bin can take a load unit: same warehouse, not locked, hazmat permission, number of handling units, weight and
 * the physical footprint. Returns the translation key of the first reason it cannot, or null when it can.
 */
final class LoadUnitPlacementGuard
{
    public function __construct(
        private readonly WarehouseCapacityService $capacity,
        private readonly LoadUnitMetrics $metrics,
    ) {}

    /**
     * @return array{key: string, replace: array<string, string>}|null
     */
    public function rejection(WmsLoadUnit $unit, WarehouseBin $bin): ?array
    {
        $bin->loadMissing('rack.aisle.zone');
        $warehouseId = $bin->rack?->aisle?->zone?->warehouse_id;

        if ($warehouseId === null || (string) $warehouseId !== (string) $unit->warehouse_id) {
            return ['key' => 'bin_other_warehouse', 'replace' => ['bin' => (string) $bin->code]];
        }

        if ($bin->is_locked) {
            return ['key' => 'bin_locked', 'replace' => ['bin' => (string) $bin->code]];
        }

        if ($unit->is_hazmat && ! $bin->is_hazmat_allowed) {
            return ['key' => 'bin_hazmat_forbidden', 'replace' => ['bin' => (string) $bin->code]];
        }

        if ($bin->max_handling_units !== null) {
            $present = WmsLoadUnit::query()
                ->where('bin_id', $bin->id)
                ->whereNull('parent_load_unit_id')
                ->whereNotIn('status', LoadUnitStatus::terminal())
                ->where('id', '!=', $unit->id)
                ->count();

            if ($present + 1 > (int) $bin->max_handling_units) {
                return ['key' => 'bin_units_full', 'replace' => ['bin' => (string) $bin->code, 'max' => (string) $bin->max_handling_units]];
            }
        }

        $rollup = $this->metrics->rollup($unit);

        if ($bin->max_weight_kg !== null) {
            $current = $this->capacity->occupancy([(string) $bin->id])[(string) $bin->id]['weight_kg'] ?? '0';

            if (Quantity::compare(Quantity::add($current, $rollup['gross_weight_kg'], 3), (string) $bin->max_weight_kg) > 0) {
                return ['key' => 'bin_weight_exceeded', 'replace' => ['bin' => (string) $bin->code, 'max' => (string) $bin->max_weight_kg]];
            }
        }

        if ($bin->length_cm !== null && $bin->width_cm !== null && $unit->length_cm !== null && $unit->width_cm !== null) {
            $unitSides = [(float) $unit->length_cm, (float) $unit->width_cm];
            $binSides = [(float) $bin->length_cm, (float) $bin->width_cm];
            sort($unitSides);
            sort($binSides);

            if ($unitSides[0] > $binSides[0] || $unitSides[1] > $binSides[1]) {
                return ['key' => 'bin_footprint_exceeded', 'replace' => ['bin' => (string) $bin->code]];
            }
        }

        if ($bin->height_cm !== null && $unit->height_cm !== null && (float) $unit->height_cm > (float) $bin->height_cm) {
            return ['key' => 'bin_height_exceeded', 'replace' => ['bin' => (string) $bin->code]];
        }

        return null;
    }
}
