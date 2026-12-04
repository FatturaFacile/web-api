<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\JobCostAllocation\Models\AllocationDriverWeight;
use Modules\JobCostAllocation\Models\CostAllocationPool;

require_once __DIR__.'/JobCostAllocationSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => jcaSetUp($this));

test('a pool is created with its allocation key and read back', function (): void {
    $id = jcaPool($this, [
        'code' => 'workshop',
        'name' => 'Workshop costs',
        'cost_tier' => 'industrial_overhead',
        'driver_type' => 'machine_hours',
        'fallback_driver_type' => 'direct_labor_hours',
        'source_account_codes' => ['6100*', '6110'],
        'eligibility_filters' => ['project_types' => ['installation']],
    ]);

    $this->getJson(JCA_API.'/pools/'.$id)->assertOk()
        ->assertJsonPath('data.code', 'WORKSHOP')
        ->assertJsonPath('data.cost_tier', 'industrial_overhead')
        ->assertJsonPath('data.driver_is_manual', true)
        ->assertJsonPath('data.fallback_driver_type', 'direct_labor_hours')
        ->assertJsonPath('data.source_account_codes', ['6100*', '6110'])
        ->assertJsonPath('data.eligibility_filters.project_types', ['installation']);

    $this->getJson(JCA_API.'/pools')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 1);
});

test('a pool needs a source account or cost center', function (): void {
    $this->postJson(JCA_API.'/pools', ['code' => 'EMPTY', 'name' => 'No source', 'cost_tier' => 'general_admin', 'driver_type' => 'production_value'])
        ->assertStatus(422)
        ->assertJsonPath('code', 'pool_needs_a_source');
});

test('the fallback key must differ from the main key', function (): void {
    $this->postJson(JCA_API.'/pools', [
        'code' => 'SAME', 'name' => 'Same keys', 'cost_tier' => 'general_admin', 'driver_type' => 'production_value',
        'fallback_driver_type' => 'production_value', 'source_account_codes' => ['6500*'],
    ])->assertStatus(422)->assertJsonPath('code', 'fallback_equals_driver');
});

test('the code is unique inside the company and the tier and key are validated', function (): void {
    jcaPool($this, ['code' => 'DUP']);

    $this->postJson(JCA_API.'/pools', ['code' => 'DUP', 'name' => 'Again', 'cost_tier' => 'general_admin', 'driver_type' => 'production_value', 'source_account_codes' => ['6500*']])
        ->assertStatus(422)->assertJsonValidationErrors(['code']);

    $this->postJson(JCA_API.'/pools', ['code' => 'BAD', 'name' => 'Bad', 'cost_tier' => 'selling', 'driver_type' => 'pi', 'source_account_codes' => ['6500*']])
        ->assertStatus(422)->assertJsonValidationErrors(['cost_tier', 'driver_type']);
});

test('a pool can be changed and keeps its own code on update', function (): void {
    $id = jcaPool($this, ['code' => 'KEEP']);

    $this->putJson(JCA_API.'/pools/'.$id, ['code' => 'KEEP', 'name' => 'Renamed', 'is_active' => false])
        ->assertOk()
        ->assertJsonPath('data.name', 'Renamed')
        ->assertJsonPath('data.is_active', false);
});

test('a pool without postings is deleted', function (): void {
    $id = jcaPool($this);

    $this->deleteJson(JCA_API.'/pools/'.$id)->assertOk();

    expect(CostAllocationPool::query()->find($id))->toBeNull();
});

test('a driver base for a job that does not exist in the company is refused', function (): void {
    $id = jcaPool($this, ['driver_type' => 'workshop_square_meters']);

    $this->putJson(JCA_API.'/pools/'.$id.'/driver-weights', [
        'year' => 2026, 'month' => 3,
        'bases' => [['project_id' => Str::uuid()->toString(), 'raw_base_value' => 100]],
    ])->assertStatus(422)->assertJsonValidationErrors(['bases.0.project_id']);
});

test('the driver weights cannot be set on a pool whose keys are computed by the system', function (): void {
    $id = jcaPool($this, ['driver_type' => 'direct_labor_hours']);

    $this->putJson(JCA_API.'/pools/'.$id.'/driver-weights', ['year' => 2026, 'month' => 3, 'bases' => []])
        ->assertStatus(422)->assertJsonPath('code', 'driver_is_not_manual');
});

test('the manual driver bases of a pool replace the previous ones and drive the allocation', function (): void {
    [$one, $two] = [jcaJob('J-1'), jcaJob('J-2')];
    $this->source->jobs = [$one, $two];
    $this->source->poolAmounts = ['SQM' => '100.00'];
    $id = jcaPool($this, ['code' => 'SQM', 'driver_type' => 'workshop_square_meters']);

    AllocationDriverWeight::query()->create([
        'run_id' => null, 'pool_id' => $id, 'project_id' => $one->id, 'period_year' => 2026, 'period_month' => 3,
        'driver_type' => 'workshop_square_meters', 'raw_base_value' => '300', 'weight_percentage' => '75', 'is_manual_override' => true,
    ]);
    AllocationDriverWeight::query()->create([
        'run_id' => null, 'pool_id' => $id, 'project_id' => $two->id, 'period_year' => 2026, 'period_month' => 3,
        'driver_type' => 'workshop_square_meters', 'raw_base_value' => '100', 'weight_percentage' => '25', 'is_manual_override' => true,
    ]);

    $run = jcaSimulate($this);
    $pool = collect($run['preview']['pools'])->firstWhere('code', 'SQM');

    expect($pool['manual_bases'])->toBeTrue()
        ->and($pool['amounts'][$one->id])->toBe('75.00')
        ->and($pool['amounts'][$two->id])->toBe('25.00')
        ->and($pool['weights'][$one->id])->toBe('75.000000');

    $this->getJson(JCA_API.'/pools/'.$id.'/driver-weights?year=2026&month=3')->assertOk()->assertJsonCount(2, 'data');
});

test('the fallback key is used when the main key has no base', function (): void {
    [$one, $two] = [jcaJob('J-1'), jcaJob('J-2')];
    $this->source->jobs = [$one, $two];
    $this->source->poolAmounts = ['FALLBACK' => '90.00'];
    $this->source->bases = ['direct_labor_hours' => [$one->id => '1', $two->id => '2']];
    jcaPool($this, ['code' => 'FALLBACK', 'driver_type' => 'workshop_square_meters', 'fallback_driver_type' => 'direct_labor_hours']);

    $pool = collect(jcaSimulate($this)['preview']['pools'])->firstWhere('code', 'FALLBACK');

    expect($pool['used_fallback_driver'])->toBeTrue()
        ->and($pool['driver_type'])->toBe('direct_labor_hours')
        ->and($pool['amounts'][$one->id])->toBe('30.00')
        ->and($pool['amounts'][$two->id])->toBe('60.00');
});

test('the eligibility filters keep a job out of the pool', function (): void {
    [$one, $two] = [jcaJob('J-1'), jcaJob('J-2')];
    $this->source->jobs = [$one, $two];
    $this->source->poolAmounts = ['ELIGIBLE' => '100.00'];
    $this->source->bases = ['direct_labor_hours' => [$one->id => '1', $two->id => '1']];
    jcaPool($this, ['code' => 'ELIGIBLE', 'eligibility_filters' => ['excluded_project_ids' => [$two->id]]]);

    $pool = collect(jcaSimulate($this)['preview']['pools'])->firstWhere('code', 'ELIGIBLE');

    expect($pool['amounts'])->toHaveCount(1)->and($pool['amounts'][$one->id])->toBe('100.00');
});
