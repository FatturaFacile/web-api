<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\StrategicFinancialPlanning\Models\FinancialScenario;

require_once __DIR__.'/PlanningFeatureSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    sfpfSetUp($this);
    $this->plan = sfpfCreatePlan($this);
    $this->base = sfpfScenarioId($this->plan, 'base');
    $this->stress = sfpfScenarioId($this->plan, 'stress');
    $this->url = SFPF_API.'/'.$this->plan['id'];
});

/**
 * @param  array<string, mixed>  $body
 * @return array<string, mixed>
 */
function sfpfSimulate(object $test, string $scenarioId, array $body = []): array
{
    return $test->postJson($test->url.'/scenarios/'.$scenarioId.'/simulate', $body)->assertOk()->json('data');
}

test('a scenario is simulated into 36 months of three statements that balance to the cent, annual roll-ups, KPIs and covenant results', function (): void {
    $result = sfpfSimulate($this, $this->base);

    expect($result['months'])->toHaveCount(36)->and($result['annual'])->toHaveCount(3)->and($result['solver']['all_balanced'])->toBeTrue()
        ->and($result['solver']['max_iterations'])->toBeLessThanOrEqual(50)->and($result['persisted'])->toBeFalse()
        ->and($result['plan'])->toMatchArray(['id' => $this->plan['id'], 'jurisdiction' => 'IT_OIC', 'currency' => 'EUR', 'horizon_months' => 36, 'start_month' => '2027-01'])
        ->and($result['scenario'])->toMatchArray(['id' => $this->base, 'kind' => 'base'])
        ->and($result['kpis'])->toHaveKeys(['ending_cash', 'min_liquidity', 'min_dscr_12m', 'total_ebitda', 'peak_overdraft'])
        ->and($result['governance']['code'])->toBe('it_art_2086')
        ->and($result['series'])->toHaveKeys(['dscr_6m', 'dscr_12m', 'pfn_ebitda', 'min_liquidity']);

    foreach ($result['months'] as $month) {
        expect($month['balance']['check'])->toEqual(0)->and($month['income'])->toHaveKeys(['revenue', 'ebitda', 'net_income'])->and($month['cashflow'])->toHaveKeys(['operating', 'closing_cash']);
    }

    expect(array_column($result['assessments'], 'code'))->toContain('dscr_6m', 'it_dscr_6m', 'it_art_2446', 'it_art_2447', 'it_fiscal_debt');
});

test('the tornado analysis is part of the answer unless it is switched off', function (): void {
    $with = sfpfSimulate($this, $this->base);
    $without = sfpfSimulate($this, $this->base, ['with_sensitivity' => false]);

    expect($with['sensitivity']['drivers'])->toHaveCount(8)->and($with['sensitivity']['baseline'])->toHaveKeys(['ending_cash', 'min_dscr_12m', 'total_ebitda'])
        ->and($with['sensitivity']['drivers'][0])->toHaveKeys(['driver', 'shock', 'low', 'high', 'delta_low', 'delta_high', 'swing_ending_cash'])
        ->and($without['sensitivity'])->toBeNull();
});

test('ad hoc driver changes recalculate the scenario without saving anything', function (): void {
    $plain = sfpfSimulate($this, $this->base, ['with_sensitivity' => false]);
    $slow = sfpfSimulate($this, $this->base, ['with_sensitivity' => false, 'drivers' => ['dso' => 150]]);
    $growth = sfpfSimulate($this, $this->base, ['with_sensitivity' => false, 'drivers' => ['volume_growth_pct' => 20]]);

    expect($slow['kpis']['ending_cash'])->toBeLessThan($plain['kpis']['ending_cash'])->and($slow['drivers']['values']['dso'])->toEqual(150)
        ->and($growth['kpis']['total_revenue'])->toBeGreaterThan($plain['kpis']['total_revenue'])
        ->and(DB::table('projected_statements_monthly')->count())->toBe(0)->and(DB::table('solvency_assessments')->count())->toBe(0);

    $stored = $this->getJson($this->url.'/scenarios')->json('data.0.drivers.dso');

    expect($stored)->not->toEqual(150);
});

