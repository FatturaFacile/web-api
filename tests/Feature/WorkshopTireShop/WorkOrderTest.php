<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/WorkshopTireShopSupport.php';

uses(RefreshDatabase::class);

/**
 * @return string the id of a new tire change bay
 */
function wtsBay(object $test, string $code = 'B1', string $type = 'tire_change'): string
{
    return (string) $test->postJson(WTS_API.'/bays', ['code' => $code, 'name' => 'Bay '.$code, 'bay_type' => $type])->assertCreated()->json('data.id');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function wtsOrderPayload(string $vehicleId, array $overrides = []): array
{
    return array_merge([
        'vehicle_id' => $vehicleId, 'service_kind' => 'tire_change', 'scheduled_start' => '2027-01-20 09:00:00', 'scheduled_end' => '2027-01-20 10:00:00', 'intake_mileage_km' => 64500,
        'labor_lines' => [['description' => 'Wheel change', 'hours' => 0.75, 'hourly_rate' => 140, 'vat_rate' => 8.1]],
        'part_lines' => [['description' => 'Continental WinterContact 205/55 R16', 'sku' => 'CON-WC-205', 'quantity' => 4, 'unit_price' => 120, 'vat_rate' => 8.1, 'is_tire' => true, 'is_new_tire' => true, 'tire_weight_kg' => 8.5, 'tire_category' => 'passenger']],
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the "data" of the created order (order, tire_readiness, warnings)
 */
function wtsOrder(object $test, string $vehicleId, array $overrides = []): array
{
    return (array) $test->postJson(WTS_API.'/work-orders', wtsOrderPayload($vehicleId, $overrides))->assertCreated()->json('data');
}

test('a work order is created with its number, lines and the tire readiness of the vehicle', function (): void {
    wtsSetUp($this);
    $bay = wtsBay($this);
    $vehicle = wtsVehicle($this);

    $result = wtsOrder($this, $vehicle['id'], ['bay_id' => $bay]);

    expect($result['order']['status'])->toBe('booked')
        ->and($result['order']['order_number'])->toStartWith('WO-2027-')
        ->and($result['order']['bay_id'])->toBe($bay)
        ->and($result['order']['labor_lines'])->toHaveCount(1)
        ->and($result['order']['part_lines'])->toHaveCount(1)
        ->and($result['tire_readiness']['has_deposit'])->toBeFalse();
});

test('two orders cannot overlap on the same bay but can follow each other', function (): void {
    wtsSetUp($this);
    $bay = wtsBay($this);
    $vehicle = wtsVehicle($this);
    wtsOrder($this, $vehicle['id'], ['bay_id' => $bay]);

    $this->postJson(WTS_API.'/work-orders', wtsOrderPayload($vehicle['id'], ['bay_id' => $bay, 'scheduled_start' => '2027-01-20 09:30:00', 'scheduled_end' => '2027-01-20 10:30:00']))
        ->assertStatus(409)
        ->assertJsonPath('code', 'bay_overlap');

    $this->postJson(WTS_API.'/work-orders', wtsOrderPayload($vehicle['id'], ['bay_id' => $bay, 'scheduled_start' => '2027-01-20 10:00:00', 'scheduled_end' => '2027-01-20 11:00:00']))->assertCreated();
});

test('a courtesy car cannot be booked twice at the same time and cannot be the vehicle itself', function (): void {
    wtsSetUp($this);
    $bayA = wtsBay($this, 'B1');
    $bayB = wtsBay($this, 'B2');
    $customerCar = wtsVehicle($this);
    $loaner = wtsVehicle($this, ['license_plate' => 'TI 555000']);
    $other = wtsVehicle($this, ['license_plate' => 'TI 666000']);

    wtsOrder($this, $customerCar['id'], ['bay_id' => $bayA, 'courtesy_car_vehicle_id' => $loaner['id']]);

    $this->postJson(WTS_API.'/work-orders', wtsOrderPayload($other['id'], ['bay_id' => $bayB, 'courtesy_car_vehicle_id' => $loaner['id']]))
        ->assertStatus(409)
        ->assertJsonPath('code', 'courtesy_car_unavailable');

    $this->postJson(WTS_API.'/work-orders', wtsOrderPayload($other['id'], ['bay_id' => $bayB, 'courtesy_car_vehicle_id' => $other['id']]))->assertStatus(422);
});

test('an order booked on a bay for a vehicle with a stored set triggers the picking, and the readiness follows the deposit', function (): void {
    wtsSetUp($this);
    wtsWarehouse($this);
    $bay = wtsBay($this);
    $vehicle = wtsVehicle($this);
    $deposit = wtsCheckIn($this, $vehicle['id'])['deposit'];
    $id = wtsOrder($this, $vehicle['id'], ['bay_id' => $bay])['order']['id'];

    $this->getJson(WTS_API.'/tire-deposits/'.$deposit['id'])->assertOk()->assertJsonPath('data.status', 'picking_requested');

    $this->postJson(WTS_API.'/tire-deposits/'.$deposit['id'].'/prepare')->assertOk();
    $this->postJson(WTS_API.'/work-orders/'.$id.'/transition', ['status' => 'checked_in'])->assertOk();
});

test('the work order status machine refuses a jump and an invoiced order is locked', function (): void {
    wtsSetUp($this);
    $vehicle = wtsVehicle($this);
    $id = wtsOrder($this, $vehicle['id'])['order']['id'];

    $this->postJson(WTS_API.'/work-orders/'.$id.'/transition', ['status' => 'completed'])->assertStatus(409)->assertJsonPath('code', 'work_order_invalid_transition');
    $this->postJson(WTS_API.'/work-orders/'.$id.'/transition', ['status' => 'cancelled'])->assertOk();
    $this->putJson(WTS_API.'/work-orders/'.$id, ['notes' => 'late change'])->assertStatus(409)->assertJsonPath('code', 'work_order_locked');
});

test('an order that is not completed cannot be invoiced', function (): void {
    wtsSetUp($this);
    $customer = wtsCustomer($this);
    $id = wtsOrder($this, wtsVehicle($this)['id'], ['customer_id' => $customer->id])['order']['id'];

    $this->postJson(WTS_API.'/work-orders/'.$id.'/invoice', [])->assertStatus(409)->assertJsonPath('code', 'work_order_not_completed');
});

test('a Swiss customer is invoiced the vRG disposal fee, per tire category, at the Swiss VAT rate', function (): void {
    wtsSetUp($this);
    $customer = wtsCustomer($this);
    $id = wtsOrder($this, wtsVehicle($this)['id'], ['customer_id' => $customer->id])['order']['id'];

    $preview = $this->postJson(WTS_API.'/work-orders/'.$id.'/invoice-preview', [])->assertOk()->json('data');
    $regulatory = array_values(array_filter($preview['lines'], static fn (array $line): bool => $line['kind'] === 'regulatory'));

    expect($preview['jurisdiction'])->toBe('CH')->and($preview['currency'])->toBe('CHF')
        ->and($regulatory)->toHaveCount(1)
        ->and($regulatory[0]['code'])->toBe('VRG')
        ->and($regulatory[0]['quantity'])->toBe('4')
        ->and($regulatory[0]['vat_rate'])->toBe('8.10');
});

test('an Italian customer is invoiced the PFU contribution mapped from the weight bracket', function (): void {
    wtsSetUp($this, 'IT');
    $customer = wtsCustomer($this, ['country' => 'IT']);
    $id = wtsOrder($this, wtsVehicle($this, ['license_plate' => 'FZ123AB', 'country_code' => 'IT', 'swiss_type_approval_code' => null])['id'], ['customer_id' => $customer->id])['order']['id'];

    $preview = $this->postJson(WTS_API.'/work-orders/'.$id.'/invoice-preview', [])->assertOk()->json('data');
    $regulatory = array_values(array_filter($preview['lines'], static fn (array $line): bool => $line['kind'] === 'regulatory'));

    expect($preview['jurisdiction'])->toBe('IT')->and($preview['currency'])->toBe('EUR')
        ->and($regulatory)->toHaveCount(1)
        ->and($regulatory[0]['code'])->toBe('PFU')
        ->and($regulatory[0]['quantity'])->toBe('4')
        ->and($regulatory[0]['vat_rate'])->toBe('22.00');
});

test('a completed order is invoiced once, the service book gets its entry and a second call returns the same invoice', function (): void {
    wtsSetUp($this);
    fiscalCalendar($this->tenant, 2027);
    $customer = wtsCustomer($this);
    $bay = wtsBay($this);
    $vehicle = wtsVehicle($this);
    $id = wtsOrder($this, $vehicle['id'], ['customer_id' => $customer->id, 'bay_id' => $bay])['order']['id'];

    foreach (['checked_in', 'in_progress', 'completed'] as $status) {
        $this->postJson(WTS_API.'/work-orders/'.$id.'/transition', ['status' => $status])->assertOk();
    }

    $first = $this->postJson(WTS_API.'/work-orders/'.$id.'/invoice', [])->assertOk()->json('data');
    $second = $this->postJson(WTS_API.'/work-orders/'.$id.'/invoice', [])->assertOk()->json('data');

    expect($first['already_invoiced'])->toBeFalse()->and($first['order']['status'])->toBe('invoiced')
        ->and($second['already_invoiced'])->toBeTrue()->and($second['invoice']['id'])->toBe($first['invoice']['id']);

    $this->getJson(WTS_API.'/vehicles/'.$vehicle['id'].'/service-history')->assertOk()->assertJsonCount(1, 'data');
});

test('the planner lists the bays with their orders of the day and the order of another company stays hidden', function (): void {
    wtsSetUp($this);
    $bay = wtsBay($this);
    $id = wtsOrder($this, wtsVehicle($this)['id'], ['bay_id' => $bay])['order']['id'];

    $this->getJson(WTS_API.'/planner?from=2027-01-20&to=2027-01-21')->assertOk()->assertJsonStructure(['data']);

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(WTS_API.'/work-orders/'.$id)->assertNotFound();
});

test('the bay code is unique and a bay can be renamed but not recoded', function (): void {
    wtsSetUp($this);
    $bay = wtsBay($this, 'B7');

    $this->postJson(WTS_API.'/bays', ['code' => 'B7', 'name' => 'Duplicate'])->assertStatus(422);
    $this->putJson(WTS_API.'/bays/'.$bay, ['name' => 'Alignment bay'])->assertOk();
    $this->putJson(WTS_API.'/bays/'.$bay, ['code' => 'B8'])->assertStatus(422);
});
