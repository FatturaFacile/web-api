<?php

declare(strict_types=1);

use Modules\DockScheduling\Domain\Services\SlotDurationCalculator;

it('adds the base, the pallets and the parcels and rounds up to the 15 minute grid', function (): void {
    // 15 + 10 x 2 + 4 x 0.5 = 37 minutes -> 45 on the grid.
    $result = (new SlotDurationCalculator)->calculate(10, 4);

    expect($result['duration_minutes'])->toBe(45)
        ->and($result['base_minutes'])->toBe(15.0)
        ->and($result['pallet_minutes'])->toBe(20.0)
        ->and($result['parcel_minutes'])->toBe(2.0)
        ->and($result['rounded_to_grid'])->toBeTrue()
        ->and($result['grid_minutes'])->toBe(15);
});

it('keeps an exact multiple of the grid unchanged', function (): void {
    // 15 + 7.5 x 2 would not be exact, use 15 + 15 x 2 = 45.
    $result = (new SlotDurationCalculator)->calculate(15, 0);

    expect($result['duration_minutes'])->toBe(45)->and($result['rounded_to_grid'])->toBeFalse();
});

it('never goes below the minimum or above the maximum slot', function (): void {
    $rules = ['base_minutes' => 5, 'minutes_per_pallet' => 1, 'min_slot_minutes' => 30, 'max_slot_minutes' => 60, 'grid_minutes' => 15];
    $calculator = new SlotDurationCalculator;

    expect($calculator->calculate(0, 0, $rules)['duration_minutes'])->toBe(30)
        ->and($calculator->calculate(500, 0, $rules)['duration_minutes'])->toBe(60);
});

it('honours the grid and the per pallet minutes of the dock rules', function (): void {
    $rules = ['base_minutes' => 10, 'minutes_per_pallet' => 3, 'minutes_per_parcel' => 1, 'min_slot_minutes' => 10, 'max_slot_minutes' => 300, 'grid_minutes' => 30];

    // 10 + 8 x 3 + 5 = 39 -> 60 on a 30 minute grid.
    expect((new SlotDurationCalculator)->calculate(8, 5, $rules)['duration_minutes'])->toBe(60);
});

it('never schedules less than the hourly pallet capacity of the dock allows', function (): void {
    $rules = ['base_minutes' => 0, 'minutes_per_pallet' => 0, 'min_slot_minutes' => 15, 'max_slot_minutes' => 300, 'grid_minutes' => 15];
    $result = (new SlotDurationCalculator)->calculate(40, 0, $rules, 20);

    // 40 pallets at 20 pallets per hour need 120 minutes.
    expect($result['capacity_floor_minutes'])->toBe(120)->and($result['duration_minutes'])->toBe(120);
});

it('falls back to the module defaults for a rule that is missing or null', function (): void {
    $result = (new SlotDurationCalculator)->calculate(2, 0, ['base_minutes' => null, 'minutes_per_pallet' => null]);

    // 15 + 2 x 2 = 19 -> 30
    expect($result['duration_minutes'])->toBe(30);
});
