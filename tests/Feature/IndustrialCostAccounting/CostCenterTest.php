<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\IndustrialCostAccounting\Models\CostAllocationDriver;
use Modules\IndustrialCostAccounting\Models\IndustrialCostCenter;

require_once __DIR__.'/IndustrialCostSupport.php';

uses(RefreshDatabase::class);

test('a cost center is created with its capacity, pools and imputed-cost parameters', function (): void {
    icaSetUp($this);

    $this->postJson(ICA_API.'/cost-centers', icaCenterPayload([
        'kalkulatorische_depreciation_delta' => 1200, 'kalkulatorische_interest_rate' => 0.05, 'invested_capital_base' => 240000, 'gl_account_prefix' => '6100',
    ]))
        ->assertCreated()
        ->assertJsonPath('data.code', 'P1')
        ->assertJsonPath('data.category', 'ProductionDirect')
        ->assertJsonPath('data.capacity_normal_hours', 1000.0)
        ->assertJsonPath('data.kalkulatorische_interest_rate', 0.05)
        ->assertJsonPath('data.gl_account_prefix', '6100')
        ->assertJsonPath('data.is_active', true);

    $this->getJson(ICA_API.'/cost-centers')->assertOk()->assertJsonCount(1, 'data');
});

test('the code and the category are required and the code is unique in the company', function (): void {
    icaSetUp($this);
    icaCenter($this);

    $this->postJson(ICA_API.'/cost-centers', ['name' => 'Missing'])->assertUnprocessable()->assertJsonValidationErrors(['code', 'category']);
    $this->postJson(ICA_API.'/cost-centers', icaCenterPayload())->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->postJson(ICA_API.'/cost-centers', icaCenterPayload(['code' => 'P9', 'category' => 'Unknown']))->assertUnprocessable()->assertJsonValidationErrors(['category']);
});

test('another company may reuse a code and never sees the cost centers of this one', function (): void {
    icaSetUp($this);
    icaCenter($this);
    icaForeignCenter($this);

    $codes = collect($this->getJson(ICA_API.'/cost-centers')->assertOk()->json('data'))->pluck('code')->all();

    expect($codes)->toBe(['P1']);
});

test('a read-only accountant reads the cost centers but cannot write', function (): void {
    icaSetUp($this, 'accountant_readonly');

    $this->getJson(ICA_API.'/cost-centers')->assertOk();
    $this->postJson(ICA_API.'/cost-centers', icaCenterPayload())->assertForbidden();
});

test('a member without the module cannot even read it', function (): void {
    icaSetUp($this, 'member');

    $this->getJson(ICA_API.'/cost-centers')->assertForbidden();
});

test('a cost center cannot become the child of its own descendant', function (): void {
    icaSetUp($this);
    $parent = icaCenter($this, ['code' => 'A', 'name' => 'A']);
    $child = icaCenter($this, ['code' => 'B', 'name' => 'B', 'parent_id' => $parent]);

    $this->putJson(ICA_API.'/cost-centers/'.$parent, ['parent_id' => $child])
        ->assertUnprocessable()
        ->assertJsonPath('code', 'cost_center_cycle');
});

test('a cost center with children cannot be deleted, a leaf can', function (): void {
    icaSetUp($this);
    $parent = icaCenter($this, ['code' => 'A', 'name' => 'A']);
    $child = icaCenter($this, ['code' => 'B', 'name' => 'B', 'parent_id' => $parent]);

    $this->deleteJson(ICA_API.'/cost-centers/'.$parent)->assertConflict()->assertJsonPath('code', 'cost_center_has_children');
    $this->deleteJson(ICA_API.'/cost-centers/'.$child)->assertOk();

    expect(IndustrialCostCenter::query()->whereKey($child)->exists())->toBeFalse();
});

test('the default drivers are global, readable by every company and read-only', function (): void {
    icaSetUp($this);

    $codes = collect($this->getJson(ICA_API.'/drivers')->assertOk()->json('data'))->pluck('code')->all();

    expect($codes)->toContain('sqm', 'kwh', 'machine_hours', 'man_hours', 'setup_count', 'quality_checks', 'order_lines', 'pallet_moves');

    $global = CostAllocationDriver::query()->where('code', 'sqm')->firstOrFail();

    $this->putJson(ICA_API.'/drivers/'.$global->id, ['name' => 'Changed'])->assertConflict()->assertJsonPath('code', 'global_driver_read_only');
});

test('an own driver is created and changed', function (): void {
    icaSetUp($this);

    $id = (string) $this->postJson(ICA_API.'/drivers', ['code' => 'weld_meters', 'name' => 'Weld meters', 'unit_of_measure' => 'm', 'source_module' => 'MANUAL', 'driver_type' => 'VARIABLE'])
        ->assertCreated()
        ->assertJsonPath('data.is_global', false)
        ->json('data.id');

    $this->putJson(ICA_API.'/drivers/'.$id, ['name' => 'Weld length'])->assertOk()->assertJsonPath('data.name', 'Weld length');
    $this->postJson(ICA_API.'/drivers', ['code' => 'weld_meters', 'name' => 'Dup', 'unit_of_measure' => 'm'])->assertUnprocessable()->assertJsonValidationErrors(['code']);
});

test('the driver matrix upserts cells, removes the empty ones and refuses a center cedeing to itself', function (): void {
    icaSetUp($this);
    $ids = icaBab($this);

    $cells = $this->getJson(ICA_API.'/driver-matrix?period_year=2027&period_month=1')->assertOk()->json('data');
    expect($cells)->toHaveCount(6);

    $this->putJson(ICA_API.'/driver-matrix', [
        'period_year' => 2027, 'period_month' => 1,
        'cells' => [['source_cost_center_id' => $ids['M'], 'target_cost_center_id' => $ids['E'], 'driver_quantity' => 0]],
    ])->assertOk()->assertJsonCount(5, 'data');

    $this->putJson(ICA_API.'/driver-matrix', [
        'period_year' => 2027, 'period_month' => 1,
        'cells' => [['source_cost_center_id' => $ids['M'], 'target_cost_center_id' => $ids['M'], 'driver_quantity' => 5]],
    ])->assertUnprocessable()->assertJsonPath('code', 'matrix_self_allocation');
});

test('the driver sync answers without ERP data', function (): void {
    icaSetUp($this);

    $this->postJson(ICA_API.'/driver-matrix/sync', ['period_year' => 2027, 'period_month' => 1])->assertOk()->assertJsonPath('data.synced_pools', 0);
});
