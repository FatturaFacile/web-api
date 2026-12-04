<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/WorkshopTireShopSupport.php';

uses(RefreshDatabase::class);

test('a vehicle is created with its plate normalised, its type approval parsed and the next inspection computed from the Swiss 5-3-2 chain', function (): void {
    wtsSetUp($this);

    $this->postJson(WTS_API.'/vehicles', wtsVehiclePayload())
        ->assertCreated()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.license_plate', 'TI123456')
        ->assertJsonPath('data.country_code', 'CH')
        ->assertJsonPath('data.next_inspection_due_date', '2028-03-10');
});

test('the Italian chain applies to an Italian vehicle', function (): void {
    wtsSetUp($this, 'IT');

    $this->postJson(WTS_API.'/vehicles', wtsVehiclePayload(['license_plate' => 'FZ123AB', 'country_code' => 'IT', 'swiss_type_approval_code' => null]))
        ->assertCreated()
        ->assertJsonPath('data.next_inspection_due_date', '2028-03-10');
});

test('a plate is unique inside the company and validation errors are reported per field', function (): void {
    wtsSetUp($this);
    wtsVehicle($this);

    $this->postJson(WTS_API.'/vehicles', wtsVehiclePayload(['license_plate' => 'ti-123 456']))->assertStatus(422);
    $this->postJson(WTS_API.'/vehicles', wtsVehiclePayload(['license_plate' => 'TI 777', 'vin_number' => 'SHORT']))->assertStatus(422)->assertJsonValidationErrors(['vin_number']);
    $this->postJson(WTS_API.'/vehicles', wtsVehiclePayload(['license_plate' => 'TI 778', 'first_registration_date' => '2099-01-01']))->assertStatus(422)->assertJsonValidationErrors(['first_registration_date']);
});

test('a vehicle can be read, updated and deleted and another company never sees it', function (): void {
    wtsSetUp($this);
    $vehicle = wtsVehicle($this);

    $this->getJson(WTS_API.'/vehicles/'.$vehicle['id'])->assertOk()->assertJsonPath('data.make', 'Volkswagen');
    $this->putJson(WTS_API.'/vehicles/'.$vehicle['id'], ['current_mileage_km' => 70000])->assertOk()->assertJsonPath('data.current_mileage_km', 70000);
    $this->getJson(WTS_API.'/vehicles?search=123456')->assertOk()->assertJsonCount(1, 'data');

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(WTS_API.'/vehicles/'.$vehicle['id'])->assertNotFound();
    $this->getJson(WTS_API.'/vehicles')->assertOk()->assertJsonCount(0, 'data');

    treasuryActAs($this, $this->actor);
    $this->deleteJson(WTS_API.'/vehicles/'.$vehicle['id'])->assertOk();
    $this->getJson(WTS_API.'/vehicles/'.$vehicle['id'])->assertNotFound();
});

test('the lookup finds a stored vehicle by plate, whatever its formatting', function (): void {
    wtsSetUp($this);
    $vehicle = wtsVehicle($this);

    $this->getJson(WTS_API.'/vehicles/lookup?query='.rawurlencode('ti 123.456'))->assertOk()->assertJsonPath('data.existing_vehicle_id', $vehicle['id']);
});

test('the lookup of an unknown plate falls back to the mock registry and the answer is served from the cache the second time', function (): void {
    wtsSetUp($this);

    $first = $this->getJson(WTS_API.'/vehicles/lookup?query=GE98765')->assertOk()->json('data');
    $second = $this->getJson(WTS_API.'/vehicles/lookup?query=GE98765')->assertOk()->json('data');

    expect($first['found'])->toBeTrue()->and($first['from_cache'])->toBeFalse()->and($first['vehicle']['make'])->toBe('Audi')->and($second['from_cache'])->toBeTrue();
    $this->assertDatabaseCount('wts_vehicle_lookup_cache', 1);
});

test('the regulatory preview returns the inspection chain of the country and the validation of a Typenschein', function (): void {
    wtsSetUp($this);

    $this->getJson(WTS_API.'/regulatory/preview?country_code=CH&first_registration_date=2020-03-10&type_approval=1234')
        ->assertOk()
        ->assertJsonPath('data.next_inspection_due_date', '2028-03-10')->assertJsonPath('data.type_approval.valid', true);
});

test('the service history of a vehicle is appended and listed', function (): void {
    wtsSetUp($this);
    $vehicle = wtsVehicle($this);

    $this->postJson(WTS_API.'/vehicles/'.$vehicle['id'].'/service-history', ['entry_type' => 'service', 'entry_date' => '2027-01-10', 'mileage_km' => 64500, 'technician_notes' => 'Oil change'])->assertCreated();
    $this->getJson(WTS_API.'/vehicles/'.$vehicle['id'].'/service-history')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(WTS_API.'/vehicles/'.$vehicle['id'].'/overview')->assertOk();
});

test('the dictionary serves the labels the frontend needs', function (): void {
    wtsSetUp($this);

    $this->getJson(WTS_API.'/dictionary')->assertOk()->assertJsonStructure(['data']);
});
