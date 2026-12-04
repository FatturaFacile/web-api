<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\StrategicFinancialPlanning\Domain\Services\DriverCatalog;

require_once __DIR__.'/PlanningFeatureSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    sfpfSetUp($this);
});

test('a plan is created with the three preset scenarios, the default covenants and a balanced opening balance sheet', function (): void {
    $plan = sfpfCreatePlan($this);

    expect($plan['jurisdiction'])->toBe('IT_OIC')->and($plan['currency'])->toBe('EUR')->and($plan['horizon_months'])->toBe(36)->and($plan['status'])->toBe('draft')
        ->and($plan['opening_source'])->toBe('manual')->and($plan['start_month'])->toBe('2027-01-01')
        ->and(array_column($plan['scenarios'], 'kind'))->toBe(['base', 'optimistic', 'stress'])
        ->and(array_column($plan['covenants'], 'code'))->toEqualCanonicalizing(['dscr_6m', 'dscr_12m', 'pfn_ebitda', 'pfn_equity', 'min_liquidity'])
        ->and($plan['headcount'])->toBe([])->and($plan['capex'])->toBe([])->and($plan['debts'])->toBe([]);

    $o = $plan['opening'];
    $assets = $o['cash'] + $o['receivables'] + $o['inventory'] + $o['vat_credit'] + $o['fixed_assets_net'];
    $liabilities = $o['overdraft'] + $o['payables'] + $o['vat_payable'] + $o['tax_payable'] + $o['provision'] + $o['term_debt'];

    expect($assets)->toEqualWithDelta($liabilities + $o['share_capital'] + $o['legal_reserves'] + $o['retained_earnings'] + $o['current_result'], 0.001);
});

test('every scenario stores the full driver set and the presets move the drivers against the base case', function (): void {
    $plan = sfpfCreatePlan($this);
    $byKind = array_column($plan['scenarios'], null, 'kind');

    foreach ($byKind as $scenario) {
        expect(array_keys($scenario['drivers']))->toEqualCanonicalizing(DriverCatalog::keys());
    }

    expect($byKind['stress']['drivers']['volume_growth_pct'])->toEqualWithDelta($byKind['base']['drivers']['volume_growth_pct'] - 12, 0.0001)
        ->and($byKind['optimistic']['drivers']['volume_growth_pct'])->toEqualWithDelta($byKind['base']['drivers']['volume_growth_pct'] + 4, 0.0001)
        ->and($byKind['stress']['drivers']['dso'])->toEqualWithDelta($byKind['base']['drivers']['dso'] + 20, 0.0001)
        ->and($byKind['base']['drivers']['base_monthly_revenue'])->toEqual(1000000)
        ->and($byKind['base']['name'])->toBeNull()
        ->and(DB::table('scenario_assumptions')->count())->toBe(3 * count(DriverCatalog::keys()));
});

test('the regime is detected from the company: a Swiss company gets Swiss GAAP FER and francs', function (): void {
    $swiss = sfpfSwissTenant();
    treasuryActor($this, 'accountant', $swiss);

    $plan = sfpfCreatePlan($this);

    expect($plan['jurisdiction'])->toBe('CH_FER')->and($plan['currency'])->toBe('CHF')
        ->and(array_column($plan['scenarios'], 'drivers')[0]['tfr_rate_pct'])->toEqual(0)
        ->and(array_column($plan['scenarios'], 'drivers')[0]['vat_rate_pct'])->toEqual(8.1);
});

test('the regime, the currency, the horizon and the first month can be chosen', function (): void {
    $plan = sfpfCreatePlan($this, ['jurisdiction' => 'CH_FER', 'currency' => 'CHF', 'horizon_months' => 60, 'start_month' => '2027-03-17', 'fx_chf_eur' => 1.05, 'description' => 'Five year plan']);

    expect($plan['jurisdiction'])->toBe('CH_FER')->and($plan['currency'])->toBe('CHF')->and($plan['horizon_months'])->toBe(60)->and($plan['start_month'])->toBe('2027-03-01')
        ->and($plan['fx_chf_eur'])->toEqual(1.05)->and($plan['description'])->toBe('Five year plan');
});

test('a plan is refused without a name, a valid regime, a horizon between 12 and 60 months or the manual opening balances', function (): void {
    $this->postJson(SFPF_API, sfpfPlanPayload(['name' => '']))->assertUnprocessable()->assertJsonValidationErrors('name');
    $this->postJson(SFPF_API, sfpfPlanPayload(['jurisdiction' => 'DE_HGB']))->assertUnprocessable()->assertJsonValidationErrors('jurisdiction');
    $this->postJson(SFPF_API, sfpfPlanPayload(['horizon_months' => 11]))->assertUnprocessable()->assertJsonValidationErrors('horizon_months');
    $this->postJson(SFPF_API, sfpfPlanPayload(['horizon_months' => 61]))->assertUnprocessable()->assertJsonValidationErrors('horizon_months');
    $this->postJson(SFPF_API, sfpfPlanPayload(['currency' => 'USD']))->assertUnprocessable()->assertJsonValidationErrors('currency');
    $this->postJson(SFPF_API, sfpfPlanPayload(['opening_source' => 'guess']))->assertUnprocessable()->assertJsonValidationErrors('opening_source');
    $this->postJson(SFPF_API, ['name' => 'No opening', 'opening_source' => 'manual'])->assertUnprocessable()->assertJsonValidationErrors('opening');
    $this->postJson(SFPF_API, sfpfPlanPayload(['opening' => ['cash' => 'a lot']]))->assertUnprocessable()->assertJsonValidationErrors('opening.cash');

    expect(DB::table('financial_plans')->count())->toBe(0);
});

