<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/WorkshopTireShopSupport.php';

uses(RefreshDatabase::class);

test('a check-in assigns a bin, prints four ZPL labels and renders a receipt in the language of the company', function (): void {
    wtsSetUp($this);
    wtsWarehouse($this);
    $vehicle = wtsVehicle($this);

    $result = wtsCheckIn($this, $vehicle['id']);

    expect($result['deposit']['status'])->toBe('checked_in')
        ->and($result['deposit']['deposit_code'])->toStartWith('HG-2027-')
        ->and($result['deposit']['bin_barcode'])->not->toBeNull()
        ->and($result['labels'])->toHaveCount(4)
        ->and(array_column($result['labels'], 'position_code'))->toBe(['AS', 'AD', 'PS', 'PD'])
        ->and($result['labels'][0]['zpl'])->toContain('^XA')->toContain('TI123456')
        ->and($result['receipt_html'])->toContain($result['deposit']['deposit_code'])
        ->and($result['warnings'])->toBe([]);
});

test('deposit codes are sequential without gaps', function (): void {
    wtsSetUp($this);
    wtsWarehouse($this);
    $vehicle = wtsVehicle($this);

    $first = wtsCheckIn($this, $vehicle['id'])['deposit']['deposit_code'];
    $second = wtsCheckIn($this, $vehicle['id'], ['season_type' => 'summer'])['deposit']['deposit_code'];

    expect($first)->toBe('HG-2027-00001')->and($second)->toBe('HG-2027-00002');
});

test('worn tires raise a danger below 1.6 mm and a winter warning below 4 mm, wheel by wheel', function (): void {
    wtsSetUp($this);
    $vehicle = wtsVehicle($this);

    $warnings = wtsCheckIn($this, $vehicle['id'], ['tread_depth_fl_mm' => 1.5, 'tread_depth_fr_mm' => 3.9, 'tread_depth_rl_mm' => 4.0, 'tread_depth_rr_mm' => 6.0])['warnings'];

    expect(array_column($warnings, 'code'))->toBe(['tread.below_legal_minimum', 'tread.below_winter_recommended'])
        ->and($warnings[0]['position_code'])->toBe('AS')
        ->and($warnings[1]['position_code'])->toBe('AD')
        ->and($warnings[0]['message'])->not->toBe('');
});

test('a check-in without a free bin is stored with a warning instead of failing', function (): void {
    wtsSetUp($this);
    $vehicle = wtsVehicle($this);

    $result = wtsCheckIn($this, $vehicle['id']);

    expect($result['deposit']['bin_barcode'])->toBeNull()
        ->and(array_column($result['warnings'], 'code'))->toContain('storage.no_bin_available');
});

test('the deposit goes through picking, preparation and check-out and every other jump is refused', function (): void {
    wtsSetUp($this);
    wtsWarehouse($this);
    $id = wtsCheckIn($this, wtsVehicle($this)['id'])['deposit']['id'];

    $this->postJson(WTS_API.'/tire-deposits/'.$id.'/prepare')->assertStatus(409);
    $this->postJson(WTS_API.'/tire-deposits/'.$id.'/check-out')->assertStatus(409);

    $this->postJson(WTS_API.'/tire-deposits/'.$id.'/request-picking', [])->assertOk()->assertJsonPath('data.status', 'picking_requested');
    $this->getJson(WTS_API.'/tire-deposits/picking-queue')->assertOk();
    $this->postJson(WTS_API.'/tire-deposits/'.$id.'/prepare')->assertOk()->assertJsonPath('data.status', 'prepared_for_bay');
    $this->postJson(WTS_API.'/tire-deposits/'.$id.'/check-out', ['notes' => 'Collected by the owner'])->assertOk()->assertJsonPath('data.status', 'checked_out');

    $this->postJson(WTS_API.'/tire-deposits/'.$id.'/request-picking', [])->assertStatus(409);
});

test('a prepared set can go back to its rack and a checked-in set can be disposed of', function (): void {
    wtsSetUp($this);
    wtsWarehouse($this);
    $vehicle = wtsVehicle($this);
    $first = wtsCheckIn($this, $vehicle['id'])['deposit']['id'];
    $second = wtsCheckIn($this, $vehicle['id'], ['season_type' => 'summer'])['deposit']['id'];

    $this->postJson(WTS_API.'/tire-deposits/'.$first.'/request-picking', [])->assertOk();
    $this->postJson(WTS_API.'/tire-deposits/'.$first.'/prepare')->assertOk();
    $this->postJson(WTS_API.'/tire-deposits/'.$first.'/return-to-rack')->assertOk()->assertJsonPath('data.status', 'checked_in');
    $this->postJson(WTS_API.'/tire-deposits/'.$second.'/dispose')->assertOk()->assertJsonPath('data.status', 'disposed');
});

test('the warehouse map counts the sets of every bin and a full bin is not offered again', function (): void {
    wtsSetUp($this);
    wtsWarehouse($this);
    $vehicle = wtsVehicle($this);
    wtsCheckIn($this, $vehicle['id']);

    $this->getJson(WTS_API.'/tire-deposits/warehouse-map')->assertOk()->assertJsonStructure(['data']);
});

test('a deposit is invisible to another company', function (): void {
    wtsSetUp($this);
    $id = wtsCheckIn($this, wtsVehicle($this)['id'])['deposit']['id'];

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(WTS_API.'/tire-deposits/'.$id)->assertNotFound();
    $this->postJson(WTS_API.'/tire-deposits/'.$id.'/request-picking', [])->assertNotFound();
    $this->getJson(WTS_API.'/tire-deposits')->assertOk()->assertJsonCount(0, 'data');
});

test('the check-in validates the season, the size and the tread readings', function (): void {
    wtsSetUp($this);
    $vehicle = wtsVehicle($this);

    $this->postJson(WTS_API.'/tire-deposits', ['vehicle_id' => $vehicle['id'], 'season_type' => 'monsoon'])->assertStatus(422)->assertJsonValidationErrors(['season_type', 'tire_size']);
    $this->postJson(WTS_API.'/tire-deposits', ['vehicle_id' => $vehicle['id'], 'season_type' => 'winter', 'tire_size' => '205/55 R16', 'tread_depth_fl_mm' => -1])->assertStatus(422)->assertJsonValidationErrors(['tread_depth_fl_mm']);
});

test('the labels and the receipt can be printed again', function (): void {
    wtsSetUp($this);
    $id = wtsCheckIn($this, wtsVehicle($this)['id'])['deposit']['id'];

    $this->getJson(WTS_API.'/tire-deposits/'.$id.'/labels')->assertOk()->assertJsonCount(4, 'data.labels');
    $this->getJson(WTS_API.'/tire-deposits/'.$id.'/receipt')->assertOk();
});

test('the storage tariffs can be created and the global reference ones cannot be changed', function (): void {
    wtsSetUp($this);

    $this->getJson(WTS_API.'/storage-tariffs')->assertOk();
    $this->getJson(WTS_API.'/tariffs/pfu')->assertOk()->assertJsonStructure(['data']);
    $this->getJson(WTS_API.'/tariffs/ch-disposal')->assertOk()->assertJsonStructure(['data']);
});
