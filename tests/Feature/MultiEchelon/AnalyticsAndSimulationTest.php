<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\MultiEchelonInventory\Domain\Services\InverseNormal;

require_once __DIR__.'/MultiEchelonSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    meioSetUp($this);
    meioRecalculate($this);
});

it('measures the capital tied up in stock, the turnover and the days of inventory', function (): void {
    $analytics = $this->getJson(MEIO_API.'/analytics')->assertOk()->json('data');

    // Stock: FAST 605 and SLOW 20 at 10.00 = 6250.00. Issued over the last 12 months (15 June 2025 - 15 June 2026) at cost:
    // FAST 500 (20 June) + 11 months x 1000, SLOW 2 x 50 = 11600.00. ITR = 11600 / 6250 = 1.856, DSI = 365 / 1.856.
    expect($analytics['currency'])->toBe('EUR')
        ->and($analytics['immobilized_capital'])->toEqual(6250)
        ->and($analytics['average_inventory_value'])->toEqual(6250)
        ->and($analytics['cogs_annual'])->toEqual(11600)
        ->and($analytics['inventory_turnover_ratio'])->toEqualWithDelta(1.856, 1e-3)
        ->and($analytics['days_sales_of_inventory'])->toEqualWithDelta(196.7, 0.1);
});

it('limits the working capital to one warehouse', function (): void {
    $branch = $this->getJson(MEIO_API.'/analytics?warehouse_id='.$this->branch->id)->assertOk()->json('data');
    $hub = $this->getJson(MEIO_API.'/analytics?warehouse_id='.$this->hub->id)->assertOk()->json('data');

    expect($branch['immobilized_capital'])->toEqual(50)
        ->and($branch['cogs_annual'])->toEqual(11600)
        ->and($hub['immobilized_capital'])->toEqual(6200)
        ->and($hub['cogs_annual'])->toEqual(0)
        ->and($hub['inventory_turnover_ratio'])->toEqual(0)
        ->and($hub['days_sales_of_inventory'])->toEqual(0);
});

it('has no slow or obsolete stock while everything moved or arrived recently', function (): void {
    $slob = $this->getJson(MEIO_API.'/analytics')->assertOk()->json('data.slob');

    expect($slob['total_value'])->toEqual(0)
        ->and($slob['share_pct'])->toEqual(0)
        ->and($slob['dead_stock_z_value'])->toEqual(0)
        ->and(array_column($slob['buckets'], 'key'))->toBe(['90', '180', '365']);
});

it('ages the stock that has not moved into the SLOB buckets and values the dead stock of class Z', function (): void {
    // The hub stock arrived long ago: SLOW 530 days ago, FAST 120 days ago. Neither ever left the hub.
    DB::table('stock_quants')->where('stock_item_id', $this->slow->id)->where('warehouse_bin_id', $this->hubBin->id)->update(['created_at' => '2025-01-01 08:00:00']);
    DB::table('stock_quants')->where('stock_item_id', $this->fast->id)->where('warehouse_bin_id', $this->hubBin->id)->update(['created_at' => '2026-02-15 08:00:00']);

    $slob = $this->getJson(MEIO_API.'/analytics')->assertOk()->json('data.slob');
    $buckets = collect($slob['buckets'])->keyBy('key');

    // FAST at the hub 6000 (120 days: bucket 90), SLOW at the hub 200 (530 days: bucket 365), both class Z at the hub (nothing is sold there).
    expect($buckets['90']['value'])->toEqual(6000)
        ->and($buckets['90']['item_count'])->toBe(1)
        ->and($buckets['180']['value'])->toEqual(0)
        ->and($buckets['365']['value'])->toEqual(200)
        ->and($slob['total_value'])->toEqual(6200)
        ->and($slob['share_pct'])->toEqualWithDelta(99.2, 0.01)
        ->and($slob['dead_stock_z_value'])->toEqual(6200);
});

it('does not count stock that is still selling as slow moving even when it is old', function (): void {
    DB::table('stock_quants')->where('stock_item_id', $this->fast->id)->where('warehouse_bin_id', $this->branchBin->id)->update(['created_at' => '2024-01-01 08:00:00']);

    $slob = $this->getJson(MEIO_API.'/analytics?warehouse_id='.$this->branch->id)->assertOk()->json('data.slob');

    // The branch issued FAST on 20 May 2026: 26 days idle.
    expect($slob['total_value'])->toEqual(0);
});