test('month range overrides sent with the simulation replace the stored ones and change the projection', function (): void {
    $plain = sfpfSimulate($this, $this->base, ['with_sensitivity' => false]);
    $slump = sfpfSimulate($this, $this->base, ['with_sensitivity' => false, 'overrides' => [['driver_key' => 'volume_growth_pct', 'value' => -40, 'month_from' => 7, 'month_to' => 18]]]);

    expect($slump['months'][5]['income']['revenue'])->toEqual($plain['months'][5]['income']['revenue'])
        ->and($slump['months'][17]['income']['revenue'])->toBeLessThan($plain['months'][17]['income']['revenue'])
        ->and($slump['drivers']['overrides']['volume_growth_pct'])->toHaveCount(1);
});

test('the simulation refuses unknown or out of range drivers and overrides', function (): void {
    $url = $this->url.'/scenarios/'.$this->base.'/simulate';

    $this->postJson($url, ['drivers' => ['made_up' => 1]])->assertUnprocessable()->assertJsonValidationErrors('drivers.made_up');
    $this->postJson($url, ['drivers' => ['dso' => 999]])->assertUnprocessable()->assertJsonValidationErrors('drivers.dso');
    $this->postJson($url, ['overrides' => [['driver_key' => 'dso', 'value' => 999, 'month_from' => 1, 'month_to' => 3]]])->assertUnprocessable()->assertJsonValidationErrors('overrides.0.value');
});

test('saving a simulation stores the drivers, the 36 months and the assessments, and saving again replaces them', function (): void {
    $saved = sfpfSimulate($this, $this->base, ['with_sensitivity' => false, 'persist' => true, 'drivers' => ['dso' => 61]]);

    expect($saved['persisted'])->toBeTrue()
        ->and(DB::table('projected_statements_monthly')->where('scenario_id', $this->base)->count())->toBe(36)
        ->and(DB::table('solvency_assessments')->where('scenario_id', $this->base)->count())->toBe(count($saved['assessments']))
        ->and(DB::table('projected_statements_monthly')->where('scenario_id', $this->base)->max('balance_check'))->toEqual(0);

    $scenarios = $this->getJson($this->url.'/scenarios')->json('data');

    expect($scenarios[0]['drivers']['dso'])->toEqual(61);

    sfpfSimulate($this, $this->base, ['with_sensitivity' => false, 'persist' => true, 'drivers' => ['dso' => 40]]);

    expect(DB::table('projected_statements_monthly')->where('scenario_id', $this->base)->count())->toBe(36)
        ->and(DB::table('scenario_assumptions')->where('scenario_id', $this->base)->count())->toBe(count($saved['drivers']['values']));
});

test('the saved results of a scenario can be read back with their assessments', function (): void {
    $url = $this->url.'/scenarios/'.$this->base.'/results';
    $empty = $this->getJson($url)->assertOk()->json('data');

    expect($empty['months'])->toBe([])->and($empty['calculated_at'])->toBeNull();

    $saved = sfpfSimulate($this, $this->base, ['with_sensitivity' => false, 'persist' => true]);
    $results = $this->getJson($url)->assertOk()->json('data');

    expect($results['months'])->toHaveCount(36)->and($results['calculated_at'])->not->toBeNull()
        ->and($results['months'][0]['period'])->toBe('2027-01')->and($results['months'][0]['balance']['check'])->toEqual(0)
        ->and($results['months'][35]['cashflow']['closing_cash'])->toEqual($saved['months'][35]['cashflow']['closing_cash'])
        ->and(array_column($results['assessments'], 'code'))->toEqual(array_column($saved['assessments'], 'code'));
});

test('a 60 month plan projects 60 months and 5 years', function (): void {
    $plan = sfpfCreatePlan($this, ['name' => 'Five years', 'horizon_months' => 60]);
    $result = $this->postJson(SFPF_API.'/'.$plan['id'].'/scenarios/'.sfpfScenarioId($plan, 'base').'/simulate', ['with_sensitivity' => false])->assertOk()->json('data');

    expect($result['months'])->toHaveCount(60)->and($result['annual'])->toHaveCount(5)->and($result['months'][59]['period'])->toBe('2031-12');
});

