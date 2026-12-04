<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Facades\DB;
use Modules\MultiEchelonInventory\Models\InventoryOptimizationPolicy;

require_once __DIR__.'/MultiEchelonSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    meioSetUp($this);
});

it('creates the default policy with the template values the first time it is read', function (): void {
    $policy = $this->getJson(MEIO_API.'/policies')->assertOk()
        ->assertJsonPath('data.warehouses', [])
        ->json('data.default');

    expect($policy['warehouse_id'])->toBeNull()
        ->and($policy['abc_criterion'])->toBe('revenue')
        ->and($policy['abc_a_pct'])->toEqual(80)
        ->and($policy['abc_b_pct'])->toEqual(15)
        ->and($policy['abc_c_pct'])->toEqual(5)
        ->and($policy['lookback_months'])->toBe(12)
        ->and($policy['xyz_x_max_cv'])->toEqual(0.5)
        ->and($policy['xyz_y_max_cv'])->toEqual(1.0)
        ->and($policy['service_levels'])->toHaveCount(9)
        ->and($policy['service_levels']['AX'])->toEqual(99)
        ->and($policy['service_levels']['BY'])->toEqual(95)
        ->and($policy['service_levels']['CZ'])->toEqual(85)
        ->and($policy['excess_stock_days'])->toBe(60);

    $this->getJson(MEIO_API.'/policies')->assertOk();
    expect(meioIn($this, fn () => InventoryOptimizationPolicy::query()->count()))->toBe(1);
});

it('saves the default policy and a separate policy for one warehouse', function (): void {
    $this->putJson(MEIO_API.'/policies', ['abc_a_pct' => 70, 'abc_b_pct' => 20, 'abc_c_pct' => 10, 'excess_stock_days' => 45, 'service_levels' => ['AX' => 99.5]])
        ->assertOk()
        ->assertJsonPath('data.abc_a_pct', 70)
        ->assertJsonPath('data.excess_stock_days', 45)
        ->assertJsonPath('data.service_levels.AX', 99.5)
        ->assertJsonPath('data.service_levels.BY', 95);

    $this->putJson(MEIO_API.'/policies', ['warehouse_id' => $this->branch->id, 'abc_criterion' => 'pick_frequency', 'ordering_cost' => 80, 'holding_cost_rate_pct' => 25])
        ->assertOk()
        ->assertJsonPath('data.warehouse_id', $this->branch->id)
        ->assertJsonPath('data.abc_criterion', 'pick_frequency');

    $all = $this->getJson(MEIO_API.'/policies')->assertOk()->json('data');

    expect($all['default']['abc_criterion'])->toBe('revenue')
        ->and($all['default']['abc_a_pct'])->toEqual(70)
        ->and($all['warehouses'])->toHaveCount(1)
        ->and($all['warehouses'][0]['ordering_cost'])->toEqual(80)
        ->and(meioIn($this, fn () => InventoryOptimizationPolicy::query()->count()))->toBe(2);

    // Saving the warehouse policy again changes it, it does not add one.
    $this->putJson(MEIO_API.'/policies', ['warehouse_id' => $this->branch->id, 'excess_stock_days' => 30])->assertOk();
    expect(meioIn($this, fn () => InventoryOptimizationPolicy::query()->where('warehouse_id', $this->branch->id)->count()))->toBe(1);
});

it('refuses a policy that does not add up or is out of range', function (array $payload, string $field): void {
    $this->putJson(MEIO_API.'/policies', $payload)->assertUnprocessable()->assertJsonValidationErrors($field);
})->with([
    'ABC shares not 100' => [['abc_a_pct' => 80, 'abc_b_pct' => 15, 'abc_c_pct' => 10], 'abc_a_pct'],
    'ABC share missing' => [['abc_a_pct' => 80, 'abc_b_pct' => 20], 'abc_c_pct'],
    'Y threshold below X' => [['xyz_x_max_cv' => 0.8, 'xyz_y_max_cv' => 0.6], 'xyz_y_max_cv'],
    'Croston alpha too high' => [['croston_alpha' => 0.5], 'croston_alpha'],
    'service level above 99.99' => [['service_levels' => ['AX' => 100]], 'service_levels.AX'],
    'service level below 50' => [['service_levels' => ['CZ' => 40]], 'service_levels.CZ'],
    'unknown criterion' => [['abc_criterion' => 'weight'], 'abc_criterion'],
    'negative ordering cost' => [['ordering_cost' => -1], 'ordering_cost'],
]);