it('simulates other service levels without touching the policy', function (): void {
    $fast = meioParameter($this, 'FAST-1', $this->branch->id);
    $zNow = InverseNormal::zScoreForServiceLevel(99.0);
    $zNew = InverseNormal::zScoreForServiceLevel(99.9);

    $simulation = $this->postJson(MEIO_API.'/simulate', ['service_levels' => ['AX' => 99.9]])->assertOk()->json('data');
    $byQuadrant = collect($simulation['quadrants'])->keyBy('quadrant');

    // The safety stock is linear in z: FAST (the only AX pair, 10.00 each) goes from 108.02 to 108.02 * z(99.9 %) / z(99 %).
    $expected = $fast['safety_stock_qty'] * ($zNew / $zNow - 1) * 10.0;

    expect($simulation['currency'])->toBe('EUR')
        ->and($simulation['delta_working_capital'])->toBeGreaterThan(300.0)
        ->and($simulation['delta_working_capital'])->toEqualWithDelta($expected, 1.0)
        ->and($byQuadrant)->toHaveCount(9)
        ->and($byQuadrant['AX']['current_service_level_pct'])->toEqual(99)
        ->and($byQuadrant['AX']['new_service_level_pct'])->toEqual(99.9)
        ->and($byQuadrant['AX']['delta'])->toEqualWithDelta($expected, 1.0)
        ->and($byQuadrant['CZ']['delta'])->toEqual(0)
        ->and($byQuadrant['CZ']['new_service_level_pct'])->toEqual(85)
        ->and($simulation['projected']['safety_stock_value'])->toEqualWithDelta($simulation['current']['safety_stock_value'] + $simulation['delta_working_capital'], 0.02)
        ->and($simulation['projected']['average_inventory_value'])->toEqualWithDelta($simulation['current']['average_inventory_value'] + $simulation['delta_working_capital'], 0.02);

    // Nothing was written.
    expect($this->getJson(MEIO_API.'/policies')->json('data.default.service_levels.AX'))->toEqual(99)
        ->and(meioParameter($this, 'FAST-1', $this->branch->id)['safety_stock_qty'])->toEqual($fast['safety_stock_qty']);
});

it('frees working capital when the service levels are lowered, quadrant by quadrant', function (): void {
    $simulation = $this->postJson(MEIO_API.'/simulate', ['service_levels' => ['AX' => 95, 'CZ' => 60]])->assertOk()->json('data');
    $byQuadrant = collect($simulation['quadrants'])->keyBy('quadrant');

    expect($simulation['delta_working_capital'])->toBeLessThan(0.0)
        ->and($byQuadrant['AX']['delta'])->toBeLessThan(0.0)
        ->and($byQuadrant['CZ']['delta'])->toBeLessThan(0.0)
        ->and(array_sum(array_column($simulation['quadrants'], 'delta')))->toEqualWithDelta($simulation['delta_working_capital'], 0.02);
});

it('simulates nothing new when the service levels are the current ones', function (): void {
    $simulation = $this->postJson(MEIO_API.'/simulate', ['service_levels' => ['AX' => 99, 'CZ' => 85]])->assertOk()->json('data');

    expect($simulation['delta_working_capital'])->toEqualWithDelta(0.0, 0.02);
});

it('refuses a simulation without or with impossible service levels', function (array $payload, string $field): void {
    $this->postJson(MEIO_API.'/simulate', $payload)->assertUnprocessable()->assertJsonValidationErrors($field);
})->with([
    'missing' => [[], 'service_levels'],
    'empty' => [['service_levels' => []], 'service_levels'],
    'above the maximum' => [['service_levels' => ['AX' => 100]], 'service_levels.AX'],
    'below the minimum' => [['service_levels' => ['BY' => 10]], 'service_levels.BY'],
    'not a number' => [['service_levels' => ['CZ' => 'high']], 'service_levels.CZ'],
]);

it('applies a simulation to the policy only when the manager asks for it', function (): void {
    $this->postJson(MEIO_API.'/simulate/apply', ['service_levels' => ['AX' => 99.5, 'AY' => 98.5]])->assertOk()
        ->assertJsonPath('data.service_levels.AX', 99.5)
        ->assertJsonPath('data.service_levels.AY', 98.5)
        ->assertJsonPath('data.service_levels.CZ', 85);

    $simulation = $this->postJson(MEIO_API.'/simulate', ['service_levels' => ['AX' => 99.5]])->assertOk()->json('data');
    $ax = collect($simulation['quadrants'])->firstWhere('quadrant', 'AX');

    expect($ax['current_service_level_pct'])->toEqual(99.5)
        ->and($simulation['delta_working_capital'])->toEqualWithDelta(0.0, 0.02);

    // The next recalculation sizes the safety stock on the applied level.
    $this->travelTo('2026-06-16 07:00:00');
    meioRecalculate($this);

    expect(meioParameter($this, 'FAST-1', $this->branch->id)['target_service_level_pct'])->toEqual(99.5);
});

it('simulates and applies for one warehouse with its own policy', function (): void {
    $this->postJson(MEIO_API.'/simulate/apply', ['warehouse_id' => $this->branch->id, 'service_levels' => ['AX' => 99.9]])->assertOk()
        ->assertJsonPath('data.warehouse_id', $this->branch->id)
        ->assertJsonPath('data.service_levels.AX', 99.9);

    $policies = $this->getJson(MEIO_API.'/policies')->json('data');

    expect($policies['default']['service_levels']['AX'])->toEqual(99)
        ->and($policies['warehouses'])->toHaveCount(1);

    $this->travelTo('2026-06-16 07:00:00');
    meioRecalculate($this);

    expect(meioParameter($this, 'FAST-1', $this->branch->id)['target_service_level_pct'])->toEqual(99.9);
});
