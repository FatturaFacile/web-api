<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/DockSchedulingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    dockSetUp($this);
});

it('creates a dock with the default hours and rules and refuses a duplicate code', function (): void {
    $dock = $this->getJson(DOCK_API.'/docks/'.$this->dockA)->assertOk()
        ->assertJsonPath('data.code', 'D1')
        ->assertJsonPath('data.dock_type', 'hydraulic_ramp')
        ->assertJsonPath('data.is_active', true)
        ->assertJsonPath('data.warehouse_name', 'Magazzino Milano')
        ->assertJsonPath('data.slot_calculation_rules.base_minutes', 15)
        ->assertJsonPath('data.slot_calculation_rules.minutes_per_pallet', 2)
        ->assertJsonPath('data.operating_hours.weekly.1.open', '07:00')
        ->assertJsonPath('data.operating_hours.weekly.6', null)
        ->json('data');

    expect($dock['required_equipment'])->toBe([]);

    $this->postJson(DOCK_API.'/docks', ['warehouse_id' => $this->warehouse->id, 'code' => 'D1', 'name' => 'Doppione', 'dock_type' => 'van_bay'])
        ->assertStatus(422)->assertJsonPath('code', 'dock_code_taken');
    $this->postJson(DOCK_API.'/docks', ['warehouse_id' => $this->warehouse->id, 'code' => 'X1', 'name' => 'Sbagliata', 'dock_type' => 'spaceport'])->assertStatus(422);
    $this->postJson(DOCK_API.'/docks', ['warehouse_id' => $this->otherWarehouse->id, 'code' => 'X2', 'name' => 'Magazzino altrui', 'dock_type' => 'van_bay'])->assertStatus(422);
});

it('updates the configuration of a dock: capacity, equipment, hours with breaks and the slot rules', function (): void {
    $this->putJson(DOCK_API.'/docks/'.$this->dockA, [
        'hourly_capacity_pallets' => 20,
        'required_equipment' => ['forklift', 'dock_leveler'],
        'operating_hours' => ['weekly' => ['2' => ['open' => '06:00', 'close' => '14:00', 'breaks' => [['start' => '10:00', 'end' => '10:30']]], '1' => null], 'buffer_minutes' => 10],
        'slot_calculation_rules' => ['base_minutes' => 20, 'minutes_per_pallet' => 3, 'grid_minutes' => 30],
    ])->assertOk()
        ->assertJsonPath('data.hourly_capacity_pallets', 20)
        ->assertJsonPath('data.required_equipment', ['forklift', 'dock_leveler'])
        ->assertJsonPath('data.operating_hours.weekly.2.close', '14:00')
        ->assertJsonPath('data.operating_hours.buffer_minutes', 10)
        ->assertJsonPath('data.slot_calculation_rules.grid_minutes', 30);

    $this->getJson(DOCK_API.'/slot-estimate?loading_dock_id='.$this->dockA.'&pallet_count=10&parcel_count=0')->assertOk()
        // 20 + 10 x 3 = 50 -> 60 on a 30 minute grid.
        ->assertJsonPath('data.duration_minutes', 60);
});

it('estimates the duration of a load from the pallets and the parcels', function (): void {
    $this->getJson(DOCK_API.'/slot-estimate?loading_dock_id='.$this->dockA.'&pallet_count=10&parcel_count=4')->assertOk()
        ->assertJsonPath('data.duration_minutes', 45)
        ->assertJsonPath('data.base_minutes', 15)
        ->assertJsonPath('data.pallet_minutes', 20)
        ->assertJsonPath('data.rounded_to_grid', true);
});

it('opens the day around the lunch break and takes the booked slots out with the buffer', function (): void {
    dockConfirmed($this, '09:00');

    $docks = $this->getJson(DOCK_API.'/availability?date=2026-06-16&loading_dock_id='.$this->dockA.'&pallet_count=10&parcel_count=4')->assertOk()
        ->assertJsonPath('data.duration_minutes', 45)
        ->json('data.docks');

    expect($docks)->toHaveCount(1);
    $dock = $docks[0];
    expect(collect($dock['open_windows'])->map(fn (array $w): string => substr($w['start'], 11, 5).'-'.substr($w['end'], 11, 5))->all())->toBe(['07:00-12:00', '13:00-18:00'])
        ->and($dock['bookings'])->toHaveCount(1);

    $starts = collect($dock['slots'])->map(fn (array $slot): string => substr($slot['start'], 11, 5));
    // 09:00-09:45 is booked, the buffer of 5 minutes blocks 08:30 (ends 09:15) .. 09:45 (starts inside the buffer) on the 15 minute grid.
    expect($starts->contains('07:00'))->toBeTrue()
        ->and($starts->contains('08:00'))->toBeTrue()
        ->and($starts->contains('08:15'))->toBeFalse()
        ->and($starts->contains('09:00'))->toBeFalse()
        ->and($starts->contains('09:45'))->toBeFalse()
        ->and($starts->contains('10:00'))->toBeTrue()
        ->and($starts->contains('11:30'))->toBeFalse()
        ->and($starts->contains('13:00'))->toBeTrue();
});

