<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\IndustrialCostAccounting\Models\CostAllocationCascadeRun;

require_once __DIR__.'/IndustrialCostSupport.php';

uses(RefreshDatabase::class);

test('the step-down simulation cascades the service centers onto the presses', function (): void {
    icaSetUp($this);
    $ids = icaBab($this);

    $response = $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids))
        ->assertOk()
        ->assertJsonPath('data.status', 'SIMULATED')
        ->assertJsonPath('data.allocation_method', 'STEP_DOWN');
    $results = $response->json('data.results');

    expect(icaResult($results, 'P1')['total_allocated_cost'])->toBe(2750.0)
        ->and(icaResult($results, 'P2')['total_allocated_cost'])->toBe(3750.0)
        ->and(icaResult($results, 'M')['total_allocated_cost'])->toBe(0.0)
        ->and(icaResult($results, 'E')['secondary_received_costs'])->toBe(250.0)
        ->and(icaResult($results, 'P1')['secondary_received_costs'])->toBe(750.0);
});

test('the reciprocal simulation solves the mutual services of maintenance and energy', function (): void {
    icaSetUp($this);
    $ids = icaBab($this);

    $results = $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids, 'IT_OIC13', 'RECIPROCAL_MATRIX'))->assertOk()->json('data.results');

    expect(icaResult($results, 'P1')['total_allocated_cost'])->toBe(2800.0)
        ->and(icaResult($results, 'P2')['total_allocated_cost'])->toBe(3700.0)
        ->and(icaResult($results, 'M')['secondary_ceded_costs'])->toBe(1200.0)
        ->and(icaResult($results, 'E')['secondary_ceded_costs'])->toBe(800.0);
});

test('the Swiss methodology adds the imputed depreciation and interest, the Italian one ignores them', function (): void {
    icaSetUp($this);
    $ids = icaBab($this);
    $this->putJson(ICA_API.'/cost-centers/'.$ids['P1'], ['kalkulatorische_depreciation_delta' => 1200, 'kalkulatorische_interest_rate' => 0.05, 'invested_capital_base' => 240000])->assertOk();

    $swiss = $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids, 'CH_BAB_FER'))->assertOk();
    $italian = $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids, 'IT_OIC13'))->assertOk();

    // 1'200 depreciation delta + 240'000 × 5 % / 12 = 1'000 of interest.
    expect(icaResult($swiss->json('data.results'), 'P1')['kalkulatorische_costs'])->toBe(2200.0)
        ->and(icaResult($swiss->json('data.results'), 'P1')['total_allocated_cost'])->toBe(4950.0)
        ->and(icaResult($italian->json('data.results'), 'P1')['kalkulatorische_costs'])->toBe(0.0)
        ->and(icaResult($italian->json('data.results'), 'P1')['total_allocated_cost'])->toBe(2750.0)
        ->and($swiss->json('data.kalkulatorische_adjustments.0.total'))->toBe(2200.0);
});

test('a new simulation replaces the previous one of the same period, standard and method', function (): void {
    icaSetUp($this);
    $ids = icaBab($this);

    $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids))->assertOk();
    $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids))->assertOk();

    expect(CostAllocationCascadeRun::query()->count())->toBe(1);
});

test('the variances split into price, efficiency and volume absorption per press', function (): void {
    icaSetUp($this);
    $ids = icaBab($this);
    $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids))->assertOk();

    $response = $this->getJson(ICA_API.'/variances?period_year=2027&period_month=1')->assertOk()->assertJsonPath('data.accounting_standard', 'IT_OIC13');
    $p1 = collect($response->json('data.centers'))->firstWhere('code', 'P1');

    // P1: cost 2'750 on 800 h = 3.4375 against a standard rate of 5; 780 standard hours; normal capacity 1'000 h on a fixed pool of 2'000.
    expect($p1['price_variance'])->toBe(-1250.0)
        ->and($p1['efficiency_variance'])->toBe(100.0)
        ->and($p1['volume_absorption_variance'])->toBe(400.0)
        ->and($p1['total_variance'])->toBe(-750.0)
        ->and($p1['favorable'])->toBeTrue()
        ->and(collect($response->json('data.centers'))->pluck('code')->sort()->values()->all())->toBe(['P1', 'P2']);
});

test('closing the period posts the analytical entries and the period cannot be closed twice', function (): void {
    icaSetUp($this);
    $ids = icaBab($this);

    $run = (string) $this->postJson(ICA_API.'/allocation-runs/close', icaRunPayload($ids))
        ->assertCreated()
        ->assertJsonPath('data.status', 'CLOSED')
        ->json('data.id');

    expect(CostAllocationCascadeRun::query()->findOrFail($run)->closed_at)->not->toBeNull();

    $entries = collect($this->getJson(ICA_API.'/allocation-runs/'.$run.'/journal')->assertOk()->json('data'));

    expect($entries->where('kind', 'primary')->sum('amount'))->toBe(6500.0)
        ->and($entries->where('kind', 'secondary')->sum('amount'))->toBe(1750.0)
        ->and($entries->where('kind', 'absorption')->sum('amount'))->toBe(6500.0)
        ->and($entries->where('kind', 'absorption')->every(fn (array $e): bool => $e['debit']['code'] === 'WIP'))->toBeTrue();

    $this->postJson(ICA_API.'/allocation-runs/close', icaRunPayload($ids))->assertConflict()->assertJsonPath('code', 'period_already_closed');
    $this->postJson(ICA_API.'/allocation-runs/close', icaRunPayload($ids, 'CH_BAB_FER'))->assertCreated();
});

