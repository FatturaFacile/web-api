<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/CmmsSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    cmmsSetUp($this);
    $this->travelTo('2028-03-31 12:00:00');
    $this->chain = cmChain($this, 'R');
    $this->from = '2028-03-01';
    $this->to = '2028-03-31';
});

/** Two failures of the component: 2 h and 4 h of downtime in a 31 day month. */
function cmTwoFailures(object $test): void
{
    cmFailure($test, $test->chain['component'], '2028-03-05 08:00:00', '2028-03-05 10:00:00', ['root_cause' => 'Worn bearing']);
    cmFailure($test, $test->chain['component'], '2028-03-20 08:00:00', '2028-03-20 12:00:00', ['root_cause' => 'Worn bearing']);
}

test('MTTR, MTBF and availability follow the failures of the period', function (): void {
    cmTwoFailures($this);

    $asset = collect($this->getJson(CMMS_API."/reports/reliability?from={$this->from}&to={$this->to}&asset_id={$this->chain['component']}")->assertOk()->json('data'))
        ->firstWhere('asset_id', $this->chain['component']);

    // Period: 1 March 00:00 up to now (31 March 12:00) = 732 h; downtime 6 h; operating time 726 h; 2 failures.
    expect($asset['failures_count'])->toBe(2)
        ->and($asset['downtime_minutes'])->toBe(360)
        ->and($asset['mttr_hours'])->toEqual(3)
        ->and($asset['mtbf_hours'])->toEqualWithDelta(363.0, 0.01)
        ->and($asset['availability_percentage'])->toEqualWithDelta(99.18, 0.02);
});

test('a failure of a component counts for every level above it', function (): void {
    cmTwoFailures($this);

    $rows = collect($this->getJson(CMMS_API."/reports/reliability?from={$this->from}&to={$this->to}")->assertOk()->json('data'))->keyBy('asset_id');

    foreach (['plant', 'production_line', 'machine', 'sub_assembly', 'component'] as $level) {
        expect($rows[$this->chain[$level]]['failures_count'])->toBe(2)->and($rows[$this->chain[$level]]['downtime_minutes'])->toBe(360);
    }

    expect($rows[$this->chain['component']]['direct_failures'])->toBe(2)->and($rows[$this->chain['machine']]['direct_failures'])->toBe(0);

    $machines = $this->getJson(CMMS_API."/reports/reliability?from={$this->from}&to={$this->to}&asset_level=machine")->assertOk()->json('data');
    expect($machines)->toHaveCount(1)->and($machines[0]['asset_id'])->toBe($this->chain['machine']);
});

test('an asset without failures is fully available', function (): void {
    $asset = collect($this->getJson(CMMS_API."/reports/reliability?from={$this->from}&to={$this->to}")->json('data'))->firstWhere('asset_id', $this->chain['plant']);

    expect($asset['failures_count'])->toBe(0)->and($asset['mtbf_hours'])->toBeNull()->and($asset['mttr_hours'])->toBeNull()->and($asset['availability_percentage'])->toEqual(100);
});

test('the daily operating hours of the asset scale the operating time', function (): void {
    $id = cmAsset($this, 'R-SHIFT', 'machine', null, ['operating_hours_per_day' => 8]);
    cmFailure($this, $id, '2028-03-05 08:00:00', '2028-03-05 10:00:00');

    $row = collect($this->getJson(CMMS_API."/reports/reliability?from={$this->from}&to={$this->to}&asset_id={$id}")->json('data'))->firstWhere('asset_id', $id);

    // 732 h * 8 / 24 = 244 h scheduled, minus 2 h of downtime.
    expect($row['operating_hours'])->toEqualWithDelta(242.0, 0.01)->and($row['mtbf_hours'])->toEqualWithDelta(242.0, 0.01);
});