it('offers no slot on a closed day and none in the past', function (): void {
    $saturday = $this->getJson(DOCK_API.'/availability?date=2026-06-20&loading_dock_id='.$this->dockA.'&pallet_count=1')->assertOk()->json('data.docks.0');
    expect($saturday['open_windows'])->toBe([])->and($saturday['slots'])->toBe([]);

    $this->travelTo('2026-06-15 10:00:00');
    $today = $this->getJson(DOCK_API.'/availability?date=2026-06-15&loading_dock_id='.$this->dockA.'&pallet_count=1')->assertOk()->json('data.docks.0');
    expect(substr($today['slots'][0]['start'], 11, 5))->toBe('10:00');
});

it('keeps incompatible docks out of the matrix: cold chain goes to the cold storage, equipment to the dock that has it', function (): void {
    $cold = $this->getJson(DOCK_API.'/availability?date=2026-06-16&warehouse_id='.$this->warehouse->id.'&pallet_count=5&requires_cold_chain=1')->assertOk()->json('data.docks');
    expect(collect($cold)->pluck('dock.code')->all())->toBe(['C1']);

    $equipped = $this->getJson(DOCK_API.'/availability?date=2026-06-16&warehouse_id='.$this->warehouse->id.'&pallet_count=5&equipment[]=forklift')->assertOk()->json('data.docks');
    expect(collect($equipped)->pluck('dock.code')->all())->toBe(['C1']);

    $all = $this->getJson(DOCK_API.'/availability?date=2026-06-16&warehouse_id='.$this->warehouse->id.'&pallet_count=5')->assertOk()->json('data.docks');
    expect(collect($all)->pluck('dock.code')->sort()->values()->all())->toBe(['C1', 'D1']);
});

it('refuses to delete a dock with open appointments and deletes a free one', function (): void {
    dockConfirmed($this, '09:00', ['loading_dock_id' => $this->dockA]);

    $this->deleteJson(DOCK_API.'/docks/'.$this->dockA)->assertStatus(409)->assertJsonPath('code', 'dock_has_open_appointments');
    $this->deleteJson(DOCK_API.'/docks/'.$this->dockCold)->assertOk();
    $this->getJson(DOCK_API.'/docks/'.$this->dockCold)->assertNotFound();
});

it('isolates the docks of a company from the others', function (): void {
    billingActAs($this, billingActor($this, 'admin', $this->otherTenant), $this->otherTenant);

    $this->getJson(DOCK_API.'/docks')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(DOCK_API.'/docks/'.$this->dockA)->assertNotFound();
    $this->putJson(DOCK_API.'/docks/'.$this->dockA, ['name' => 'Rubata'])->assertNotFound();
});

it('serves the lookups with the grace period and the thresholds, and lets the managers change the settings', function (): void {
    $this->getJson(DOCK_API.'/lookups')->assertOk()
        ->assertJsonPath('data.grace_period_minutes', 90)
        ->assertJsonPath('data.thresholds.warning', 60)
        ->assertJsonPath('data.thresholds.critical', 85)
        ->assertJsonPath('data.warehouses.0.name', 'Magazzino Milano');

    // The accountant is not a manager of the docks.
    billingActAs($this, $this->accountant);
    $this->putJson(DOCK_API.'/settings', ['grace_period_minutes' => 120])->assertForbidden();
    $this->postJson(DOCK_API.'/docks', ['warehouse_id' => $this->warehouse->id, 'code' => 'Z9', 'name' => 'Z', 'dock_type' => 'van_bay'])->assertForbidden();

    billingActAs($this, $this->admin);
    $this->putJson(DOCK_API.'/settings', ['grace_period_minutes' => 120])->assertOk()->assertJsonPath('data.grace_period_minutes', 120);
    $this->getJson(DOCK_API.'/lookups')->assertOk()->assertJsonPath('data.thresholds.warning', 90)->assertJsonPath('data.thresholds.critical', 115);
});