test('a plan can be listed, filtered by status, shown with all its parts, renamed, archived and deleted with everything below it', function (): void {
    $plan = sfpfCreatePlan($this);
    sfpfCreatePlan($this, ['name' => 'Second plan']);

    $this->getJson(SFPF_API)->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.total', 2);
    $this->getJson(SFPF_API.'/'.$plan['id'])->assertOk()->assertJsonPath('data.name', 'Piano 2027-2029')->assertJsonCount(3, 'data.scenarios')->assertJsonCount(5, 'data.covenants');

    $this->putJson(SFPF_API.'/'.$plan['id'], ['name' => 'Renamed', 'status' => 'active', 'horizon_months' => 48])->assertOk()
        ->assertJsonPath('data.name', 'Renamed')->assertJsonPath('data.status', 'active')->assertJsonPath('data.horizon_months', 48);
    $this->getJson(SFPF_API.'?status=active')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.name', 'Renamed');
    $this->putJson(SFPF_API.'/'.$plan['id'], ['status' => 'frozen'])->assertUnprocessable()->assertJsonValidationErrors('status');

    $this->deleteJson(SFPF_API.'/'.$plan['id'])->assertOk();
    $this->getJson(SFPF_API.'/'.$plan['id'])->assertNotFound();

    expect(DB::table('financial_plans')->count())->toBe(1)->and(DB::table('financial_scenarios')->count())->toBe(3)
        ->and(DB::table('scenario_assumptions')->count())->toBe(3 * count(DriverCatalog::keys()))->and(DB::table('covenant_thresholds')->count())->toBe(5);
});

test('the opening balance can be replaced by hand and rebases the run rate drivers of every scenario', function (): void {
    $plan = sfpfCreatePlan($this);
    $opening = sfpfOpening();
    $opening['ltm_revenue'] = 24000000;
    $opening['ltm_cogs'] = 14400000;
    $opening['receivables'] = 2400000;

    $updated = $this->putJson(SFPF_API.'/'.$plan['id'].'/opening', ['opening_source' => 'manual', 'opening' => $opening])->assertOk()->json('data');
    $byKind = array_column($updated['scenarios'], null, 'kind');

    expect($byKind['base']['drivers']['base_monthly_revenue'])->toEqual(2000000)
        ->and($byKind['base']['drivers']['gross_margin_pct'])->toEqual(40)
        ->and($byKind['stress']['drivers']['dso'] - $byKind['base']['drivers']['dso'])->toEqualWithDelta(20.0, 0.001)
        ->and($byKind['base']['drivers']['volume_growth_pct'])->toEqual(2)
        ->and($updated['opening']['receivables'])->toEqual(2400000);

    $this->putJson(SFPF_API.'/'.$plan['id'].'/opening', ['opening_source' => 'manual'])->assertUnprocessable()->assertJsonValidationErrors('opening');
});

test('a plan of another company is neither listed nor readable, changeable or deletable', function (): void {
    $plan = sfpfCreatePlan($this);

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(SFPF_API)->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(SFPF_API.'/'.$plan['id'])->assertNotFound();
    $this->putJson(SFPF_API.'/'.$plan['id'], ['name' => 'Hijacked'])->assertNotFound();
    $this->putJson(SFPF_API.'/'.$plan['id'].'/opening', ['opening_source' => 'manual', 'opening' => sfpfOpening()])->assertNotFound();
    $this->deleteJson(SFPF_API.'/'.$plan['id'])->assertNotFound();
    $this->getJson(SFPF_API.'/'.$plan['id'].'/scenarios')->assertNotFound();

    expect(DB::table('financial_plans')->where('name', 'Hijacked')->count())->toBe(0)->and(DB::table('financial_plans')->count())->toBe(1);
});

test('the finance roles write, the read-only roles read and the other members are refused', function (): void {
    $plan = sfpfCreatePlan($this);

    treasuryActor($this, 'accountant_readonly');
    $this->getJson(SFPF_API)->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(SFPF_API.'/'.$plan['id'])->assertOk();
    $this->postJson(SFPF_API, sfpfPlanPayload())->assertForbidden();
    $this->putJson(SFPF_API.'/'.$plan['id'], ['name' => 'Nope'])->assertForbidden();
    $this->deleteJson(SFPF_API.'/'.$plan['id'])->assertForbidden();

    treasuryActor($this, 'member');
    $this->getJson(SFPF_API)->assertForbidden();
    $this->getJson(SFPF_API.'/meta')->assertForbidden();
});

test('the meta endpoint lists the drivers with their bounds, the enums, the default covenants and the tornado shocks', function (): void {
    $meta = $this->getJson(SFPF_API.'/meta')->assertOk()->json('data');

    expect(array_keys($meta['drivers']))->toEqualCanonicalizing(DriverCatalog::keys())
        ->and($meta['drivers']['dso'])->toMatchArray(['group' => 'working_capital', 'unit' => 'days', 'min' => 0, 'max' => 180])
        ->and($meta['jurisdictions'])->toBe(['IT_OIC', 'CH_FER'])
        ->and($meta['amortization_types'])->toBe(['french', 'italian', 'bullet'])
        ->and($meta['benchmarks'])->toBe(['fixed', 'euribor', 'saron'])
        ->and($meta['covenant_codes'])->toHaveCount(5)
        ->and($meta['default_covenants']['dscr_6m']['threshold'])->toEqual(1)
        ->and($meta['sensitivity_shocks'])->toHaveKeys(['volume_growth_pct', 'dso', 'interest_shock_bps'])
        ->and($meta['horizon_months'])->toBe(['min' => 12, 'max' => 60, 'default' => 36])
        ->and($meta['monte_carlo'])->toBe(['min_iterations' => 50, 'max_iterations' => 500, 'default_iterations' => 250]);
});