it('refuses a warehouse of another company', function (): void {
    [$foreign] = meioWarehouse($this->otherTenant, 'OTH', false);

    $this->putJson(MEIO_API.'/policies', ['warehouse_id' => $foreign->id, 'excess_stock_days' => 30])->assertUnprocessable()->assertJsonValidationErrors('warehouse_id');
    $this->postJson(MEIO_API.'/recalculate', ['warehouse_id' => $foreign->id])->assertUnprocessable()->assertJsonValidationErrors('warehouse_id');
});

it('lets every member read but only an inventory manager write', function (): void {
    billingActAs($this, $this->accountant);

    $this->getJson(MEIO_API.'/policies')->assertOk();
    $this->getJson(MEIO_API.'/matrix')->assertOk();
    $this->putJson(MEIO_API.'/policies', ['excess_stock_days' => 30])->assertForbidden();
    $this->postJson(MEIO_API.'/recalculate')->assertForbidden();
    $this->postJson(MEIO_API.'/simulate/apply', ['service_levels' => ['AX' => 99.5]])->assertForbidden();
});

it('recalculates the classification, the parameters and the transfer suggestions of the company', function (): void {
    $summary = meioRecalculate($this);

    // 2 items over the company + 2 in the branch + 2 in the hub; 4 item-warehouse pairs; the hub lends FAST and SLOW to the branch.
    expect($summary['period_year'])->toBe(2026)
        ->and($summary['period_month'])->toBe(6)
        ->and($summary['classified'])->toBe(6)
        ->and($summary['calculated'])->toBe(4)
        ->and($summary['transfer_suggestions'])->toBe(2)
        ->and(meioRowCount('abc_xyz_classifications'))->toBe(6)
        ->and(meioRowCount('safety_stock_calculations'))->toBe(4)
        ->and(meioRowCount('inter_branch_transfer_suggestions'))->toBe(2)
        ->and(meioRowCount('seasonal_indices'))->toBe(48);
});

it('gives the same rows when it runs again', function (): void {
    meioRecalculate($this);
    $again = meioRecalculate($this);

    expect($again['classified'])->toBe(6)
        ->and(meioRowCount('abc_xyz_classifications'))->toBe(6)
        ->and(meioRowCount('safety_stock_calculations'))->toBe(4)
        ->and(meioRowCount('seasonal_indices'))->toBe(48)
        ->and(meioRowCount('inter_branch_transfer_suggestions'))->toBe(2);
});

it('recalculates one warehouse and leaves the others as they were', function (): void {
    meioRecalculate($this);
    $hubBefore = DB::table('safety_stock_calculations')->where('warehouse_id', $this->hub->id)->pluck('id')->sort()->values()->all();

    $this->travelTo('2026-06-16 07:00:00');
    $summary = meioRecalculate($this, $this->branch->id);

    // The company classification (2) and the branch (2), the branch parameters (2) and its suggestions (2).
    expect($summary['classified'])->toBe(4)
        ->and($summary['calculated'])->toBe(2)
        ->and($summary['transfer_suggestions'])->toBe(2)
        ->and(DB::table('safety_stock_calculations')->where('warehouse_id', $this->hub->id)->pluck('id')->sort()->values()->all())->toBe($hubBefore)
        ->and(DB::table('safety_stock_calculations')->where('warehouse_id', $this->branch->id)->count())->toBe(4);

    // The reads show the latest calculation of each warehouse.
    $rows = $this->getJson(MEIO_API.'/parameters?per_page=100')->assertOk()->json('data');
    expect($rows)->toHaveCount(4)
        ->and(collect($rows)->where('warehouse_id', $this->branch->id)->pluck('calculation_date')->unique()->values()->all())->toBe(['2026-06-16'])
        ->and(collect($rows)->where('warehouse_id', $this->hub->id)->pluck('calculation_date')->unique()->values()->all())->toBe(['2026-06-15']);
});

it('recalculates nothing for a company without warehouses', function (): void {
    billingActor($this, 'admin', $this->otherTenant);

    $summary = meioRecalculate($this);

    expect($summary['classified'])->toBe(0)->and($summary['calculated'])->toBe(0)->and($summary['transfer_suggestions'])->toBe(0);
});

it('runs from the command for one company, in the foreground', function (): void {
    $this->artisan('inventory:optimize-multi-echelon', ['--tenant' => $this->tenant->id, '--sync' => true])->assertSuccessful();

    expect(DB::table('abc_xyz_classifications')->where('tenant_id', $this->tenant->id)->count())->toBe(6)
        ->and(DB::table('abc_xyz_classifications')->where('tenant_id', $this->otherTenant->id)->count())->toBe(0);
});

it('registers the monthly recalculation of every company in the scheduler', function (): void {
    Artisan::call('schedule:list');
    $output = Artisan::output();

    expect($output)->toContain('inventory:optimize-multi-echelon')->toContain('40 3 1 * *');
});
