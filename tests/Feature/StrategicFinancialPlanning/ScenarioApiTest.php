<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\StrategicFinancialPlanning\Domain\Services\DriverCatalog;

require_once __DIR__.'/PlanningFeatureSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    sfpfSetUp($this);
    $this->plan = sfpfCreatePlan($this);
    $this->url = SFPF_API.'/'.$this->plan['id'].'/scenarios';
});

test('the scenarios of a plan are listed in their order with their drivers', function (): void {
    $response = $this->getJson($this->url)->assertOk()->assertJsonCount(3, 'data');

    expect(array_column($response->json('data'), 'kind'))->toBe(['base', 'optimistic', 'stress'])
        ->and(array_keys($response->json('data.0.drivers')))->toEqualCanonicalizing(DriverCatalog::keys());
});

test('a custom scenario is a copy of the scenario it starts from and of the base case by default', function (): void {
    $stressId = sfpfScenarioId($this->plan, 'stress');
    $fromStress = $this->postJson($this->url, ['name' => 'Aggressive growth', 'copy_from' => $stressId])->assertCreated()->json('data');
    $fromBase = $this->postJson($this->url, ['name' => 'Plain copy'])->assertCreated()->json('data');
    $stress = array_column($this->plan['scenarios'], null, 'kind')['stress'];
    $base = array_column($this->plan['scenarios'], null, 'kind')['base'];

    expect($fromStress['kind'])->toBe('custom')->and($fromStress['name'])->toBe('Aggressive growth')->and($fromStress['sort_order'])->toBe(3)
        ->and($fromStress['drivers'])->toEqual($stress['drivers'])->and($fromBase['drivers'])->toEqual($base['drivers'])->and($fromBase['sort_order'])->toBe(4)
        ->and(DB::table('scenario_assumptions')->count())->toBe(5 * count(DriverCatalog::keys()));
});

test('a custom scenario can be created with its own drivers, overrides and revenue mix in one call', function (): void {
    $created = $this->postJson($this->url, [
        'name' => 'Custom', 'drivers' => ['dso' => 77, 'volume_growth_pct' => 9],
        'overrides' => [['driver_key' => 'price_index_pct', 'value' => 4, 'month_from' => 13, 'month_to' => 24]],
        'revenue_mix' => [['category' => 'Services', 'share_pct' => 100]],
    ])->assertCreated()->json('data');

    expect($created['drivers']['dso'])->toEqual(77)->and($created['drivers']['volume_growth_pct'])->toEqual(9)
        ->and($created['overrides'])->toHaveCount(1)->and($created['overrides'][0])->toMatchArray(['driver_key' => 'price_index_pct', 'month_from' => 13, 'month_to' => 24])
        ->and($created['revenue_mix'])->toHaveCount(1);
});

test('a scenario needs a name and can only be copied from a scenario of the same plan', function (): void {
    $other = sfpfCreatePlan($this, ['name' => 'Other plan']);

    $this->postJson($this->url, ['copy_from' => sfpfScenarioId($this->plan, 'base')])->assertUnprocessable()->assertJsonValidationErrors('name');
    $this->postJson($this->url, ['name' => 'Foreign', 'copy_from' => sfpfScenarioId($other, 'base')])->assertNotFound();
});

test('the drivers of a scenario are saved in place, validated against the catalog and bounded', function (): void {
    $id = sfpfScenarioId($this->plan, 'base');
    $url = $this->url.'/'.$id;

    $saved = $this->putJson($url, ['drivers' => ['dso' => 75, 'volume_growth_pct' => 6.5]])->assertOk()->json('data');
    $before = array_column($this->plan['scenarios'], null, 'kind')['base']['drivers'];

    expect($saved['drivers']['dso'])->toEqual(75)->and($saved['drivers']['volume_growth_pct'])->toEqual(6.5)->and($saved['drivers']['dpo'])->toEqual($before['dpo'])
        ->and(DB::table('scenario_assumptions')->where('scenario_id', $id)->count())->toBe(count(DriverCatalog::keys()));

    $this->putJson($url, ['drivers' => ['made_up' => 1]])->assertUnprocessable()->assertJsonValidationErrors('drivers.made_up');
    $this->putJson($url, ['drivers' => ['dso' => 500]])->assertUnprocessable()->assertJsonValidationErrors('drivers.dso');
    $this->putJson($url, ['drivers' => ['volume_growth_pct' => -80]])->assertUnprocessable()->assertJsonValidationErrors('drivers.volume_growth_pct');
    $this->putJson($url, ['drivers' => ['dso' => 'slow']])->assertUnprocessable()->assertJsonValidationErrors('drivers.dso');
});

