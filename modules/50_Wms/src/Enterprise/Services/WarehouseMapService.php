<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Services\WarehouseCapacityService;
use Modules\Wms\Enterprise\Enums\LoadUnitStatus;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;

/**
 * Floor-plan / rack-elevation data of a warehouse: zones, aisles, racks, levels and bins with their 3D coordinates and a
 * colour bucket for the chosen lens (occupancy, ABC velocity, temperature or blocked), plus the totals of the lens.
 */
final class WarehouseMapService
{
    public const array METRICS = ['occupancy', 'abc', 'temperature', 'blocked'];

    public function __construct(private readonly WarehouseCapacityService $capacity) {}

    /**
     * @return array{warehouse_id: string, metric: string, summary: array<string, int|float>, buckets: array<string, int>, zones: list<array<string, mixed>>}
     */
    public function map(Warehouse $warehouse, string $metric): array
    {
        $metric = in_array($metric, self::METRICS, true) ? $metric : 'occupancy';
        $bins = WarehouseBin::query()
            ->with('rack.aisle.zone')
            ->whereHas('rack.aisle.zone', static fn ($zone) => $zone->where('warehouse_id', $warehouse->id))
            ->orderBy('code')
            ->get();
        $binIds = $bins->map(static fn (WarehouseBin $bin): string => (string) $bin->id)->all();
        $occupancy = $this->capacity->occupancy($binIds);
        $units = WmsLoadUnit::query()
            ->selectRaw('bin_id, COUNT(*) AS units')
            ->whereIn('bin_id', $binIds)
            ->whereNull('parent_load_unit_id')
            ->whereNotIn('status', LoadUnitStatus::terminal())
            ->groupBy('bin_id')
            ->toBase()
            ->pluck('units', 'bin_id');

        $zones = [];
        $buckets = [];
        $percentages = [];
        $occupied = 0;
        $blocked = 0;

        foreach ($bins as $bin) {
            $rack = $bin->rack;
            $aisle = $rack?->aisle;
            $zone = $aisle?->zone;

            if ($rack === null || $aisle === null || $zone === null) {
                continue;
            }

            $info = $occupancy[(string) $bin->id];
            $unitCount = (int) ($units[(string) $bin->id] ?? 0);
            $pct = $this->occupancyPct($bin, $info, $unitCount);
            $bucket = $this->bucket($metric, $bin, $pct);
            $buckets[$bucket] = ($buckets[$bucket] ?? 0) + 1;

            if ($pct !== null) {
                $percentages[] = $pct;
            }

            $occupied += $info['items'] > 0 || $unitCount > 0 ? 1 : 0;
            $blocked += $bin->is_locked ? 1 : 0;

            $level = (int) ($bin->level_number ?? 0);
            $zones[(string) $zone->id]['node'] ??= ['id' => (string) $zone->id, 'code' => $zone->code, 'name' => $zone->name, 'zone_type' => $zone->zone_type, 'temperature_control' => $zone->temperature_control ?? 'ambient'];
            $zones[(string) $zone->id]['aisles'][$aisle->code]['racks'][$rack->code]['levels'][$level][] = [
                'id' => (string) $bin->id,
                'code' => $bin->code,
                'full_path_code' => $bin->full_path_code,
                'barcode' => $bin->barcode,
                'bin_type' => $bin->bin_type,
                'storage_type' => $bin->storage_type,
                'coord_x' => $bin->coord_x !== null ? (float) $bin->coord_x : null,
                'coord_y' => $bin->coord_y !== null ? (float) $bin->coord_y : null,
                'coord_z' => $bin->coord_z !== null ? (float) $bin->coord_z : null,
                'abc_velocity_class' => $bin->abc_velocity_class,
                'max_weight_kg' => $bin->max_weight_kg !== null ? (float) $bin->max_weight_kg : null,
                'max_volume_cbm' => $bin->max_volume_cbm !== null ? (float) $bin->max_volume_cbm : null,
                'max_handling_units' => $bin->max_handling_units,
                'is_hazmat_allowed' => (bool) $bin->is_hazmat_allowed,
                'min_temp_c' => $bin->min_temp_c !== null ? (float) $bin->min_temp_c : null,
                'max_temp_c' => $bin->max_temp_c !== null ? (float) $bin->max_temp_c : null,
                'is_locked' => (bool) $bin->is_locked,
                'block_reason' => $bin->block_reason,
                'occupancy_pct' => $pct,
                'weight_kg' => $info['weight_kg'],
                'volume_m3' => $info['volume_m3'],
                'sku_count' => $info['items'],
                'load_units' => $unitCount,
                'bucket' => $bucket,
            ];
        }

        $out = [];

        foreach ($zones as $zoneData) {
            $aislesOut = [];

            foreach ($zoneData['aisles'] as $aisleCode => $aisleData) {
                $racksOut = [];

                foreach ($aisleData['racks'] as $rackCode => $rackData) {
                    krsort($rackData['levels']);
                    $levelsOut = [];

                    foreach ($rackData['levels'] as $level => $levelBins) {
                        $levelsOut[] = ['level' => $level, 'bins' => $levelBins];
                    }

                    $racksOut[] = ['code' => $rackCode, 'levels' => $levelsOut];
                }

                $aislesOut[] = ['code' => $aisleCode, 'racks' => $racksOut];
            }

            $out[] = [...$zoneData['node'], 'aisles' => $aislesOut];
        }

        return [
            'warehouse_id' => (string) $warehouse->id,
            'metric' => $metric,
            'summary' => [
                'bins' => $bins->count(),
                'occupied_bins' => $occupied,
                'blocked_bins' => $blocked,
                'average_occupancy_pct' => $percentages === [] ? 0.0 : round(array_sum($percentages) / count($percentages), 1),
            ],
            'buckets' => $buckets,
            'zones' => $out,
        ];
    }