test('the plan items flow into the projection: a hire, a machine and a loan change the statements', function (): void {
    $plain = sfpfSimulate($this, $this->base, ['with_sensitivity' => false]);

    $this->putJson($this->url.'/headcount', ['lines' => [['role' => 'Sales', 'headcount' => 3, 'gross_annual_salary' => 60000, 'start_month' => 4]]])->assertOk();
    $this->putJson($this->url.'/capex', ['items' => [['category' => 'Machinery', 'amount' => 600000, 'month' => 6, 'useful_life_months' => 60]]])->assertOk();
    $this->putJson($this->url.'/debts', ['facilities' => [['name' => 'Loan', 'principal' => 500000, 'start_month' => 6, 'duration_months' => 48, 'amortization' => 'french', 'benchmark' => 'euribor', 'spread_bps' => 250]]])->assertOk();

    $with = sfpfSimulate($this, $this->base, ['with_sensitivity' => false]);

    expect($with['months'][3]['income']['personnel'])->toBeGreaterThan($plain['months'][3]['income']['personnel'])
        ->and($with['months'][5]['cashflow']['capex'])->toEqual(-600000)
        ->and($with['months'][5]['cashflow']['drawdowns'])->toEqual(500000)
        ->and($with['months'][10]['debt']['principal'])->toBeGreaterThan($plain['months'][10]['debt']['principal'])
        ->and($with['solver']['all_balanced'])->toBeTrue();
});

test('the covenant thresholds of the plan decide the traffic lights', function (): void {
    $this->putJson($this->url.'/covenants', ['thresholds' => [['code' => 'min_liquidity', 'comparator' => 'min', 'threshold' => 99000000, 'warning_margin' => 0, 'is_active' => true]]])->assertOk();

    $result = sfpfSimulate($this, $this->base, ['with_sensitivity' => false]);
    $byCode = array_column($result['assessments'], null, 'code');

    expect($byCode['min_liquidity']['status'])->toBe('red')->and($byCode['min_liquidity']['first_breach_month'])->toBe(1)->and($byCode)->not->toHaveKey('dscr_6m');
});

test('the stress scenario ends with less cash than the base case, with the Italian early warning in red', function (): void {
    $base = sfpfSimulate($this, $this->base, ['with_sensitivity' => false]);
    $stress = sfpfSimulate($this, $this->stress, ['with_sensitivity' => false]);

    expect($stress['kpis']['ending_cash'])->toBeLessThan($base['kpis']['ending_cash'])->and($stress['overall'])->toBe('red')->and($stress['governance']['status'])->toBe('red')
        ->and($stress['kpis']['first_negative_cash_month'])->not->toBeNull();
});

test('a Swiss plan reports the Art. 716a and 725 CO checks and no TFR', function (): void {
    $plan = sfpfCreatePlan($this, ['name' => 'Swiss plan', 'jurisdiction' => 'CH_FER', 'currency' => 'CHF']);
    $result = $this->postJson(SFPF_API.'/'.$plan['id'].'/scenarios/'.sfpfScenarioId($plan, 'base').'/simulate', ['with_sensitivity' => false])->assertOk()->json('data');
    $governance = array_values(array_filter($result['assessments'], static fn (array $a): bool => $a['group'] === 'governance'));

    expect($result['governance']['code'])->toBe('ch_art_716a_725')->and(array_column($governance, 'code'))->toBe(['ch_art_725_liquidity', 'ch_art_725a', 'ch_art_725b'])
        ->and($result['months'][0]['income']['personnel_tfr'])->toEqual(0)->and($result['months'][0]['income']['personnel_pension'])->toBeGreaterThan(0);
});

