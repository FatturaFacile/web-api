<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\CuttingOptimizer\Models\RemnantLot;

require_once __DIR__.'/CuttingSupport.php';

uses(RefreshDatabase::class);

test('stock profiles are created, filtered, changed and deleted', function (): void {
    cutSetUp($this);
    $profile = cutProfile($this);
    cutProfile($this, ['code' => 'MDF-2800', 'name' => 'MDF', 'kind' => 'SHEET', 'material' => 'MDF', 'alloy' => null, 'thickness_mm' => 18, 'length_mm' => 2800, 'width_mm' => 2070]);

    $this->getJson(CUT_API.'/cutting-stock-profiles?kind=SHEET')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.code', 'MDF-2800');
    $this->getJson(CUT_API.'/cutting-stock-profiles?search=alu')->assertOk()->assertJsonCount(1, 'data');
    $this->putJson(CUT_API."/cutting-stock-profiles/{$profile->id}", ['unit_cost' => 72.5, 'available_quantity' => 12])->assertOk()->assertJsonPath('data.unit_cost', 72.5)->assertJsonPath('data.available_quantity', 12);
    $this->postJson(CUT_API.'/cutting-stock-profiles', ['code' => 'ALU-6000', 'name' => 'Dup', 'kind' => 'LINEAR', 'material' => 'Aluminium', 'length_mm' => 6000])
        ->assertUnprocessable()->assertJsonPath('code', 'profile_code_in_use');
    $this->deleteJson(CUT_API."/cutting-stock-profiles/{$profile->id}")->assertOk();
    $this->getJson(CUT_API."/cutting-stock-profiles/{$profile->id}")->assertNotFound();
});

test('a sheet profile needs a width and a positive length', function (): void {
    cutSetUp($this);

    $this->postJson(CUT_API.'/cutting-stock-profiles', ['code' => 'S1', 'name' => 'Sheet', 'kind' => 'SHEET', 'material' => 'MDF', 'length_mm' => 2800])->assertUnprocessable()->assertJsonValidationErrors(['width_mm']);
    $this->postJson(CUT_API.'/cutting-stock-profiles', ['code' => 'S2', 'name' => 'Bar', 'kind' => 'LINEAR', 'material' => 'MDF', 'length_mm' => 0])->assertUnprocessable()->assertJsonValidationErrors(['length_mm']);
});

test('a remnant lot gets a barcode, is filtered by status and material and can be scrapped', function (): void {
    cutSetUp($this);
    $lot = cutRemnant($this);
    cutRemnant($this, ['material' => 'Steel', 'alloy' => null, 'length_mm' => 900, 'location' => 'RACK-C3']);

    expect($lot->barcode)->toStartWith('RM-');

    $this->getJson(CUT_WMS.'?material=aluminium')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CUT_WMS.'?location=c3')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CUT_WMS.'?min_length=2000')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CUT_WMS.'?search='.$lot->barcode)->assertOk()->assertJsonCount(1, 'data');
    $this->putJson(CUT_WMS."/{$lot->id}", ['status' => 'Scrapped'])->assertOk()->assertJsonPath('data.status', 'Scrapped');
    $this->getJson(CUT_WMS.'?status=Available')->assertOk()->assertJsonCount(1, 'data');
});

test('the barcode of a remnant is unique and the managed statuses cannot be set by hand', function (): void {
    cutSetUp($this);
    $lot = cutRemnant($this, ['barcode' => 'RM-MANUAL-1']);

    $this->postJson(CUT_WMS, ['kind' => 'LINEAR', 'material' => 'Aluminium', 'length_mm' => 1000, 'barcode' => 'RM-MANUAL-1'])->assertUnprocessable()->assertJsonPath('code', 'barcode_in_use');
    $this->putJson(CUT_WMS."/{$lot->id}", ['status' => 'Reserved'])->assertUnprocessable()->assertJsonPath('code', 'status_managed_by_jobs');
    $this->putJson(CUT_WMS."/{$lot->id}", ['barcode' => 'OTHER'])->assertUnprocessable();
});

test('defect zones of a slab are mapped inside its bounds', function (): void {
    cutSetUp($this);
    $slab = cutRemnant($this, ['kind' => 'SHEET', 'material' => 'Marble', 'alloy' => null, 'length_mm' => 2000, 'width_mm' => 1000, 'thickness_mm' => 20]);

    $this->putJson(CUT_WMS."/{$slab->id}/defect-zones", ['zones' => [
        ['x' => 100, 'y' => 50, 'width' => 200, 'height' => 80, 'type' => 'vein'],
        ['x' => 1500, 'y' => 600, 'width' => 120, 'height' => 120, 'type' => 'crack'],
    ]])->assertOk()->assertJsonCount(2, 'data.defect_zones')->assertJsonPath('data.defect_zones.0.type', 'vein');

    $this->putJson(CUT_WMS."/{$slab->id}/defect-zones", ['zones' => [['x' => 1900, 'y' => 0, 'width' => 300, 'height' => 100]]])->assertUnprocessable()->assertJsonPath('code', 'defect_outside_remnant');
    $this->putJson(CUT_WMS."/{$slab->id}/defect-zones", ['zones' => [['x' => 10, 'y' => 10, 'width' => 0, 'height' => 5]]])->assertUnprocessable()->assertJsonValidationErrors(['zones.0.width']);
    $this->putJson(CUT_WMS."/{$slab->id}/defect-zones", ['zones' => []])->assertOk()->assertJsonCount(0, 'data.defect_zones');
});

test('a reserved remnant cannot be changed or deleted', function (): void {
    cutSetUp($this);
    cutProfile($this);
    $lot = cutRemnant($this);
    $job = cutJob($this, cutBarItems());
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();

    expect($lot->refresh()->status->value)->toBe('Reserved');

    $this->putJson(CUT_WMS."/{$lot->id}", ['location' => 'RACK-Z'])->assertUnprocessable()->assertJsonPath('code', 'remnant_locked');
    $this->deleteJson(CUT_WMS."/{$lot->id}")->assertUnprocessable()->assertJsonPath('code', 'remnant_locked');
});

test('remnants of another company are invisible and not used by the solver', function (): void {
    cutSetUp($this);
    cutProfile($this);
    treasuryInTenant($this->otherTenant, fn () => RemnantLot::query()->create([
        'tenant_id' => $this->otherTenant->id, 'barcode' => 'RM-FOREIGN', 'kind' => 'LINEAR', 'material' => 'Aluminium', 'alloy' => '6060', 'length_mm' => 2500,
        'width_mm' => 40, 'thickness_mm' => 3, 'status' => 'Available',
    ]));
    $job = cutJob($this, cutBarItems());

    $this->getJson(CUT_WMS)->assertOk()->assertJsonCount(0, 'data');

    $sources = array_column($this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk()->json('data.patterns'), 'stock_source');
    expect($sources)->not->toContain('REMNANT');
});