test('the dashboard summarises the failures, the work orders and the costs', function (): void {
    cmTwoFailures($this);
    $this->postJson(CMMS_API.'/work-orders', ['asset_id' => $this->chain['machine'], 'title' => 'Open job', 'type' => 'preventive'])->assertCreated();

    $data = $this->getJson(CMMS_API."/reports/dashboard?from={$this->from}&to={$this->to}")->assertOk()->json('data');

    expect($data['failures_count'])->toBe(2)
        ->and($data['downtime_minutes'])->toBe(360)
        ->and($data['mttr_hours'])->toEqual(3)
        ->and($data['open_work_orders'])->toBe(1)
        ->and($data['completed_work_orders'])->toBe(2)
        ->and($data['preventive_ratio'])->toEqualWithDelta(33.3, 0.1)
        ->and($data['work_orders_by_type'])->toEqual(['corrective' => 2, 'preventive' => 1])
        ->and($data['availability_percentage'])->toBeGreaterThan(99.0);
});

test('the Pareto ranks assets and causes by the number of failures', function (): void {
    cmTwoFailures($this);
    $other = cmAsset($this, 'R-OTHER', 'machine');
    cmFailure($this, $other, '2028-03-10 08:00:00', '2028-03-10 09:00:00', ['root_cause' => 'Overheating']);

    $byAsset = $this->getJson(CMMS_API."/reports/pareto?from={$this->from}&to={$this->to}&by=asset")->assertOk()->json('data');
    expect($byAsset[0]['id'])->toBe($this->chain['component'])
        ->and($byAsset[0]['count'])->toBe(2)
        ->and($byAsset[0]['cumulative_percentage'])->toEqualWithDelta(66.7, 0.1)
        ->and($byAsset[1]['cumulative_percentage'])->toEqual(100);

    $byCause = $this->getJson(CMMS_API."/reports/pareto?from={$this->from}&to={$this->to}&by=cause")->assertOk()->json('data');
    expect($byCause[0]['label'])->toBe('Worn bearing')->and($byCause[0]['count'])->toBe(2)->and($byCause[1]['label'])->toBe('Overheating');
});

test('the costs are grouped by asset and by month', function (): void {
    $id = cmFailure($this, $this->chain['component'], '2028-03-05 08:00:00', '2028-03-05 10:00:00');
    $this->postJson(CMMS_API."/work-orders/{$id}/parts", ['product_id' => (string) $this->product->id, 'warehouse_id' => (string) $this->warehouse->id, 'quantity' => 2])->assertStatus(422);

    $open = (string) $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->chain['machine'], 'title' => 'Another', 'failed_at' => '2028-03-30 08:00:00'])->json('data.id');
    $this->postJson(CMMS_API."/work-orders/{$open}/parts", ['product_id' => (string) $this->product->id, 'warehouse_id' => (string) $this->warehouse->id, 'quantity' => 2])->assertCreated();
    $partId = $this->getJson(CMMS_API."/work-orders/{$open}")->json('data.parts.0.id');
    $this->postJson(CMMS_API."/work-orders/{$open}/parts/{$partId}/consume")->assertOk();

    $costs = $this->getJson(CMMS_API."/reports/costs?from={$this->from}&to={$this->to}")->assertOk()->json('data');

    expect($costs['by_asset'][0]['code'])->toBe('R-MACH')
        ->and($costs['by_asset'][0]['parts'])->toEqual(25)
        ->and($costs['by_month'][0]['month'])->toBe('2028-03')
        ->and($costs['by_month'][0]['total'])->toEqual(25);
});

test('the summary of an asset reports its reliability and cost', function (): void {
    cmTwoFailures($this);

    $summary = $this->getJson(CMMS_API."/assets/{$this->chain['machine']}/summary?from={$this->from}&to={$this->to}")->assertOk()->json('data');

    expect($summary['failures_count'])->toBe(2)
        ->and($summary['mttr_hours'])->toEqual(3)
        ->and($summary['open_work_orders'])->toBe(0)
        ->and($summary['availability_percentage'])->toBeGreaterThan(99.0);
});