test('the Monte Carlo endpoint returns reproducible P10, P50 and P90 bands', function (): void {
    $url = $this->url.'/scenarios/'.$this->base.'/monte-carlo';
    $first = $this->postJson($url, ['iterations' => 50, 'seed' => 11])->assertOk()->json('data.monte_carlo');
    $again = $this->postJson($url, ['iterations' => 50, 'seed' => 11])->assertOk()->json('data.monte_carlo');

    expect($first)->toEqual($again)->and($first['iterations'])->toBe(50)->and($first['months'])->toHaveCount(36)->and($first['ending_cash'])->toHaveKeys(['p10', 'p50', 'p90'])
        ->and($first['ending_cash']['p10'])->toBeLessThanOrEqual($first['ending_cash']['p90'])
        ->and($first['probability_liquidity_shortfall'])->toBeGreaterThanOrEqual(0)->and($first['probability_liquidity_shortfall'])->toBeLessThanOrEqual(1);

    $this->postJson($url, ['iterations' => 10])->assertUnprocessable()->assertJsonValidationErrors('iterations');
    $this->postJson($url, ['iterations' => 501])->assertUnprocessable()->assertJsonValidationErrors('iterations');
    $this->postJson($url, ['drivers' => ['made_up' => 1]])->assertUnprocessable()->assertJsonValidationErrors('drivers.made_up');
});

test('the comparison lists the scenarios side by side with their KPIs, statuses, annual figures and monthly series', function (): void {
    $comparison = $this->getJson($this->url.'/compare')->assertOk()->json('data');

    expect($comparison['scenarios'])->toHaveCount(3)->and(array_column(array_column($comparison['scenarios'], 'scenario'), 'kind'))->toBe(['base', 'optimistic', 'stress']);

    foreach ($comparison['scenarios'] as $row) {
        expect($row['series']['closing_cash'])->toHaveCount(36)->and($row['series']['periods'])->toHaveCount(36)->and($row['series']['dscr_12m'])->toHaveCount(36)
            ->and($row['annual'])->toHaveCount(3)->and($row['kpis'])->toHaveKey('ending_cash')->and(['green', 'amber', 'red'])->toContain($row['overall']);
    }

    $kpi = array_column(array_column($comparison['scenarios'], 'kpis'), 'ending_cash');

    expect($kpi[1])->toBeGreaterThan($kpi[0])->and($kpi[2])->toBeLessThan($kpi[0]);

    $one = $this->getJson($this->url.'/compare?scenario_ids[]='.$this->stress)->assertOk()->json('data.scenarios');

    expect($one)->toHaveCount(1)->and($one[0]['scenario']['kind'])->toBe('stress');

    $this->getJson($this->url.'/compare?scenario_ids[]=not-a-uuid')->assertUnprocessable()->assertJsonValidationErrors('scenario_ids.0');
});

test('a scenario is simulated only through its own plan and company', function (): void {
    $other = sfpfCreatePlan($this, ['name' => 'Other plan']);
    $foreign = sfpfScenarioId($other, 'base');

    $this->postJson($this->url.'/scenarios/'.$foreign.'/simulate')->assertNotFound();
    $this->postJson($this->url.'/scenarios/'.$foreign.'/monte-carlo', ['iterations' => 50])->assertNotFound();
    $this->getJson($this->url.'/scenarios/'.$foreign.'/results')->assertNotFound();

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->postJson($this->url.'/scenarios/'.$this->base.'/simulate')->assertNotFound();
    $this->postJson($this->url.'/scenarios/'.$this->base.'/monte-carlo', ['iterations' => 50])->assertNotFound();
    $this->getJson($this->url.'/compare')->assertNotFound();
    $this->getJson($this->url.'/scenarios/'.$this->base.'/results')->assertNotFound();

    expect(FinancialScenario::withoutGlobalScopes()->count())->toBe(6)->and(DB::table('projected_statements_monthly')->count())->toBe(0);
});

test('the read-only roles recalculate and compare but cannot save', function (): void {
    treasuryActor($this, 'accountant_readonly');

    $this->postJson($this->url.'/scenarios/'.$this->base.'/simulate', ['with_sensitivity' => false])->assertOk()->assertJsonCount(36, 'data.months');
    $this->postJson($this->url.'/scenarios/'.$this->base.'/monte-carlo', ['iterations' => 50])->assertOk();
    $this->getJson($this->url.'/compare')->assertOk();
    $this->getJson($this->url.'/scenarios/'.$this->base.'/results')->assertOk();
    $this->postJson($this->url.'/scenarios/'.$this->base.'/simulate', ['persist' => true, 'with_sensitivity' => false])->assertForbidden();

    treasuryActor($this, 'member');
    $this->postJson($this->url.'/scenarios/'.$this->base.'/simulate')->assertForbidden();

    expect(DB::table('projected_statements_monthly')->count())->toBe(0);
});
