<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Domain\Services;

/**
 * Minutes a truck needs on a dock: base + pallets x minutes per pallet + parcels x minutes per parcel, never below what the hourly pallet capacity of the dock
 * allows, clamped to the minimum / maximum slot and rounded up to the grid of the calendar (15 minutes by default).
 */
final class SlotDurationCalculator
{
    /**
     * @param  array<string, mixed>|null  $rules  slot_calculation_rules of the dock; missing keys fall back to the module defaults
     * @return array{duration_minutes: int, base_minutes: float, pallet_minutes: float, parcel_minutes: float, capacity_floor_minutes: int, rounded_to_grid: bool, grid_minutes: int}
     */
    public function calculate(int $pallets, int $parcels, ?array $rules = null, ?int $hourlyCapacityPallets = null): array
    {
        $rules = array_replace((array) config('dock_scheduling.default_slot_rules'), array_filter($rules ?? [], static fn (mixed $value): bool => $value !== null));

        $base = (float) $rules['base_minutes'];
        $palletMinutes = max(0, $pallets) * (float) $rules['minutes_per_pallet'];
        $parcelMinutes = max(0, $parcels) * (float) $rules['minutes_per_parcel'];
        $grid = max(1, (int) $rules['grid_minutes']);
        $capacityFloor = $hourlyCapacityPallets !== null && $hourlyCapacityPallets > 0 ? (int) ceil(max(0, $pallets) * 60 / $hourlyCapacityPallets) : 0;

        $raw = max($base + $palletMinutes + $parcelMinutes, (float) $capacityFloor);
        $raw = max($raw, (float) $rules['min_slot_minutes']);
        $raw = min($raw, max((float) $rules['max_slot_minutes'], (float) $rules['min_slot_minutes']));

        $rounded = (int) (ceil($raw / $grid) * $grid);

        return [
            'duration_minutes' => $rounded,
            'base_minutes' => $base,
            'pallet_minutes' => $palletMinutes,
            'parcel_minutes' => $parcelMinutes,
            'capacity_floor_minutes' => $capacityFloor,
            'rounded_to_grid' => (float) $rounded !== $raw,
            'grid_minutes' => $grid,
        ];
    }
}
