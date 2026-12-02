<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;

require_once __DIR__.'/PlanningFeatureSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    sfpfSetUp($this);
    $this->plan = sfpfCreatePlan($this);
    $this->url = SFPF_API.'/'.$this->plan['id'];
});

test('the headcount plan is replaced as a whole and returned with the plan', function (): void {
    $lines = [
        ['role' => 'Sales manager', 'headcount' => 2, 'gross_annual_salary' => 65000, 'start_month' => 4],
        ['role' => 'Leaving operator', 'headcount' => -1, 'gross_annual_salary' => 42000, 'start_month' => 10, 'end_month' => 24],
    ];

    $first = $this->putJson($this->url.'/headcount', ['lines' => $lines])->assertOk()->json('data.headcount');
    $second = $this->putJson($this->url.'/headcount', ['lines' => [$lines[0]]])->assertOk()->json('data.headcount');

    expect($first)->toHaveCount(2)->and($first[0]['role'])->toBe('Sales manager')->and($first[0]['end_month'])->toBeNull()->and($first[1]['headcount'])->toEqual(-1)->and($first[1]['end_month'])->toBe(24)
        ->and($second)->toHaveCount(1)->and(DB::table('plan_headcount_lines')->whereNull('deleted_at')->count())->toBe(1);

    $this->putJson($this->url.'/headcount', ['lines' => []])->assertOk()->assertJsonPath('data.headcount', []);
});

test('the headcount plan is validated', function (): void {
    $line = ['role' => 'Sales', 'headcount' => 1, 'gross_annual_salary' => 50000, 'start_month' => 1];

    $this->putJson($this->url.'/headcount', [])->assertUnprocessable()->assertJsonValidationErrors('lines');
    $this->putJson($this->url.'/headcount', ['lines' => [[...$line, 'role' => '']]])->assertUnprocessable()->assertJsonValidationErrors('lines.0.role');
    $this->putJson($this->url.'/headcount', ['lines' => [[...$line, 'headcount' => 0]]])->assertUnprocessable()->assertJsonValidationErrors('lines.0.headcount');
    $this->putJson($this->url.'/headcount', ['lines' => [[...$line, 'gross_annual_salary' => -1]]])->assertUnprocessable()->assertJsonValidationErrors('lines.0.gross_annual_salary');
    $this->putJson($this->url.'/headcount', ['lines' => [[...$line, 'start_month' => 61]]])->assertUnprocessable()->assertJsonValidationErrors('lines.0.start_month');
    $this->putJson($this->url.'/headcount', ['lines' => [[...$line, 'start_month' => 10, 'end_month' => 5]]])->assertUnprocessable()->assertJsonValidationErrors('lines.0.end_month');
});

test('the capex plan starts depreciating the month after the purchase unless told otherwise', function (): void {
    $items = [
        ['category' => 'Machinery', 'amount' => 600000, 'month' => 6, 'useful_life_months' => 60],
        ['category' => 'Vehicles', 'amount' => 80000, 'month' => 12, 'useful_life_months' => 48, 'depreciation_start_month' => 15],
    ];

    $capex = $this->putJson($this->url.'/capex', ['items' => $items])->assertOk()->json('data.capex');

    expect($capex)->toHaveCount(2)->and($capex[0]['depreciation_start_month'])->toBe(7)->and($capex[0]['amount'])->toEqual(600000)->and($capex[1]['depreciation_start_month'])->toBe(15)
        ->and($capex[1]['useful_life_months'])->toBe(48);

    $this->putJson($this->url.'/capex', ['items' => [[...$items[0], 'useful_life_months' => 0]]])->assertUnprocessable()->assertJsonValidationErrors('items.0.useful_life_months');
    $this->putJson($this->url.'/capex', ['items' => [[...$items[0], 'amount' => -5]]])->assertUnprocessable()->assertJsonValidationErrors('items.0.amount');
    $this->putJson($this->url.'/capex', ['items' => [[...$items[0], 'month' => 0]]])->assertUnprocessable()->assertJsonValidationErrors('items.0.month');
});

