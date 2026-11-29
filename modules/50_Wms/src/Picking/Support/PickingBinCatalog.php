<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Support;

use Illuminate\Support\Facades\DB;
use Modules\Wms\Picking\Routing\RouteStop;

/**
 * Read-only lookup of the physical position of bins (zone, aisle, bay, level, coordinates, walk sequence) for the routing
 * and the screens, without touching the inventory models.
 */
final class PickingBinCatalog
{
    /**
     * @param  list<string>  $binIds
     * @return array<string, object{id: string, code: string, bin_type: string, is_locked: int|bool, is_pickable: int|bool|null, warehouse_id: string, zone_id: string, zone_code: string, aisle: string, rack_code: string, bay_number: int|null, level_number: int|null, coord_x: string|float|null, coord_y: string|float|null, coord_z: string|float|null, walk_sequence: int|null, pick_sequence: int|null, barcode: string}>
     */
    public static function forBins(string $tenantId, array $binIds): array
    {
        if ($binIds === []) {
            return [];
        }

        $rows = DB::table('warehouse_bins as b')
            ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
            ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
            ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
            ->where('b.tenant_id', $tenantId)
            ->whereIn('b.id', array_values(array_unique($binIds)))
            ->get([
                'b.id', 'b.code', 'b.barcode', 'b.bin_type', 'b.is_locked', 'b.is_pickable', 'b.bay_number', 'b.level_number',
                'b.coord_x', 'b.coord_y', 'b.coord_z', 'b.walk_sequence', 'b.pick_sequence', 'b.aisle_code',
                'z.id as zone_id', 'z.code as zone_code', 'z.warehouse_id', 'a.code as aisle_physical', 'r.code as rack_code',
            ]);

        $catalog = [];

        foreach ($rows as $row) {
            $row->aisle = (string) ($row->aisle_code ?? $row->aisle_physical);
            $catalog[(string) $row->id] = $row;
        }

        /** @var array<string, object{id: string, code: string, bin_type: string, is_locked: int|bool, is_pickable: int|bool|null, warehouse_id: string, zone_id: string, zone_code: string, aisle: string, rack_code: string, bay_number: int|null, level_number: int|null, coord_x: string|float|null, coord_y: string|float|null, coord_z: string|float|null, walk_sequence: int|null, pick_sequence: int|null, barcode: string}> $catalog */
        return $catalog;
    }

    /**
     * The routing stop of a bin; the key identifies the stop in the route.
     *
     * @param  object{code: string, zone_code: string, aisle: string, bay_number: int|null, level_number: int|null, coord_x: string|float|null, coord_y: string|float|null, coord_z: string|float|null, walk_sequence: int|null, pick_sequence: int|null}  $bin
     */
    public static function stop(string $key, object $bin): RouteStop
    {
        $number = static fn (mixed $value): ?float => $value === null ? null : (float) $value;

        return new RouteStop(
            key: $key,
            zone: (string) $bin->zone_code,
            aisle: (string) $bin->aisle,
            bay: $bin->bay_number !== null ? (int) $bin->bay_number : null,
            level: $bin->level_number !== null ? (int) $bin->level_number : null,
            x: $number($bin->coord_x),
            y: $number($bin->coord_y),
            z: $number($bin->coord_z),
            walkSequence: $bin->walk_sequence !== null ? (int) $bin->walk_sequence : ($bin->pick_sequence !== null ? (int) $bin->pick_sequence : null),
            binCode: (string) $bin->code,
        );
    }
}