    /**
     * The tightest of weight, volume and handling-unit utilisation, in percent; null when the bin declares no limit.
     *
     * @param  array{quantity: string, weight_kg: string, volume_m3: string, items: int}  $info
     */
    private function occupancyPct(WarehouseBin $bin, array $info, int $unitCount): ?float
    {
        $values = [];

        if ($bin->max_weight_kg !== null && (float) $bin->max_weight_kg > 0) {
            $values[] = (float) $info['weight_kg'] / (float) $bin->max_weight_kg * 100;
        }

        if ($bin->max_volume_cbm !== null && (float) $bin->max_volume_cbm > 0) {
            $values[] = (float) $info['volume_m3'] / (float) $bin->max_volume_cbm * 100;
        }

        if ($bin->max_handling_units !== null && (int) $bin->max_handling_units > 0) {
            $values[] = $unitCount / (int) $bin->max_handling_units * 100;
        }

        if ($values === []) {
            return $info['items'] > 0 || $unitCount > 0 ? null : 0.0;
        }

        return round(min(100.0, max($values)), 1);
    }

    private function bucket(string $metric, WarehouseBin $bin, ?float $pct): string
    {
        return match ($metric) {
            'abc' => $bin->abc_velocity_class !== null ? strtoupper((string) $bin->abc_velocity_class) : 'none',
            'blocked' => $bin->is_locked ? 'blocked' : 'free',
            'temperature' => match (true) {
                $bin->min_temp_c === null && $bin->max_temp_c === null => 'none',
                $bin->max_temp_c !== null && (float) $bin->max_temp_c <= -10 => 'frozen',
                $bin->max_temp_c !== null && (float) $bin->max_temp_c <= 10 => 'chilled',
                $bin->min_temp_c !== null && (float) $bin->min_temp_c >= 25 => 'warm',
                default => 'ambient',
            },
            default => match (true) {
                $bin->is_locked => 'blocked',
                $pct === null => 'unknown',
                $pct <= 0 => 'empty',
                $pct < 50 => 'low',
                $pct < 80 => 'medium',
                $pct < 100 => 'high',
                default => 'full',
            },
        };
    }
}