test('the debt and leasing schedule keeps the amortization, the benchmark, the rate and the spread', function (): void {
    $facilities = [
        ['name' => 'Term loan', 'principal' => 500000, 'start_month' => 6, 'duration_months' => 48, 'amortization' => 'french', 'benchmark' => 'saron', 'spread_bps' => 250],
        ['name' => 'Lease', 'principal' => 120000, 'start_month' => 3, 'duration_months' => 24, 'amortization' => 'italian', 'benchmark' => 'fixed', 'fixed_rate_pct' => 4.25],
    ];

    $debts = $this->putJson($this->url.'/debts', ['facilities' => $facilities])->assertOk()->json('data.debts');

    expect($debts)->toHaveCount(2)->and($debts[0])->toMatchArray(['name' => 'Lease', 'amortization' => 'italian', 'benchmark' => 'fixed'])
        ->and($debts[0]['fixed_rate_pct'])->toEqual(4.25)->and($debts[1]['spread_bps'])->toEqual(250)->and($debts[1]['amortization'])->toBe('french');

    $bad = $facilities[0];
    $this->putJson($this->url.'/debts', ['facilities' => [[...$bad, 'amortization' => 'balloon']]])->assertUnprocessable()->assertJsonValidationErrors('facilities.0.amortization');
    $this->putJson($this->url.'/debts', ['facilities' => [[...$bad, 'benchmark' => 'libor']]])->assertUnprocessable()->assertJsonValidationErrors('facilities.0.benchmark');
    $this->putJson($this->url.'/debts', ['facilities' => [[...$bad, 'duration_months' => 0]]])->assertUnprocessable()->assertJsonValidationErrors('facilities.0.duration_months');
    $this->putJson($this->url.'/debts', ['facilities' => [[...$bad, 'principal' => -1]]])->assertUnprocessable()->assertJsonValidationErrors('facilities.0.principal');
});

test('the bank covenant thresholds are replaced, switched off and validated', function (): void {
    $thresholds = [
        ['code' => 'dscr_6m', 'comparator' => 'min', 'threshold' => 1.25, 'warning_margin' => 0.15, 'is_active' => true],
        ['code' => 'pfn_ebitda', 'comparator' => 'max', 'threshold' => 3.5, 'warning_margin' => 0.5, 'is_active' => false],
    ];

    $covenants = $this->putJson($this->url.'/covenants', ['thresholds' => $thresholds])->assertOk()->json('data.covenants');
    $byCode = array_column($covenants, null, 'code');

    expect($covenants)->toHaveCount(2)->and($byCode['dscr_6m']['threshold'])->toEqual(1.25)->and($byCode['dscr_6m']['is_active'])->toBeTrue()->and($byCode['pfn_ebitda']['is_active'])->toBeFalse()
        ->and(DB::table('covenant_thresholds')->whereNull('deleted_at')->count())->toBe(2);

    $this->putJson($this->url.'/covenants', ['thresholds' => [['code' => 'made_up', 'comparator' => 'min', 'threshold' => 1]]])->assertUnprocessable()->assertJsonValidationErrors('thresholds.0.code');
    $this->putJson($this->url.'/covenants', ['thresholds' => [['code' => 'dscr_6m', 'comparator' => 'between', 'threshold' => 1]]])->assertUnprocessable()->assertJsonValidationErrors('thresholds.0.comparator');
    $this->putJson($this->url.'/covenants', ['thresholds' => [$thresholds[0], $thresholds[0]]])->assertUnprocessable()->assertJsonValidationErrors('thresholds.0.code');
    $this->putJson($this->url.'/covenants', ['thresholds' => [['code' => 'dscr_6m', 'comparator' => 'min']]])->assertUnprocessable()->assertJsonValidationErrors('thresholds.0.threshold');
});

test('the plan items of a plan of another company cannot be touched and the read-only roles cannot change them', function (): void {
    $line = ['role' => 'Sales', 'headcount' => 1, 'gross_annual_salary' => 50000, 'start_month' => 1];

    treasuryActor($this, 'accountant_readonly');
    $this->putJson($this->url.'/headcount', ['lines' => [$line]])->assertForbidden();
    $this->putJson($this->url.'/capex', ['items' => []])->assertForbidden();
    $this->putJson($this->url.'/debts', ['facilities' => []])->assertForbidden();
    $this->putJson($this->url.'/covenants', ['thresholds' => []])->assertForbidden();

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->putJson($this->url.'/headcount', ['lines' => [$line]])->assertNotFound();
    $this->putJson($this->url.'/covenants', ['thresholds' => []])->assertNotFound();

    expect(DB::table('plan_headcount_lines')->count())->toBe(0)->and(DB::table('covenant_thresholds')->count())->toBe(5);
});