test('month range overrides are replaced as a whole and validated', function (): void {
    $id = sfpfScenarioId($this->plan, 'base');
    $url = $this->url.'/'.$id;
    $override = ['driver_key' => 'volume_growth_pct', 'value' => 10, 'month_from' => 7, 'month_to' => 12];

    $first = $this->putJson($url, ['overrides' => [$override, ['driver_key' => 'dso', 'value' => 40, 'month_from' => 1, 'month_to' => 6]]])->assertOk()->json('data');
    $second = $this->putJson($url, ['overrides' => [$override]])->assertOk()->json('data');
    $none = $this->putJson($url, ['overrides' => []])->assertOk()->json('data');

    expect($first['overrides'])->toHaveCount(2)->and($second['overrides'])->toHaveCount(1)->and($none['overrides'])->toBe([])
        ->and($first['drivers']['volume_growth_pct'])->toEqual($none['drivers']['volume_growth_pct']);

    $this->putJson($url, ['overrides' => [['driver_key' => 'dso', 'value' => 40, 'month_from' => 12, 'month_to' => 7]]])->assertUnprocessable()->assertJsonValidationErrors('overrides.0.month_to');
    $this->putJson($url, ['overrides' => [['driver_key' => 'dso', 'value' => 400, 'month_from' => 1, 'month_to' => 7]]])->assertUnprocessable()->assertJsonValidationErrors('overrides.0.value');
    $this->putJson($url, ['overrides' => [['driver_key' => 'nope', 'value' => 1]]])->assertUnprocessable()->assertJsonValidationErrors('overrides.0.value');
    $this->putJson($url, ['overrides' => [['value' => 1]]])->assertUnprocessable()->assertJsonValidationErrors('overrides.0.driver_key');
    $this->putJson($url, ['overrides' => [['driver_key' => 'dso', 'value' => 40, 'month_from' => 61]]])->assertUnprocessable()->assertJsonValidationErrors('overrides.0.month_from');
});

test('the revenue mix of a scenario is saved and cleared', function (): void {
    $url = $this->url.'/'.sfpfScenarioId($this->plan, 'base');
    $mix = [
        ['category' => 'Products', 'share_pct' => 70, 'volume_growth_delta_pct' => 3, 'price_index_delta_pct' => 0.5],
        ['category' => 'Services', 'share_pct' => 30, 'volume_growth_delta_pct' => -1, 'price_index_delta_pct' => 0],
    ];

    $saved = $this->putJson($url, ['revenue_mix' => $mix])->assertOk()->json('data.revenue_mix');
    $cleared = $this->putJson($url, ['revenue_mix' => []])->assertOk()->json('data.revenue_mix');

    expect($saved)->toHaveCount(2)->and($saved[0]['category'])->toBe('Products')->and($saved[1]['share_pct'])->toEqual(30)->and($cleared)->toBe([]);

    $this->putJson($url, ['revenue_mix' => [['share_pct' => 50]]])->assertUnprocessable()->assertJsonValidationErrors('revenue_mix.0.category');
    $this->putJson($url, ['revenue_mix' => [['category' => 'X', 'share_pct' => 150]]])->assertUnprocessable()->assertJsonValidationErrors('revenue_mix.0.share_pct');
});

test('only a custom scenario can be renamed and deleted, the presets keep their name and stay', function (): void {
    $baseId = sfpfScenarioId($this->plan, 'base');
    $custom = $this->postJson($this->url, ['name' => 'Mine'])->assertCreated()->json('data.id');

    $this->putJson($this->url.'/'.$baseId, ['name' => 'Renamed base'])->assertOk()->assertJsonPath('data.name', null);
    $this->putJson($this->url.'/'.$custom, ['name' => 'Renamed mine'])->assertOk()->assertJsonPath('data.name', 'Renamed mine');
    $this->deleteJson($this->url.'/'.$baseId)->assertUnprocessable()->assertJsonValidationErrors('scenario');
    $this->deleteJson($this->url.'/'.$custom)->assertOk();

    expect(DB::table('financial_scenarios')->count())->toBe(3)->and(DB::table('scenario_assumptions')->where('scenario_id', $custom)->count())->toBe(0);
});

test('a scenario is only reachable through its own plan and its own company', function (): void {
    $other = sfpfCreatePlan($this, ['name' => 'Other plan']);
    $foreignScenario = sfpfScenarioId($other, 'base');

    $this->putJson($this->url.'/'.$foreignScenario, ['drivers' => ['dso' => 10]])->assertNotFound();
    $this->deleteJson($this->url.'/'.sfpfScenarioId($other, 'stress'))->assertNotFound();

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->putJson($this->url.'/'.sfpfScenarioId($this->plan, 'base'), ['drivers' => ['dso' => 10]])->assertNotFound();
    $this->postJson($this->url, ['name' => 'Intruder'])->assertNotFound();
});

test('the read-only roles list the scenarios but cannot change them', function (): void {
    treasuryActor($this, 'accountant_readonly');

    $this->getJson($this->url)->assertOk()->assertJsonCount(3, 'data');
    $this->postJson($this->url, ['name' => 'Nope'])->assertForbidden();
    $this->putJson($this->url.'/'.sfpfScenarioId($this->plan, 'base'), ['drivers' => ['dso' => 10]])->assertForbidden();
    $this->deleteJson($this->url.'/'.sfpfScenarioId($this->plan, 'base'))->assertForbidden();
});