test('the BAB sheet has one column per center and a row per cost tier with the outflows negative', function (): void {
    icaSetUp($this);
    $ids = icaBab($this);
    $run = (string) $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids))->json('data.id');

    $sheet = $this->getJson(ICA_API.'/allocation-runs/'.$run.'/matrix')->assertOk();
    $rows = collect($sheet->json('data.rows'))->keyBy('key');

    expect($sheet->json('data.columns'))->toHaveCount(4)
        ->and($rows->keys()->all())->toContain('primary_fixed', 'secondary_received', 'secondary_ceded', 'total', 'actual_rate', 'standard_rate')
        ->and($rows['secondary_ceded']['values'][$ids['M']])->toBe(-1000.0)
        ->and($rows['total']['values'][$ids['P1']])->toBe(2750.0)
        ->and(count($sheet->json('data.transfers')))->toBe(5);
});

test('the Sankey graph links the primary costs to the centers and the centers to each other', function (): void {
    icaSetUp($this);
    $ids = icaBab($this);
    $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids))->assertOk();

    $graph = $this->getJson(ICA_API.'/cost-flows?period_year=2027&period_month=1')->assertOk()->json('data');
    $fromPrimary = collect($graph['links'])->where('source', 'primary:payables')->sum('value');

    expect($fromPrimary)->toBe(6500.0)
        ->and(collect($graph['nodes'])->pluck('id')->all())->toContain('primary:payables', 'center:'.$ids['P1'])
        ->and(collect($graph['links'])->contains(fn (array $l): bool => $l['source'] === 'center:'.$ids['M'] && $l['target'] === 'center:'.$ids['P1']))->toBeTrue();
});

test('a run needs at least one production center', function (): void {
    icaSetUp($this);
    $ids = ['M' => icaCenter($this, ['code' => 'M', 'category' => 'AuxiliaryService', 'name' => 'Maintenance'])];

    $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids + ['P1' => $ids['M'], 'P2' => $ids['M']]))
        ->assertUnprocessable()
        ->assertJsonPath('code', 'no_production_center');
});

test('a closed loop of service centers is reported instead of looping forever', function (): void {
    icaSetUp($this);
    $a = icaCenter($this, ['code' => 'A', 'name' => 'A', 'category' => 'AuxiliaryService', 'allocation_order' => 1, 'fixed_cost_pool' => 100]);
    $b = icaCenter($this, ['code' => 'B', 'name' => 'B', 'category' => 'AuxiliaryService', 'allocation_order' => 2, 'fixed_cost_pool' => 100]);
    $p = icaCenter($this, ['code' => 'P', 'name' => 'P']);
    $this->putJson(ICA_API.'/driver-matrix', ['period_year' => 2027, 'period_month' => 1, 'cells' => [
        ['source_cost_center_id' => $a, 'target_cost_center_id' => $b, 'driver_quantity' => 1],
        ['source_cost_center_id' => $b, 'target_cost_center_id' => $a, 'driver_quantity' => 1],
    ]])->assertOk();

    $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload(['P1' => $p, 'P2' => $p], 'IT_OIC13', 'RECIPROCAL_MATRIX'))
        ->assertUnprocessable()
        ->assertJsonPath('code', 'reciprocal_matrix_singular');
});

test('the run request is validated', function (): void {
    icaSetUp($this);

    $this->postJson(ICA_API.'/allocation-runs/simulate', ['period_year' => 1999, 'period_month' => 13, 'accounting_standard' => 'X', 'allocation_method' => 'Y'])
        ->assertUnprocessable()
        ->assertJsonValidationErrors(['period_year', 'period_month', 'accounting_standard', 'allocation_method']);
});

test('a read-only accountant can read the runs but not run or close the allocation', function (): void {
    icaSetUp($this, 'accountant_readonly');
    $payload = icaRunPayload(['P1' => (string) Str::uuid(), 'P2' => (string) Str::uuid()]);

    $this->getJson(ICA_API.'/allocation-runs')->assertOk();
    $this->postJson(ICA_API.'/allocation-runs/simulate', $payload)->assertForbidden();
    $this->postJson(ICA_API.'/allocation-runs/close', $payload)->assertForbidden();
});

test('the runs of another company are not visible', function (): void {
    icaSetUp($this);
    $ids = icaBab($this);
    $this->postJson(ICA_API.'/allocation-runs/simulate', icaRunPayload($ids))->assertOk();

    $foreign = icaForeignRun($this);

    $this->getJson(ICA_API.'/allocation-runs')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(ICA_API.'/allocation-runs/'.$foreign->id)->assertNotFound();
});
