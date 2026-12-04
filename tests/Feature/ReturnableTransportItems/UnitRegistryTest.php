<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/RtiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    rtiSetUp($this);
    $this->ibc = rtiIbcType($this);
});

test('a unit is registered clean in the house with the serial number as QR code', function (): void {
    $unit = rtiUnit($this, $this->ibc['id'], 'IBC-000001');

    expect($unit['status'])->toBe('available_clean')
        ->and($unit['qr_code'])->toBe('IBC-000001')
        ->and($unit['current_holder_type'])->toBe('warehouse')
        ->and($unit['total_cycles_count'])->toBe(0)
        ->and($unit['inspection_expired'])->toBeFalse();
});

test('serial number, QR code and RFID tag are unique inside the company', function (): void {
    rtiUnit($this, $this->ibc['id'], 'IBC-000001', ['qr_code' => 'QR-1', 'rfid_epc' => 'E280689400004012']);

    $this->postJson(RTI_API.'/units', ['rti_container_type_id' => $this->ibc['id'], 'serial_number' => 'IBC-000001'])->assertStatus(409)->assertJsonPath('code', 'SERIAL_EXISTS');
    $this->postJson(RTI_API.'/units', ['rti_container_type_id' => $this->ibc['id'], 'serial_number' => 'IBC-000002', 'qr_code' => 'QR-1'])->assertStatus(409)->assertJsonPath('code', 'QR_EXISTS');
    $this->postJson(RTI_API.'/units', ['rti_container_type_id' => $this->ibc['id'], 'serial_number' => 'IBC-000003', 'rfid_epc' => 'e280689400004012'])->assertStatus(409)->assertJsonPath('code', 'RFID_EXISTS');
});

test('a type that needs the periodic inspection starts blocked when no valid inspection date is given', function (): void {
    $unit = $this->postJson(RTI_API.'/units', ['rti_container_type_id' => $this->ibc['id'], 'serial_number' => 'IBC-NEW'])->assertCreated()->json('data');
    $expired = $this->postJson(RTI_API.'/units', ['rti_container_type_id' => $this->ibc['id'], 'serial_number' => 'IBC-OLD', 'next_inspection_due_at' => '2026-03-01'])->assertCreated()->json('data');

    expect($unit['status'])->toBe('inspection_expired')->and($expired['status'])->toBe('inspection_expired')->and($expired['inspection_expired'])->toBeTrue();
});

test('the next inspection is derived from the last one and the interval of the type', function (): void {
    $unit = $this->postJson(RTI_API.'/units', ['rti_container_type_id' => $this->ibc['id'], 'serial_number' => 'IBC-DER', 'last_inspection_at' => '2026-01-10'])->assertCreated()->json('data');

    expect($unit['next_inspection_due_at'])->toBe('2028-07-10')->and($unit['status'])->toBe('available_clean');
});

test('only serialized types accept units', function (): void {
    $klt = rtiKltType($this);

    $this->postJson(RTI_API.'/units', ['rti_container_type_id' => $klt['id'], 'serial_number' => 'KLT-1'])->assertStatus(422)->assertJsonPath('code', 'TYPE_NOT_SERIALIZED');
});

test('the batch generator creates consecutive serial numbers whose QR code is the serial number', function (): void {
    $response = $this->postJson(RTI_API.'/units/generate', [
        'rti_container_type_id' => $this->ibc['id'], 'prefix' => 'IBC', 'start' => 10, 'count' => 5, 'padding' => 4, 'next_inspection_due_at' => '2027-12-31',
    ])->assertCreated();

    expect($response->json('data.count'))->toBe(5)
        ->and(array_column($response->json('data.units'), 'serial_number'))->toBe(['IBC-0010', 'IBC-0011', 'IBC-0012', 'IBC-0013', 'IBC-0014'])
        ->and(array_column($response->json('data.units'), 'qr_code'))->toBe(['IBC-0010', 'IBC-0011', 'IBC-0012', 'IBC-0013', 'IBC-0014']);
});

test('the batch generator refuses a range that overlaps an existing serial number and creates nothing', function (): void {
    rtiUnit($this, $this->ibc['id'], 'IBC-0012');

    $this->postJson(RTI_API.'/units/generate', ['rti_container_type_id' => $this->ibc['id'], 'prefix' => 'IBC', 'start' => 10, 'count' => 5, 'padding' => 4])
        ->assertStatus(409)->assertJsonPath('code', 'SERIAL_EXISTS');

    $this->getJson(RTI_API.'/units')->assertOk()->assertJsonCount(1, 'data');
});

test('scanning a serial number, QR code or RFID EPC finds the unit and tells whether it can be dispatched', function (): void {
    $unit = rtiUnit($this, $this->ibc['id'], 'IBC-000001', ['qr_code' => 'QR-A', 'rfid_epc' => 'ABCDEF01']);

    foreach (['IBC-000001', 'QR-A', 'abcdef01'] as $code) {
        $this->getJson(RTI_API.'/units/scan/'.$code)->assertOk()->assertJsonPath('data.unit.id', $unit['id'])->assertJsonPath('data.can_dispatch', true)->assertJsonPath('data.block', null);
    }

    $this->getJson(RTI_API.'/units/scan/NOPE')->assertNotFound()->assertJsonPath('code', 'UNIT_NOT_FOUND');
});

test('the registry filters by status, type, ADR expiry and free text', function (): void {
    rtiUnit($this, $this->ibc['id'], 'IBC-000001');
    $this->postJson(RTI_API.'/units', ['rti_container_type_id' => $this->ibc['id'], 'serial_number' => 'IBC-OLD', 'next_inspection_due_at' => '2026-03-01'])->assertCreated();

    $this->getJson(RTI_API.'/units?inspection_expired=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.serial_number', 'IBC-OLD');
    $this->getJson(RTI_API.'/units?status=available_clean')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(RTI_API.'/units?search=000001')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.serial_number', 'IBC-000001');
    $this->getJson(RTI_API.'/units?rti_container_type_id='.$this->ibc['id'])->assertOk()->assertJsonCount(2, 'data');
});

test('a unit without history can be deleted, one that moved cannot', function (): void {
    $clean = rtiUnit($this, $this->ibc['id'], 'IBC-000001');
    $moved = rtiUnit($this, $this->ibc['id'], 'IBC-000002');
    rtiDispatch($this, [['unit' => 'IBC-000002']])->assertCreated();

    $this->deleteJson(RTI_API.'/units/'.$clean['id'])->assertOk();
    $this->deleteJson(RTI_API.'/units/'.$moved['id'])->assertStatus(422)->assertJsonPath('code', 'UNIT_HAS_HISTORY');
});

test('the status of a unit in the house can be changed by hand only along the allowed transitions', function (): void {
    $unit = rtiUnit($this, $this->ibc['id'], 'IBC-000001');

    $this->putJson(RTI_API.'/units/'.$unit['id'], ['status' => 'maintenance'])->assertOk()->assertJsonPath('data.status', 'maintenance');
    $this->putJson(RTI_API.'/units/'.$unit['id'], ['status' => 'in_use_in_house'])->assertStatus(422)->assertJsonPath('code', 'INVALID_UNIT_TRANSITION');
    $this->putJson(RTI_API.'/units/'.$unit['id'], ['status' => 'at_customer'])->assertStatus(422)->assertJsonPath('code', 'STATUS_MANAGED_BY_CUSTODY');
});
